"""Check a Pages deployment or local preview using Playwright and system Chromium."""
import os
import shutil
import sys
from playwright.sync_api import sync_playwright, expect

url, revision, build = sys.argv[1:]
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(
        executable_path=shutil.which("chromium") or shutil.which("google-chrome")
    )
    for width, height in [(1280, 800), (375, 812)]:
        page = browser.new_page(viewport={"width": width, "height": height})
        page.on("pageerror", lambda error: print(error))
        page.on("console", lambda msg: print(msg.text) if msg.type == "error" else None)
        assemblies = []
        page.on("response", lambda res: assemblies.append(res.url)
                if res.ok and "/_framework/Hearthbound.Sim." in res.url else None)
        page.goto(url)
        expect(page.locator("#source")).to_have_attribute(
            "href", "https://github.com/oJerico/hearthbound/commit/" + revision)
        expect(page.locator("#source")).to_have_text(revision[:7])
        expect(page.locator("#build")).to_have_text(build)
        expect(page.locator("#status")).to_have_text("Check passed", timeout=60000)
        expect(page.locator("#answer")).to_have_text("5050")
        assert assemblies, "Simulation assembly did not load"
        assert page.evaluate("document.documentElement.scrollWidth <= innerWidth")
        if os.getenv("SCREENSHOTS"):
            page.screenshot(path=f"build/browser-{width}.png", full_page=True)
        page.context.set_offline(True)
        page.get_by_role("button", name="Run again").click()
        expect(page.locator("#status")).to_have_text("2 checks passed")
        expect(page.locator("#answer")).to_have_text("5050")
        print(f"{width}px: build {build}, {revision[:7]}, 5050 and offline rerun passed")
        page.close()

    # A static result or a JS fallback must not pass with the C# library missing.
    page = browser.new_page()
    page.route("**/_framework/Hearthbound.Sim.*", lambda route: route.abort())
    page.goto(url)
    expect(page.locator("#status")).to_have_attribute("data-state", "failed", timeout=60000)
    expect(page.locator("#answer")).not_to_have_text("5050")
    print("Missing assembly correctly prevented success")
    browser.close()

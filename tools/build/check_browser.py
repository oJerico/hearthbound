"""Check a Pages deployment or a local preview using Playwright and system Chromium.

Plays the golden run from sim-tests/golden/part-1.run in the page, tap by tap, and checks that the
page's own run record is the same text. The native tests replay the same file, so a pass here means
the browser build and the native build agree to the checksum after every phase.
"""
import os
import pathlib
import shutil
import sys
from playwright.sync_api import sync_playwright, expect

url, revision, build = sys.argv[1:]
repository = os.getenv("GITHUB_REPOSITORY", "oJerico/inherit-the-winter")
root = pathlib.Path(__file__).resolve().parents[2]
golden = (root / "sim-tests/golden/part-1.run").read_text(encoding="utf-8").replace("\r", "").strip()
lines = [line.split() for line in golden.split("\n")]
seed = next(words[1] for words in lines if words[0] == "seed")
commands = [words[1:] for words in lines if words[0] == "command"]
AVOIDABILITY = {"unavoidable", "forced", "shifted", "avoidable"}


def fits(page, where):
    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth"), f"The page scrolls sideways: {where}"


def tap(page, name, args):
    if name == "SetHeat":
        page.locator(f'[data-household="{args[0]}"][data-level="{args[1]}"]').click()
    elif name == "AssignApprentice":
        page.locator(f'[data-apprentice="{args[0]}"]').click()
    elif name == "SealDoors":
        page.locator("#seal").click()
    elif name == "ResolveWinter":
        page.locator("#winter").click()
    else:
        raise AssertionError(f"The golden run holds a command this check cannot tap: {name}")


def read_report(page):
    """The winter report must explain every harm it lists, and the replay must match."""
    expect(page.locator("body")).to_have_attribute("data-phase", "reckoning")
    expect(page.locator("#report-line")).not_to_be_empty()
    expect(page.locator("#replay")).to_have_attribute("data-matches", "true")
    harms = page.locator("[data-harm]")
    for at in range(harms.count()):
        harm = harms.nth(at)
        assert harm.locator("table.causes tr").count() >= 3, "A harm does not list its causes"
        assert harm.locator("[data-avoidability]").get_attribute("data-avoidability") in AVOIDABILITY
    return harms.count()


def read_loyalty(page):
    """Open every resident after the winter: the amounts in each Why panel must add up to the loyalty it shows."""
    folds = page.locator("[data-why]")
    assert folds.count() > 0, "No resident has a Why panel after the winter"
    moved = 0
    for at in range(folds.count()):
        fold = folds.nth(at)
        who = fold.get_attribute("data-why")
        fold.locator("summary").click()
        expect(fold.locator("table.sums")).to_be_visible()
        amounts = [int(cell.get_attribute("data-amount")) for cell in fold.locator("[data-amount]").all()]
        total = int(fold.locator("[data-total]").get_attribute("data-total"))
        assert amounts and sum(amounts) == total, f"The Why panel of {who} does not add up: {amounts} against {total}"
        assert 0 <= total <= 100, f"The loyalty of {who} is outside 0 to 100: {total}"
        for row in fold.locator("tr[data-source]").all():
            assert row.locator("td span").inner_text().strip().endswith("."), f"A part of {who}'s loyalty has no finished line"
        moved += total != amounts[0]
    assert moved > 0, "The golden winter moved nobody's loyalty"
    fits(page, "the Why panels open")
    return folds.count(), moved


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
                if res.ok and "/_framework/InheritTheWinter.Sim." in res.url else None)
        page.goto(url)
        expect(page.locator("#source")).to_have_attribute(
            "href", "https://github.com/" + repository + "/commit/" + revision)
        expect(page.locator("#source")).to_have_text(revision[:7])
        expect(page.locator("#build")).to_have_text(build)
        expect(page.locator("#status")).to_have_attribute("data-state", "ready", timeout=60000)
        assert assemblies, "Simulation assembly did not load"
        fits(page, "start")

        # The golden run, tapped in the page.
        page.locator("#seed").fill(seed)
        page.locator("#begin").click()
        expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
        fits(page, "the Sealing")
        for name, *args in commands:
            tap(page, name, args)
            fits(page, "after " + name)
        harms = read_report(page)
        people, moved = read_loyalty(page)
        record = page.locator("#record").input_value().replace("\r", "").strip()
        assert record == golden, "The page's run record differs from the golden run:\n" + record
        if os.getenv("SCREENSHOTS"):
            page.screenshot(path=f"build/browser-{width}.png", full_page=True)

        # The same winter again with the network off: a refused command, then a full winter.
        page.context.set_offline(True)
        page.locator("#again").click()
        expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
        page.locator('[data-household="h1"][data-level="warm"]').click()
        page.locator('[data-household="h2"][data-level="warm"]').click()
        expect(page.locator('[data-household-card="h2"] [role="alert"]')).not_to_be_empty()
        expect(page.locator('[data-household="h2"][data-level="warm"]')).to_have_attribute("aria-pressed", "false")
        fits(page, "a refused command")
        page.locator('[data-household="h2"][data-level="cold"]').click()
        page.locator('[data-household="h3"][data-level="adequate"]').click()
        page.locator("#seal").click()
        page.locator("#winter").click()
        read_report(page)
        read_loyalty(page)
        print(f"{width}px: build {build}, {revision[:7]}, golden run matched with {harms} harms explained, "
              f"{people} Why panels added up and {moved} loyalties moved, offline rerun passed")
        page.close()

    # A static page or a JS fallback must not pass with the C# library missing.
    page = browser.new_page()
    page.route("**/_framework/InheritTheWinter.Sim.*", lambda route: route.abort())
    page.goto(url)
    expect(page.locator("#status")).to_have_attribute("data-state", "failed", timeout=60000)
    expect(page.locator("#begin")).to_have_count(0)
    print("Missing assembly correctly prevented a run")
    browser.close()

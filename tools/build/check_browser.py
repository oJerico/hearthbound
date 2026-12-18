"""Check a Pages deployment or a local preview using Playwright and system Chromium.

Plays the golden run from sim-tests/golden/bad-winter.run in the page, tap by tap, through the Sealing, the
winter and the Reckoning, reads who will comply before the doors are sealed and the Chronicle after the Reckoning
closes, and checks that the page's own run record is the same text. The native tests replay the same file, so a pass here means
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
golden = (root / "sim-tests/golden/bad-winter.run").read_text(encoding="utf-8").replace("\r", "").strip()
lines = [line.split() for line in golden.split("\n")]
seed = next(words[1] for words in lines if words[0] == "seed")
commands = [words[1:] for words in lines if words[0] == "command"]
AVOIDABILITY = {"unavoidable", "forced", "shifted", "avoidable"}
COMPLIANCE = {"gladly", "grudgingly", "refuses"}
ENTRIES = {"sealing", "apprentice", "harm", "quiet-winter", "demand", "quiet-reckoning", "admission", "hearing",
           "match", "leadership", "succession", "promise-kept", "promise-broken"}


def fits(page, where):
    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth"), f"The page scrolls sideways: {where}"
    # A missing value drawn as text is a bug in the page, never a line from the simulation.
    stray = page.evaluate(r"(document.querySelector('#screen').innerText.match(/\b(null|undefined|NaN)\b/) || [''])[0]")
    assert not stray, f"The page shows the word {stray}: {where}"


def tap(page, name, args):
    if name == "SetHeat":
        page.locator(f'[data-household="{args[0]}"][data-level="{args[1]}"]').click()
    elif name == "AssignApprentice":
        page.locator(f'[data-apprentice="{args[0]}"]').click()
    elif name == "SealDoors":
        page.locator("#seal").click()
    elif name == "ResolveWinter":
        page.locator("#winter").click()
    elif name == "AnswerItem":
        page.locator(f'[data-item="{args[0]}"][data-answer="{args[1]}"]').click()
    elif name == "CloseReckoning":
        page.locator("#close").click()
    else:
        raise AssertionError(f"The golden run holds a command this check cannot tap: {name}")


def read_compliance(page):
    """With every household's heat set, each resident who is asked says how they will answer, and why."""
    expect(page.locator("#compliance-line")).not_to_be_empty()
    answers = page.locator("[data-comply]")
    assert answers.count() > 0, "Nobody's compliance shows with every household's heat set"
    for at in range(answers.count()):
        answer = answers.nth(at)
        who = answer.get_attribute("data-comply")
        assert answer.get_attribute("data-answer") in COMPLIANCE, f"{who} gives an answer that is not one of the three"
        for line in answer.locator("span, small").all():
            assert line.inner_text().strip().endswith("."), f"The compliance of {who} has an unfinished line: {line.inner_text()}"
    fits(page, "who will comply")
    return answers.count()


def read_chronicle(page):
    """At the Turn of the year the Chronicle holds the year, and a name in it opens that resident's loyalty."""
    entries = page.locator("#chronicle [data-entry]")
    assert entries.count() >= 4, f"The Chronicle holds too little of the year: {entries.count()} entries"
    for at in range(entries.count()):
        entry = entries.nth(at)
        assert entry.get_attribute("data-entry") in ENTRIES, "The Chronicle holds an entry of a kind this check does not know"
        assert entry.locator("p.line").inner_text().strip().endswith("."), "A Chronicle entry has an unfinished line"
    assert entries.first.get_attribute("data-entry") == "sealing", "The year in the Chronicle does not open with the Sealing"
    link = page.locator("#chronicle [data-person]").first
    who = link.get_attribute("data-person")
    link.click()
    expect(page.locator(f'[data-why="{who}"]')).to_have_attribute("open", "")
    fits(page, "the Chronicle")
    return entries.count()


def read_report(page, phase):
    """The winter report must explain every harm it lists, and the replay must match."""
    expect(page.locator("body")).to_have_attribute("data-phase", phase)
    expect(page.locator("#report-line")).not_to_be_empty()
    expect(page.locator("#replay")).to_have_attribute("data-matches", "true")
    harms = page.locator("[data-harm]")
    for at in range(harms.count()):
        harm = harms.nth(at)
        assert harm.locator("table.causes tr").count() >= 3, "A harm does not list its causes"
        assert harm.locator("[data-avoidability]").get_attribute("data-avoidability") in AVOIDABILITY
    return harms.count()


def read_agenda(page):
    """At the Reckoning every item says who speaks, why it is heard and what harm is behind it, and offers three answers."""
    expect(page.locator("#agenda-line")).not_to_be_empty()
    expect(page.locator("#ledger-line")).not_to_be_empty()
    items = page.locator("[data-item-card]")
    for at in range(items.count()):
        item = items.nth(at)
        which = item.get_attribute("data-item-card")
        for line in item.locator("p.lead, p.line, ul.links li").all():
            assert line.inner_text().strip().endswith("."), f"Item {which} has an unfinished line: {line.inner_text()}"
        assert item.locator("ul.links li").count() >= 1, f"Item {which} names no harm behind it"
        if item.get_attribute("data-answered") is None and item.locator(".eyebrow").inner_text().lower().startswith("slot"):
            assert item.locator("[data-answer]").count() == 3, f"Item {which} does not offer the three answers"
        else:
            assert item.locator("[data-answer]").count() == 0, f"Item {which} still offers an answer"
    fits(page, "the agenda")
    return items.count()


def read_loyalty(page):
    """Open every resident: the amounts in each Why panel must add up to the loyalty it shows."""
    folds = page.locator("[data-why]")
    assert folds.count() > 0, "No resident has a Why panel after the winter"
    moved = 0
    for at in range(folds.count()):
        fold = folds.nth(at)
        who = fold.get_attribute("data-why")
        if fold.get_attribute("open") is None:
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


def play_new_winters(page, width):
    """Test the two wishes, a quiet close and the optional hearing with the same winter luck."""
    for case in ("good-winter", "peaceful-year", "vote", "majority"):
        scenario = "peaceful-year" if case in ("vote", "majority") else case
        page.locator(f'[data-scenario="{scenario}"]').click()
        page.locator("#seed").fill("1")
        page.locator("#begin").click()
        expect(page.locator(".wish")).to_have_count(2)
        for home in ("h1", "h2", "h3"):
            tap(page, "SetHeat", [home, "cold" if case == "vote" and home == "h3" else "adequate"])
        fits(page, "the new Sealing")
        tap(page, "SealDoors", [])
        tap(page, "ResolveWinter", [])
        assert read_report(page, "reckoning") == 0
        expect(page.locator("#admission")).to_be_visible()
        if case == "good-winter":
            cards = page.locator("[data-item-card]")
            expect(cards).to_have_count(2)
            expect(cards.first).to_contain_text("Anton Brandt")
            expect(cards.last).to_contain_text("Elias Lindqvist")
            assert all("The harm behind it" not in card.inner_text() for card in cards.all())
            if os.getenv("SCREENSHOTS"):
                page.locator(".items").screenshot(path=f"build/browser-{width}-rivals.png")
            cards.first.locator('[data-answer="grant"]').click()
            expect(cards.first).to_contain_text("Keeper’s own household")
            expect(cards.last).to_contain_text("already granted")
            cards.last.locator('[data-answer="grant"]').click()
            expect(cards.last.locator('[role="alert"]')).to_be_visible()
            cards.last.locator('[data-answer="promise"]').click()
            expect(page.locator("[data-promise]")).to_have_count(1)
            expect(cards.last.locator("[data-answer-line]")).to_contain_text("already granted")
            page.locator("#table").click()
            expect(page.locator("#vote-no")).to_be_visible()
            if os.getenv("SCREENSHOTS"):
                page.locator("#admission").screenshot(path=f"build/browser-{width}-choice.png")
            page.locator("#vote-yes").click()
            expect(page.locator("#vote-result")).to_contain_text("4 in favor")
            page.locator(".ballots summary").click()
            expect(page.locator('[data-ballot="r1"]')).to_contain_text("votes yes")
            expect(page.locator('[data-ballot="r2"]')).to_contain_text("household +2")
            expect(page.locator('[data-ballot="r7"]')).to_contain_text("Promised heat +0")
            expect(page.locator("#vote-no")).to_have_count(0)
            if os.getenv("SCREENSHOTS"):
                page.locator("#admission").screenshot(path=f"build/browser-{width}-grant.png")
        else:
            expect(page.locator("[data-item-card]")).to_have_count(0)
            if case in ("vote", "majority"):
                page.locator("#pledge").click()
                expect(page.locator("[data-promise]")).to_contain_text("Voss")
                page.locator("#table").click()
                page.locator("#close").click()
                expect(page.locator(".act [role=alert]")).to_be_visible()
                page.locator("#vote-no").click()
                expect(page.locator('[data-ballot="r1"]')).to_contain_text("votes no")
                page.locator(".ballots summary").click()
                expect(page.locator("[data-ballot]")).to_have_count(6)
                expect(page.locator("#vote-result")).to_contain_text("tie" if case == "vote" else "4 in favor")
                if os.getenv("SCREENSHOTS"):
                    page.locator("#admission").screenshot(path=f"build/browser-{width}-{case}.png")
        fits(page, case)
        page.locator("#close").click()
        assert read_report(page, "turn-of-year") == 0
        if case in ("vote", "majority"):
            expect(page.locator("[data-promise]")).to_contain_text("Settled in year 11")
            expect(page.locator("#ledger-line")).to_contain_text("Still open: 0")
            expect(page.locator('[data-entry="hearing"]')).to_have_count(1)
            if os.getenv("SCREENSHOTS"):
                page.locator("#ledger").screenshot(path=f"build/browser-{width}-kept.png")
        fits(page, "after " + case)
        kind = {"good-winter": "demand", "peaceful-year": "quiet-reckoning", "vote": "admission", "majority": "admission"}[case]
        expect(page.locator(f'[data-entry="{kind}"]')).to_have_count(2 if case == "good-winter" else 1)
        page.locator("#choose-winter").click()
    print(f"{width}px: two rival requests, quiet close, promised hearing, six ballots and replay passed")


def play_challenge(page, width):
    """The challenge year twice with the same luck: once the office is lost and changes hands, once a matched offer and a tie keep it."""
    for case in ("kept", "lost"):
        if case == "kept":
            page.locator('[data-scenario="election-challenge"]').click()
            page.locator("#seed").fill("1")
            page.locator("#begin").click()
        else:
            page.locator("#again").click()
        expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
        expect(page.locator("#challenge")).to_have_attribute("data-held", "false")
        expect(page.locator("#challenge-line")).to_contain_text("stands against")
        expect(page.locator("[data-offer]")).to_have_count(2)
        expect(page.locator("[data-match]")).to_have_count(0)
        fits(page, "a challenge at the Sealing")
        heat = ("warm", "adequate", "cold") if case == "lost" else ("cold", "adequate", "warm")
        for home, level in zip(("h1", "h2", "h3"), heat):
            tap(page, "SetHeat", [home, level])
        tap(page, "SealDoors", [])
        tap(page, "ResolveWinter", [])
        read_report(page, "reckoning")
        read_agenda(page)
        expect(page.locator("[data-match]")).to_have_count(2)
        expect(page.locator("#close-warning")).to_be_visible()
        expect(page.locator("[data-promise]")).to_have_count(1)
        page.locator('[data-match="o1"]').click()
        expect(page.locator('[data-match-line="o1"]')).to_contain_text("You matched this offer")
        expect(page.locator("[data-match]")).to_have_count(1)
        expect(page.locator("[data-promise]")).to_have_count(2)
        fits(page, "a matched offer")
        if os.getenv("SCREENSHOTS"):
            page.locator("#challenge").screenshot(path=f"build/browser-{width}-challenge.png")
        for item in page.locator("[data-item-card]:not([data-answered]) [data-answer=promise]").all():
            item.click()
        page.locator("#close").click()
        read_report(page, "turn-of-year")
        expect(page.locator("#challenge")).to_have_attribute("data-held", "true")
        expect(page.locator("#challenge")).to_have_attribute("data-stays", "false" if case == "lost" else "true")
        expect(page.locator("[data-match]")).to_have_count(0)
        ballots = page.locator("[data-leader-ballot]")
        expect(ballots).to_have_count(6)
        for ballot in ballots.all():
            assert ballot.inner_text().strip().endswith("."), "A leadership ballot has an unfinished line: " + ballot.inner_text()
        expect(page.locator('[data-leader-ballot="r7"]')).to_contain_text("matching promise counts")
        expect(page.locator('[data-leader-ballot="r7"]')).to_have_attribute("data-for", "challenger" if case == "lost" else "keeper")
        expect(page.locator('#chronicle [data-entry="match"]')).to_have_count(1)
        expect(page.locator('#chronicle [data-entry="leadership"]')).to_have_count(1)
        if case == "lost":
            expect(page.locator("#leader-result")).to_contain_text("Carmen Reyes takes the office of Keeper")
            expect(page.locator("#succession-line")).to_contain_text("Carmen Reyes succeeds Ilse Brandt")
            assert page.locator("#succession [data-promise-line]").count() >= 3, "The succession lists too few promises"
            expect(page.locator('#chronicle [data-entry="succession"]')).to_have_count(1)
            expect(page.locator("#succession-shortfall")).to_have_count(0)
            expect(page.locator("[data-answer-line]", has_text="earn no support")).to_have_count(0)
            expect(page.locator("#loyalty h3")).to_have_text("Loyalty to the new Keeper")
            expect(page.locator('[data-why="r5"]')).to_have_count(0)
            expect(page.locator('[data-why="r1"]')).to_have_count(1)
            if os.getenv("SCREENSHOTS"):
                page.locator("#challenge").screenshot(path=f"build/browser-{width}-ballots.png")
                page.locator("#succession").screenshot(path=f"build/browser-{width}-succession.png")
        else:
            expect(page.locator("#leader-result")).to_contain_text("A tie leaves Ilse Brandt in office")
            expect(page.locator("#succession")).to_have_count(0)
            expect(page.locator('#chronicle [data-entry="succession"]')).to_have_count(0)
            expect(page.locator('[data-why="r1"]')).to_have_count(0)
        # Every Why panel adds up under either Keeper.
        for fold in page.locator("[data-why]").all():
            amounts = [int(cell.get_attribute("data-amount")) for cell in fold.locator("[data-amount]").all()]
            total = int(fold.locator("[data-total]").get_attribute("data-total"))
            assert amounts and sum(amounts) == total, f"A Why panel does not add up after the vote: {amounts} against {total}"
        fits(page, "after the vote, " + case)
    print(f"{width}px: a leadership challenge kept on a tie with a matched offer, then lost with a succession, and both replays passed")

    # The next winter as the new Keeper: two mandate promises come due, and the forecast says what each draft does to them.
    page.locator("#successor").click()
    expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
    expect(page.locator("#challenge")).to_have_count(0)
    expect(page.locator("[data-due]")).to_have_count(2)
    expect(page.locator('[data-due][data-outcome="undecided"]')).to_have_count(2)
    expect(page.locator("[data-promises-line]")).to_contain_text("Promises that come due this winter: 2")
    for home, level in zip(("h1", "h2", "h3"), ("adequate", "cold", "warm")):
        tap(page, "SetHeat", [home, level])
    expect(page.locator("[data-promises-line]")).to_contain_text("keeps 2 and breaks 0")
    tap(page, "SetHeat", ["h1", "cold"])
    tap(page, "SetHeat", ["h2", "adequate"])
    expect(page.locator("[data-promises-line]")).to_contain_text("keeps 1 and breaks 1")
    expect(page.locator("[data-promises-line]")).to_contain_text("their largest gain and their largest loss once each. Both can apply in the same winter.")
    expect(page.locator('[data-due="p2"]')).to_contain_text("Hanna Lindqvist +2")
    expect(page.locator('[data-due="p3"]')).to_contain_text("Hanna Lindqvist −4")
    expect(page.locator('[data-due="p3"]')).to_have_attribute("data-outcome", "broken")
    expect(page.locator('[data-due="p3"]')).to_contain_text("Ilse Brandt −12")
    expect(page.locator('[data-comply="r1"]')).to_contain_text("breaks the promise")
    for line in page.locator("[data-due] p").all():
        assert line.inner_text().strip()[-1] in ".0123456789", "A promise that comes due has an unfinished line: " + line.inner_text()
    fits(page, "promises that come due")
    if os.getenv("SCREENSHOTS"):
        page.locator('[data-panel="due"]').screenshot(path=f"build/browser-{width}-due.png")
    tap(page, "SealDoors", [])
    expect(page.locator('[data-due="p3"]')).to_have_attribute("data-outcome", "broken")
    tap(page, "ResolveWinter", [])
    read_report(page, "reckoning")
    read_agenda(page)
    expect(page.locator("#ledger")).to_contain_text("It was broken in the winter of year 11")
    expect(page.locator('[data-why="r1"] tr[data-source="promise-broken"] [data-amount]')).to_have_attribute("data-amount", "-12")
    read_loyalty(page)
    for item in page.locator("[data-item-card]:not([data-answered]) [data-answer=promise]").all():
        item.click()
    page.locator("#close").click()
    read_report(page, "turn-of-year")
    expect(page.locator('#chronicle [data-entry="promise-kept"]')).to_have_count(1)
    expect(page.locator('#chronicle [data-entry="promise-broken"]')).to_have_count(1)
    expect(page.locator("#successor")).to_have_count(0)
    read_chronicle(page)
    fits(page, "after the mandate year")
    page.locator("#choose-winter").click()
    print(f"{width}px: the successor's winter with two mandate promises due, one kept and one broken, and its replay passed")


def play_clash(page, width):
    """One warm place promised twice: at home in answer to an item, and to the Lindqvists by a match. The page warns before the match, after it and beside the Close button, and the match counts for nothing."""
    page.locator('[data-scenario="election-challenge"]').click()
    page.locator("#seed").fill("12")
    page.locator("#begin").click()
    expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
    for home, level in zip(("h1", "h2", "h3"), ("adequate", "cold", "adequate")):
        tap(page, "SetHeat", [home, level])
    tap(page, "SealDoors", [])
    tap(page, "ResolveWinter", [])
    read_report(page, "reckoning")
    read_agenda(page)
    expect(page.locator("[data-clash-line]")).to_have_count(0)
    tap(page, "AnswerItem", ["a2", "refuse"])
    tap(page, "AnswerItem", ["a1", "promise"])
    expect(page.locator('[data-clash-line="o1"]')).to_contain_text("A match here could not be kept in year 11")
    expect(page.locator("#close-clash")).to_have_count(0)
    page.locator('[data-match="o1"]').click()
    expect(page.locator('[data-match-line="o1"]')).to_contain_text("You matched this offer")
    expect(page.locator('[data-clash-line="o1"]')).to_contain_text("your matching promises count for nothing in the vote")
    expect(page.locator("#close-clash")).to_contain_text("your matching promises count for nothing in the vote")
    expect(page.locator('[data-item-card="a1"] [data-answer-line]')).to_contain_text("Conflicting promises earn no support")
    fits(page, "a match that clashes with a promise")
    if os.getenv("SCREENSHOTS"):
        page.locator("#challenge").screenshot(path=f"build/browser-{width}-clash.png")
        page.locator("#close-clash").screenshot(path=f"build/browser-{width}-clash-close.png")
    page.locator("#close").click()
    read_report(page, "turn-of-year")
    expect(page.locator("#challenge")).to_have_attribute("data-stays", "false")
    expect(page.locator("#leader-result")).to_contain_text("The Hall voted 4 for Carmen Reyes and 2 for Ilse Brandt")
    expect(page.locator('[data-leader-ballot="r7"]')).to_contain_text("matching promise counts for nothing")
    expect(page.locator('[data-leader-ballot="r7"]')).to_have_attribute("data-for", "challenger")
    expect(page.locator("[data-clash-line]")).to_have_count(0)
    expect(page.locator('[data-item-card="a1"] [data-answer-line]')).to_contain_text("Conflicting promises earn no support")
    expect(page.locator("#succession-shortfall")).to_contain_text("next winter’s problem for Carmen Reyes")
    fits(page, "after a vote lost with a clashing match")
    page.locator("#choose-winter").click()
    print(f"{width}px: a match that clashes with a promise warned of before it, after it and at the close, counted for nothing, and its replay passed")


def play_mandate(page, width):
    """Promises and a match that all fit, and a lost vote. The mandate written afterwards asks more of next winter than it can give: the answers say what they said before the close, and the succession names it as next winter's problem."""
    page.locator('[data-scenario="election-challenge"]').click()
    page.locator("#seed").fill("1")
    page.locator("#begin").click()
    expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
    for home, level in zip(("h1", "h2", "h3"), ("adequate", "adequate", "cold")):
        tap(page, "SetHeat", [home, level])
    tap(page, "SealDoors", [])
    tap(page, "ResolveWinter", [])
    read_report(page, "reckoning")
    read_agenda(page)
    tap(page, "AnswerItem", ["a1", "promise"])
    tap(page, "AnswerItem", ["a2", "promise"])
    page.locator('[data-match="o2"]').click()
    expect(page.locator('[data-match-line="o2"]')).to_contain_text("You matched this offer")
    expect(page.locator('[data-clash-line="o2"]')).to_have_count(0)
    expect(page.locator("#close-clash")).to_have_count(0)
    before = [line.inner_text() for line in page.locator("[data-answer-line]").all()]
    assert len(before) == 2 and not any("earn no support" in line for line in before), f"A promise that fits is marked before the vote: {before}"
    page.locator("#close").click()
    read_report(page, "turn-of-year")
    expect(page.locator("#challenge")).to_have_attribute("data-stays", "false")
    expect(page.locator('[data-leader-ballot="r2"]')).to_contain_text("Ilse Brandt’s matching promise counts -1.")
    after = [line.inner_text() for line in page.locator("[data-answer-line]").all()]
    assert after == before, f"The close changed what the answers say about the vote: {before} became {after}"
    expect(page.locator("#succession-shortfall")).to_have_text(
        "The Furnace cannot give all the heat now granted and promised for year 11. That is next winter’s problem for Carmen Reyes. "
        "The vote just held was counted before the mandate was written.")
    fits(page, "a mandate that overfills next winter")
    if os.getenv("SCREENSHOTS"):
        page.locator("#succession").screenshot(path=f"build/browser-{width}-shortfall.png")
        page.locator('[data-item-card="a1"]').screenshot(path=f"build/browser-{width}-answers-after.png")
    page.locator("#choose-winter").click()
    print(f"{width}px: a mandate written after the vote left the answers as they were and was named as next winter's problem, and its replay passed")


def play_grudge(page, width):
    """Test D: a child carries a family story into year 20, brings it to the Reckoning, and one grant makes it right while the memory stays."""
    page.locator('[data-scenario="inherited-grudge"]').click()
    page.locator("#seed").fill("6")
    page.locator("#begin").click()
    expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
    # Before anything is decided, the Sealing says who carries a memory and what it costs.
    expect(page.locator("#loyalty h3")).to_have_text("What the Hall remembers")
    expect(page.locator("[data-why]")).to_have_count(2)
    story = page.locator('[data-why="r8"]')
    assert story.get_attribute("open") is None, "A new run opened with a Why panel already unfolded"
    story.locator("summary").click()
    expect(story.locator("table.sums")).to_be_visible()
    expect(story.locator(".total")).to_have_text("44 of 100")
    expect(story.locator("p.line")).to_contain_text("never made right cost the Keeper 6")
    expect(story.locator('tr[data-source="memory"]')).to_contain_text("carries a family story of the winter of year 9")
    expect(story.locator('tr[data-source="memory"]')).to_contain_text("holds it against Ilse Brandt")
    expect(story.locator('tr[data-source="memory"] small')).to_contain_text("Secondhand")
    expect(story.locator('tr[data-source="memory"] small')).to_contain_text("Strength 50 of 100")
    expect(story.locator('tr[data-source="memory"] [data-amount]')).to_have_attribute("data-amount", "-6")
    fits(page, "a family story at the Sealing")
    if os.getenv("SCREENSHOTS"):
        page.locator("#loyalty").screenshot(path=f"build/browser-{width}-story.png")
    for home, level in zip(("h1", "h2", "h3"), ("adequate", "cold", "warm")):
        tap(page, "SetHeat", [home, level])
    tap(page, "SealDoors", [])
    tap(page, "ResolveWinter", [])
    read_report(page, "reckoning")
    assert read_agenda(page) == 1, "The family story did not come to the Reckoning alone"
    item = page.locator("[data-item-card]")
    expect(item.locator("p.lead")).to_contain_text("Elias Lindqvist speaks for the Lindqvist household and brings a family story")
    expect(item).to_contain_text("A family story counts for half the days of its harm")
    fits(page, "a family story at the Reckoning")
    if os.getenv("SCREENSHOTS"):
        item.screenshot(path=f"build/browser-{width}-story-item.png")
    item.locator("[data-answer=grant]").click()
    page.locator("#close").click()
    read_report(page, "turn-of-year")
    # One remedy made it right, and the memory remains with nothing against it.
    story = page.locator('[data-why="r8"]')
    if story.get_attribute("open") is None:
        story.locator("summary").click()
    expect(story.locator(".total")).to_have_text("57 of 100")
    expect(story.locator('tr[data-source="memory"]')).to_contain_text("The memory stays")
    expect(story.locator('tr[data-source="memory"] small')).to_contain_text("Made right")
    expect(story.locator('tr[data-source="memory"] [data-amount]')).to_have_attribute("data-amount", "0")
    expect(story.locator('tr[data-source="demand-granted"] [data-amount]')).to_have_attribute("data-amount", "2")
    expect(page.locator('[data-why="r7"] .total')).to_have_text("67 of 100")
    read_loyalty(page)
    expect(page.locator('#chronicle [data-entry="demand"]')).to_contain_text("The story was made right, and it is still remembered")
    read_chronicle(page)
    expect(page.locator("#replay .checks li")).to_have_count(3)
    fits(page, "after the family story")
    if os.getenv("SCREENSHOTS"):
        page.locator("#loyalty").screenshot(path=f"build/browser-{width}-story-right.png")
    page.locator("#choose-winter").click()
    print(f"{width}px: an inherited grudge explained at the Sealing, brought to the Reckoning, made right by one grant with the memory kept, and its replay passed")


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

        if os.getenv("SCREENSHOTS"):
            page.screenshot(path=f"build/browser-{width}-start.png")
        play_new_winters(page, width)
        play_challenge(page, width)
        play_clash(page, width)
        play_mandate(page, width)
        play_grudge(page, width)
        page.locator('[data-scenario="bad-winter"]').click()
        # The golden run, tapped in the page.
        page.locator("#seed").fill(seed)
        page.locator("#begin").click()
        expect(page.locator("body")).to_have_attribute("data-phase", "sealing")
        fits(page, "the Sealing")
        items = 0
        asked = 0
        for name, *args in commands:
            if name == "SealDoors":
                asked = read_compliance(page)
                if os.getenv("SCREENSHOTS"):
                    page.screenshot(path=f"build/browser-{width}-sealing.png", full_page=True)
            tap(page, name, args)
            fits(page, "after " + name)
            if name == "ResolveWinter":
                read_report(page, "reckoning")
                items = read_agenda(page)
                if os.getenv("SCREENSHOTS"):
                    page.screenshot(path=f"build/browser-{width}-reckoning.png", full_page=True)
        assert items > 0, "The golden winter brought no demand to the Reckoning"
        harms = read_report(page, "turn-of-year")
        assert read_agenda(page) == items, "An item left the agenda when the Reckoning closed"
        expect(page.locator("[data-answered]")).to_have_count(items)
        expect(page.locator("#replay .checks li")).to_have_count(3)
        people, moved = read_loyalty(page)
        entries = read_chronicle(page)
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

        # Still offline: an apprentice whose household is left cold refuses the place, and the forecast says so first.
        page.locator('[data-apprentice="r5"]').click()
        expect(page.locator('[data-comply="r5"]')).to_have_attribute("data-answer", "refuses")
        read_compliance(page)
        if os.getenv("SCREENSHOTS"):
            page.screenshot(path=f"build/browser-{width}-refusal.png", full_page=True)
        page.locator("#seal").click()
        expect(page.locator(".furnace .fact").nth(1)).to_contain_text("Nobody")
        page.locator("#winter").click()
        read_report(page, "reckoning")
        read_loyalty(page)

        # The Reckoning, still offline: it will not close with an item waiting, and a promise goes into the ledger.
        waiting = read_agenda(page)
        assert waiting == items, "The same winter brought a different agenda"
        page.locator("#close").click()
        expect(page.locator(".act [role=alert]")).not_to_be_empty()
        expect(page.locator("body")).to_have_attribute("data-phase", "reckoning")
        expect(page.locator("[data-promise]")).to_have_count(0)
        first = page.locator("[data-item-card]").first.get_attribute("data-item-card")
        page.locator(f'[data-item="{first}"][data-answer="promise"]').click()
        expect(page.locator("[data-promise]")).to_have_count(1)
        expect(page.locator(f'[data-item-card="{first}"]')).to_have_attribute("data-answered", "promise")
        fits(page, "a promise in the ledger")
        for item in page.locator("[data-item-card]:not([data-answered]) [data-answer=refuse]").all():
            item.click()
        page.locator("#close").click()
        read_report(page, "turn-of-year")
        read_agenda(page)
        expect(page.locator("[data-promise]")).to_have_count(1)
        read_loyalty(page)
        read_chronicle(page)
        expect(page.locator('#chronicle [data-entry="apprentice"]')).to_contain_text("refused it")
        if os.getenv("SCREENSHOTS"):
            page.screenshot(path=f"build/browser-{width}-refused-year.png", full_page=True)
        print(f"{width}px: build {build}, {revision[:7]}, golden run matched with {asked} answers on who will comply, {harms} harms "
              f"explained, agenda items answered: {items}, {people} Why panels added up and {moved} loyalties moved, "
              f"{entries} Chronicle entries read, offline rerun with a refused apprentice place and a promise passed")
        page.close()

    # A static page or a JS fallback must not pass with the C# library missing.
    page = browser.new_page()
    page.route("**/_framework/InheritTheWinter.Sim.*", lambda route: route.abort())
    page.goto(url)
    expect(page.locator("#status")).to_have_attribute("data-state", "failed", timeout=60000)
    expect(page.locator("#begin")).to_have_count(0)
    print("Missing assembly correctly prevented a run")
    browser.close()

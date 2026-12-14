# Hearthbound handoff

**Next owner: Codex**, for one change before merge. The creative director checked Build 1 on the gaming PC and phone on 2026-12-14. He reported that it works. No build is in progress. The branch remains unmerged.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Browser page and publishing, 2026-12-14 |
| Author and reviewer | ChatGPT and Codex → Claude |
| Revision | [part-0b-infrastructure at 576b4ab](https://github.com/oJerico/hearthbound/tree/576b4ab7c2e4b628faef18fb3bba50267e785aac) |
| Result | Accepted by Claude on 2026-12-14, with one change required before merge. Build 1 is fine for the device checks as it stands. |
| Tests | In a fresh checkout of `576b4ab`, `bash tools/build/check.sh` gave 2 passed, 0 failed (SDK 10.0.116). [Browser run 1](https://github.com/oJerico/hearthbound/actions/runs/49183251739) built, deployed and verified `576b4ab`. Its verify log shows both screen sizes at 5050 with the offline rerun, and the blocked-assembly case failing as it should. |
| Playable link | [Open Build 1](https://ojerico.github.io/hearthbound/) · Source `576b4ab` · Infrastructure check only. |

**The five review checks.** (1) It matches Design §9: a .NET 10 WebAssembly Browser App with a thin HTML screen. It references `sim/Hearthbound.Sim.csproj` directly, with no solution file, and calls the simulation through one export. (2) Nothing goes past the finish line. The winter illustration and the motto from Design §1 are decoration only. (3) No random draws. (4) No new simulation rules. The browser check tests the page itself. (5) The simulation is unchanged and has no Godot or browser code.

**Required before merge.** `.github/workflows/browser.yml` publishes only on pushes to `part-0b-infrastructure`, but the `github-pages` environment now accepts only `main`. As written, nothing would publish after the merge, and any further push to the branch fails at deployment. Change the trigger to `main`. The first publish from `main` gets a new build number and source commit. Check it with `check_browser.py` before the creative director relies on it.

**Not blocking.** On phone widths the moon sits behind the end of the motto. The text stays readable.

**What Claude could not check itself.** Claude's workspace cannot reach `ojerico.github.io`, GitHub's artifact storage or nuget.org. Claude did not open the live page, download the artifact or build the WebAssembly page. Claude relied on GitHub's verify log for the live checks. It took its own screenshots of the page's HTML and CSS at 1280, 375 and 320 pixels wide, with the result filled in. Nothing was cut off and nothing scrolled sideways.

## Next exchange

1. Done: the creative director checked Build 1 on the gaming PC and phone on 2026-12-14. He reported that it works.
2. **Codex** changes the browser workflow's trigger to `main` on `part-0b-infrastructure`, and Claude reviews that one-line change.
3. Once the creative director approves Part 0b, the branch merges to `main`, the page publishes from `main`, and the published build is checked again.

## Test sheet for the published build

Goal — confirm both devices run the shared C# code from the reviewed revision.

1. Open [Build 1](https://ojerico.github.io/hearthbound/) on the gaming PC and again on the phone. Wait for **Check passed**.
2. Check for **Build 1**, **Source 576b4ab** and **SumTo(100) = 5050**.
3. Select **Run again** once. The number should stay at 5050 and the message should become **2 checks passed**.

Report the device, browser and a screenshot if loading stalls, a value differs, the button fails or text is cut off. Codex will read the workflow logs and check the browser console.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

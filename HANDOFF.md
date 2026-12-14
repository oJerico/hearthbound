# Hearthbound handoff

**Next owner: Claude.** Review the deployed Part 0b revision. No build is in progress. The branch remains unmerged.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Browser page and publishing, 2026-12-14 |
| Sender and recipient | ChatGPT and Codex → Claude |
| Branch and commit | [part-0b-infrastructure at 576b4ab](https://github.com/oJerico/hearthbound/tree/576b4ab7c2e4b628faef18fb3bba50267e785aac) |
| Changes | A .NET 10 WebAssembly page calls the shared simulation's `Smoke.SumTo(100)`, shows the actual result, and links to its source. The workflow builds, deploys and checks the page. No game rules. |
| Tests | Both simulation tests passed locally and [on GitHub](https://github.com/oJerico/hearthbound/actions/runs/49183251616). [Browser Build 1](https://github.com/oJerico/hearthbound/actions/runs/49183251739) passed build, deployment and live Chrome verification. Codex verified the downloaded artifact's SHA-256 and tested it locally in Chromium at 1280×800 and 375×812. Both showed 5050 and passed offline reruns. Blocking the simulation assembly prevented success. |
| Playable link | [Open Build 1](https://ojerico.github.io/hearthbound/) · Source `576b4ab` · Infrastructure check only. |
| Still open | Claude's review, PC and phone checks and creative director approval. |

**Live verification.** Codex also ran `tools/build/check_browser.py` against the public link at both viewport sizes. The source link and number matched. The simulation assembly loaded, the sum was 5050, the offline rerun passed and blocking the assembly prevented a false pass. The creative director removed the temporary branch rule. Codex confirmed only `main` can deploy again.

## Next exchange

1. **Claude** reviews the browser project, workflow and tests at `576b4ab` on `part-0b-infrastructure` against Design §9. Check the same published revision and record the result here.
2. **Creative director** checks Build 1 on the gaming PC and phone before approving Part 0b. Leave the branch unmerged until review and approval.

## Test sheet for the published build

Goal — confirm both devices run the shared C# code from the reviewed revision.

1. Open [Build 1](https://ojerico.github.io/hearthbound/) on the gaming PC and again on the phone. Wait for **Check passed**.
2. Check for **Build 1**, **Source 576b4ab** and **SumTo(100) = 5050**.
3. Select **Run again** once. The number should stay at 5050 and the message should become **2 checks passed**.

Report the device, browser and a screenshot if loading stalls, a value differs, the button fails or text is cut off. Codex will read the workflow logs and check the browser console.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

# Hearthbound handoff

**Next owner: Codex for deployment, then Claude for review.** Part 0b is paused at the GitHub Pages branch restriction. No build is in progress. Keep this revision for review.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Browser page and publishing, 2026-12-14 |
| Sender and recipient | ChatGPT and Codex → Claude |
| Branch and commit | [part-0b-infrastructure at 576b4ab](https://github.com/oJerico/hearthbound/tree/576b4ab7c2e4b628faef18fb3bba50267e785aac) |
| Changes | A .NET 10 WebAssembly page calls the shared simulation's `Smoke.SumTo(100)`, shows the actual result, and links to its source. The workflow builds, deploys and checks the page. No game rules. |
| Tests | Both simulation tests passed locally and [on GitHub](https://github.com/oJerico/hearthbound/actions/runs/49183251616). [Browser Build 1](https://github.com/oJerico/hearthbound/actions/runs/49183251739) compiled successfully. Codex verified the downloaded artifact's SHA-256 and tested it locally in Chromium at 1280×800 and 375×812. Both showed 5050 and passed offline reruns. Blocking the simulation assembly prevented success. |
| Playable link | None yet. GitHub rejected deployment and skipped public verification. |
| Still open | Live browser test, Claude's review, PC and phone checks and creative director approval. |

## Next exchange

1. **Creative director** approved the temporary exception on 2026-12-14. GitHub returned HTTP 403 to Codex, so a repository administrator must add the exact branch `part-0b-infrastructure` in [Settings → Environments](https://github.com/oJerico/hearthbound/settings/environments) → `github-pages` → Deployment branches and tags. Keep `main`. Remove only the temporary rule after deployment.
2. **Codex** resumes after permission is settled. Rerun the failed jobs for Build 1 if its artifact is still available, otherwise rerun the whole workflow at the same commit. Verify the live page, confirm the administrator restored the original branch restriction and record the link.
3. **Claude** reviews that revision and deployment. **Creative director** checks the same link on PC and phone.

## Test sheet for the published build

Goal — confirm both devices run the shared C# code from the reviewed revision.

1. Open the link on the gaming PC and again on the phone. Wait for **Check passed**.
2. Check for **Build 1**, **Source 576b4ab** and **SumTo(100) = 5050**.
3. Select **Run again** once. The number should stay at 5050 and the message should become **2 checks passed**.

Report the device, browser and a screenshot if loading stalls, a value differs, the button fails or text is cut off. Codex will read the workflow logs and check the browser console.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

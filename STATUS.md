# Hearthbound status

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. Hearthbound replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0 and 0b are closed. Part 1 is built on the branch `part-1-sealing-winter` and waits for publishing, ChatGPT's review and the creative director's play. It has one Sealing, one winter and a report of why each harm happened, with a replay check.

GitHub built Part 1 as Build 4 from `7e9e036` and its 67 tests pass. Build 4 is not live, because GitHub only lets `main` publish the page. The link still opens [Build 3](https://ojerico.github.io/hearthbound/) from `85d4706`, the check page with no gameplay.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Built on 2026-12-14. Waits for publishing, review and play. |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Not started |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

The working rules for all three assistants are in `docs/RULES.md`.

## What waits on the creative director

1. **Let Build 4 publish.** In the repository's Settings, under Environments, `github-pages`, add a deployment branch rule for `part-1-sealing-winter`. Then tell Claude or ChatGPT, who publishes the build. `HANDOFF.md` has the steps.
2. **Play Build 4** with the test sheet in `HANDOFF.md`, once it is live.
3. **Approve Part 1**, after ChatGPT's review, so it can join `main`.

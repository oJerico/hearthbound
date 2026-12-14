# Hearthbound status

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. Hearthbound replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0, 0b and 1 are closed. Part 1 has one Sealing, one winter and a report of why each harm happened, with a replay check. The creative director played it and approved it on 2026-12-14, and it is on `main`.

[Play Build 5](https://ojerico.github.io/hearthbound/?build=5), published from `main` at `554abff`. All 67 tests passed and GitHub verified the live build in Chrome at 1280 and 375 pixels wide.

The game's new name is *Inherit the Winter*, and the Hearth becomes the Furnace. The creative director gave the go on 2026-12-14. The rename is built on the branch `part-1b-rename` at `b7722ad` and waits for ChatGPT's review and a look from the creative director. GitHub built it as Build 6, which is not live. The repository, this page's title and the link keep the old name until the rename joins `main`.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Built on 2026-12-14. Waits for publishing, review and a look. |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Not started |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

The working rules for all three assistants are in `docs/RULES.md`.

## What waits on the creative director

1. **Let Build 6 publish.** In the repository's Settings, under Environments, `github-pages`, add a deployment branch rule for `part-1b-rename`, and remove the rule for `part-1-sealing-winter`. Then tell Claude or ChatGPT.
2. **Look at Build 6** once it is live, using the test sheet in `HANDOFF.md`, and approve the rename.
3. **Rename the repository** after the rename joins `main`. `HANDOFF.md` has the steps.
4. **Give the go for Part 2.**

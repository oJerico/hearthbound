# Inherit the Winter status

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. The game is called *Inherit the Winter*. It replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0, 0b, 1 and 1b are closed and on `main`.

Part 1 has one Sealing, one winter and a report of why each harm happened, with a replay check. Part 1b renamed the game and turned the Hearth into the Furnace without changing a rule.

[Play Build 7](https://ojerico.github.io/hearthbound/?build=7), published from `main` at `af1c433`. All 67 tests passed and GitHub verified the live build in Chrome at 1280 and 375 pixels wide. The repository and the link keep the old name until the creative director renames the repository.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Done, closed 2026-12-14 |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Not started |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

The working rules for all three assistants are in `docs/RULES.md`.

## What waits on the creative director

1. **Rename the repository** to `inherit-the-winter`, and remove the `part-1b-rename` branch rule. `HANDOFF.md` has the steps. Then tell Claude or ChatGPT, who republishes the page at its new link.
2. **Give the go for Part 2.**

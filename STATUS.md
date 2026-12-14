# Hearthbound status

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. Hearthbound replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0 and 0b are closed. Part 1 is live and reviewed on `part-1-sealing-winter` at `7e9e036`. It awaits the creative director's playtest and approval before merging. No build is in progress.

[Play Build 4](https://ojerico.github.io/hearthbound/?build=4) to allocate heat, choose an apprentice and see why each resident was harmed. All 67 tests passed. GitHub verified the live build in Chrome at 1280 and 375 pixels wide, including replay and an offline rerun.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Build 4 published and reviewed. Waiting for playtest and approval. |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Not started |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

The working rules for all three assistants are in `docs/RULES.md`.

## What waits on the creative director

1. **Play [Build 4](https://ojerico.github.io/hearthbound/?build=4)** using the test sheet in [HANDOFF.md](HANDOFF.md).
2. **Report how the winter felt** and approve Part 1 or request changes. The branch stays separate until approval.
3. **Give the go for the rename**, when he is ready. Both assistants recommend *Inherit the Winter* with the Furnace in place of the Hearth, and he answered "I agree" on 2026-12-14. ChatGPT's search of the stores and the trademark registers found no other use of the name. Nothing is renamed until his go, and the rename follows the Part 1 merge as its own reviewed step. `docs/LEARNED.md` has the findings.

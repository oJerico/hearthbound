# Inherit the Winter status

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` on `main` still describes the bunker until the `design-great-hall` branch is merged. ChatGPT reviewed Claude's response and all twelve mechanics on `main` at `8ee6ba6`, and Claude accepted that review in `HANDOFF.md`. ChatGPT checked Claude's wording fixes at `64bc81f` and recommends merging the Great Hall document. Jerico retains merge approval. Step 0 is unchanged.

**Architecture review.** Both assessments are in [HANDOFF.md](HANDOFF.md#review-outcome-and-next-decisions). Claude has two cases to consider before Step 1, covering room identity after a split and safe bed swaps. Neither blocks the design merge or Part 2. No new architecture, engine version or cleanup has been approved.

**Director decisions.** Residents choose partners subject to kinship rules. Admissions stop at 60 and births continue. The middle test run targets 35–55 residents by year 50. Founder succession or sufficient public demand triggers the first leadership vote. The additional posts are storekeeper, builder, teacher and expedition leader. A wing starts with a plain name, and the Keeper grants its lasting name at the Reckoning. The great door stays barred all winter with no exceptions, and newcomers enter at the thaw.

**The look is low-poly 3D** with a fixed isometric view. Which low-poly style it uses, such as rounded or boxy, is open, and the creative director has approved none yet.

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. The game is called *Inherit the Winter*. It replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0, 0b, 1 and 1b are closed and on `main`.

Part 1 has one Sealing, one winter and a report of why each harm happened, with a replay check. Part 1b renamed the game and turned the Hearth into the Furnace without changing a rule.

[Play Build 8](https://ojerico.github.io/inherit-the-winter/?build=8), published from `main` at `4a2f4d6`. It plays the same as Build 7, and its source link carries the repository's new name. All 67 tests passed and GitHub verified the live build in Chrome at 1280 and 375 pixels wide. The repository is `oJerico/inherit-the-winter`.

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

1. **Remove the `part-1b-rename` branch rule** in Settings, Environments, `github-pages`, if it is still there. Nothing waits on it.
2. **Give the go for Part 2.**
3. **Decide whether to merge `design-great-hall` at `64bc81f`**, and consider the remaining design proposals. The Hall's former use is open, and he will come back to it. The specific low-poly style is open until he has seen pictures of the same scene in each style. Both assistants recommend testing the Hall without household stoves before deciding on them.
4. **Before Step 1**, consider the simulation pace, engine check and how a refused offer affects a heat promise. The three optional code changes are separate from the Part 2 go.
5. **Set up a cloud environment for Claude just before Step 1.** It is not needed for Step 0. Claude gives him the list of allowed sites and the set-up script to paste in. The note is in `docs/LEARNED.md` under "Tools and sites".

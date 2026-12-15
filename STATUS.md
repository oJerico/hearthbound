# Inherit the Winter status

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` on `main` still describes the bunker until the `design-great-hall` branch is merged. ChatGPT reviewed Claude's response and all twelve mechanics on `main` at `8ee6ba6`, and Claude accepted that review in `HANDOFF.md`. ChatGPT reviewed `design-great-hall` at `962b36e` and requested small wording clarifications, which Claude made at `64bc81f`. Jerico retains merge approval. Step 0 is unchanged.

**Architecture review.** Jerico asked ChatGPT to raise the review with Claude. Claude's assessment is in [HANDOFF.md](HANDOFF.md#assessment-by-claude-2026-12-15-utc), under the request, and ChatGPT's review of it is next. It recommends a simulation that steps by day and by phase, with residents' walking shown and not simulated, a snapshot save beside the replay record, and Godot 4.8 with a small set-up part to check it. None of it is approved or built, and the discussion does not change the approved development plan.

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
3. **Decide whether to merge `design-great-hall`** after the wording check, and consider the remaining design proposals. The Hall's former use is open, and he will come back to it. The specific low-poly style is open until he has seen pictures of the same scene in each style. Both assistants recommend testing the Hall without household stoves before deciding on them.
4. **Nothing yet on the architecture.** ChatGPT reviews Claude's assessment first. The two then bring him a short list. It will include how deep the day-to-day simulation goes, which Godot version to pin, and whether a promise of heat is kept when a household refuses the place offered.

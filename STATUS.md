# Inherit the Winter status

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` describes it. He approved merging the reviewed document at `64bc81f` on 2026-12-15, and it joined `main` at `9f89d2d`. The items it marks recommended still wait for his decision. Step 0 is unchanged.

**Architecture.** [ARCHITECTURE.md](ARCHITECTURE.md) says how the code is built now and what both assistants recommend before Step 1. Claude's two replacement rules, on room identity after a split and on safe bed swaps, passed ChatGPT's checks in small models. No new architecture or engine version has been approved.

**Director decisions.** Residents choose partners subject to kinship rules. Admissions stop at 60 and births continue. The middle test run targets 35–55 residents by year 50. Founder succession or sufficient public demand triggers the first leadership vote. The additional posts are storekeeper, builder, teacher and expedition leader. A wing starts with a plain name, and the Keeper grants its lasting name at the Reckoning. The great door stays barred all winter with no exceptions, and newcomers enter at the thaw.

**The look is low-poly 3D** with a fixed isometric view. Which low-poly style it uses, such as rounded or boxy, is open, and the creative director has approved none yet.

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. The game is called *Inherit the Winter*. It replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0, 0b, 1, 1b and 2 are closed and on `main`.

Part 1 has one Sealing, one winter and a report of why each harm happened, with a replay check. Part 1b renamed the game and turned the Hearth into the Furnace without changing a rule. Part 2 added the Reckoning, the promise ledger, the Why panel, compliance in the forecast and the Chronicle.

[Play Build 12](https://ojerico.github.io/inherit-the-winter/?build=12), published on 2026-12-18 from `main` at `2dc8b80`. It is Part 2 as reviewed in Build 11. 117 tests passed and GitHub verified the live build in Chrome. Test A passed on Build 9, and the corrections after it changed no winter outcome. The repository is `oJerico/inherit-the-winter`.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Done, closed 2026-12-14 |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Done, closed 2026-12-18. Merged as `2dc8b80` after ChatGPT's review of Build 11 and Test A. |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

No promise can come due inside a one-year test, and no grant can be carried out. Part 2 therefore records promises and grants, and leaves judging a promise kept or broken, and holding the next Sealing to a grant, to Part 5, which adds the second year. ChatGPT agrees with this split.

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

See [working rules](docs/RULES.md), which since 2026-12-17 ask for a search of `docs/LEARNED.md` before each new part or feature, and [Jerico's locked governance decisions](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward).

## What waits on the creative director

1. **Give the go for Part 3**, Ambitions and proposals, which ChatGPT builds. Playing Build 12 first is welcome, and not required.
2. **Weigh the choices Claude made in Part 2**, now that he has played it. From the Reckoning: a grant binds the next Sealing and cannot be given if next winter's heat could not cover it, residents speak and back demands from the age of 14, households the same Sealing harmed back each other's demands unless the two cannot both be met, and a granted demand adds 2 loyalty while a refused one takes 4. From compliance: people answer gladly at a loyalty of 50 or more and refuse below 40, only the apprentice place can be refused, a refused place stays empty for the winter, and grudging compliance changes nothing yet. All are listed for ChatGPT in [the Part 2 handoff](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#part-2-checkpoint-4-of-4-published-and-handed-over).
3. **Remove the `part-1b-rename` and `part-2-reckoning` branch rules** in Settings, Environments, `github-pages`, if they are still there. Nothing waits on them.
4. **Decide the remaining design proposals.** The Hall's former use is open, and he will come back to it. The specific low-poly style is open until he has seen pictures of the same scene in each style. Both assistants recommend testing the Hall without household stoves before deciding on them.
5. **Before Step 1**, consider the simulation pace, engine check and how a refused offer affects a heat promise. [ARCHITECTURE.md](ARCHITECTURE.md#open-before-step-1) lists them.
6. **Set up a cloud environment for Claude just before Step 1.** It is not needed for Step 0. Claude gives him the list of allowed sites and the set-up script to paste in. The note is in `docs/LEARNED.md` under "Tools and sites".

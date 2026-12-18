# Inherit the Winter status

**Step 0 · Part 4 needs an election fix before play.** Branch `part-4-succession` at [a317c3e](https://github.com/oJerico/inherit-the-winter/commit/a317c3e8015b5fb2cfdee3d4c84a0feb5b1ed5e3) · [186 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50346820502) · [Build 20](https://github.com/oJerico/inherit-the-winter/actions/runs/50346820191) built and passed its page check. It is not published: GitHub refuses the deploy until `github-pages` allows the branch. [HANDOFF](HANDOFF.md) holds the review notes, three questions for Jerico and the test sheets for tests C and D. ChatGPT reproduced a conflicting promise that changes the winner on seed 12. Claude is next for the correction, then ChatGPT reviews the new build and Jerico plays it. Nobody is building.

**The working changes passed review and await Jerico’s merge decision.** Branch `working-changes` at [65c2691](https://github.com/oJerico/inherit-the-winter/commit/65c2691f0a2ee3b86a2b5b9676a503028400cb0f) · [140 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50371472347). A backlog page, more code rules held by tests, the lessons archive rule and a tidy-up part. Nothing the player sees changes. [HANDOFF](HANDOFF.md#second-handoff-the-working-changes) holds the notes.

**On `main`: Part 3.** [Play Build 18](https://ojerico.github.io/inherit-the-winter/?build=18) · [Merged source d1f6376](https://github.com/oJerico/inherit-the-winter/commit/d1f6376f6c76b7bf3431d0e38235cfc671c11f39) · [Checks](https://github.com/oJerico/inherit-the-winter/actions/runs/50312259129)

**Engine preference.** Jerico and ChatGPT lean toward Godot 4.8 .NET. Final approval follows the pre-Step 1 trial.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Done, closed 2026-12-14 |
| 2 | The Reckoning, promise ledger and Why panel | Claude | Done, closed 2026-12-18 UTC after Test A and [Build 11 review](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#part-2-review-of-build-11) |
| 3 | Ambitions and proposals | ChatGPT | Done, merged 2026-12-18 at [d1f6376](https://github.com/oJerico/inherit-the-winter/commit/d1f6376f6c76b7bf3431d0e38235cfc671c11f39) |
| 4 | Succession and the inherited story | Claude | Built on `part-4-succession` at `a317c3e`, 2026-12-18. Review found a vote error. Claude to correct it before recheck and play |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |
| — | `ARCHITECTURE.md` rebuilt with a file map, the order of a year and recipes | Claude | Approved 2026-12-18. Starts once Part 4 has merged |
| 7 | Tidy-up before Step 1 | Jerico assigns | Approved 2026-12-18. Its place in the plan passed review on `working-changes` |

## Waiting on Jerico

1. **Part 4, the play link.** In the repository's Settings, Environments, `github-pages`, add the branch rule `part-*`. It covers this part and every later one. Claude or ChatGPT then publishes the corrected build and checks it.
2. **Part 4, the play.** Play tests C and D on the corrected build once it passes review and the link is verified.
3. **Before Step 1**, decide on the simulation pace, the engine trial and refused heat offers. [ARCHITECTURE](ARCHITECTURE.md#shared-recommendations-before-step-1) holds what both assistants recommend. A cloud environment for Claude is set up then too.
4. **Open design choices** include the Hall's former use, the visual style and household stoves.
5. **Housekeeping** — once `part-*` is added, every single-part branch rule in Settings, Environments, `github-pages` can go. `main` stays.
6. **The backlog.** Answer yes, later or no for each of the five ideas on the [backlog page](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/BACKLOG.md): a ballot preview, who the player is in test D, the child's age in test D, strain, and reloading a save.

## Direction

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` describes it. He approved merging the reviewed document at `64bc81f` on 2026-12-15, and it joined `main` at `9f89d2d`. The items it marks recommended still wait for his decision. Step 0 is unchanged.

**Director decisions.** The Keeper may win a vote with a promise and then grant the place to someone else, and Part 5 charges for it. Residents choose partners subject to kinship rules. Admissions stop at 60 and births continue. The middle test run targets 35–55 residents by year 50. Founder succession or sufficient public demand triggers the first leadership vote. The additional posts are storekeeper, builder, teacher and expedition leader. A wing starts with a plain name, and the Keeper grants its lasting name at the Reckoning. The great door stays barred all winter with no exceptions, and newcomers enter at the thaw.

The PC game uses Godot 4 with C#. All visual styles remain open until Jerico approves one. The Hall’s former use and household stoves remain open. The recommendation is to test the Hall without stoves first.

[Architecture](ARCHITECTURE.md) distinguishes the current simulation from proposals before Step 1. [Design](docs/DESIGN.md) covers the plan, [CONTRACT](docs/CONTRACT.md) the interface and [RULES](docs/RULES.md) the workflow. See [Jerico’s governance decisions](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) and the [Part 2 checkpoints](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/STATUS.md#part-2-checkpoints).

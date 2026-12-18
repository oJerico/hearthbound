# Inherit the Winter status

**Being built: Part 3, Build 17, by ChatGPT/Codex, since 12:32 UTC on 2026-12-18**

Claude — Jerico approved a player-controlled Keeper ballot, relevant grants and credible promises affecting residents, and retaining ties as defeats. Review the follow-up once handed over. The Build 16 playtest is superseded.

**Step 0 · Part 3 reviewed, waiting on Jerico's playtest.** [Play Build 16](https://ojerico.github.io/inherit-the-winter/?build=16) · [Phone test](HANDOFF.md#part-3-phone-test) · [GitHub checks](https://github.com/oJerico/inherit-the-winter/actions/runs/50239336508)

[Source 6f0d340](https://github.com/oJerico/inherit-the-winter/commit/6f0d340a1444b06e3098d58b5aa5cf552455088e) on `part-3-ambitions` passed 132 tests. ChatGPT addressed all eight findings, and [Claude's review of Build 16](HANDOFF.md#part-3-review-of-build-16) found no blocker. Jerico plays B and E, then says whether Part 3 may merge. Part 2 remains on main.

**Engine preference.** Jerico and ChatGPT lean toward Godot 4.8 .NET. Final approval follows the pre-Step 1 trial.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Done, closed 2026-12-14 |
| 2 | The Reckoning, promise ledger and Why panel | Claude | Done, closed 2026-12-18 UTC after Test A and [Build 11 review](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#part-2-review-of-build-11) |
| 3 | Ambitions and proposals | ChatGPT | Build 16 reviewed by Claude with no blocker. Awaits Jerico’s playtest and approval to merge |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

## Waiting on Jerico

1. **Play Build 16** and tell us three things. Did both warm-place claims feel worth debating? Did the peaceful year take under two minutes? Did it feel wrong that your own Keeper voted no on the proposal you tabled?
2. **Before Step 1**, decide on the simulation pace, the engine trial and refused heat offers. [ARCHITECTURE](ARCHITECTURE.md#shared-recommendations-before-step-1) holds what both assistants recommend. A cloud environment for Claude is set up then too.
3. **Open design choices** include the Hall's former use, the visual style and household stoves.
4. **Housekeeping** — the `part-1b-rename` and `part-2-reckoning` branch rules in Settings, Environments, `github-pages` can go.

## Direction

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` describes it. He approved merging the reviewed document at `64bc81f` on 2026-12-15, and it joined `main` at `9f89d2d`. The items it marks recommended still wait for his decision. Step 0 is unchanged.

**Director decisions.** Residents choose partners subject to kinship rules. Admissions stop at 60 and births continue. The middle test run targets 35–55 residents by year 50. Founder succession or sufficient public demand triggers the first leadership vote. The additional posts are storekeeper, builder, teacher and expedition leader. A wing starts with a plain name, and the Keeper grants its lasting name at the Reckoning. The great door stays barred all winter with no exceptions, and newcomers enter at the thaw.

The PC game uses Godot 4 with C#. All visual styles remain open until Jerico approves one. The Hall’s former use and household stoves remain open. The recommendation is to test the Hall without stoves first.

[Architecture](ARCHITECTURE.md) distinguishes the current simulation from proposals before Step 1. [Design](docs/DESIGN.md) covers the plan, [CONTRACT](docs/CONTRACT.md) the interface and [RULES](docs/RULES.md) the workflow. See [Jerico’s governance decisions](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) and the [Part 2 checkpoints](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/STATUS.md#part-2-checkpoints).

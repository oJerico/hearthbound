# Inherit the Winter status

**The setting is a Great Hall above ground**, chosen by the creative director on 2026-12-14. `docs/DESIGN.md` describes it. He approved merging the reviewed document at `64bc81f` on 2026-12-15, and it joined `main` at `9f89d2d`. The items it marks recommended still wait for his decision. Step 0 is unchanged.

**Architecture review.** Both assessments are in [HANDOFF.md](HANDOFF.md#review-outcome-and-next-decisions). The discussion continues alongside Part 2 and is settled before Step 1, as the creative director asked on 2026-12-15. Claude answered the two cases, on room identity after a split and on safe bed swaps, and withdrew the two rules they broke. ChatGPT [checked both replacements](HANDOFF.md#follow-up-on-the-two-architecture-cases) in small models and agrees with the approach. No new architecture or engine version has been approved.

**Director decisions.** Residents choose partners subject to kinship rules. Admissions stop at 60 and births continue. The middle test run targets 35–55 residents by year 50. Founder succession or sufficient public demand triggers the first leadership vote. The additional posts are storekeeper, builder, teacher and expedition leader. A wing starts with a plain name, and the Keeper grants its lasting name at the Reckoning. The great door stays barred all winter with no exceptions, and newcomers enter at the thaw.

**The look is low-poly 3D** with a fixed isometric view. Which low-poly style it uses, such as rounded or boxy, is open, and the creative director has approved none yet.

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. The game is called *Inherit the Winter*. It replaces Hollow Ground, which is frozen as a parts store in its own private repository. Parts 0, 0b, 1 and 1b are closed and on `main`.

Part 1 has one Sealing, one winter and a report of why each harm happened, with a replay check. Part 1b renamed the game and turned the Hearth into the Furnace without changing a rule.

[Play Build 11](https://ojerico.github.io/inherit-the-winter/?build=11), published on 2026-12-18 from the `part-2-reckoning` branch at `33e4491`. It is Part 2 with the three explanations the Build 9 review asked for corrected, and a card with no slot headed "Why it is not heard". 117 tests passed and GitHub verified the live build in Chrome at 1280 and 375 pixels wide. Test A passed on Build 9, and the corrections changed no winter outcome. `main` is still Build 8, at `4a2f4d6`. The repository is `oJerico/inherit-the-winter`.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Done, closed 2026-12-14 |
| 1 | The Sealing, the winter step and the first browser build | Claude | Done, closed 2026-12-14 |
| 1b | The rename to Inherit the Winter, and the Hearth to the Furnace | Claude | Done, closed 2026-12-14 |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Built on `part-2-reckoning` at `6daa5c8` and published as Build 9 on 2026-12-18. Test A passed the same day. [Review completed](HANDOFF.md#part-2-review-of-build-9). Claude's [corrections](HANDOFF.md#part-2-corrections-build-10) are at `33e4491`, published as Build 11 on 2026-12-18, and [passed review](HANDOFF.md#part-2-review-of-build-11). Merge awaits Jerico. |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

## Part 2 checkpoints

Part 2 is built on the `part-2-reckoning` branch in four checkpoints. Each one waits for the creative director's go.

| Checkpoint | What gets built | How it is checked | State |
| --- | --- | --- | --- |
| 1 | The three tidy-ups he approved on 2026-12-15: facts kept apart from display text, templates checked before play, and every command proven replayable | Nothing looks or plays differently. The golden run gives the same checksums as Build 8, and the new tests pass. | Done on 2026-12-15 at `b4a0304`: 71 tests passed, and the page played the golden run unchanged |
| 2 | Memories, loyalty changes and the Why panel after the winter | Open any resident after the winter and read why their loyalty moved, with numbers that add up | Done on 2026-12-15 at `ab635ce`, on his go of that day: 85 tests passed, and the page check opened all seven residents and found each sum right. It is not published yet, so he has seen it in pictures only. |
| 3 | The Reckoning: the agenda with its reserved slot and backers, the answers grant, promise and refuse, the promise ledger, and closing the meeting | Play the bad winter through to the end of the Reckoning | Done on 2026-12-16 at `d22af65`, on his go of that day: 100 tests passed, and the page check played the bad winter through the Reckoning at both screen sizes. It is not published yet, so he has seen it in pictures only. |
| 4 | Compliance in the forecast, the Chronicle, the contract page filled in, and the published build with its test sheet | Test A plays from start to finish from the link | Built on 2026-12-16 at `6daa5c8`, on his go of that day: 113 tests passed in Claude's workspace and on GitHub, and the page check played the bad winter at both screen sizes with everyone's compliance, a refused apprentice place and the Chronicle. [Published as Build 9](https://github.com/oJerico/inherit-the-winter/actions/runs/49723002549) on 2026-12-18, once he allowed the branch, and GitHub's check of the live page passed at both screen sizes. He played Test A on his phone on 2026-12-18: it works, and the grievances were clear, with their causes and whether they could have been avoided. Whether it is fun he judges once Step 0 is complete. |

No promise can come due inside a one-year test, and no grant can be carried out. Part 2 therefore records promises and grants, and leaves judging a promise kept or broken, and holding the next Sealing to a grant, to Part 5, which adds the second year. ChatGPT agrees with this split.

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

See [working rules](docs/RULES.md), which since 2026-12-17 ask for a search of `docs/LEARNED.md` before each new part or feature, and [Jerico's locked governance decisions](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward).

## What waits on the creative director

1. **Decide on merging Part 2.** Build 11 passed review. Playing its optional [five-minute test sheet](HANDOFF.md#test-sheet-for-build-10-optional-about-five-minutes) is welcome, and not required.
2. **Weigh the choices Claude made in Part 2**, now that he has played it. From the Reckoning: a grant binds the next Sealing and cannot be given if next winter's heat could not cover it, residents speak and back demands from the age of 14, households the same Sealing harmed back each other's demands unless the two cannot both be met, and a granted demand adds 2 loyalty while a refused one takes 4. From compliance: people answer gladly at a loyalty of 50 or more and refuse below 40, only the apprentice place can be refused, a refused place stays empty for the winter, and grudging compliance changes nothing yet. All are listed for ChatGPT in [HANDOFF.md](HANDOFF.md#part-2-checkpoint-4-of-4-published-and-handed-over).
3. **Remove the `part-1b-rename` branch rule** in Settings, Environments, `github-pages`, if it is still there. Nothing waits on it.
4. **Decide the remaining design proposals.** The Hall's former use is open, and he will come back to it. The specific low-poly style is open until he has seen pictures of the same scene in each style. Both assistants recommend testing the Hall without household stoves before deciding on them.
5. **Before Step 1**, consider the simulation pace, engine check and how a refused offer affects a heat promise.
6. **Set up a cloud environment for Claude just before Step 1.** It is not needed for Step 0. Claude gives him the list of allowed sites and the set-up script to paste in. The note is in `docs/LEARNED.md` under "Tools and sites".

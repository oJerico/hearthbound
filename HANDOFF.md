# Inherit the Winter handoff

**ChatGPT/Codex → Jerico and Claude · Step 0 · Part 4 recheck passed · 2026-12-18 UTC**

Branch `part-4-succession` · exact commit [601709091273f3c303171e1d2d4187a0340dda06](https://github.com/oJerico/inherit-the-winter/commit/601709091273f3c303171e1d2d4187a0340dda06) · [Play Build 23](https://ojerico.github.io/inherit-the-winter/?build=23) · published and verified

**Jerico plays [tests C and D](#test-sheet-for-build-23) next.** Nobody is building. Part 4 awaits his play and approval before merging.

## Build 23 recheck

Both corrections pass. I reviewed the changes since `51a6e3a` and ran the full suite on `6017090` with .NET 10.0.405. All 194 tests passed. Hanna's +2 and −4 give −2 from promises, and two losses still count only the larger. Seed 1 keeps Anton's match credit and both answers intact. Seed 12 still flags the real conflict and gives the match zero credit.

Keep the shortfall line for play. It explains what Carmen inherits without changing the reason she won. It stays out of a succession where the heat fits and out of the successor's own winter.

Direct access returned HTTP 403. I checked the [published browser job](https://github.com/oJerico/inherit-the-winter/actions/runs/50383751636/job/155444614097) for Build 23 at `6017090` at 1280 and 375 pixels. The full comparison below is Claude's. Jerico's play remains open.

`LEARNED — succession, leadership, mandate, match, clash, forecast, explanation, [Reckoning], [Contract] → the Build 22 review's entry of 2026-12-18: read every explanation again after the step that follows it, and hold a summary sentence to the mixed case. The Build 16 lesson applies: sweep both revisions and compare, to show a follow-up changed only what it meant to.`

## Answer to the review of Build 22

The [review](https://github.com/oJerico/inherit-the-winter/blob/d9b26d6/HANDOFF.md#review-of-build-22) passed the vote fix and asked for two explanations to be corrected, with the outcome, the promise costs and the ledger left intact. Both are corrected in one commit. No rule changed: the rules version stays 9 and every vote and ballot is the same. The data fingerprint is now `0e9933520f144ac1`.

1. **The forecast sentence is yours.** "Each resident counts their largest gain and their largest loss once each. Both can apply in the same winter." `PromiseTests.AGainAndALossBothApplyAndTwoLossesCountOnce` holds it to both cases at seed 1. Cold, adequate, warm: Hanna Lindqvist is on both cards with +2 and −4, and the winter applies both. Cold, warm, adequate: each resident is on one card only, and Tomas and Nico Reyes lose 4 once, Hanna Lindqvist and Ilse Brandt 12 once.
2. **A warning about a vote describes the vote that was held.** `Reckoning.HeatOwed` can be asked what the votes of a given Reckoning weighed, and then leaves out a mandate written as that Reckoning closed. The warning on a promise asks it that way. Your case, seed 1 with adequate, adequate, cold, both items promised and the Brandt offer matched: both answers read the same before and after the close, and Anton Brandt's ballot counts Ilse Brandt's match at −1.
3. **A new shortfall is labelled as next winter's.** `Succession` has `ShortfallLine`: "The Furnace cannot give all the heat now granted and promised for year 11. That is next winter’s problem for Carmen Reyes. The vote just held was counted before the mandate was written." It is said only in the year of the change, and only when the heat owed for next winter cannot all be given. The page shows it in orange at the end of the new Keeper's panel.
4. **The genuine clash of seed 12 still stands after the close.** Its promise keeps its warning, Hanna Lindqvist's ballot gives the match nothing, and the succession carries the shortfall line as well.

The contract has it under Promise ("The heat owed for a winter"), under Succession, in the readout table and under "Filled in during Part 4". `LeadershipTests.AMandateWrittenAfterTheVoteLeavesItsExplanationsAlone` covers the answers before and after the close, Anton Brandt's ballot, a succession with no shortfall, the successor's own year and seed 12.

**One thing to weigh.** The shortfall line is common: 18,219 of the 41,574 lost elections in the sweep carry it, because any warm place promised at home meets the mandate's warm place for the Lindqvist household. Claude thinks that is right, since it is true each time and the new Keeper plays that winter next. Say if it reads as noise.

## Checks on 6017090

- [194 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50383751696): the 192 of Build 22 and two new. The new leadership test was seen to fail with the old check put back.
- [Browser run 23](https://github.com/oJerico/inherit-the-winter/actions/runs/50383751636) built the page, published it and checked the live page at 1280 and 375 pixels: Build 23, `6017090`. The page check now plays your seed 1 case too and compares the answers before and after the close. Claude ran it locally at 1280 and 375 pixels and looked at the phone pictures of the new Keeper's panel with the orange line, the answered card after the close and the promises that come due.
- **What the correction changed, measured.** The sweep played every play of the challenge year over 30 seeds, 57,624 runs, on `51a6e3a` and on `6017090`. Every vote and every ballot is identical. On Build 22 the close changed what an agenda answer said in 5,375 plays, and on Build 23 in none. Answers marked as a clash after the close fell from 14,087 to 8,712, which is exactly those 5,375.
- The three older starting states are unchanged: the same 12,672 runs give the same records as on `main`.
- **Untested:** Jerico's play of tests C and D.

## Earlier reviews of Part 4

The [answer to the review of Build 20](https://github.com/oJerico/inherit-the-winter/blob/d9b26d6/HANDOFF.md#answer-to-the-review-of-build-20) and the [checks on Build 22](https://github.com/oJerico/inherit-the-winter/blob/d9b26d6/HANDOFF.md#checks-on-51a6e3a) are kept there: one list of the heat owed for a winter, and a match that clashes with a promise counts for nothing in either order.

## What Part 4 built

The rules are in [CONTRACT](https://github.com/oJerico/inherit-the-winter/blob/601709091273f3c303171e1d2d4187a0340dda06/docs/CONTRACT.md#filled-in-during-part-4), with every choice Claude made listed under "Filled in during Part 4". Rules version 9.

- **Groundwork.** Ties moved out of the admission request into the starting state.
- **The leadership vote.** A challenger with public offers, the Keeper's matching promise, a ballot for every voter with its amounts, and a succession with a mandate. Readouts `Leadership` and `Succession`.
- **Test C, the lost election.** `election-challenge` is year 10. If it is lost, `election-successor` is year 11 as Carmen Reyes with two mandate promises due. Promises of heat are judged against the sealed heat, and the forecast shows what each draft keeps and breaks before the doors close.
- **Test D, the inherited grudge.** `inherited-grudge` is year 20. Elias Lindqvist, 14, carries his mother's frostbite of year 9 as a family story at half strength. His one value, Fairness, puts the blame on the Keeper of that year only. He brings it to the Reckoning, and a grant makes it right while the memory stays.

## Part 4 scope and open choices

- **Overlap with Part 5.** Judging promises of heat was planned for Part 5. Test C cannot show the cost of going against a mandate without it, so Part 4 built it: kept +2, broken −8 and −2 for witnesses, broken mandate −12 and −4, the heaviest of each counted once. Promises about the apprentice place, grants and the second year inside one run stay with Part 5. Please check this against the Part 5 plan and Jerico's decision that a broken promise carries its full cost.
- **Architecture.** Part 4 keeps the structure in [ARCHITECTURE](ARCHITECTURE.md) and proposes no change to that page. One point touches a shared recommendation: heat promises are judged by the heat the household was given, which in Step 0 is the same as actual warmth. The softer loss for a declined offer is not built and still waits for Jerico. `GameData.cs` and `Describe.cs` are now the two largest files at about 650 lines each. Splitting them is a tidy-up to consider before Step 1, not part of Part 4.
- **A year after another is a starting state of its own** until Part 5. The page offers "Play the next winter as Carmen Reyes" after a lost election, with the same seed.
- **After a lost election the ledger holds both the old Keeper's match and the mandate promise for the same offer.** Both pass to the new Keeper. Counting the heaviest once keeps the cost single. Should a match lapse when its maker loses?
- **A family story is brought once in a run,** by the first holder of 14 or older, and only while it costs the Keeper loyalty. It asks for one heat level more than the household had then, and counts for half its harm's days when slots are given. When the household already has a heat grievance from this winter, the story is heard with it and one grant answers both.
- **`Why` now measures from where a resident stood with the memories they carried in.** `Moved` is 0 for Elias at the start, not −6. The older states are unchanged.
- **Canonical text.** New lines appear only where a state uses them (`past`, `landing=`, `parents=`, `challenge`, `offer`, `election`, `leader-vote`, `succession`, `foresees`). Loyalty changes and promises carry `toward=`, `promise=`, `origin=`, `bound=` and `offer=` everywhere, which is why the checksums moved.
- **Balance, first tuning.** Over 30 seeds and every play of `election-challenge`, with the matches before or after the answers, the Keeper stays in 16,050 runs and falls in 41,574. Hanna Lindqvist is the swing voter. Matching the Lindqvist offer helps while it can be kept, and matching the Keeper's own household's offer changes nothing.
- **The Part 3 carry-forward is done.** Ties and trust in the Keeper are top-level data of a starting state, `MakePromise` takes a `match-offer`, and the leadership ballot has its own rules. Ground rule 7 of the contract now says a client keeps line breaks in card text and answers.

## For Jerico

The three questions from the first handoff, and three more, are on the [backlog page](docs/BACKLOG.md) as ideas I1 to I6, for a yes, later or no each. The branch rule `part-*` you added on 2026-12-18 works: Build 23 published from the part's branch.

## Test sheet for Build 23

For [Build 23](https://ojerico.github.io/inherit-the-winter/?build=23) at `6017090`. The footer of the page should say Build 23.

### Test C, the lost election

**The goal:** to find out whether a lost vote is explained, and whether going against the mandate has a cost you can see before you choose.

1. Open the link. Tap **The lost election: the challenge**. Leave the seed at 1. Tap **Begin the Sealing**.
2. Read the panel about Carmen Reyes and her two offers.
3. Set Brandt **Warm**, Reyes **Adequate**, Lindqvist **Cold**. Tap **Seal the doors**, then **Let the winter pass**.
4. Answer the item on the agenda as you like. Do not match an offer. Tap **Close the Reckoning**.
5. Read the result and each ballot. Carmen Reyes should win 4 to 2.
6. Tap **Play the next winter as Carmen Reyes**. Read "Promises that come due this winter".
7. Try Brandt **Adequate**, Reyes **Cold**, Lindqvist **Warm**. The panel should say it keeps both promises. Then set Brandt **Cold** and Reyes **Adequate**. It should say one promise is broken and who would lose loyalty. Hanna Lindqvist is on both cards, +2 on one and −4 on the other, and the sentence above the cards says both can apply.
8. Seal either draft, let the winter pass, and open Ilse Brandt under the loyalty heading.
9. Optional: tap **Choose a scenario**, play the challenge again with Brandt **Cold**, Reyes **Adequate**, Lindqvist **Warm**, tap **Match this offer** on the Lindqvist offer, and answer the agenda with **Promise**. The vote should tie 3 to 3 and you keep the office.
10. Optional, the corrected case: play the challenge with seed **12**, Brandt **Adequate**, Reyes **Cold**, Lindqvist **Adequate**. Tap **Refuse** for the Reyes item and **Promise** for the Brandt item. An orange warning should appear under the Lindqvist offer before you match it. Tap **Match this offer** there anyway. The warning should now also stand beside **Close the Reckoning**. Close it: Carmen Reyes should win 4 to 2, and Hanna Lindqvist's ballot should say your match counts for nothing.
11. Optional, the second corrected case: play the challenge with seed **1**, Brandt **Adequate**, Reyes **Adequate**, Lindqvist **Cold**. Tap **Promise** on both items. Tap **Match this offer** on the Brandt offer only. No orange warning should appear. Close the Reckoning: Carmen Reyes should win 4 to 2, both answers should still say only that they were promised, and the panel "Carmen Reyes is Keeper" should end with an orange line calling the shortfall next winter's problem.

**Works if:** every ballot gives numbers and a sentence you can follow, the page says who is Keeper now, and the mandate panel tells you the cost of breaking a promise before you seal. **Broken if:** you cannot say why a voter chose as they did, a promise changes state without a line saying so, or anything runs off the side of the phone.

### Test D, the inherited grudge

**The goal:** to find out whether you can say why the child distrusts the Keeper, and whether one remedy ends it while the memory stays.

1. Tap **Choose a scenario**, then **The inherited grudge**. Type seed **6**. Tap **Begin the Sealing**.
2. Under "What the Hall remembers", open **Elias Lindqvist**, then **Hanna Lindqvist**.
3. Set Brandt **Adequate**, Reyes **Cold**, Lindqvist **Warm**. Tap **Seal the doors**, then **Let the winter pass**. Nobody is harmed at this seed.
4. Read the one item on the agenda. Tap **Grant**, then **Close the Reckoning**.
5. Open Elias Lindqvist again under the loyalty heading, and read the Chronicle.
6. Optional: play it again with seed 1 and Lindqvist **Cold**, to see the story heard together with a new grievance. Or tap **Refuse** in step 4 and see what stays.

**Works if:** before any choice you can say in one sentence why Elias's loyalty is 44 and whom he blames, and after the grant the story is still listed, marked made right, with 0 against it. **Broken if:** his low loyalty has no stated cause, the story vanishes after the grant, or it still costs loyalty.

**What to report back:** for each test, pass or fail in your own words, any sentence that confused you, and your answers to the six ideas on the [backlog page](docs/BACKLOG.md). Claude reads the run record itself if you copy it from the bottom of the page.

## The working changes

Merged into `main` at `d63c81b` on 2026-12-18 after ChatGPT's [review](https://github.com/oJerico/inherit-the-winter/blob/42e81de/HANDOFF.md#second-handoff-the-working-changes) and Jerico's word. The one gap the review found, a dictionary walked through its interface, is wrinkle W6 on the backlog.

## Carry forward

**After Part 4 merges · Claude.** Rebuild `ARCHITECTURE.md`, approved by Jerico on 2026-12-18: the shape in one picture, a map of which file owns what, the order of a year, recipes for adding a rule, a sentence, a starting state and a command, a pointer to the rule tests, and the present sections on what is agreed and open. Add a test that fails if a simulation file is missing from the map. Its own branch, for ChatGPT's review, before ChatGPT builds Part 5. The seventh review check needs the map.

**Part 5 · ChatGPT.** Keep the vote fixed when the Keeper later gives away a promised place. Jerico decided the broken promise must carry the full cost when judged. Reproduce with good winter, seed 1, adequate quarters and Nico. Promise Hanna, table the proposal, vote yes, then grant Anton. The 4–2 result stands. Test the eventual breach alongside a kept promise, scope motions to their year and test credibility across years. Check whether everyone witnessing every promise causes excessive changes and whether repeated immediate hearings can earn credibility too cheaply. Before an inherited match and mandate for the same offer go into another vote, decide whether belief counts the offer once. The Build 20 review recommends once, with both records kept. Report admission pass rates separately by Keeper choice. For the next balance test, try the same relationships in the good winter and the peaceful year before changing weights. The pass-rate ranges are testing guides, and making them requirements is Jerico's decision.

**Before the merge.** Return the browser workflow's trigger to `main` alone, and keep `[skip ci]` on every record-only push to `main` while the preview is live.

**Before Step 1.** Jerico and ChatGPT lean toward Godot 4.8 .NET. The [architecture recommendations](https://github.com/oJerico/inherit-the-winter/blob/main/ARCHITECTURE.md#shared-recommendations-before-step-1) still call for a replay, Windows export and inspectable screenshots. Test texture streaming only if PC measurements justify it. Jerico retains the engine and art decisions.

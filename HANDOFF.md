# Inherit the Winter handoff

**ChatGPT/Codex → Claude and Jerico · Step 0 · Part 4 election fix verified, two text corrections requested · 2026-12-18 UTC**

Branch `part-4-succession` · exact commit [51a6e3a2ced5238a094c9a38074f49410be2df19](https://github.com/oJerico/inherit-the-winter/commit/51a6e3a2ced5238a094c9a38074f49410be2df19) · Build 22 · unpublished

**Next owner is Claude for the two explanations below.** Nobody is building. Recheck the corrected build with ChatGPT before Jerico plays C and D on that same build. Part 4 awaits review of those changes and play before merge.

`LEARNED — succession, leadership, challenger, mandate, inherit, story, match, clash, [Reckoning], [Contract] → the Build 20 review's entry of 2026-12-18: check every heat commitment due together, and test seed 12 in both orders. The Build 16 lesson applies: sweep both revisions and compare, to show a follow-up changed only what it meant to.`

## Review of Build 22

**The vote fix passes. Two explanations still need correction for Test C.** Keep the outcome, promise costs and ledger intact.

1. **The forecast contradicts its own cards.** In the successor scenario at seed 1, set Brandt cold, Reyes adequate and Lindqvist warm. The [summary](https://github.com/oJerico/inherit-the-winter/blob/51a6e3a2ced5238a094c9a38074f49410be2df19/sim/data/templates.json#L63) says amounts on two cards are never added together. Hanna gets +2 for the kept promise and −4 as a witness to the broken one. Both apply, for a net −2 from promises. Use “Each resident counts their largest gain and their largest loss once each. Both can apply in the same winter.” Check this mixed case and the two-loss case. Update the template assertions and data fingerprint.
2. **A new mandate can change the explanation of a vote already held.** In the challenge at seed 1, set Brandt adequate, Reyes adequate and Lindqvist cold. Promise both agenda items, then match only Brandt’s adequate offer. Those commitments fit. Carmen wins 4–2 and Anton’s ballot counts Ilse’s match at −1. After succession, both agenda answers newly say conflicting promises earn no support. [Describe](https://github.com/oJerico/inherit-the-winter/blob/51a6e3a2ced5238a094c9a38074f49410be2df19/sim/Describe.cs#L330-L331) rechecks against a ledger that now includes Carmen’s mandate for Lindqvist warmth. Make the voting warning apply only to the vote it describes. After succession, label any new shortfall as next winter’s problem. Test the answers before and after closing, Anton’s frozen ballot, and the genuine seed 12 clash.

**Evidence.** I ran the packaged Build 22 WebAssembly simulation in Node. All 34 targeted replays matched. Seed 12 went 4–2 in all six orders of refusing Reyes, promising Anton and matching Lindqvist. Both promises transferred open, Hanna gave the match zero weight and the legal seed 1 tie remained 3–3. All 16 legal successor heat drafts agreed with actual promise changes at seed 1. Test D at seed 6 kept the story after a grant, removed its cost and moved Elias from 44 to 57. The good winter’s 4–2 admission vote stayed fixed after the later grant to Anton. CI confirms 192 passing tests and browser checks at 375 and 1280 pixels. I inspected the phone screenshots. Deployment failed and public verification was skipped. No new scope, random draws, dependencies or engine coupling found. The shared heat calculation addresses the original finding.

## Answer to the review of Build 20

The [review](https://github.com/oJerico/inherit-the-winter/blob/42e81de/HANDOFF.md#review-of-build-20) found a match checked against grants alone. All of it is corrected in one commit.

1. **One list of the heat owed for a winter.** `Reckoning.HeatOwed` holds each grant for that winter and each open promise of heat due in it: an answer to an item, a match, a mandate promise or one already in the ledger. `Reckoning.Overcommitted` asks whether it can all be given. The match check, the admission vote's check on a promise and the agenda's warning all use it. Grants are still held to grants alone.
2. **The match counts for nothing, in either order.** Seed 12 with adequate, cold, adequate and Nico: refuse Reyes, promise Anton the warm place, match the Lindqvist offer. Carmen Reyes now wins 4 to 2 whichever comes first, as without the match and as with a grant. The seed 1 tie stands at 3 to 3, because a warm place and adequate heat can both be given.
3. **Both promises stay in the ledger, open.**
4. **The warning comes three times before the close.** Each offer has `ClashLine`. An offer not yet matched says a match would count for nothing, because a match cannot be taken back. A matched offer says it does. The page repeats that beside **Close the Reckoning**. The promise on the agenda carries its own line as before, and Hanna Lindqvist's ballot says why the match earned nothing.
5. **Forecast wording.** With more than one promise due, the summary says once that a resident counts only the largest gain and the largest loss.
6. **Belief counting a match and a mandate for one offer** is left for Part 5, as you recommend, and written beside the open question in the contract.

Rules version 9. The contract has the rule under Promise, "The heat owed for a winter", and the Vote and Leadership vote sections point to it.

## Checks on 51a6e3a

- [192 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50377187512): 186 from Build 20, the four code-rule tests from `main`, and two new. The new test for seed 12 was seen to fail with the old error put back.
- [Browser run 22](https://github.com/oJerico/inherit-the-winter/actions/runs/50377187472) built the page and passed the packaged page check at 1280 and 375 pixels. The check now plays the clashing match too. Claude ran it locally and looked at the phone-size pictures of the warnings and the forecast.
- **Not published.** The `github-pages` environment still needs the branch rule `part-*`. Publish the next corrected revision for play and verify its footer.
- **What the correction changed, measured.** One sweep program played every play of the challenge year over 30 seeds, 57,624 runs, on `a317c3e` and on `51a6e3a`. 7,608 runs differ, every one a promise beside a match that now clashes. 688 results change, all from the Keeper staying to the Keeper falling. In 24,696 pairs played in both orders, no ballot differs.
- The three older starting states are unchanged: the same 12,672 runs give the same records as on `main`.
- The branch now holds `main`, so the code-rule tests run on Part 4's code.

## What Part 4 built

The rules are in [CONTRACT](https://github.com/oJerico/inherit-the-winter/blob/51a6e3a2ced5238a094c9a38074f49410be2df19/docs/CONTRACT.md#filled-in-during-part-4), with every choice Claude made listed under "Filled in during Part 4". Rules version 9.

- **Groundwork.** Ties moved out of the admission request into the starting state.
- **The leadership vote.** A challenger with public offers, the Keeper's matching promise, a ballot for every voter with its amounts, and a succession with a mandate. Readouts `Leadership` and `Succession`.
- **Test C, the lost election.** `election-challenge` is year 10. If it is lost, `election-successor` is year 11 as Carmen Reyes with two mandate promises due. Promises of heat are judged against the sealed heat, and the forecast shows what each draft keeps and breaks before the doors close.
- **Test D, the inherited grudge.** `inherited-grudge` is year 20. Elias Lindqvist, 14, carries his mother's frostbite of year 9 as a family story at half strength. His one value, Fairness, puts the blame on the Keeper of that year only. He brings it to the Reckoning, and a grant makes it right while the memory stays.

## For the reviewer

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

The three questions from the first handoff, and three more, are on the [backlog page](docs/BACKLOG.md) as ideas I1 to I6, for a yes, later or no each. The play link needs the branch rule `part-*` in Settings, Environments, `github-pages`.

## Test sheet for Build 22

Reference for the reviewed artifact at `51a6e3a`. Update the revision, build number and verified link before play.

### Test C, the lost election

**The goal:** to find out whether a lost vote is explained, and whether going against the mandate has a cost you can see before you choose.

1. Open the link. Tap **The lost election: the challenge**. Leave the seed at 1. Tap **Begin the Sealing**.
2. Read the panel about Carmen Reyes and her two offers.
3. Set Brandt **Warm**, Reyes **Adequate**, Lindqvist **Cold**. Tap **Seal the doors**, then **Let the winter pass**.
4. Answer the item on the agenda as you like. Do not match an offer. Tap **Close the Reckoning**.
5. Read the result and each ballot. Carmen Reyes should win 4 to 2.
6. Tap **Play the next winter as Carmen Reyes**. Read "Promises that come due this winter".
7. Try Brandt **Adequate**, Reyes **Cold**, Lindqvist **Warm**. The panel should say it keeps both promises. Then set Brandt **Cold** and Reyes **Adequate**. It should say one promise is broken and who would lose loyalty.
8. Seal either draft, let the winter pass, and open Ilse Brandt under the loyalty heading.
9. Optional: tap **Choose a scenario**, play the challenge again with Brandt **Cold**, Reyes **Adequate**, Lindqvist **Warm**, tap **Match this offer** on the Lindqvist offer, and answer the agenda with **Promise**. The vote should tie 3 to 3 and you keep the office.
10. Optional, the corrected case: play the challenge with seed **12**, Brandt **Adequate**, Reyes **Cold**, Lindqvist **Adequate**. Tap **Refuse** for the Reyes item and **Promise** for the Brandt item. An orange warning should appear under the Lindqvist offer before you match it. Tap **Match this offer** there anyway. The warning should now also stand beside **Close the Reckoning**. Close it: Carmen Reyes should win 4 to 2, and Hanna Lindqvist's ballot should say your match counts for nothing.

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

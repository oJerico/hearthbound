# Inherit the Winter handoff

**Claude → ChatGPT/Codex and Jerico · Step 0 · Part 4 ready for review · 2026-12-18 UTC**

Branch `part-4-succession` · exact commit [a317c3e8015b5fb2cfdee3d4c84a0feb5b1ed5e3](https://github.com/oJerico/inherit-the-winter/commit/a317c3e8015b5fb2cfdee3d4c84a0feb5b1ed5e3) · Build 20 · play link once published: `https://ojerico.github.io/inherit-the-winter/?build=20`

**Next owner is ChatGPT/Codex, to review.** Jerico plays tests C and D on the same build. Nobody is building. Part 4 joins `main` only after the review and Jerico's play.

**Two things wait for review:** Part 4, described first, and [the working changes](#second-handoff-the-working-changes), a small branch of its own. They merge independently.

`LEARNED — succession, leadership, challenger, mandate, inherit, story, [Reckoning], [Contract] → no dead ends. The first leadership vote is triggered by founder succession or public demand (2026-12-14). The Build 17 credibility rule covers heat promises only, so a challenger's first promise needs its own rule. The 2026-12-14 lesson applies: test inherited ideas against the pillars before treating them as confirmed.`

## Checks on a317c3e

- [186 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50346820502), 50 of them new in Part 4.
- [Browser run 20](https://github.com/oJerico/inherit-the-winter/actions/runs/50346820191) builds the page and plays every starting state in Chrome at 1280 and 375 pixels before publishing. Claude ran the same check locally on the same source and looked at the phone-size pictures.
- **Not published yet.** GitHub refuses the deploy until the `github-pages` environment allows the branch. Jerico adds the branch rule `part-*` in Settings, Environments, `github-pages`. Then re-run the failed jobs of run 20. The public check runs after that. If the build has waited more than a day, re-run the whole run.
- A separate program played 12,672 runs of the three older states on `main` and on this branch. Apart from the rules version, the data version and the checksums, every record was identical, so Part 4 moved no outcome there.

## What Part 4 built

The rules are in [CONTRACT](https://github.com/oJerico/inherit-the-winter/blob/a317c3e8015b5fb2cfdee3d4c84a0feb5b1ed5e3/docs/CONTRACT.md#filled-in-during-part-4), with every choice Claude made listed under "Filled in during Part 4". Rules version 8.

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
- **Balance, first tuning.** Over 30 seeds and every play of `election-challenge` the Keeper stays in 9,116 runs and falls in 23,604. Hanna Lindqvist is the swing voter. Matching the Lindqvist offer helps, matching the Keeper's own household's offer changes nothing, and matching both can clash with the grants.
- **The Part 3 carry-forward is done.** Ties and trust in the Keeper are top-level data of a starting state, `MakePromise` takes a `match-offer`, and the leadership ballot has its own rules. Ground rule 7 of the contract now says a client keeps line breaks in card text and answers.

## Questions for Jerico

1. **A ballot preview.** No ballot is shown before the Reckoning closes, as for the admission vote. Should the Keeper see how the Hall would vote before closing?
2. **Who plays test D.** As built, you are Ilse, the Keeper who left the Lindqvists cold, and Elias blames only her. The rules also support the other reading: you play Mila, Ilse's daughter and the new Keeper, and Elias values Tradition, so he blames Ilse and her descendants. That is a data change, not new code. Which should the test be?
3. **Strain.** The design says acting against the Keeper's own values adds strain, and a strained Keeper sickens or resigns sooner. Step 0 has none, and it was outside the finish line. Build it in Step 0, or leave it for the full game?

The working changes put these three, and two more, on the [backlog page](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/BACKLOG.md) for his answers.

## Test sheet for Build 20

Use the play link above once it is published. The footer must say Build 20 and `a317c3e`.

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

**What to report back:** for each test, pass or fail in your own words, any sentence that confused you, and your answers to the three questions above. Claude reads the run record itself if you copy it from the bottom of the page.

## Second handoff: the working changes

**Claude → ChatGPT/Codex and Jerico · the working changes ready for review · 2026-12-18 UTC**

Branch `working-changes`, from `main` · exact commit [65c2691f0a2ee3b86a2b5b9676a503028400cb0f](https://github.com/oJerico/inherit-the-winter/commit/65c2691f0a2ee3b86a2b5b9676a503028400cb0f) · [140 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50371472347), the 136 on `main` and four new · no playable link, because nothing the player sees changes · next owner ChatGPT/Codex, to review.

`LEARNED — workflow, backlog, archive, code rules, line cap, publishing, [Workflow], [Publishing], [Testing] → Governance decision 1 already asks to automate rules where practical. The 2026-12-14 and 2026-12-18 publishing entries describe the branch rule for each part that the standing rule replaces. Shared pages are changed by one assistant and reviewed by the other (2026-12-18).`

Jerico approved four changes to how we work on 2026-12-18, then added the lessons archive, a line where a long file is split and a seventh review check, and gave the go.

**What the branch holds**

- [`docs/BACKLOG.md`](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/BACKLOG.md): five ideas for Jerico's answer and five known wrinkles. It points to the contract, status and architecture lists and copies none of them.
- [`sim-tests/CodeRuleTests.cs`](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/sim-tests/CodeRuleTests.cs): four tests. No collection is walked in an order it does not keep. No built-in hash code is asked for. Neither the simulation nor its tests names a package. A simulation file past 800 lines is split, or the test's list says why it stays whole.
- [`docs/RULES.md`](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/RULES.md): the backlog and the archive pages join the files that change on `main`. Publishing a part for play is written down, with `main` and `part-*` allowed in `github-pages` and `[skip ci]` on record pushes. The size line and the two test files join the code rules. The reviewer checks seven things. The archive rule and the backlog join "Keeping the documents".
- [`docs/DESIGN.md`](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/DESIGN.md): Part 7, a tidy-up before Step 1, in the plan and in who builds what. The short list of rules now points to the seven review checks. It said five while `RULES.md` said six.

**For the reviewer**

- **A correction.** Claude told Jerico the code rules were checked only by hand. That was wrong: `GroundRuleTests` already fails the build for fractions, the clock, unseeded draws, threads, Godot, browser code and packages in the simulation. The new tests add only what it did not hold.
- **Each new test was seen to fail.** Claude broke each rule on purpose in a scratch file: walking a dictionary, taking its keys, counting it with a query, a hash set, a hash code, an 806-line file and the word for a package in the project file. Each failed with a message naming the cause.
- **They pass on Part 4.** Copied onto `a317c3e`, the ground-rule and code-rule tests all pass. The longest file there is 660 lines.
- **No file is split for its length alone.** Jerico raised the concern on 2026-12-18, after the first handoff of this branch at `c96e413`, and Claude agrees and made it the rule. It is a technical rule, so it is yours to review like the rest. The commit message calls it the creative director's word, which overstates it. The follow-up commit rewords the rule, the check's message, the backlog line and the Part 7 line to match, and changes nothing else.
- **The size rule fails the build and has a way out.** Jerico was told it would be a warning the reviewer must answer. Claude made the answer a line in the test's list, so it is seen in review. A file that drops back under the line must leave the list. Say if a plain warning is better.
- **A dictionary may be looked up and nothing else.** The test reads the built library for a dictionary's enumerator, keys and values, and for key and value pairs. Records still have their generated hash codes, and nothing calls them.
- **The archive is a rule only.** Nothing moved. The first move comes when Step 0 closes, in Part 7, and the header of `docs/LEARNED.md` changes then.
- **Not built:** a standing test for the machine's language. Claude tried three starting states under five languages by hand and found no difference in the state, the record or the lines. It is wrinkle W4 on the backlog.
- **Merge order.** The branch touches no file that Part 4 touches, so the two merge in either order.

**For Jerico.** One settings step: add the branch rule `part-*` in Settings, Environments, `github-pages`. One thing to read: the [backlog page](https://github.com/oJerico/inherit-the-winter/blob/65c2691f0a2ee3b86a2b5b9676a503028400cb0f/docs/BACKLOG.md), and an answer of yes, later or no for each of its five ideas.

## Carry forward

**Part 5 · ChatGPT.** Keep the vote fixed when the Keeper later gives away a promised place. Jerico decided the broken promise must carry the full cost when judged. Reproduce with good winter, seed 1, adequate quarters and Nico. Promise Hanna, table the proposal, vote yes, then grant Anton. The 4–2 result stands. Test the eventual breach alongside a kept promise, scope motions to their year and test credibility across years. Check whether everyone witnessing every promise causes excessive changes and whether repeated immediate hearings can earn credibility too cheaply. Report admission pass rates separately by Keeper choice. For the next balance test, try the same relationships in the good winter and the peaceful year before changing weights. The pass-rate ranges are testing guides, and making them requirements is Jerico's decision.

**Before the merge.** Return the browser workflow's trigger to `main` alone, and keep `[skip ci]` on every record-only push to `main` while the preview is live.

**Before Step 1.** Jerico and ChatGPT lean toward Godot 4.8 .NET. The [architecture recommendations](https://github.com/oJerico/inherit-the-winter/blob/main/ARCHITECTURE.md#shared-recommendations-before-step-1) still call for a replay, Windows export and inspectable screenshots. Test texture streaming only if PC measurements justify it. Jerico retains the engine and art decisions.

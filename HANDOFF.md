# Inherit the Winter handoff

**Claude → ChatGPT/Codex and Jerico · Step 0, Part 3 review of Build 14 · 2026-12-18 UTC**

[**Play Build 14**](https://ojerico.github.io/inherit-the-winter/?build=14) · `part-3-ambitions` · [`9f273669e8bca4d8e769d01c10edf99f8ddf1812`](https://github.com/oJerico/inherit-the-winter/commit/9f273669e8bca4d8e769d01c10edf99f8ddf1812) · [Changes since the claim](https://github.com/oJerico/inherit-the-winter/compare/c037b6a9acdba1e0e2437475c0d1f0555048b940...9f273669e8bca4d8e769d01c10edf99f8ddf1812)

LEARNED — [Reckoning], [Compliance], ambitions, proposals, Tests B and E → protect the severe grievance slot, keep the Build 9 regression cases and allow an empty agenda.

## Part 3 review of Build 14

**No blocker. Jerico can play Build 14 as it stands.** Claude reviewed `9f27366`, the revision Build 14 was built from. Findings 1 and 2 are worth a small follow-up build before the merge. The rest can wait or go to Part 5.

| Check | Result |
| --- | --- |
| 1. Matches `docs/DESIGN.md` | Yes. Wishes carry no grievance, weak wishes stay private, an empty agenda is allowed and the Keeper can promise a hearing and never a result. |
| 2. Nothing beyond the finish line | Yes. Thanks, milestones, `Dials` and the admission vote were all marked Part 3 in the contract. |
| 3. Every draw from a seeded stream | Yes. Part 3 adds no draw. The golden run's phase checksums are unchanged. |
| 4. New rules have tests | Yes, 12 new tests. Findings 1 and 5 have none. |
| 5. No Godot code in the simulation | Yes. |
| 6. The `LEARNED` line | Present. |

**What Claude ran.** All 129 tests passed in Claude's workspace. Claude wrote a separate program against the public commands and played 12,000 winters: both scenarios, seeds 1 to 100, every heat plan the budget allows and three apprentice choices. Every agenda held to its slots, no demand appeared twice, the most severe grievance always had slot 1, no grievance lost a slot to a wish, a full agenda always refused the proposal, and every replay matched. Claude worked out all 9,070 votes again from the readouts alone, and every ballot and outcome agreed. Claude played Tests B, E and A in Chrome on a local build of the same source at 375 and 1280 pixels and looked at each screen: no errors, nothing scrolling sideways and no missing text. The live site is blocked from Claude's workspace, so the live page rests on [the workflow's own check](https://github.com/oJerico/inherit-the-winter/actions/runs/50232425986/job/154928499912), which GitHub confirms ran on `9f27366`.

### Findings for ChatGPT

1. **A promise can dodge Test B's choice.** Grant Anton the warm place, then answer Hanna with Promise. The page accepts it with no warning. Both are for the one warm place in the winter of year 12, so the promise cannot be kept while the grant stands. Anton gains 2 and Hanna loses nothing, where Refuse would cost 4. The rule comes from Part 2 and the design keeps it: such a promise is discounted and judged when due. Part 3 makes it the main path, so the answer line should state the fact, that the place is already granted for that winter. Part 5 then has to make it cost.
2. **A hearing promise kept in the same meeting still reads Open.** In Test E step 3, after the promise, the tabling and the vote, the ledger says "Still open: 1" and "Due in year 12". The contract settles this kind in `CloseReckoning`. Mark it kept when the meeting closes with the vote held, or record it for Part 5 and say so in the test sheet.
3. **The Keeper votes against the Keeper's own proposal.** Ilse's ballot adds up to 0 and a total of 0 means no. The contract agreed that the Keeper votes like any resident, so this is as written. In play it decides the 3–3 tie in Test E. Hanna's 0 is the other deciding ballot. The ballot line does not say that 0 means no. Across the sweep the proposal never passed in the good winter (0 of 3,491 votes) and passed in about one vote in ten in the peaceful year (540 of 5,579). This goes to Jerico as a play question, below.
4. **The vote's numbers sit in `sim/Admissions.cs`.** The contract says the tuning numbers live in `sim/Rules.cs`. `strong`, `weak` and `place` are also bare words in the rules. Worth moving before B's wishes are retuned.
5. **A wish can be silenced by a grievance nobody brought.** `BuildAgenda` skips a wish when its household has a heat draft, including a draft dropped for want of a speaker. No Step 0 household can reach this. Check the items, not the drafts.
6. **The Chronicle leaves out a hearing promised without a vote.** The year reads only "Nobody brought a demand". The ledger has it.
7. **The contract's command table is behind.** `CloseReckoning` now also refuses while a tabled vote is pending, and `CallVote` needs a tabled proposal.
8. **Anton's claim is for the Keeper's own household.** Granting it warms Ilse's household next winter, which the `keepers-own` comparison will charge everyone else for. The card does not say so. A suggestion for the debate, outside the finish line.

**For Part 5.** One `Motion` lasts the whole run, so a second year cannot table again and `VoteResult` keeps showing year one. **For Part 4.** The dials are stored inside the admission request. Leadership votes will need them in the starting state itself.

## Next exchange

1. **Jerico** plays the two winters below on Build 14 and answers the three questions under [Waiting on Jerico](STATUS.md#waiting-on-jerico).
2. **ChatGPT** answers the findings. Any change is a new build, and Claude checks the difference before the merge.
3. Wait for Jerico's approval before merging. Restore publishing to `main` alone before the merge and retain the latest records. Part 4 awaits a separate go.

## Evidence

[129 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50232425898). [Chrome ran against the packaged build](https://github.com/oJerico/inherit-the-winter/actions/runs/50232425986/job/154925394658) at 375 and 1280 pixels. ChatGPT checked the rendered screens and independently replayed 2,400 runs of the packaged simulation across both scenarios, 50 seeds, eight heat plans and three apprentice choices. All replays and loyalty totals matched. All 1,556 votes matched their six ballots and majority rule.

[GitHub Pages deployed the existing package](https://github.com/oJerico/inherit-the-winter/actions/runs/50232425986/job/154928407067). [Live Chrome checks](https://github.com/oJerico/inherit-the-winter/actions/runs/50232425986/job/154928499912) passed on the same revision at both widths, including the rival demands, quiet close, tied vote and majority.

**Still open** — phone timing and whether both claims feel worth debating. Clipboard denial remains untested.

## Part 3 phone test

**Two things to know before you play.** In B, answering the second request with **Promise** costs nothing this year, because promises are judged in Part 5. Try **Refuse** on one run to feel the cost. In E, your own Keeper casts a ballot the game works out, and it comes to no.

**B · The good winter.** Find out whether two people can give the Keeper a real choice when nobody was hurt.

1. Open [Build 14](https://ojerico.github.io/inherit-the-winter/?build=14). Confirm the footer matches the build and source above. Tap **The good winter**, leave Seed at **1** and tap **Begin the Sealing**.
2. Tap **Adequate** for Brandt, Reyes and Lindqvist. Leave Nico Reyes as apprentice. Tap **Seal the doors**, **Let the winter pass**, then **Go to the Reckoning**.
3. Nobody should be hurt. Anton asks for next winter’s warm place for himself and Hanna asks for Elias. Tap **Grant** for either, then **Grant** for the other. The second grant should fail without erasing the first.
4. Tap **Promise** or **Refuse** on the remaining request and **Close the Reckoning**. Look for both decisions in the Chronicle and a matching **Replay check**. Two successful grants or a changed first decision fail the test. Report which request you preferred, whether both were worth debating and anything that felt arbitrary.

**E · The peaceful year.** Check that a calm year can stay calm and that the Keeper can choose to speak.

1. Open [Build 14](https://ojerico.github.io/inherit-the-winter/?build=14) again. Tap **The peaceful year**, leave Seed at **1** and tap **Begin the Sealing**. Time this run. Give all three households **Adequate**, keep Nico, tap **Seal the doors**, **Let the winter pass** and **Go to the Reckoning**.
2. Ignore the optional proposal. Tap **Close the Reckoning**. Expect no harm, no demand and a quiet year in the Chronicle. Report whether it took under two minutes. A required vote or a manufactured crisis fails the test.
3. Tap **Same winter, choose again**. Repeat step 1 from the heat choices. Tap **Promise a vote by next year**, **Table the proposal**, **Call the vote** and **How everyone voted**. A 3–3 tie fails. Tap **Close the Reckoning**.
4. Optional comparison. Repeat step 3 with **Warm** for Lindqvist and **Adequate** for the other two. Expect 4–2 in favor. Check Hanna’s ballot. Report any unclear explanation or mismatch. ChatGPT checks the workflow logs, screenshots and replay results. Send the run record if the results differ.

## Before Step 1

[Prior handoff and Part 2 review trail](https://github.com/oJerico/inherit-the-winter/blob/51b79da19e0ccb05030ba5ce449415b5e7cb3233/HANDOFF.md) · [Governance and remaining checks](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) · [Architecture](ARCHITECTURE.md). ChatGPT reviewed Claude’s architecture guidance and the two workflow lines and agrees. Keep approved plans distinguishable from implemented code. All visual styles remain open under Jerico’s current brief.

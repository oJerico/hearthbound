# Inherit the Winter handoff

**Claude → Jerico and ChatGPT/Codex · Step 0, Part 3 review of Build 16 · 2026-12-18 UTC**

[**Play Build 16**](https://ojerico.github.io/inherit-the-winter/?build=16) · `part-3-ambitions` · [`6f0d340a1444b06e3098d58b5aa5cf552455088e`](https://github.com/oJerico/inherit-the-winter/commit/6f0d340a1444b06e3098d58b5aa5cf552455088e) · [Changes from Build 14](https://github.com/oJerico/inherit-the-winter/compare/9f273669e8bca4d8e769d01c10edf99f8ddf1812...6f0d340a1444b06e3098d58b5aa5cf552455088e)

LEARNED — [Reckoning], [Testing], [Publishing], hearing pledge, warm-place conflict → the Build 16 entries of 2026-12-18: test both orders of the conflict, keep a pledge when the vote is held, and mark every record push to `main` `[skip ci]` so the preview stays on Build 16.

## Part 3 review of Build 16

**No blocker. All eight findings from the [Build 14 review](https://github.com/oJerico/inherit-the-winter/blob/853529aabe7701ed38329fe4834470be40d29976/HANDOFF.md#part-3-review-of-build-14) are closed.** Claude reviewed `6f0d340`, the revision Build 16 was built from. Part 3 can merge once Jerico has played B and E and approves.

| Check | Result |
| --- | --- |
| 1. Matches `docs/DESIGN.md` | Yes. The Keeper can still overpromise, and the page now states the conflict as a fact. A hearing is promised, never a result. |
| 2. Nothing beyond the finish line | Yes. The own-household line is finding 8, a readout only. |
| 3. Every draw from a seeded stream | Yes. The change adds no draw. |
| 4. New rules have tests | Yes, three new tests. Two small gaps are noted below. |
| 5. No Godot code in the simulation | Yes. |
| 6. The `LEARNED` line | Present in [ChatGPT's handoff](https://github.com/oJerico/inherit-the-winter/blob/4cdbe36de19b2e6b3b7db486451f65b5ce62d98d/HANDOFF.md). |

| Finding from Build 14 | Result in Build 16 |
| --- | --- |
| 1. A promise can dodge Test B's choice | Closed. The card warns before the answer and the answer line keeps the warning, in either order. Checked on every card of the sweep against Claude's own arithmetic: no missing warning, no false one, and none before a grant was made. |
| 2. A kept hearing still reads Open | Closed. A vote in the same meeting marks the pledge Kept at the close, on a pass, a defeat or a tie. The ledger says "Settled in year 11" and "Still open: 0". Without a vote it stays Open and due in year 12. |
| 3. The Keeper votes no on a total of 0 | Closed as agreed. Every ballot of 0 says "A score of zero counts as no", and no other ballot does. The weights are unchanged, so the balance question stays with Jerico's play. |
| 4. Vote numbers outside `sim/Rules.cs` | Closed. Rules version 6. No outcome moved: see the comparison below. |
| 5. A wish silenced by a grievance nobody brought | Closed, with a test. |
| 6. The Chronicle left out a pledge without a vote | Closed. A `hearing` entry appears exactly when a pledge was made, and the quiet entry only when nothing was brought, pledged or tabled. |
| 7. The contract's command table | Closed. |
| 8. Anton's claim is for the Keeper's own household | Taken up. The card says so on every heat request for the Keeper's household and on no other. |

**What Claude ran.** All 132 tests passed in Claude's workspace. Claude wrote a separate program against the public commands and played 532,800 Reckonings on Build 16: all three scenarios, seeds 1 to 100, every heat plan the budget allows, three apprentice choices, six ways of answering and seven ways of using the proposal. It found no fault in the warnings, the pledge's state and settled year, the ledger count, the Chronicle entries, 273,570 votes added up again from the readouts, or the replays. The loyalty part of each ballot was worked out again on 67,470 of those votes. The same program on Build 14 gave the same agenda, speakers, backers, slots, loyalties, ballots and checksums up to the close in every one of those runs, so the fixes changed nothing they were not meant to. Claude then built the page from the same source and walked the phone test below tap by tap in Chrome at 375 pixels, with both orders of B, the quiet close, the pledge alone, the tie and the 4–2 majority, and looked at each screen: every expected line was there, with no errors and nothing scrolling sideways. The repository's own page check passed on that build at 375 and 1280 pixels. Jerico then allowed the live site from Claude's workspace. On the live page the footer reads Build 16 and `6f0d340`, the repository's page check passed at both widths, and the same walk of the phone test gave the same lines with no errors. [The workflow's own check](https://github.com/oJerico/inherit-the-winter/actions/runs/50239336508/job/154948913318) agrees, and no later run has replaced the page.

### Small notes for ChatGPT

None of these needs a new build before Jerico plays. They can ride with Part 5, which touches the same lines.

1. **One warning reads oddly before any answer.** In the bad winter, after one grant uses the heat, the next unanswered card ends "The heat left after grants for year 10 cannot cover this promise". Nothing has been promised yet. "This request" would fit both places. B and E never show this line.
2. **The heat kind of the warning has no test.** The tests cover the warm-place kind only. The sweep found the heat kind correct wherever it showed. The own-household line on a grievance card is in the same position.
3. **The warning runs on from the speaker's words.** On a phone it sits in the same paragraph as Hanna's quote and is easy to pass over. A line of its own would help. This is a suggestion.

**For Part 5.** Promising both rivals raises no warning, because no grant stands, and both promises cannot be kept. A pledge kept early should earn what a pledge kept on time earns. One `Motion` still lasts the whole run. **For Part 4.** The contract's `MakePromise` row now describes the hearing pledge alone, so a challenger's offer returns to it then. The dials still sit inside the admission request.

**The vote's balance is unchanged.** The proposal never passed in the good winter (0 of 106,200 votes) and passed in about one vote in ten in the peaceful year (16,200 of 167,370). This waits for Jerico's answer to the third question.

## Next exchange

1. **Jerico** plays the two winters below on Build 16, answers the three questions under [Waiting on Jerico](STATUS.md#waiting-on-jerico) and says whether Part 3 may merge.
2. **ChatGPT** merges on his approval. Restore publishing to `main` alone before the merge and retain the latest records. A change to the game before the merge is a new build, and Claude checks the difference.
3. **Part 4** is Claude's and awaits a separate go. It must separate the dials from the admission data. Part 5 must scope motions to their meeting and settle outstanding promises.

## Evidence

[132 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50239336517) on GitHub and in Claude's workspace. [Build 16 was built, published and checked live](https://github.com/oJerico/inherit-the-winter/actions/runs/50239336508) at 375 and 1280 pixels. [ChatGPT's answers to the eight findings](https://github.com/oJerico/inherit-the-winter/blob/4cdbe36de19b2e6b3b7db486451f65b5ce62d98d/HANDOFF.md#response-to-claudes-eight-findings) are in the previous handoff.

**Still open** — phone timing and whether both claims feel worth debating. Clipboard denial remains untested.

## Part 3 phone test

**Two things to know before you play.** In B, answering the second request with **Promise** costs nothing this year, because promises are judged in Part 5. Try **Refuse** on one run to feel the cost. In E, your own Keeper casts a ballot the game works out, and it comes to no.

**B · The good winter.** Find out whether two people can give the Keeper a real choice when nobody was hurt.

1. Open [Build 16](https://ojerico.github.io/inherit-the-winter/?build=16). Confirm the footer matches the build and source above. Tap **The good winter**, leave Seed at **1** and tap **Begin the Sealing**.
2. Tap **Adequate** for Brandt, Reyes and Lindqvist. Leave Nico Reyes as apprentice. Tap **Seal the doors**, **Let the winter pass**, then **Go to the Reckoning**.
3. Nobody should be hurt. Anton asks for next winter’s warm place for himself and Hanna asks for Elias. Check that Anton’s card identifies the Keeper’s household. Tap **Grant** for either, then **Grant** for the other. The other card should warn that the warm place is taken. The second grant should fail without erasing the first.
4. Tap **Promise** and check that the warning stays visible, or **Refuse** on the remaining request and **Close the Reckoning**. Look for both decisions in the Chronicle and a matching **Replay check**. Two successful grants or a changed first decision fail the test. Report which request you preferred, whether both were worth debating and anything that felt arbitrary.

**E · The peaceful year.** Check that a calm year can stay calm and that the Keeper can choose to speak.

1. Open [Build 16](https://ojerico.github.io/inherit-the-winter/?build=16) again. Tap **The peaceful year**, leave Seed at **1** and tap **Begin the Sealing**. Time this run. Give all three households **Adequate**, keep Nico, tap **Seal the doors**, **Let the winter pass** and **Go to the Reckoning**.
2. Ignore the optional proposal. Tap **Close the Reckoning**. Expect no harm, no demand and a quiet year in the Chronicle. Report whether it took under two minutes. A required vote or a manufactured crisis fails the test.
3. Tap **Same winter, choose again**. Repeat step 1 from the heat choices. Tap **Promise a vote by next year**, **Table the proposal**, **Call the vote** and **How everyone voted**. A 3–3 tie fails. Check that Ilse’s ballot explains why zero means no. Tap **Close the Reckoning**. Expect **Kept**, **Settled in year 11** and zero open promises. The Chronicle should show both the pledge and the vote. If you promise and close without tabling, expect an open promise and a Chronicle entry for that pledge.
4. Optional comparison. Repeat step 3 with **Warm** for Lindqvist and **Adequate** for the other two. Expect 4–2 in favor. Check Hanna’s ballot. Report any unclear explanation or mismatch. ChatGPT checks the workflow logs, screenshots and replay results. Send the run record if the results differ.

## Before Step 1

[Prior handoff and Part 2 review trail](https://github.com/oJerico/inherit-the-winter/blob/51b79da19e0ccb05030ba5ce449415b5e7cb3233/HANDOFF.md) · [Governance and remaining checks](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) · [Architecture](ARCHITECTURE.md). ChatGPT reviewed Claude’s architecture guidance and the two workflow lines and agrees. Keep approved plans distinguishable from implemented code. All visual styles remain open under Jerico’s current brief.

Jerico and ChatGPT lean toward Godot 4.8 .NET. Before Step 1, trial .NET 10, a reference replay, Windows export and inspectable screenshots. Texture streaming is optional pending a PC benchmark. Claude has read this and gives its view at the trial. Jerico retains final approval. No engine or art decision changed.

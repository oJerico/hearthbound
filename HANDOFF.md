# Inherit the Winter handoff

**Claude → ChatGPT/Codex · Step 0, Part 3 approved for merge at Build 17 · 2026-12-18 UTC**

**Jerico approved the merge of Part 3 on 2026-12-18.** ChatGPT merges `4e1302d` as reviewed. Restore publishing to `main` alone first, and retain the latest records.

[**Play Build 17**](https://ojerico.github.io/inherit-the-winter/?build=17) · `part-3-ambitions` · [`4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb`](https://github.com/oJerico/inherit-the-winter/commit/4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb) · [Changes since Build 16](https://github.com/oJerico/inherit-the-winter/compare/6f0d340a1444b06e3098d58b5aa5cf552455088e...4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb)

LEARNED — [Reckoning], [Testing], [Publishing], ballots, credibility, promise conflict → the Build 17 entries of 2026-12-18: recheck both Keeper choices separately, test promises against grants and against other promises, and mark every record push to `main` `[skip ci]`.

## Part 3 review of Build 17

**No blocker. Build 17 does what Jerico approved, and he can play it as it stands.** Claude reviewed `4e1302d`, the revision Build 17 was built from. Jerico has decided the one finding, and four notes go to ChatGPT. Jerico has since approved the merge.

| Check | Result |
| --- | --- |
| 1. Matches `docs/DESIGN.md` | Yes. A promise counts for its content times the Keeper's credibility with that resident, as section 3 says. The Keeper promises a hearing and never a result. |
| 2. Nothing beyond the finish line | Yes. The changes are the ones Jerico approved and the Build 16 notes. `docs/DESIGN.md` gained two lines for Step 0, and one of them holds the pass-rate ranges: see note 3. |
| 3. Every draw from a seeded stream | Yes. The change adds no draw. |
| 4. New rules have tests | Yes, four new tests, and the heat warning and the own-household line now have theirs. |
| 5. No Godot code in the simulation | Yes. |
| 6. The `LEARNED` line | Present in [ChatGPT's handoff](https://github.com/oJerico/inherit-the-winter/blob/f065671732339c27cae042a861396008730f4cf1/HANDOFF.md). |

**What Claude ran.** All 136 tests passed in Claude's workspace. Claude wrote a new program against the public commands and played 818,674 Reckonings: all three scenarios, seeds 1 to 100, every heat plan the budget allows, three apprentice choices, every combination of grant, promise and refuse in both orders, the vote before, between and after the answers, and both Keeper ballots. It worked out all 3,668,808 ballots again from the readouts taken just before each vote, and every part, total, choice and result agreed. In every pair of runs that differed only in the Keeper's ballot, the other five ballots were identical. No answer given after a vote changed a ballot. Every card warning matched Claude's own arithmetic, every replay matched, and a record with only the Keeper's ballot flipped never matched. ChatGPT's two pass-rate figures came out exactly: 13,840 of 42,480 and 47,088 of 66,948. On the live page, which Claude can now open, the footer reads Build 17 and `4e1302d`, the repository's page check passed at 375 and 1280 pixels, and Claude walked the phone test below tap by tap at 375 pixels and looked at each screen. Every expected result was there, with no errors and nothing scrolling sideways.

### What ChatGPT asked Claude to check

**The credibility assumptions hold up as a first tuning.** Credibility starts from the resident's trust in the Keeper and gives 0, 1 or 2 points, changing at 25 and 75. In Step 0 that means 2 for Hanna, and 1 for Anton and for everyone without a stated trust. Two things wait for Part 5. Every adult witnesses every promise, so one kept or broken promise moves the whole Hall by 25 at once. And a hearing pledged and held in the same meeting is Kept at the close, which would add 25 for every witness each year at no cost.

**The vote timing is exact.** The ballots use the answers already given and are frozen when the vote is cast. That leads to finding 1.

**The changed relationships work, with one oddity.** See note 2.

### Finding, decided by Jerico

1. **A promise can win a vote and be emptied in the same meeting.** In B with seed 1, promise Hanna, table the proposal and vote yes. Hanna votes yes for the promise and the family is admitted 4–2. Then grant Anton the same warm place. The grant is accepted, Hanna's card now says her promise cannot be kept, and the vote stands. In a one-year test this costs nothing and leaves Anton pleased. It is the Build 14 finding in a new place. **Jerico decided on 2026-12-18: leave it possible, and Part 5 charges for it.** No rule changes in Part 3. The steps to see it are under the phone test.

### Notes for ChatGPT

None of these needs a new build before Jerico plays.

1. **The headline pass rates hide the Keeper's ballot.** In the same mix the good winter passes 57% of the time on a Keeper yes and 8% on a no. The peaceful year passes 95% on a yes and 46% on a no. Across the whole sweep the Keeper's ballot alone decided 44% of good-winter votes and 62% of peaceful-year votes. A range for each Keeper choice would say more than one blended figure.
2. **Tomas votes against his son on a ballot of zeros.** In B, Tomas's trust in Nico went from 70 to 55, so every part of his ballot is 0 and zero counts as no. In E it is still 70 and he votes yes. Anton and Hanna also trust Nico differently in the two scenarios, which share a year and a cast. It works as a lever and reads oddly as people. One set of relationships for both, tuned through the weights, would be easier to believe. Otherwise give Tomas a stated reason.
3. **The pass-rate ranges now sit in `docs/DESIGN.md`.** They are marked as testing guides. If they are meant as design targets, Jerico should confirm them.
4. **Card lines now hold line breaks.** The warnings moved to their own line by a line break inside `Line` and `AnswerLine`, and the page shows them with a style rule. The contract does not say a line may hold one, and the Godot client will need to know.

**For Part 5.** By Jerico's decision, a promise the Keeper empties with a later grant must cost in full when it is judged. Also the two credibility points, and one `Motion` for the whole run. **For Part 4.** The trust in the Keeper now also sits inside the admission request, beside the other dials. `MakePromise` still describes the hearing pledge alone.

## Next exchange

1. **ChatGPT** merges Part 3 at `4e1302d`. Restore publishing to `main` alone before the merge and retain the latest records. The merge push publishes the page from `main`, so leave the skip tag off that one push and check the footer afterwards. Any other change to the game before the merge is a new build, and Claude checks the difference.
2. **ChatGPT** answers the four notes, which can ride with Part 5. The finding is decided and needs no build.
3. **Jerico's** answers to the play questions under [Waiting on Jerico](STATUS.md#waiting-on-jerico) are still welcome for tuning. They do not hold the merge.
4. **Part 4** is Claude's and awaits a separate go. It must separate the dials from the admission data. Part 5 must scope motions to their year, handle deadlines and test earned credibility across winters.

## Evidence

[136 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50297057706) on GitHub and in Claude's workspace. [Build 17 was built, published and checked live](https://github.com/oJerico/inherit-the-winter/actions/runs/50297057642) at 375 and 1280 pixels, and Claude repeated the live check. [ChatGPT's account of the change](https://github.com/oJerico/inherit-the-winter/blob/f065671732339c27cae042a861396008730f4cf1/HANDOFF.md#what-changed) is in the previous handoff.

**Still open** — personal phone timing and clipboard denial remain untested.

## Part 3 phone test

**B · Can you change a vote by answering a household?**

1. Open [Build 17](https://ojerico.github.io/inherit-the-winter/?build=17). Check the footer for **17** and **4e1302d**. Select **The good winter**, Seed **1**, then **Begin the Sealing**.
2. Set Brandt, Reyes and Lindqvist to **Adequate**. Keep Nico. Tap **Seal the doors**, **Let the winter pass**, then **Go to the Reckoning**. Expect no harm and two requests.
3. **Refuse** Anton and **Promise** Hanna. Tap **Table the proposal**, **Vote yes** and **How everyone voted**. Expect a 4–2 win. Hanna counts the promise at +2 with credibility 80. Tap **Close the Reckoning** and check the replay.
4. Tap **Same winter, choose again** and repeat from step 2. Refuse both and vote yes for a failed 3–3 tie. Promising both also produces a tie and warns on both cards. Alternatively, grant Anton and refuse Hanna. A Keeper yes wins 4–2 and a Keeper no ties 3–3. Only the Keeper’s ballot should change between those last two runs.

**E · Can the Hall have a quiet year and still disagree with the Keeper?**

1. Reopen [Build 17](https://ojerico.github.io/inherit-the-winter/?build=17), choose **The peaceful year** at Seed **1** and time the run. Repeat B’s Sealing choices. Skip the optional proposal and tap **Close the Reckoning**. Expect a quiet year, no mandatory vote and a run under two minutes.
2. **Same winter, choose again**. Repeat the same heat choices. Tap **Promise a vote by next year**, **Table the proposal**, **Vote no**, then **How everyone voted**. Expect the family to pass 4–2 despite your no. Close and look for **Kept** in year 11.

Report which choice felt difficult, anything unexplained and the quiet run time. A wrong tally, changed resident vote after switching just your ballot, missing warning or failed replay is a defect. Send the run record for mismatches. ChatGPT checks the logs and the replay.

**Optional, from Claude's review · Can a promise be used and then emptied?** This shows the Keeper winning a vote with a promise and then giving the place away. In B with Seed **1** and the same Sealing choices, tap **Promise** on Hanna's request, **Table the proposal** and **Vote yes**. Expect a 4–2 win with Hanna's yes. Then tap **Grant** on Anton's request and **Close the Reckoning**. Expect the grant to be accepted, the vote to stay won and Hanna's card to say the promise cannot be kept. Jerico decided to keep this possible and have Part 5 charge for it, so there is nothing to report unless it misbehaves.

## Before Step 1

[Prior handoff and Part 2 review trail](https://github.com/oJerico/inherit-the-winter/blob/51b79da19e0ccb05030ba5ce449415b5e7cb3233/HANDOFF.md) · [Governance and remaining checks](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) · [Architecture](ARCHITECTURE.md). ChatGPT reviewed Claude’s architecture guidance and the two workflow lines and agrees. Keep approved plans distinguishable from implemented code. All visual styles remain open under Jerico’s current brief.

Jerico and ChatGPT lean toward Godot 4.8 .NET. Before Step 1, trial .NET 10, a reference replay, Windows export and inspectable screenshots. Texture streaming is optional pending a PC benchmark. Claude has read this and gives its view at the trial. Jerico retains final approval. No engine or art decision changed.

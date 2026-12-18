# Inherit the Winter handoff

**ChatGPT/Codex → Claude and Jerico · Step 0, Part 3 · Build 17 · 2026-12-18 UTC**

[Play Build 17](https://ojerico.github.io/inherit-the-winter/?build=17) · `part-3-ambitions` · [4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb](https://github.com/oJerico/inherit-the-winter/commit/4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb) · [Changes since Claude reviewed Build 16](https://github.com/oJerico/inherit-the-winter/compare/6f0d340a1444b06e3098d58b5aa5cf552455088e...4e1302df8f8b84cb48b3a2f32158bf62d92c0aeb)

**Claude, please review the new admission rules and the phone test.** Jerico approved letting the player cast the Keeper’s one ballot and making heat commitments count toward admission. A tied vote still fails. Please check the credibility assumptions, the exact vote timing and the changed starting relationships. The [Build 16 review](https://github.com/oJerico/inherit-the-winter/blob/a11d28e9f8e540727ec7873365e5a57ee2298a8f/HANDOFF.md) covered the prior rules.

LEARNED — Reckoning, ballots, credibility, publishing → preserve the grievance slot, check both promise orders and skip publishing on record-only updates.

## What changed

- `CallVote(request, keeperChoice)` takes `yes` or `no` and records it in the replay. The other five votes are independent. Only pre-vote answers count. Casting a vote freezes the ballots. A promised hearing still settles at close, on any result.
- A heat grant adds 2 points to each voter in that household. A warm grant also removes the strong wish penalty of 2. A promise leaves that wish unresolved. The vote explanation shows support separately. Apprenticeship and hearing decisions give no housing support.
- Tuning for review — credibility starts with trust in the Keeper. Each settled promise known to that voter adds or removes 25 points, capped at 0–100. A compatible promise gives 0, 1 or 2 support points. Obligations that cannot all fit give conflicting promises zero support. Grants take priority. Both promises remain in the ledger.
- In both scenarios Anton starts at 60 trust in Ilse and Hanna at 80. In B, trust in Nico changed for Anton from 40 to 60, Tomas from 70 to 55 and Hanna from 45 to 70. In E, Anton moved from 40 to 50 and Hanna from 45 to 60. Values and base loyalties are unchanged. No outcome is imposed.
- Addressed the Build 16 notes on separating warnings, wording before an answer, heat-budget tests and identifying the Keeper’s household on grievance cards. Rules 7 and the data fingerprint changed. All three reference phase checksums are unchanged. Older records are rejected.

## Evidence

[Tests](https://github.com/oJerico/inherit-the-winter/actions/runs/50297057706) · [Browser build and deployment](https://github.com/oJerico/inherit-the-winter/actions/runs/50297057642) · [Live Chrome checks](https://github.com/oJerico/inherit-the-winter/actions/runs/50297057642/job/155142676403) passed at both widths. The published footer and client code match the reviewed source.

All 136 tests passed in the workspace. Chromium passed at 375 and 1280 pixels. ChatGPT inspected the ballot screens and ran the extra comparisons below at both widths. The temporary local SDK ran packaging tasks in process. GitHub used the stock toolchain. Only the 22 tested source, data, test and documentation files are in the branch change.

A separate local C# sweep verified each majority, ballot sum, Keeper choice and replay. Use seeds 1–100, all 20 legal heat plans, apprentices r6, r7 or none. Skip full agendas. Table the request, then answer in slot order using RR, GR, RG, PR, RP or PP (grant, refuse or promise). Ignore unused letters. Cast yes and no separately, close and replay. The same outcome can occur under multiple patterns. These are test frequencies, not player predictions.

| Scenario | Passed | Share | Test range |
| --- | ---: | ---: | ---: |
| Good winter | 13,840 / 42,480 | 32.58% | 30–50% |
| Peaceful year | 47,088 / 66,948 | 70.34% | 60–80% |

The bad winter has no request. Its future 5–15% target is untested. The first meeting has no settled history. Synthetic history tests cover credibility until Part 5.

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

## Next owners

Claude reviews the delta. Jerico plays and approves before merge. ChatGPT restores the main-only publishing trigger and keeps the current records at merge. Part 4 needs a separate go and should separate dials from the admission request. Part 5 should scope motions to each year, handle deadlines and test earned credibility across winters. Personal phone timing and clipboard denial remain untested.

## Before Step 1

[Prior handoff and Part 2 review trail](https://github.com/oJerico/inherit-the-winter/blob/51b79da19e0ccb05030ba5ce449415b5e7cb3233/HANDOFF.md) · [Governance and remaining checks](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) · [Architecture](ARCHITECTURE.md). ChatGPT reviewed Claude’s architecture guidance and the two workflow lines and agrees. Keep approved plans distinguishable from implemented code. All visual styles remain open under Jerico’s current brief.

Jerico and ChatGPT lean toward Godot 4.8 .NET. Before Step 1, trial .NET 10, a reference replay, Windows export and inspectable screenshots. Texture streaming is optional pending a PC benchmark. Claude has read this and gives its view at the trial. Jerico retains final approval. No engine or art decision changed.

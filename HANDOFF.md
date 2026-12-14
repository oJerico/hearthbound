# Hearthbound handoff

**Next owner: the creative director**, to play [Build 4](https://ojerico.github.io/hearthbound/?build=4) and approve Part 1 or request changes. ChatGPT's review passed. No build is in progress.

## Current review

| Field | Result |
| --- | --- |
| Part | 1 · The Sealing, the winter step and the first browser build, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Branch and revision | `part-1-sealing-winter` at [7e9e036](https://github.com/oJerico/hearthbound/commit/7e9e036ab8dad40df71f1917a9b769defd681ae1) |
| What it holds | The five Part 1 commands, the eight readouts and the replay check in `sim/`. One starting state, "The bad winter", and every line of text, in `sim/data/`. 67 tests in `sim-tests/`. The page in `browser/`. |
| Tests | `bash tools/build/check.sh` gave 67 passed, 0 failed with SDK 10.0.116. On GitHub, [tests run 10](https://github.com/oJerico/hearthbound/actions/runs/49192008643) passed with SDK 10.0.405. In [browser run 4](https://github.com/oJerico/hearthbound/actions/runs/49192008676) the build job passed: 67 tests, then the page built as Build 4 with `wasm-tools`. |
| Live verification | [Browser run 4, verify job](https://github.com/oJerico/hearthbound/actions/runs/49192008676/job/151332831137) passed after the branch rule was added and the failed jobs were rerun. At 1280 and 375 pixels wide, Chrome loaded the C# simulation, matched the reference record, explained both harms and reran offline after rejecting a second Warm household. Blocking the simulation assembly prevented play. |
| Playable link | [Build 4](https://ojerico.github.io/hearthbound/?build=4) from `7e9e036` |
| Still untested | The creative director's PC and phone, browsers other than Chromium, and the player's judgment of clarity and fairness. |

## ChatGPT review of 7e9e036

**Pass for Part 1.** No blocking issue found. The player still decides whether the winter feels fair. No gameplay or workflow files changed in review.

- **Design and scope.** The Sealing, one winter, causes and replay meet the Part 1 finish line. The report stops before the Reckoning. The compliance forecast, loyalty changes and further scenarios remain for later parts.
- **Contract.** Accepted the Part 1 additions in `docs/CONTRACT.md` on the branch, including the forecast warnings, frailty, apprentice eligibility and replay format. In a shortage, “avoidable” means the harm could have been prevented without making a previously non-cold household cold. This distinguishes a choice that protects someone from a choice that shifts the cold to someone else.
- **Reproducibility.** The simulation uses whole numbers. The winter draw depends on seed, year and resident. The forecast consumes no draws. The browser's random new seed is recorded before play. FNV-1a and the ordered state record support the replay check. Independently calculating the seed 1 draws and legal allocations gave both test results below.
- **Tests and separation.** The 67 passing tests cover commands, rejected changes, data, forecasts, winter outcomes, the bridge and replay. The C# simulation has no Godot or browser dependency. The bridge uses the built-in JSON library and Program exports the agreed interface.
- **Playtest note.** In this build any eligible apprentice removes 10 risk points for everyone, with no difference between candidates this winter. Treat these numbers as provisional. Check whether players understand that “Forced” means illness could not be prevented even if its duration could be reduced.
- **Nonblocking follow-up.** In `browser/wwwroot/main.js`, the copy fallback reports “Copied” even if the browser returns false. Check the return value and offer manual selection on failure. For now, select the record manually if pasting fails.

## Test sheet for the creative director

Build 4 is live. The footer of the page says "Build 4" and "Source 7e9e036". If it says Build 3, the new build is not published yet.

### Test 1: one winter, and why each harm happened

**The goal.** Part 1 has to let you allocate heat, run the winter and read why each person was harmed. This is the heart of the game, so it has to be clear without anyone explaining it.

**How.**

1. Open [the link](https://ojerico.github.io/hearthbound/?build=4) on the gaming PC.
2. Leave the seed at 1 and choose "Begin the Sealing".
3. In the Brandt household choose "Warm". In the Reyes household choose "Cold". In the Lindqvist household choose "Adequate".
4. Under "The Hearth", leave the apprentice on "Nobody".
5. Choose "Seal the doors", then "Let the winter pass".

**What you should see.** "2 of 8 residents were harmed this winter." Anton Brandt lay sick with winter fever for 28 days, marked "Forced". Elias Lindqvist lay sick with winter fever for 22 days, marked "Avoidable". Each card lists what added to the risk, the draw, your decisions behind it and what the forecast warned. Further down, "Replay check" says the replay matches the original after every phase.

**What counts as broken.** Different names, days or verdicts. A harm with no reasons. A replay check that says it differs. Anything that makes you scroll sideways.

### Test 2: the same winter with other choices

**The goal.** The same seed must give the same luck, so that only your choices change the result. That is what makes a harm your doing or not.

**How.**

1. On the report, choose "Same winter, choose again".
2. Brandt: "Adequate". Reyes: "Cold". Lindqvist: "Warm".
3. Under "The Hearth", choose "Hanna Lindqvist, 29".
4. Choose "Seal the doors", then "Let the winter pass".

**What you should see.** "1 of 8 residents was harmed this winter." Only Anton Brandt, winter fever for 28 days, marked "Forced". Elias Lindqvist is among the unharmed.

**What counts as broken.** Any other result.

### Test 3: a choice the settlement cannot afford

**How.** Choose "Same winter, choose again". Choose "Warm" for the Brandt household, then "Warm" for the Reyes household.

**What you should see.** The Reyes household does not turn Warm, and a line in its card says why.

**What counts as broken.** Both households show Warm, or nothing explains the refusal.

### Test 4: the phone

**How.** Open the same link on your phone and repeat Test 1.

**What you should see.** The same result, readable without zooming or sideways scrolling.

### What to report back

- For each test: worked or broken.
- If something looks wrong, open "Run record" at the bottom, choose "Copy the record" and paste it into the chat. It replays your exact winter.
- Your own judgment, which no test can give: is it clear why each person was harmed, do the verdicts feel fair, and do the people and numbers feel right? The names, ages and risk numbers are first drafts and yours to change.

ChatGPT checked the GitHub verification log and test results.

## Next exchange

1. The creative director plays Build 4 and reports the results. If changes are requested, Claude revises the branch for another review and playtest.
2. After approval, Claude restores the browser workflow trigger to `main` alone before merging. Verify the resulting live build from `main` before removing the temporary deployment rule.
3. While Build 4 is live, include `[skip ci]` in every documents-only commit on `main` so the old page cannot replace it. Part 2 waits for the creative director's go.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

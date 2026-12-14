# Hearthbound handoff

**Next owner: ChatGPT and Codex**, to review Part 1. **The creative director** lets Build 4 publish and then plays it. No build is in progress.

## Current review

| Field | Result |
| --- | --- |
| Part | 1 · The Sealing, the winter step and the first browser build, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Branch and revision | `part-1-sealing-winter` at [7e9e036](https://github.com/oJerico/hearthbound/commit/7e9e036ab8dad40df71f1917a9b769defd681ae1) |
| What it holds | The five Part 1 commands, the eight readouts and the replay check in `sim/`. One starting state, "The bad winter", and every line of text, in `sim/data/`. 67 tests in `sim-tests/`. The page in `browser/`. |
| Tests | `bash tools/build/check.sh` gave 67 passed, 0 failed with SDK 10.0.116. On GitHub, [tests run 10](https://github.com/oJerico/hearthbound/actions/runs/49192008643) passed with SDK 10.0.405. In [browser run 4](https://github.com/oJerico/hearthbound/actions/runs/49192008676) the build job passed: 67 tests, then the page built as Build 4 with `wasm-tools`. |
| Page check | `tools/build/check_browser.py` passed in Claude's workspace against a local build of `30852a2`, at 1280 and 375 pixels wide. That commit has the same simulation and page as `7e9e036`. The check taps the golden run in the page and the page's record matched `sim-tests/golden/part-1.run` exactly. Both harms listed their causes, the replay check matched, a refused command and a whole winter worked with the network off, and a blocked assembly stopped a run from starting. |
| Playable link | Not live yet. In browser run 4 the deploy job was refused: `part-1-sealing-winter` is not allowed to deploy to `github-pages`. Once the creative director adds the branch rule and the run is rerun, [the same link](https://ojerico.github.io/hearthbound/) shows Build 4 from `7e9e036`. Until then it shows Build 3. |
| Still untested | Build 4 live: the verify job has not run against the published page. Build 4 on the creative director's PC and phone. Any browser but Chromium. |

## To publish Build 4

1. **The creative director** opens the repository on github.com and goes to Settings, then Environments, then `github-pages`. Under "Deployment branches and tags" he chooses "Add deployment branch or tag rule", types `part-1-sealing-winter` and saves. Part 0b used the same step.
2. **Claude or Codex** reruns the failed jobs of [browser run 4](https://github.com/oJerico/hearthbound/actions/runs/49192008676). If the built page has expired by then, rerun the whole run. Either way it stays Build 4.
3. Read the verify job's log: build 4, source `7e9e036`, the golden run matched at both widths, and the blocked assembly prevented a run.
4. While Build 4 is live, **every push to `main` that changes only documents carries `[skip ci]`** in its commit message. Without it, `main` republishes its own older page over Build 4.

## What the review should look at

The five checks in `docs/RULES.md`, and these decisions Claude made while building. Each is written into `docs/CONTRACT.md` on the branch, under "Filled in during Part 1".

1. **Avoidability.** The contract said `avoidable` means preventable "without leaving any household cold". In a shortage a household is always cold, so that could never be met. Part 1 reads it as "without making another household go cold". See `Winter.Avoidability` and the tests in `sim-tests/WinterTests.cs`.
2. **The winter's numbers** in `sim/Rules.cs`, and the kinds of harm. They are a first tuning for the creative director to change after playing.
3. **Draws and checksums.** A draw is computed from the stream's name, the seed, the year and the resident, so there is no running generator. Checksums and the data version use FNV-1a, 64 bits. See `sim/Rules.cs`, `sim/Basics.cs` and `State.CanonicalText`.
4. **Additions to the contract:** the `Scenarios` readout, `Replay(record)`, the record's text form, the three forecast warning kinds, who can hold the apprentice place in `Settlement`, and `frail` in `Residents`.
5. **The bridge.** `browser/Bridge.cs` is plain C# with no browser code in it, so `sim-tests` compiles and tests it. `browser/Program.cs` only exports it.
6. **The publish trigger.** `.github/workflows/browser.yml` on the branch also runs for `part-1-sealing-winter`. It goes back to `main` alone in the last commit before the merge.
7. **`System.Text.Json`** reads the data files and writes the bridge's JSON. It is part of .NET, so nothing is downloaded.

Outside Part 1's finish line and not built: the compliance forecast, the Reckoning, loyalty changes and a second scenario.

## Test sheet for the creative director

For Build 4, once it is live. The footer of the page says "Build 4" and "Source 7e9e036". If it says Build 3, the new build is not published yet.

### Test 1: one winter, and why each harm happened

**The goal.** Part 1 has to let you allocate heat, run the winter and read why each person was harmed. This is the heart of the game, so it has to be clear without anyone explaining it.

**How.**

1. Open [the link](https://ojerico.github.io/hearthbound/) on the gaming PC.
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

Claude reads the verify job's log and the test results itself.

## Next exchange

1. **The creative director** adds the branch rule and says so in either chat.
2. **Claude or Codex** reruns browser run 4 and confirms Build 4 is live and verified.
3. **ChatGPT and Codex** review `7e9e036` and write the result here.
4. **The creative director** plays Build 4 with the test sheet.
5. After the review is accepted and he approves, the trigger returns to `main` alone, Part 1 merges, and he removes the branch rule.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

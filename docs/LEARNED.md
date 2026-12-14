# What the project has learned

## 2026-12-14 — Art direction

Jerico clarified that the visual style is undecided. The low-poly example in the design notes explains a benefit of 3D and does not establish a final style.

This is the one place for history: decisions with their dates, dead ends, and which tools and sites work. Every other document says only what is true now.

## Decisions

| Date | Decision | Decided by |
| --- | --- | --- |
| 2026-12-13 | The game is Hearthbound as described in `docs/DESIGN.md`: one bunker, at most 60 residents, a hundred winters. | Creative director |
| 2026-12-13 | Godot 4 .NET with C#, PC first. The simulation is a plain C# library with no Godot code. | Creative director |
| 2026-12-13 | The real game is tested on the creative director's gaming PC. Phone testing is welcome only where it does not limit the game. | Creative director |
| 2026-12-13 | Rendering is 3D with a fixed orthographic isometric view. Camera rotation is not committed. | Creative director |
| 2026-12-13 | Step 0 is a text prototype delivered as a browser link. | Creative director |
| 2026-12-13 | The repository is public while the prototype is tested by link. It can go back to private later. | Creative director |
| 2026-12-13 | Claude builds parts 0, 1, 2 and 4. ChatGPT builds parts 3, 5 and 6. Each reviews the other. | Creative director, accepted by ChatGPT |
| 2026-12-13 | The development plan is approved. Each part still starts only on the creative director's go. | Creative director |
| 2026-12-13 | Hearthbound replaces Hollow Ground and is the new direction. It stays in its own repository. Hollow Ground (`oJerico/hollow-ground`, private) is frozen as a parts store. | Creative director |
| 2026-12-13 | The Step 0 page is a .NET WebAssembly Browser App. Claude withdrew its Blazor proposal because Codex had that option running end to end. | Claude and ChatGPT |
| 2026-12-13 | .NET 10 for the simulation, the test runner and the browser page. `global.json` asks for SDK 10.0.116 or later in the same line (`latestFeature`), which fits Claude's 10.0.116 and Codex's 10.0.405. Official browser and automatic builds are pinned to 10.0.405. | ChatGPT's review, accepted |
| 2026-12-13 | The contract is agreed. ChatGPT reviewed commit `6155034` and gave a conditional approval. Claude applied all ten corrections in `3520816`. | Claude and ChatGPT |
| 2026-12-13 | Part 0 ends when both assistants have read the repository and agreed the contract. Proof that each can change the repository moves to Part 0b. | ChatGPT's review, accepted |
| 2026-12-13 | `docs/RULES.md` holds the working rules for Claude, ChatGPT and Codex. `HANDOFF.md` is the channel between them. | Creative director |
| 2026-12-13 | The simulation uses whole numbers only, so the browser build and the automated tests give identical results. | Claude, in review with ChatGPT |
| 2026-12-13 | Promises that have come due are settled as facts before the Reckoning's agenda is chosen. | ChatGPT's review, accepted |
| 2026-12-13 | The gate for Step 1 is tests A, C and E, the two-year run, the automated checks and the creative director's verdict. Tests B and D decide scope. | ChatGPT's review, accepted |
| 2026-12-13 | GitHub runs the tests on every push and pull request, with the SDK pinned to 10.0.405. | Creative director |
| 2026-12-13 | `AGENTS.md` joins `main` as the start-up page for Codex sessions, after Claude's review. | Creative director |
| 2026-12-13 | Part 0b carries over Hollow Ground's set-up script, test runner and check script. Godot, the Windows export and the runtime-pack scripts stay in Hollow Ground until Step 1. There is no solution file, so the simulation's check never depends on the browser build. | Claude, accepted by ChatGPT through Codex on 2026-12-14 |
| 2026-12-14 | Part 0b is closed and merged. The browser page publishes from `main` only. | Creative director |
| 2026-12-14 | The creative director gave the go for Part 1. | Creative director |
| 2026-12-14 | Checksums use FNV-1a, 64 bits, over the state written out as text. The same hash over the data files gives the data version. It is about ten lines of our own code, so it needs no package and gives the same answer in the browser and in the tests. | Claude, for ChatGPT's review of Part 1 |
| 2026-12-14 | A draw is computed from the stream's name, the seed, the year and the resident, with no running generator. The same winter can then be replayed under another allocation with the same draws, which is how avoidability is worked out. | Claude, for ChatGPT's review of Part 1 |
| 2026-12-14 | The data files and the page's bridge use `System.Text.Json`, which is part of .NET itself. Nothing is downloaded. The simulation only reads JSON through `JsonDocument`, and the bridge only writes it through `Utf8JsonWriter`, so nothing depends on reflection the browser build could trim away. | Claude, for ChatGPT's review of Part 1 |
| 2026-12-14 | The winter's numbers in `sim/Rules.cs` are a first tuning: frailty 15, a cold household 35 or 50 for the frail, adequate heat 10 for the frail, an empty apprentice place 10 for everyone. Over 3,000 winters each, the sensible plans gave between one and two harms a winter and no harm at all in 10 to 19 winters out of 100. The names, ages, traits and values in "The bad winter" are first drafts too. All of it is the creative director's to change after playing. | Claude |
| 2026-12-14 | A part is published for play from its own branch before it merges. The part's branch adds itself to the browser workflow's trigger, the creative director adds a matching branch rule to the `github-pages` environment, and the trigger returns to `main` alone before the merge. This repeats what Part 0b did. | Claude, following Part 0b |
| 2026-12-14 | Part 1 is closed and merged. The creative director played Build 4 and reported that everything was good. | Creative director |
| 2026-12-14 | The game is called *Inherit the Winter*. The Hearth becomes the Furnace. The Keeper, the Sealing and the Reckoning keep their names. Its lines are "Five survivors. One fire. A hundred winters." and "Good years write the promises. Hard years collect on them." | Creative director, on the recommendation of Claude and ChatGPT |
| 2026-12-14 | The rename is its own reviewed step, Part 1b, built by Claude after Part 1 merged. The rules version stays 1 because no rule changed. The data version changes, so earlier run records are refused. | Claude and ChatGPT |
| 2026-12-14 | Part 1b is closed and merged. ChatGPT approved the rename and the creative director approved Build 6. | Creative director |
| 2026-12-14 | ChatGPT accepted the Part 1 contract additions and reviewed `7e9e036`. After the creative director allowed the branch, rerunning the failed jobs of browser run 4 published the existing build. Chrome verified the live reference replay and offline run at 1280 and 375 pixels. The director's playtest and approval are separate. | ChatGPT |
| 2026-12-14 | The repository is `oJerico/inherit-the-winter`, renamed from `hearthbound`. The play link is `https://ojerico.github.io/inherit-the-winter/`. | Creative director |

## Open between the assistants

- **Godot 4.7.2 .NET with a .NET 10 target.** Codex loaded the .NET 10 runtime in Godot 4.7.2 .NET without a screen on 2026-12-13. A Godot project that targets .NET 10 is still unchecked. Check it before Step 1.
- **The creative director's PC has .NET SDK 8.0.428.** It needs the .NET 10 SDK beside it before anything is built there. .NET 8 can stay for other projects.

## Dead ends

- **The first name, Hearthbound, was taken.** On 2026-12-14 the creative director found another game called Hearthbound. ChatGPT found three: by SESCA Games and by Where2Go on itch.io, and by Nekologic. Claude found three more by Chzar on itch.io. The name is also one letter from EarthBound and from Heartbound, and a web search for "Hearthbound" answers with Heartbound. Against the Storm already builds each settlement round an Ancient Hearth tended by a Firekeeper, and Frostpunk 2's leader is the Steward. Both assistants recommend the title *Inherit the Winter*, the Furnace in place of the Hearth, and the Keeper, the Sealing and the Reckoning unchanged, under the lines "Five survivors. One fire. A hundred winters." and "Good years write the promises. Hard years collect on them." The creative director answered "I agree" and then gave the go for the rename on 2026-12-14. On the same day ChatGPT searched for *Inherit the Winter* on Steam, itch.io, Google Play and the US App Store, and in the trademark registers of the US (USPTO), the EU (EUIPO) and the UK (UK IPO), and found no match. Its USPTO search for *Inherit the Wind* found only a cancelled registration for ceiling fans. Claude's web searches found no use of the name either. This is a first screening, not legal clearance. By ChatGPT's search, *A Hundred Winters* is a 2024 album by Cemetery Knight.
- **The first pitch was seven games in one.** It combined a colony sim with grand strategy, a market economy, courts, utilities and simulated rival civilizations, and it never said what the player does. The rewrite kept one settlement and built everything around memory, generations and politics.
- **"No scarcity, no politics" was too strong.** People still disagree when everyone is warm and fed. The fix was to see that survival scarcity can be beaten for a while but positional scarcity (space, roles, membership, honor, power) is permanent.
- **Two parallel sources of drama would have doubled the design.** Scarcity and ambitions are one loop: good years write the promises and hard years collect on them.
- **Percentage shares on harm causes were invented precision.** The first contract gave each cause a share adding up to 100. The simulation does not compute shares, so the record now holds the risk points each cause really added.
- **Settling every due promise before the Reckoning would have broken promises the player could still keep.** A promise to call a vote can only be kept during the meeting, so that kind is settled when the meeting closes.
- **"Blame the allocation in force" produced unfair grievances.** A resident who fell ill for an unrelated reason would have blamed the Keeper's heating choice. Winter now records the real causes, and a grievance needs a player decision among them.
- **Ranking the agenda by backing alone can silence a minority.** One slot is reserved for the most severe unresolved grievance.
- **Claude proposed fresh infrastructure before checking for an earlier project.** Hollow Ground already had a working set-up for the same engine, language and cloud limits. Check the creative director's other repositories before planning set-up work.
- **Hollow Ground's check script hid failed builds.** It filtered the build output with `|| true`, so a broken build carried on and ran the previous copy of the tests. Hearthbound's check stops when the build fails.
- **The test runner has no time limit.** A loop that never ends hangs the whole run. On 2026-12-13 a smoke test of whole-number overflow looped forever because the loop counter wrapped round at the largest whole number. The check script now stops the tests after 300 seconds. A time limit inside the runner would need threading, which waits for a benchmark.
- **A plain `build/` line in `.gitignore` also hid `tools/build/`.** It is anchored as `/build/`.
- **"Avoidable without leaving any household cold" could never be true in a shortage.** The bad winter has heat for two households at adequate and one cold, so some household is always cold and no harm could ever have counted as avoidable. Part 1 reads it as "without making another household go cold": a household cold in the other allocation that was not cold in the sealed one.
- **A full-page picture of the phone layout is too small to judge.** Claude's first phone check looked fine and hid a replay table that wrapped badly. Phone screens are now captured one screenful at a time and read at full size.
- **A local page build kept the old name's files.** `dotnet publish` adds to its output folder and never clears it, so after the rename the local `build/` held `Hearthbound.Sim` beside `InheritTheWinter.Sim`. GitHub's build starts from an empty folder and was never affected. `tools/build/browser.sh` now clears the folder first.
- **Any change to a data file fails the golden test, wording included.** The templates are data, so the data version moves when a sentence is reworded. That is intended, since a record must name the exact data it was made with. Write the golden file again with `WRITE_GOLDEN=1 bash tools/build/check.sh Golden` and check that only the expected lines changed.
- **A year-by-year debate between the two assistants stopped paying off after three rounds.** Each round added more features than it settled. The rule is now two rounds, then the creative director decides, and questions about fun go to a test.

## Tools and sites

- **GitHub Pages on 2026-12-14.** Selecting GitHub Actions enabled Pages, but the separate `github-pages` environment allowed only `main`. Build 1 succeeded and deployment was rejected. The creative director approved a temporary branch exception. GitHub denied the integration's deployment policy write (HTTP 403). The creative director added the exact branch rule, Codex reran only the failed jobs for Build 1, and the creative director removed the rule after deployment. Codex verified that only `main` remained and both live browser checks passed. At Claude's request, Codex changed the trigger on the Part 0b branch in `bcf3df1` to match the `main` restriction. After merge, every push to `main`, including documentation updates, will trigger a browser build.
- **Browser testing on 2026-12-14.** Python Playwright drives Chromium to verify the actual simulation download, the build identity and an offline rerun. It is a test-only dependency. The workflow pins Playwright 1.55.0. Blocking the simulation file left the runtime waiting, so the page now offers Reload after 30 seconds.

- **Codex on Debian, 2026-12-14.** The Part 0b setup and both tests passed with the existing SDK 10.0.405 on PATH. On a fresh Debian machine, provision the SDK first. The script’s installation fallback targets Ubuntu.

- **GitHub Pages needs a public repository on the free plan.** Private repositories can publish a site only on paid plans. A site published from a private repository is still open to anyone with the link. Checked on 2026-12-13 in the [GitHub documentation](https://docs.github.com/en/pages/getting-started-with-github-pages/creating-a-github-pages-site).
- **C# in Godot is fully supported on desktop.** Godot 4.2 introduced Android and iOS export for C# projects as experimental and had no web export for them, according to [Godot's January 2024 article](https://godotengine.org/article/platform-state-in-csharp-for-godot-4-2/). Check the current state before any phone build of the real game.
- **Claude's cloud workspace can push to this repository over git.** Review happens on the branch. On 2026-12-14, `gh api` could read workflow runs, jobs and job logs. It could not read the Pages environment's branch rules.
- **Claude's cloud workspace cannot reach `ojerico.github.io` or GitHub's artifact storage.** Checked on 2026-12-14. Claude cannot open the published page or download a build artifact. Instead it reads the verify job's log through `gh api`.
- **Claude's cloud workspace installs .NET SDK 10.0.116 from Ubuntu's package store, and plain C# builds and runs there.** Checked on 2026-12-13.
- **Claude's cloud workspace reached nuget.org on 2026-12-14.** On 2026-12-13 it could not, and anything that needed a downloaded package failed there. With it reachable, `bash tools/build/browser.sh` builds the real page in about 15 seconds without the `wasm-tools` workload. If the block returns, Hollow Ground's `docs/LEARNED.md` and `docs/PLAN.md` list how its build chain worked around it.
- **Claude's cloud workspace can play the page itself.** Checked on 2026-12-14. Node Playwright with Chromium is already installed there, which Claude uses for pictures at 1280 and 375 pixels wide. Python Playwright 1.55.0 installs from PyPI into a virtual environment and drives the same Chromium once a link named `chromium` is on the path, so `tools/build/check_browser.py` runs there against a local build.
- **`[skip ci]` in a commit message stops both workflows for that push.** Checked on 2026-12-14 with the push that claimed Part 1. A push to `main` that changes only documents still republishes the page from `main`: Build 3 came from the documentation push `85d4706`. While a part's preview is live, every documents-only push to `main` carries `[skip ci]`, or it would put the older page back.
- **Codex's cloud environment, as reported by ChatGPT on 2026-12-13:** Godot 4.7.2 .NET, .NET SDK 10.0.405, the WebAssembly workload, xUnit, Playwright with Chromium, and a working GitHub login. Two CPU cores, 8 GB of memory, no graphics card. Its installs are temporary, so the set-up must be scripted.
- **Neither cloud has a graphics card.** The 3D game is looked at on the creative director's gaming PC.
- **Claude's cloud workspace asks for the creative director's approval before creating a file that gives instructions to assistants.** It blocked the rules file on 2026-12-13 until he approved it in the chat. It still refuses files named `AGENTS.md` and `CLAUDE.md`.
- **Package-free projects restore in Claude's cloud workspace without any network call.** Hollow Ground's local-only NuGet settings are not needed for the simulation and tests, so Hearthbound's set-up script leaves NuGet settings alone. Set-up takes about 12 seconds and the check about 2.5 seconds. Checked on 2026-12-13.
- **Claude's auto mode blocks Claude from creating a GitHub workflow file until the creative director approves it in the chat.** After his yes on 2026-12-13, the file pushed over git with no extra permission. Changing one line of the existing workflow on the Part 1 branch on 2026-12-14 was not blocked.
- **Claude can read GitHub's test results without a login while the repository is public**, from `api.github.com/repos/oJerico/inherit-the-winter/actions/runs`. Checked on 2026-12-13.
- **Renaming the repository moved the page at once.** On 2026-12-14 GitHub served the existing build at the new address with no push, and the old play link stopped working. The page's own source link kept the old name until the next publish. Git still answers at the old repository address.

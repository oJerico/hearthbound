# What the project has learned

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

## Open between the assistants

- **Godot 4.7.2 .NET with a .NET 10 target.** Codex loaded the .NET 10 runtime in Godot 4.7.2 .NET without a screen on 2026-12-13. A Godot project that targets .NET 10 is still unchecked. Check it before Step 1.
- **The creative director's PC has .NET SDK 8.0.428.** It needs the .NET 10 SDK beside it before anything is built there. .NET 8 can stay for other projects.

## Dead ends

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
- **Claude's cloud workspace cannot reach nuget.org.** Anything that needs a downloaded package fails there: xUnit, and the browser build's runtime pieces. Hollow Ground's `docs/LEARNED.md` and `docs/PLAN.md` list what is reachable and how its build chain works around the block. The creative director's PC reaches nuget.org.
- **Codex's cloud environment, as reported by ChatGPT on 2026-12-13:** Godot 4.7.2 .NET, .NET SDK 10.0.405, the WebAssembly workload, xUnit, Playwright with Chromium, and a working GitHub login. Two CPU cores, 8 GB of memory, no graphics card. Its installs are temporary, so the set-up must be scripted.
- **Neither cloud has a graphics card.** The 3D game is looked at on the creative director's gaming PC.
- **Claude's cloud workspace asks for the creative director's approval before creating a file that gives instructions to assistants.** It blocked the rules file on 2026-12-13 until he approved it in the chat. It still refuses files named `AGENTS.md` and `CLAUDE.md`.
- **Package-free projects restore in Claude's cloud workspace without any network call.** Hollow Ground's local-only NuGet settings are not needed for the simulation and tests, so Hearthbound's set-up script leaves NuGet settings alone. Set-up takes about 12 seconds and the check about 2.5 seconds. Checked on 2026-12-13.
- **Claude's auto mode blocks Claude from creating a GitHub workflow file until the creative director approves it in the chat.** After his yes on 2026-12-13, the file pushed over git with no extra permission.
- **Claude can read GitHub's test results without a login while the repository is public**, from `api.github.com/repos/oJerico/hearthbound/actions/runs`. Checked on 2026-12-13.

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
| 2026-12-13 | The simulation uses whole numbers only, so the browser build and the automated tests give identical results. | Claude, in review with ChatGPT |
| 2026-12-13 | Promises that have come due are settled as facts before the Reckoning's agenda is chosen. | ChatGPT's review, accepted |
| 2026-12-13 | The gate for Step 1 is tests A, C and E, the two-year run, the automated checks and the creative director's verdict. Tests B and D decide scope. | ChatGPT's review, accepted |

## Open between the assistants

- **Which .NET version.** Hollow Ground and the creative director's PC use .NET 8 (SDK 8.0.428 on the PC). Codex installed SDK 10.0.405, and Claude's cloud workspace gets 10.0.116 from Ubuntu. Part 0b settles one version that all three can build.
- **Whether Part 0b goes ahead as written.** The creative director has not yet given its go.

## Dead ends

- **The first pitch was seven games in one.** It combined a colony sim with grand strategy, a market economy, courts, utilities and simulated rival civilizations, and it never said what the player does. The rewrite kept one settlement and built everything around memory, generations and politics.
- **"No scarcity, no politics" was too strong.** People still disagree when everyone is warm and fed. The fix was to see that survival scarcity can be beaten for a while but positional scarcity (space, roles, membership, honor, power) is permanent.
- **Two parallel sources of drama would have doubled the design.** Scarcity and ambitions are one loop: good years write the promises and hard years collect on them.
- **"Blame the allocation in force" produced unfair grievances.** A resident who fell ill for an unrelated reason would have blamed the Keeper's heating choice. Winter now records the real causes, and a grievance needs a player decision among them.
- **Ranking the agenda by backing alone can silence a minority.** One slot is reserved for the most severe unresolved grievance.
- **Claude proposed fresh infrastructure before checking for an earlier project.** Hollow Ground already had a working set-up for the same engine, language and cloud limits. Check the creative director's other repositories before planning set-up work.
- **A year-by-year debate between the two assistants stopped paying off after three rounds.** Each round added more features than it settled. The rule is now two rounds, then the creative director decides, and questions about fun go to a test.

## Tools and sites

- **GitHub Pages needs a public repository on the free plan.** Private repositories can publish a site only on paid plans. A site published from a private repository is still open to anyone with the link. Checked on 2026-12-13 in the [GitHub documentation](https://docs.github.com/en/pages/getting-started-with-github-pages/creating-a-github-pages-site).
- **C# in Godot is fully supported on desktop.** Godot 4.2 introduced Android and iOS export for C# projects as experimental and had no web export for them, according to [Godot's January 2024 article](https://godotengine.org/article/platform-state-in-csharp-for-godot-4-2/). Check the current state before any phone build of the real game.
- **Claude's cloud workspace can push to this repository over git.** Its `gh` command-line tool has no valid login there, so Claude cannot open pull requests with it. Review happens on the branch.
- **Claude's cloud workspace installs .NET SDK 10.0.116 from Ubuntu's package store, and plain C# builds and runs there.** Checked on 2026-12-13.
- **Claude's cloud workspace cannot reach nuget.org.** Anything that needs a downloaded package fails there: xUnit, and the browser build's runtime pieces. Hollow Ground's `docs/LEARNED.md` and `docs/PLAN.md` list what is reachable and how its build chain works around the block. The creative director's PC reaches nuget.org.
- **Codex's cloud environment, as reported by ChatGPT on 2026-12-13:** Godot 4.7.2 .NET, .NET SDK 10.0.405, the WebAssembly workload, xUnit, Playwright with Chromium, and a working GitHub login. Two CPU cores, 8 GB of memory, no graphics card. Its installs are temporary, so the set-up must be scripted.
- **Neither cloud has a graphics card.** The 3D game is looked at on the creative director's gaming PC.
- **Claude's cloud workspace refuses to create files that give instructions to assistants.** On 2026-12-13 it blocked `AGENTS.md`, `CLAUDE.md` and a `docs/RULES.md`. A shared rules file needs the creative director's explicit approval. Until then the working rules are the Rules list in `docs/DESIGN.md` section 10.

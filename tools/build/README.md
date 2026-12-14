# tools/build: set-up and checks

Carried over from Hollow Ground (`oJerico/hollow-ground`, `tools/build/`) in Part 0b and cut down to what Step 0 needs. Godot, the Windows export and the runtime-pack scripts stay in Hollow Ground until Step 1 needs them.

## The commands

Run from the repository root.

| Command | What it does | When |
| --- | --- | --- |
| `bash tools/build/setup_cloud.sh` | Installs the .NET 10 SDK from Ubuntu's package store if no .NET 10 SDK is present, then checks it satisfies `global.json`. Never changes NuGet settings. | Once at the start of a workspace session |
| `bash tools/build/check.sh` | Builds the simulation and its tests with warnings as errors, then runs every test. Exits 0 only if all of that passes. | Before every handoff |
| `bash tools/build/check.sh Smoke` | The same, running only the tests whose name contains `Smoke` | While working on one area |

## The projects

| Folder | Project | What it is |
| --- | --- | --- |
| `sim/` | `Hearthbound.Sim.csproj` | The simulation: a plain .NET 10 library with no Godot code, no browser code and no downloaded packages |
| `sim-tests/` | `Hearthbound.SimTests.csproj` | Our own test runner and the tests. Every public static method in a class whose name ends in `Tests` is a test. |

There is no solution file, so building the browser page never becomes part of the simulation's check. The page's own project references `sim/Hearthbound.Sim.csproj` directly.

## For the browser page

`Hearthbound.Sim.Smoke.SumTo(100)` returns `5050`. It is the one C# method the Part 0b page calls to prove the simulation runs inside the page, and the tests check the same answer. It is removed when Part 1 gives the page real commands.

### Publish and verify Part 0b

The browser project uses the .NET 10 WebAssembly SDK and calls the simulation through a single C# export. No browser tools are needed for the simulation checks above.

- On the approved branch, the browser workflow checks the simulation, installs `wasm-tools`, and runs `bash tools/build/browser.sh` with SDK 10.0.405. Only the static files in `build/browser/wwwroot` go to GitHub Pages. The build number is the workflow run number. The source link points to the full checkout revision.
- Pages must use GitHub Actions and the `github-pages` environment must permit the branch being deployed. A separate job tests the live URL using Python Playwright and Chrome. It checks the exact build, the assembly download, the result on two screen sizes, an offline rerun and a blocked assembly.
- To reproduce locally with the same SDK and workload, run `bash tools/build/browser.sh`, then `python -m http.server 5174 --bind 127.0.0.1 --directory build/browser`. In a second shell with Python Playwright and Chrome or Chromium installed, run `python tools/build/check_browser.py http://127.0.0.1:5174/wwwroot/ "$(git rev-parse HEAD)" local`. Local builds display the checkout revision even with uncommitted edits. Only numbered builds are for review.

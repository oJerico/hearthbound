# tools/build: set-up and checks

Carried over from Hollow Ground (`oJerico/hollow-ground`, `tools/build/`) in Part 0b and cut down to what Step 0 needs. Godot, the Windows export and the runtime-pack scripts stay in Hollow Ground until Step 1 needs them.

## The commands

Run from the repository root.

| Command | What it does | When |
| --- | --- | --- |
| `bash tools/build/setup_cloud.sh` | Installs the .NET 10 SDK from Ubuntu's package store if no .NET 10 SDK is present, then checks it satisfies `global.json`. Never changes NuGet settings. | Once at the start of a workspace session |
| `bash tools/build/check.sh` | Builds the simulation and its tests with warnings as errors, then runs every test. Exits 0 only if all of that passes. | Before every handoff |
| `bash tools/build/check.sh Winter` | The same, running only the tests whose name contains `Winter` | While working on one area |
| `WRITE_GOLDEN=1 bash tools/build/check.sh Golden` | Writes the golden run again from the current rules and data | Only after a rule or a data file changed on purpose |
| `bash tools/build/browser.sh` | Builds the page into `build/browser/wwwroot` | Before looking at the page or running the page check |

## The projects

| Folder | Project | What it is |
| --- | --- | --- |
| `sim/` | `InheritTheWinter.Sim.csproj` | The simulation: a plain .NET 10 library with no Godot code, no browser code and no downloaded packages. Its data files in `sim/data/` are built into the library. |
| `sim-tests/` | `InheritTheWinter.SimTests.csproj` | Our own test runner and the tests. Every public static method in a class whose name ends in `Tests` is a test. It also compiles `browser/Bridge.cs`, so the page's bridge is tested without a browser. |
| `browser/` | `InheritTheWinter.Browser.csproj` | The Step 0 page. `Bridge.cs` turns each command and readout into JSON, `Program.cs` exports the bridge to the page, and `wwwroot/main.js` draws what the readouts say. |

There is no solution file, so building the browser page never becomes part of the simulation's check. The page's own project references `sim/InheritTheWinter.Sim.csproj` directly.

## The golden run

`sim-tests/golden/bad-winter.run` is one run record: the bad winter with seed 1, the Brandt household warm, the Reyes household cold, the Lindqvist household adequate and no apprentice. A test replays it and fails if any checksum differs. The page check taps the same commands in the page and compares the page's record with the file, so the browser build and the native build are held to the same checksums.

The file's data version changes whenever a data file changes, wording included, so the golden test fails after any edit under `sim/data/`. Write the file again with the command in the table and check that only the lines you expected changed.

## The browser page

The page uses the .NET 10 WebAssembly SDK and calls the simulation through the exports in `browser/Program.cs`. No browser tools are needed for the simulation checks above.

- The browser workflow checks the simulation, installs `wasm-tools`, and runs `bash tools/build/browser.sh` with SDK 10.0.405. Only the static files in `build/browser/wwwroot` go to GitHub Pages. The build number is the workflow run number. The source link points to the full checkout revision.
- Pages must use GitHub Actions and the `github-pages` environment must permit the branch being deployed. A separate job tests the live URL with `tools/build/check_browser.py`, using Python Playwright and Chrome. On two screen sizes it checks the exact build, the assembly download, the golden run tapped in the page against the golden file, that everyone asked says how they will comply before the doors are sealed, that every harm lists its causes and its avoidability, that every agenda item names its harm and offers the three answers, that every Why panel adds up, that the Chronicle holds the year and a name in it opens that resident's loyalty, that the replay check matches, that nothing scrolls sideways and no missing value is drawn as text, and that a blocked assembly stops a run from starting. It also plays the admission request, the leadership challenge kept on a tie and then lost, a match that clashes with a promise and counts for nothing, a mandate written after the vote that leaves the agenda's answers as they were and is named as next winter's problem, the successor's winter with one mandate promise kept and one broken, and the inherited grudge from the Sealing to the grant that makes it right. With the network off it checks a refused command, an apprentice who refuses the place, and a whole winter and Reckoning.
- To check a page locally, run `bash tools/build/browser.sh`, then `python -m http.server 5174 --bind 127.0.0.1 --directory build/browser`. In a second shell with Python Playwright 1.55.0 installed and `chromium` or `google-chrome` on the path, run `python tools/build/check_browser.py http://127.0.0.1:5174/wwwroot/ "$(git rev-parse HEAD)" local`. The local build works without the `wasm-tools` workload. Local builds display the checkout revision even with uncommitted edits. Only numbered builds are for review.

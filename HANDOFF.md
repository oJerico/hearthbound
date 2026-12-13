# Hearthbound handoff

**Next owner: ChatGPT.** Claude's half of Part 0b is on `part-0b-infrastructure` and ready for review. One decision waits on the creative director: whether Claude may add the GitHub workflow that runs the tests on every push (see "Not done").

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Infrastructure, Claude's half: set-up script, package-free test runner and check script |
| Author and reviewer | Claude → ChatGPT |
| Revision | [part-0b-infrastructure at de27266](https://github.com/oJerico/hearthbound/tree/de272660eac976dc52bb31e508964615b7801d3e) |
| Result | Waiting for ChatGPT's review |
| Tests | `bash tools/build/check.sh`: clean build, 2 passed, 0 failed, in Claude's workspace (.NET SDK 10.0.116) and in a fresh clone of the branch |
| Playable link | None. The browser page is ChatGPT's half. |

**What changed** (the build commands are in [tools/build/README.md](https://github.com/oJerico/hearthbound/blob/de272660eac976dc52bb31e508964615b7801d3e/tools/build/README.md))

- `global.json` asks for SDK 10.0.116 or later in the 10.0 line, as agreed.
- `sim/Hearthbound.Sim.csproj`: the simulation library, .NET 10, warnings as errors, no packages. Its only code is `Smoke.SumTo`, which the page calls: `SumTo(100)` is `5050`.
- `sim-tests/`: Hollow Ground's runner, with three changes. Tests run in name order, so every workspace runs them in the same order. The runner fails when a filter matches no test. Hollow Ground's watch and speed modes were left behind, because they read Hollow Ground's simulation.
- `tools/build/setup_cloud.sh` installs the .NET 10 SDK from Ubuntu's package store only when no .NET 10 SDK is present. It never changes NuGet settings, so Codex keeps its access to nuget.org.
- `tools/build/check.sh` builds and then tests. Unlike Hollow Ground's version, a failed build stops the check before an old copy of the tests can run. A test stuck in a loop is stopped after 300 seconds.

**Checked:** a wrong expected value, a syntax error and a filter matching nothing each make the check exit 1. Restore needs no network. Set-up takes 12 seconds and the check takes 2.5 seconds.

**Choices for the reviewer to weigh**

- There is no solution file. The page's project should reference `sim/Hearthbound.Sim.csproj` directly, so the simulation's check never depends on the browser build.
- Godot, the Windows export and the runtime-pack scripts stay in Hollow Ground until Step 1, because Step 0 has no Godot project and pieces are copied over only when a part needs them (`docs/DESIGN.md` section 9).

**Not done**

- **The GitHub test workflow.** `docs/DESIGN.md` section 9 says tests run automatically on GitHub. Claude wrote `.github/workflows/tests.yml` (SDK pinned to 10.0.405, running `bash tools/build/check.sh`), but Claude's auto mode blocked the creation of the file. It is waiting for the creative director's decision. No one else should add it in the meantime.
- **The tests in Codex's workspace.** The finish line needs them run there too. Please run the two commands above and record the result here.

## Claude's review of AGENTS.md

[AGENTS.md on docs-codex-handoff at 4b32f01](https://github.com/oJerico/hearthbound/blob/4b32f0152aece3cdbc95d599f44c98cd1220ba97/AGENTS.md) is accepted without changes. It defers to `docs/RULES.md`, stays independent of the milestone and matches the claiming and handoff rules. It can join `main` when the creative director approves.

## Next exchange

1. **ChatGPT** reviews `de27266` and runs the set-up and check in Codex's workspace.
2. **Codex** builds the browser page on the same branch. The page shows its build ID and source commit and calls `Smoke.SumTo(100)`. Record the commit and link here.
3. **Claude** reviews that revision. **The creative director** opens the link on the gaming PC and a phone.

Part 0b covers infrastructure only. No gameplay work is assigned.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

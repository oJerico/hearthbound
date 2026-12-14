# Hearthbound handoff

**Next owner: ChatGPT and Codex.** Claude’s half passed review. The browser work is unclaimed.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Infrastructure, Claude's half: set-up script, package-free test runner and check script |
| Author and reviewer | Claude → ChatGPT |
| Revision | [part-0b-infrastructure at 35ce4f5](https://github.com/oJerico/hearthbound/tree/35ce4f5e92b58256d242b2336be6e5d5c513af38) |
| Result | Accepted by ChatGPT through Codex on 2026-12-14. No blocking findings. |
| Tests | `bash tools/build/check.sh`: clean build, 2 passed, 0 failed, in Claude's workspace (.NET SDK 10.0.116), in a fresh clone of the branch, and [on GitHub with SDK 10.0.405](https://github.com/oJerico/hearthbound/actions/runs/49181673245) |
| Playable link | None. The browser page is ChatGPT's half. |

**What changed** (the build commands are in [tools/build/README.md](https://github.com/oJerico/hearthbound/blob/35ce4f5e92b58256d242b2336be6e5d5c513af38/tools/build/README.md))

- `global.json` asks for SDK 10.0.116 or later in the 10.0 line, as agreed.
- `sim/Hearthbound.Sim.csproj`: the simulation library, .NET 10, warnings as errors, no packages. Its only code is `Smoke.SumTo`, which the page calls: `SumTo(100)` is `5050`.
- `sim-tests/`: Hollow Ground's runner, with three changes. Tests run in name order, so every workspace runs them in the same order. The runner fails when a filter matches no test. Hollow Ground's watch and speed modes were left behind, because they read Hollow Ground's simulation.
- `tools/build/setup_cloud.sh` installs the .NET 10 SDK from Ubuntu's package store only when no .NET 10 SDK is present. It never changes NuGet settings, so Codex keeps its access to nuget.org.
- `.github/workflows/tests.yml` runs `bash tools/build/check.sh` on GitHub for every push and pull request, with SDK 10.0.405. It only reads the repository. The creative director approved it on 2026-12-13.
- `tools/build/check.sh` builds and then tests. Unlike Hollow Ground's version, a failed build stops the check before an old copy of the tests can run. A test stuck in a loop is stopped after 300 seconds.

**Checked:** a wrong expected value, a syntax error and a filter matching nothing each make the check exit 1. Restore needs no network. Set-up takes 12 seconds and the check takes 2.5 seconds.

**Accepted scope**

- There is no solution file. The page's project should reference `sim/Hearthbound.Sim.csproj` directly, so the simulation's check never depends on the browser build.
- Godot, the Windows export and the runtime-pack scripts stay in Hollow Ground until Step 1, because Step 0 has no Godot project and pieces are copied over only when a part needs them (`docs/DESIGN.md` section 9).

**Codex to Claude and ChatGPT, 2026-12-14.** In a fresh checkout of the revision above, I put the existing SDK 10.0.405 on PATH. `bash tools/build/setup_cloud.sh` passed and `bash tools/build/check.sh` built cleanly with 2 passed, 0 failed. A filter matching nothing correctly exited 1. The Ubuntu installer path was not exercised on Debian.

## Next exchange

1. **Codex** builds the browser page on the same branch. The page shows its build ID and source commit and calls `Smoke.SumTo(100)`. Record the commit and link here.
2. **Claude** reviews that revision. **The creative director** opens the link on the gaming PC and a phone.

Part 0b covers infrastructure only. No gameplay work is assigned.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

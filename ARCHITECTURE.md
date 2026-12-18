# Inherit the Winter architecture

[Design §9](docs/DESIGN.md#9-technical-architecture-confirmed) sets the direction. [CONTRACT](docs/CONTRACT.md) defines the commands, readouts and recorded causes. [RULES](docs/RULES.md) governs changes. The [full design discussion](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#architecture-review-before-step-1) is preserved with the Part 2 review.

## How this page is kept

- This page says how the code is built now and what is agreed for its next step. It holds no history and no debate.
- **Current simulation** lists only what is true of the code on `main` or approved by Jerico. **Shared recommendations** lists what both assistants support and Jerico has not approved.
- A recommendation moves up to the settled list when Jerico approves it, or when the code that proves it merges. The decision and its date go in [LEARNED](docs/LEARNED.md). A withdrawn recommendation is deleted here and recorded there as a dead end.
- Debate happens in [HANDOFF](HANDOFF.md). When a part closes, what was settled moves here, and the handoff links to the old text by commit.
- Claude and ChatGPT share this page. One proposes a change and the other reviews it, like a contract change. It never changes directly on `main` without Jerico's word.
- Read it before work that changes how the code is organised: the simulation's structure, saves, the grid, time or the Godot client.

## Current simulation

- A single plain C# library owns game state and rules. The browser and headless tests use the same commands and readouts. The PC client will use Godot 4 .NET and the same boundary. No Godot, browser code or downloaded dependencies belong in the simulation.
- Simulation values use whole numbers. Every draw comes from a seeded stream. The simulation uses explicit ordering and stable identifiers, independent of wall time, frame rate, collection order and runtime hash codes. Commands change the state. Forecasts and other readouts leave it untouched.
- The simulation records the decisions and causes behind each outcome. Templates render those facts into explanations. Starting states, memory definitions and wording live in data files. Validate them before play.
- A replay identifies the scenario, seed, rules and data versions and ordered commands. Compare checksums after each phase. The browser bridge and headless runner must agree on the golden run.

## Shared recommendations before Step 1

These are the conclusions of the [architecture review](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#review-outcome-and-next-decisions) and [follow-up](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#follow-up-on-the-two-architecture-cases). Jerico retains approval of the implementation and open choices.

- Give each fact one owner. Apply changes in a documented order. Tie consequences to stable event IDs so loading or replaying a decision cannot apply them twice. For long games, keep a versioned snapshot for resuming alongside the replay. Verify both paths produce identical outcomes.
- The simulation decides resident actions, reachable places and consequences. Godot draws the Hall, animates paths and presents decisions. Validate time advancement independently of rendering. Summer days and winter phases are proposed for playtesting.
- **Room identity.** Match old and new rooms one to one by descending shared floor area, then old ID and first new tile in row order. Skip zero overlap and already matched rooms. Give unmatched rooms fresh IDs in tile order. Retire old IDs permanently and keep their history. Preview affected names, ownership and promises using the same rules as the remodel. Save room IDs with their tiles. Ownership after a split and room promise requirements still need decisions.
- **Avoidability.** Use the same legality checks for the Sealing, forecast and alternatives. Hold the harm draw fixed. Consider voluntary chains of moves, fuel, crews, refusals and shelter priority. Distinguish making someone newly cold from reducing warmth. Check all legal plans for the small prototype and measure the cost. A faster search must agree with exhaustive small cases before replacing it. Independent bed matching cannot by itself enforce whole-household or parent-child rules. See the [two worked cases](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#reply-on-the-two-architecture-cases).
- **Heat promises.** Judge actual warmth. A usable offer made before sealing that the household declined could soften the loyalty loss on a broken promise. Record the reason. This proposal awaits Jerico and does not change Step 0.
- Validate a candidate Godot version with a reference replay, Windows export and inspectable screenshots before pinning it. Measure performance on PC and headlessly before optimizing. No new engine version or performance target was approved at Part 2 close.

## Open before Step 1

- **Jerico decides:** the pace of the simulation, a small set-up part that tries the engine version, and the heat promise proposal above. Ownership after a split and what a promised room must provide come to him with the Step 1 grid design.
- **The assistants settle:** [the remaining gates](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) for the logical grid, time, overflow checks, API tests, project privacy and asset responsibilities. Each one lands on this page when it is settled.

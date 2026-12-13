# The contract

Every client uses the simulation only through what this page lists: commands that change it, readouts that show it, and records that explain it. The clients are the Step 0 browser prototype, the automated runs and, from Step 1, the Godot game.

**Status:** agreed by Claude and ChatGPT on 2026-12-13. It covers Step 0. Entries marked for Parts 3 to 6 are provisional and are confirmed at the start of their part.

## Ground rules

1. A command is either accepted or rejected with a reason. A rejected command changes nothing: not the state, the random streams, the ID counters, the command log, the phase, the drafts or the checksums. An automated test compares everything before and after.
2. A readout never changes the simulation and never draws a random number. It can be called any number of times, in any order.
3. Every list comes back in a fixed order, by ID unless stated.
4. Every quantity is a whole number. Loyalty, the three dials and memory strength all run from 0 to 100.
5. IDs are stable for the whole run: residents `r1`, households `h1`, events `e1`, memories `m1`, promises `p1`, agenda items `a1`.
6. A year moves through four phases in one order: Sealing, Winter, Reckoning, Turn of year. Each command is valid in one phase.
7. The simulation returns facts and a finished line of text built from templates. Clients show that line and never write their own.

## Commands

| Command | Phase | What it does | Rejected when | Part |
| --- | --- | --- | --- | --- |
| `StartRun(scenario, seed)` | Before a run | Loads a starting state and opens the scenario's own starting year at the Sealing | The scenario is unknown | 1 |
| `SetHeat(household, level)` | Sealing | Drafts a household's winter heat: cold, adequate or warm. The check releases that household's current draft first, so a warm household can be changed. Setting the level it already has is accepted and changes nothing. | The heat budget would be exceeded, or no warm place is left | 1 |
| `AssignApprentice(resident or none)` | Sealing | Drafts who trains under the Hearth engineer | The resident cannot hold the place | 1 |
| `Appoint(post, resident)` | Sealing | Drafts who holds a post | The resident cannot hold the post | 3 |
| `SealDoors()` | Sealing | Fixes the allocations, stores a copy of the forecast and moves to Winter | A household has no heat level | 1 |
| `ResolveWinter()` | Winter | Runs the winter in one step, records every harm with its causes, settles the due promises that winter or the Sealing can fulfil, builds the agenda and moves to the Reckoning | Never | 1 |
| `AnswerItem(item, answer)` | Reckoning | Grants, promises or refuses an agenda item. A promise goes into the ledger. | The item is already answered, or the grant is impossible | 2 |
| `TableProposal(kind, target)` | Reckoning | Puts the Keeper's own proposal on the agenda | No slot is free | 3 |
| `MakePromise(to, kind, target)` | Reckoning | Makes a promise outside an agenda answer, such as matching a challenger's offer | The promise is not the Keeper's to make: a person's consent, or the result of a vote | 3 |
| `CallVote(request)` | Reckoning | Puts an admission request to the residents and records every vote with its reasons | The request is not open | 3 |
| `CloseReckoning()` | Reckoning | Settles the due promises that only a Reckoning action can fulfil, then applies loyalty changes, holds any leadership challenge, applies a succession and moves to Turn of year | An agenda item is unanswered | 2, challenge and succession in 4 |
| `AdvanceYear()` | Turn of year | Opens the next year at the Sealing with everything carried over | The scenario ends after this year | 5 |

## Readouts

| Readout | What the screen gets | Part |
| --- | --- | --- |
| `Run` | Scenario, rules version, data version, seed, year, phase, current Keeper, the checksum after each finished phase, and whether the scenario is complete | 1 |
| `Settlement` | Heat budget, the cost of each heat level, the number of warm places, and the drafted or fixed allocation | 1 |
| `Households` | Members, drafted heat level and last winter's level | 1 |
| `Residents` | Name, age, household, post, traits, values and loyalty to the Keeper. Ambition from Part 3. | 1 |
| `Forecast` | For the current draft: each household's expected outcome and warnings, and whether a shortage is unavoidable. From Part 2, each resident's compliance with its reason and demand. After `SealDoors`, the stored copy. | 1 |
| `WinterReport` | Every harm with its cause record | 1 |
| `Ledger` | Every promise record, a summary of which promises came due and whether each was kept or broken, and the promises still pending in this meeting. None of these takes an agenda slot. | 2 |
| `Agenda` | Up to three items, each with speaker, backers, demand, the facts behind it, its finished line and why it has its slot. Also the eligible demands that got no slot, and thanks and milestones. | 2, proposals and thanks in 3 |
| `Why(resident)` | The loyalty total and every contribution with its amount and source. The contributions always add up to the total. When the sum falls outside 0 to 100, a line named `limit` carries the difference. | 2 |
| `Memories(resident)` | Each memory: year, event, who it is about, strength, whether it is secondhand and whether it was made right | 2 |
| `Dials(resident)` | Affection, Trust and Respect toward each other resident | 2 |
| `VoteResult` | Each voter's choice with reasons and amounts, and the outcome | 3 for admission, 4 for leadership |
| `Succession` | Old Keeper, new Keeper, the mandate, and which promises moved with the office | 4 |
| `Chronicle` | Entries by year with the people involved | 2 |
| `RunRecord` | The replay record described below | 1 |

## Recorded causes

Every outcome the player can be blamed or thanked for carries a record of why it happened.

### Harm

A harm record holds the event ID, the resident, the kind of harm and its length in days, and four things that explain it.

- **Causes.** Each has a kind and the risk points it added in the simulation's own calculation. The kinds in Step 0 are `insufficient-heat`, `frailty` and `hearth-fault`. The record also holds the draw that decided the outcome. No share or percentage is shown that the simulation did not compute.
- **Decision links.** The player decisions that contributed: the household's heat level, or the empty apprentice place. A harm can have none.
- **Avoidability.** One of four values. `avoidable`: another allowed allocation would have prevented it without leaving any household cold. `shifted`: it could only have been prevented by moving the cold to another household. `forced`: a decision contributed, but no allowed choice would have prevented it. `unavoidable`: no decision contributed.
- **Warning.** The warning the stored forecast showed for it, if any.

Avoidability is worked out by replaying the winter under other allowed allocations with the same draws. Each resident's draw depends only on the seed, the year and the resident, so the replays match and the live simulation does not advance.

A grievance can only come from a harm with at least one decision link. A `shifted` harm gives a grievance about who bore it, not about the cold itself. A `forced` harm gives none about the choice. An empty apprentice place counts as a decision link only if the stored forecast warned about it.

### Loyalty change

Each change records the resident, the amount, the source and the event behind it. The sources are a memory, a promise kept or broken, a comparison with another household's allocation, a gap from expectation, and a demand granted or refused. One event changes one resident's loyalty once, however many demands cite it.

### Promise

A promise record holds the ID, the maker, whether it binds the person or the office, the beneficiaries, the kind, the fulfillment test, the year made, the year due, the witnesses, the state (open, kept or broken), the year settled and the facts it was settled on.

Step 0 has three fulfillment tests, and the simulation can check each one by itself.

- A household has at least a given heat level in a given winter.
- A resident holds the apprentice place by a given Sealing.
- An admission request is put to a vote by a given Reckoning.

A renewed promise is a new record. The broken one stays broken.

Promises are settled at two points. The first two tests are settled in `ResolveWinter`. The third needs a Reckoning action, so it is settled in `CloseReckoning`, before any leadership vote. The player always has the chance to keep a promise before it is judged.

### Agenda slot

Each item records why it has its slot: `most-severe-unresolved` for the reserved slot, or `backing` with its rank. The agenda also lists every eligible demand that got no slot, with the reason.

### Vote

Each voter's record holds the choice and its reasons with amounts: loyalty from memories, current conditions against expectation, and how far each side's promises serve the voter's ambition and values at that side's credibility. A tied leadership vote leaves the Keeper in office, and a tied admission vote fails. The scenario data says which residents can vote. The Keeper and a challenger each vote for themselves in a leadership vote, and the Keeper votes like any other resident on an admission.

### Compliance

For each resident the forecast records gladly, grudgingly or refuses, the reason, and the demand that would change it.

## Replay record

A run can be replayed exactly from five things: the starting state ID, the rules version, the data version, the seed and the ordered list of accepted commands. Rejected commands are not recorded.

- After each phase the simulation computes a checksum over everything that can affect a later outcome: year and phase, current Keeper, residents, households, posts and the apprentice place, dials, memories, loyalty, drafted and fixed allocations, promises, agenda items and their answers, mandates, the position of each random stream, and the ID counters. Text made only for display is left out.
- The state is written out as text in one fixed form, in ID order, with numbers in plain digits, and hashed with one named algorithm. Part 1 fixes that algorithm and records it in `docs/LEARNED.md`. The language's built-in hash codes are never used.
- A record is refused if its rules version or data version differs from the simulation's.
- Step 0 has one random stream, `winter`, used for harm. The forecast, the agenda and votes are fully determined by the state. Scripted Keepers draw from their own stream outside the simulation. A `weather` stream arrives at Step 1.

## What Part 1 uses

Part 1 builds five commands and seven readouts.

- Commands: `StartRun`, `SetHeat`, `AssignApprentice`, `SealDoors`, `ResolveWinter`
- Readouts: `Run`, `Settlement`, `Households`, `Residents`, `Forecast` with warnings only, `WinterReport`, `RunRecord`

## Settled in review

| Question | Answer |
| --- | --- |
| Is heat costed per household or per resident? | Per household for Step 0. Revisit when household sizes differ widely in the full game. |
| Is the forecast free of dice? | Yes. It never advances a random stream. |
| Are `SealDoors` and `ResolveWinter` one command or two? | Two, each with its own checksum. |
| Do dials exist between every pair of residents? | Yes: 56 pairs for eight residents. |
| Does the Keeper's own proposal take an agenda slot? | Yes. It competes for a free slot. |
| Which .NET version? | .NET 10. See `docs/LEARNED.md`. |

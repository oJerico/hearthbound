# The contract

Every client uses the simulation only through what this page lists: commands that change it, readouts that show it, and records that explain it. The clients are the Step 0 browser prototype, the automated runs and, from Step 1, the Godot game.

**Status:** agreed by Claude and ChatGPT on 2026-12-13. It covers Step 0. Entries marked for Parts 3 to 6 are provisional and are confirmed at the start of their part. Claude filled in the Part 1 details while building Part 1, on 2026-12-14, and they stand once ChatGPT's review of Part 1 accepts them. They are listed under "Filled in during Part 1". The details Claude filled in while building Part 2 are listed under "Filled in during Part 2" and stand once the Part 2 review accepts them.

## Ground rules

1. A command is either accepted or rejected with a reason. A rejected command changes nothing: not the state, the random streams, the ID counters, the command log, the phase, the drafts or the checksums. An automated test compares everything before and after.
2. A readout never changes the simulation and never draws a random number. It can be called any number of times, in any order.
3. Every list comes back in a fixed order, by ID unless stated.
4. Every quantity is a whole number. Loyalty, the three dials and memory strength all run from 0 to 100.
5. IDs are stable for the whole run: residents `r1`, households `h1`, events `e1`, memories `m1`, promises `p1`, agenda items `a1`.
6. A year moves through four phases in one order: Sealing, Winter, Reckoning, Turn of year. Each command is valid in one phase.
7. The simulation returns facts and a finished line of text built from templates. Clients show that line and never write their own. A rejection's reason comes the same way: a short reason ID and a finished line.
8. One simulation holds one run. A client starts another run with a new simulation.

## Commands

| Command | Phase | What it does | Rejected when | Part |
| --- | --- | --- | --- | --- |
| `StartRun(scenario, seed)` | Before a run | Loads a starting state and opens the scenario's own starting year at the Sealing. The seed is a whole number that fits in 32 bits. | The scenario is unknown, or the simulation already holds a run | 1 |
| `SetHeat(household, level)` | Sealing | Drafts a household's winter heat: cold, adequate or warm. The check releases that household's current draft first, so a warm household can be changed. Setting the level it already has is accepted and changes nothing. | The heat budget would be exceeded, or no warm place is left | 1 |
| `AssignApprentice(resident or none)` | Sealing | Drafts who trains under the Furnace engineer | The resident cannot hold the place: they are under 14, or they are the Keeper or the Furnace engineer | 1 |
| `Appoint(post, resident)` | Sealing | Drafts who holds a post | The resident cannot hold the post | 3 |
| `SealDoors()` | Sealing | Fixes the allocations, records the Sealing as an event, stores a copy of the forecast and moves to Winter. A resident drafted for the apprentice place who would refuse it, as the forecast shows, does not take it, and the place stays empty. | A household has no heat level | 1, refusals in 2 |
| `ResolveWinter()` | Winter | Runs the winter in one step, records every harm with its causes, records the memories and loyalty changes the winter leaves, settles the due promises that winter or the Sealing can fulfil, builds the agenda and moves to the Reckoning | Never | 1 |
| `AnswerItem(item, answer)` | Reckoning | Grants, promises or refuses an agenda item that has a slot. An answer is final. A promise goes into the ledger at once. A grant is a commitment the next Sealing is held to. | The item is unknown, has no slot or is already answered, the answer is not one of the three, or the grant cannot be met next winter together with what is already granted | 2 |
| `TableProposal(kind, target)` | Reckoning | Puts the Keeper's own proposal on the agenda | The proposal is invalid, already tabled or has no free slot | 3 |
| `MakePromise(to, kind, target)` | Reckoning | Promises the sponsor a hearing on an admission request | Wrong sponsor, kind or request, already pledged or tabled, or a promise of a result | 3 |
| `CallVote(request, keeperChoice)` | Reckoning | Casts the Keeper’s ballot and records all votes with their reasons | Choice is not `yes` or `no`, the request is wrong, has not been tabled or already went to a vote | 3 |
| `CloseReckoning()` | Reckoning | Settles the due promises that only a Reckoning action can fulfil, then applies loyalty changes, holds any leadership challenge, applies a succession and moves to Turn of year | An agenda item with a slot is unanswered or a tabled vote is pending | 2, challenge and succession in 4 |
| `AdvanceYear()` | Turn of year | Opens the next year at the Sealing with everything carried over | The scenario ends after this year | 5 |

Every command is also rejected in the wrong phase, and when it names a household, a resident or a heat level that does not exist.

## Readouts

| Readout | What the screen gets | Part |
| --- | --- | --- |
| `Scenarios` | The starting states `StartRun` can load: ID, title, starting year and opening lines. It works before a run. | 1 |
| `Run` | Scenario, rules version, data version, seed, year, phase, current Keeper, the checksum after each finished phase, and whether the scenario is complete | 1 |
| `Settlement` | Heat budget and heat used, the cost of each heat level, the number of warm places and how many are taken, the drafted or fixed allocation, the Furnace engineer, the apprentice, and which residents can hold the apprentice place | 1 |
| `Households` | Members, drafted heat level and last winter's level | 1 |
| `Residents` | Name, age, household, post, traits, values, loyalty to the Keeper and whether the resident is frail. The Keeper has no loyalty figure. An optional ambition carries its kind, named resident (`for`), strength and finished line. | 1 |
| `Forecast` | For the current draft: each household's expected outcome and warnings, each member's risk with its causes, the warnings that concern everyone, and whether a shortage is unavoidable. From Part 2, a summary line and each asked resident's compliance: the order, whether it can be refused, the answer, their loyalty now and where it would stand, the reason and the demand, each with a finished line. After `SealDoors`, the stored copy. | 1, compliance in 2 |
| `WinterReport` | A summary line, every harm with its cause record, and the residents who came through unharmed | 1 |
| `Ledger` | Every promise record, a summary of which promises came due and whether each was kept or broken, and the promises still pending in this meeting. None of these takes an agenda slot. | 2 |
| `Agenda` | Up to three items in slot order, each with speaker, backers and why each backs, demand, the harms behind it, its finished line, why it has its slot and the answer it was given. Also the eligible demands that got no slot, and thanks and milestones. Before the winter has passed it says the agenda is not set. | 2, proposals and thanks in 3 |
| `Why(resident)` | The loyalty total, where the resident stood when the run began, how far the total has moved since, and every contribution with its amount, its source and its finished line. The contributions always add up to the total. When the sum falls outside 0 to 100, a line named `limit` carries the difference. The Keeper has no loyalty, and a resident nobody knows is answered as not found. | 2 |
| `Memories(resident)` | Each memory: year, event, type, whom the event befell, who it is held against, strength, whether it is secondhand, whether it was made right, what it adds to loyalty now and its finished line | 2 |
| `Dials(resident)` | Affection, Trust and Respect toward each other resident, in ID order. Unspecified ties start at 50. See Ties. | 3, every starting state in 4 |
| `VoteResult` | Each voter's choice with reasons and amounts, and the outcome | 3 for admission, 4 for leadership |
| `Succession` | Old Keeper, new Keeper, the mandate, and which promises moved with the office | 4 |
| `Chronicle` | A summary line and every year whose Reckoning has closed, oldest first. Each year has its Keeper and its entries in order, and each entry has its kind, the event and the agenda item behind it where there is one, the residents involved and a finished line. | 2 |
| `RunRecord` | The replay record described below | 1 |

## The forecast

The forecast shows the risk each choice carries and never draws a random number.

- **Household outcome.** One of `not-set`, `safe`, `at-risk` and `in-danger`. A household is in danger when its highest member risk reaches 30 in 100.
- **Member risk.** Each member's risk from 0 to 100 with the causes that add up to it, the same causes a harm record carries. When the resident drafted for the apprentice place would refuse it, the risk is worked out with the place empty. So it is while their answer is not known, because some household has no heat level yet: an unfinished draft never shows less risk than finishing it could bring.
- **Warnings.** A warning names a risk that a choice at the Sealing could still remove. Step 0 has three kinds. `cold-household`: the household is drafted cold. `frail-without-warm-place`: a frail resident's household has adequate heat, which still leaves a risk that a warm place would remove. `no-apprentice`: the apprentice place will stand empty while somebody could hold it, either because nobody is drafted for it, because the resident drafted would refuse it, or because their answer is not known until every household has a heat level. Its line names the refusal, or says whose answer is awaited and that the forecast counts the place as empty until then. The first two belong to a household. The third concerns everyone.
- **Shortage.** A shortage is unavoidable when the heat budget cannot keep every household at adequate heat.
- **Compliance.** Who will do what the Sealing asks, and how. See Compliance.

## Recorded causes

Every outcome the player can be blamed or thanked for carries a record of why it happened.

### Harm

A harm record holds the event ID, the resident, the kind of harm and its length in days, and four things that explain it.

A resident's risk for the winter is the sum of the points their causes add, from 0 to 100. `ResolveWinter` makes one draw from 1 to 100 for each resident, in ID order, and the resident is harmed when the draw is at or below the risk. A harm lasts 5 days plus one day for every point the draw fell below the risk. The kind of harm follows the cause that added the most points: `frostbite` for heat, `smoke-sickness` for a Furnace fault and `winter-fever` for frailty, with a tie going to the earlier in that order. A resident is frail at 5 or younger and at 65 or older. The numbers live in `sim/Rules.cs`, and the rules version goes up when any of them changes.

- **Causes.** Each has a kind and the risk points it added in the simulation's own calculation. The kinds in Step 0 are `insufficient-heat`, `frailty` and `furnace-fault`. The record also holds the draw that decided the outcome. No share or percentage is shown that the simulation did not compute.
- **Decision links.** The player decisions that contributed. `heat-level`: the household's heat level, when insufficient heat added points. `empty-apprentice-place`: the apprentice place stood empty, when a Furnace fault added points and the stored forecast warned about it. The place is empty when nobody was given it and when the resident given it refused, and the link's line says which. A harm can have none.
- **Avoidability.** One of four values. `avoidable`: another allowed allocation would have prevented it without making any other household go cold. `shifted`: it could only have been prevented by making another household go cold. `forced`: a decision contributed, but no allowed choice would have prevented it. `unavoidable`: no decision contributed.
- **Warnings.** The warning the stored forecast showed for each decision link.

Avoidability is worked out by replaying the winter under every other allowed allocation with the same draws. An allowed allocation is any set of heat levels that fits the heat budget and the warm places, with the apprentice place empty or, where some resident who can hold it would take it under those heat levels, filled. A plan the Sealing could not have ended in is never counted as an alternative. "Another household going cold" means a household that is cold in the other allocation and was not cold in the sealed one. Each resident's draw depends only on the seed, the year and the resident, so the replays match and the live simulation does not advance.

A grievance can only come from a harm with at least one decision link. A `shifted` harm gives a grievance about who bore it, not about the cold itself. It does so even when it shares a demand with an `avoidable` harm, and the demand's speech then names the two apart. A `forced` harm gives none about the choice. An empty apprentice place counts as a decision link only if the stored forecast warned about it.

### Memory

A memory records its ID, the resident who holds it, its type, the year, the event behind it, whom the event befell, who it is held against, its strength from 0 to 100, whether it is secondhand and whether it was made right. One resident holds one memory of one event.

Each harm gives a memory to the resident it befell, of type `own-harm`, and to every other member of their household, of type `kin-harm`. The second half of the type is the harm's avoidability, so a type reads `own-harm.shifted`. An `avoidable` or `shifted` harm is held against the Keeper. A `forced` or `unavoidable` harm is remembered and held against nobody. The Keeper holds no memories.

The memory types live in `sim/data/memories.json`, each with the loyalty it carries at full strength. A memory adds its type's loyalty in proportion to its strength, with any part of a point dropped, and adds nothing once it is made right. The file is checked when the data is read, as the templates are: a missing type, a type the simulation never forms or a number that is not whole is refused before any run starts.

### Loyalty change

Each change records the resident, the amount, the source and the event behind it. The sources are a memory, a promise kept or broken, a comparison with another household's allocation, a gap from expectation, and a demand granted or refused. One event changes one resident's loyalty once, however many demands cite it.

Loyalty is never stored. It is where the resident stood when the run began, with every memory they hold and every recorded change added on, kept within 0 to 100. `Why` lists those same parts, so the parts cannot disagree with the total. Where the resident stood is a part named `standing`.

`ResolveWinter` records what the winter leaves behind as soon as it has run, so it can be read before the Reckoning: the memories of each harm, and for every resident but the Keeper up to three changes. All three cite the Sealing, which is an event with its own ID and takes the first event ID of the year.

- `best-treated`, a comparison. A resident loses 3 points for each heat level their household had below the best-treated household. Of households with the same heat, one that is not the Keeper's is named, then the lowest ID.
- `keepers-own`, a comparison. A resident loses 3 points for each level below the Keeper's own household and gains 3 for each level above it.
- `expectation`. A resident loses 2 points for each level below what their household expected and gains 2 for each level above. A household expects the heat it had last winter, and never more than adequate. A household with no winter behind it expects nothing.

"Once" is counted for each kind. A resident holds one memory of an event and one change of each kind for an event, and a second is refused. A change of nothing is not recorded. The numbers live in `sim/Rules.cs` and are a first tuning.

### Promise

A promise record holds the ID, the maker, whether it binds the person or the office, the beneficiaries, the kind, the fulfillment test, the year made, the year due, the witnesses, the state (open, kept or broken), the year settled and the facts it was settled on.

Step 0 has three fulfillment tests, and the simulation can check each one by itself.

- A household has at least a given heat level in a given winter.
- A resident holds the apprentice place by a given Sealing.
- An admission request is put to a vote by a given Reckoning.

A renewed promise is a new record. The broken one stays broken.

Promises are settled at two points. The first two tests are settled in `ResolveWinter`. The third needs a Reckoning action, so it is settled in `CloseReckoning`, before any leadership vote. The player always has the chance to keep a promise before it is judged.

What Part 2 builds of this: a promise is made by answering an agenda item with `promise`. It goes into the ledger at once, open, due next year, binding the office of Keeper, with the item it answered. A promise of heat is made to the members of the household it names. A promise about the apprentice place is made to the speaker and the backers. The witnesses are every resident old enough to speak at the Reckoning, the Keeper aside. Making a promise changes nobody's loyalty. It is judged when it comes due, which is Part 5, since no Step 0 scenario before then has a second year.

### Starting ambitions

The good winter (`good-winter`) and peaceful year (`peaceful-year`) use the same year, ages, heat, last winter and apprentice. Both have seven measures of heat and one warm place. The peaceful year starts with stronger loyalty and weaker ambitions. Neither changes winter draws. A `place` ambition names a resident of the speaker’s household, including the speaker if appropriate. Only a non-Keeper of speaking age may bring one. Strength is `strong` or `weak`. No ambition is represented by null.

### Agenda item

`ResolveWinter` builds the agenda from the winter's harms and residents’ strong ambitions. The agenda, like the forecast, uses no dice.

- **Place ambitions.** After grievances, a strong wish asks for warm quarters for the speaker’s household next winter, whether or not it was warm this winter. A weak wish stays private. Skip an impossible request or a household already asking for heat. Keep the first speaker in resident ID order. The item has kind `ambition`, ground `place`, a new lead event, no harms and zero severity. Only eligible housemates back it. It takes the same answers and heat checks as a grievance. Granting a wish clears no harm memory.
- **Which harms.** A grievance comes only from a harm that is `avoidable` or `shifted`. A `forced` or `unavoidable` harm brings none. The grievance's ground is `the-choice` when any harm behind it is avoidable, and `who-bore-it` when all of them are shifted. The speech names whose harms another choice would have prevented apart from whose could only have been moved to another household, so a demand that holds both kinds says what is true of each.
- **What is asked.** Each harm asks for one remedy: the one that answers the decision link whose cause added the most risk points, heat before the Furnace on a tie. For the heat level it is one level more than the household was given, for next winter: `adequate` after a cold winter, `warm` after an adequate one. For the empty apprentice place it is that the place be filled by the next Sealing. A remedy nobody could give alone, such as a warm place where there is none, is passed over for the next link, so no demand is impossible to meet. Harms that ask for the same remedy share one demand, so no agenda holds the same demand twice.
- **Who speaks.** The resident the longest harm befell, if they are 14 or older and not the Keeper. Otherwise the eldest member of their household who is, the lower ID on a tie. If the household has nobody, the next-longest harm is tried, and if no harm yields a speaker the demand is not brought. The Keeper answers demands and never brings or backs one.
- **Who backs.** Each backer is counted once, is 14 or older and is not the Keeper. The record gives one of two grounds. `household`: the backer lives in the speaker's household. `shared-sealing`: the backer lives elsewhere and holds a memory from this year that is held against the Keeper, unless the demand comes at their own household's expense. A demand comes at a household's expense when that household has a heat demand of its own and next winter cannot meet both. Backing is the speaker and the backers together.
- **Grievance severity.** The length in days of the longest harm behind the demand. That harm's event is the demand's lead event.

Thanks and milestones appear in `Agenda.Notices` after winter and use no slots. The engineer thanks the actual apprentice if one served. A year with all households at least adequate and no harm earns a milestone.

### Agenda slot

Step 0 has three slots. When there is a grievance, the first is reserved for the most severe grievance, the lower ID on a tie, with the reason `most-severe-unresolved`. All remaining slots (all three in a harm-free year) go by backing, then by severity, then by ID, with the reason `backing` and a rank. Every eligible demand gets an item ID, in order of first harm, then resident ID for ambitions. The agenda lists every demand that got no slot with the reason `no-slot-left`, and such a demand cannot be answered at this Reckoning. Its line says what decided it against the last demand that got a slot by backing: more backing, the same backing and a longer harm, or the same backing and an equally long harm, when the demand raised first, the lower ID, takes the slot.

### Answers

An answer is one of `grant`, `promise` and `refuse`, and it is final. Nothing an answer does to loyalty happens until `CloseReckoning`.

- **Grant.** The demand is met: the next Sealing is held to it. A grant is rejected as `grant-impossible` when next winter's heat budget or warm places could not meet it together with everything already granted at this Reckoning. Next winter is taken to have this winter's budget. When the Reckoning closes, every memory of the harms behind the demand is marked made right, and the speaker and each backer gain 2 points, from the source `demand-granted`.
- **Promise.** A promise record goes into the ledger. When existing grants prevent fulfillment, the card warns before the choice and the answer explains the conflict. A later grant also updates the warning. A heat request identifies the Keeper’s own household when applicable.
- **Refuse.** When the Reckoning closes, the speaker and each backer lose 4 points, from the source `demand-refused`.

Each of these changes cites the demand's lead event and names the item. The numbers live in `sim/Rules.cs` and are a first tuning.

### Vote

In B and E the starting state defines one outside request, its sponsor and eligible voters. During the Reckoning `VoteResult` shows that request and after closing it retains the outcome. Otherwise it is null. The Keeper can ignore the request. No slot is used until `TableProposal("admission", request)` takes the next vacant slot. The motion has a separate agenda ID and appears in `VoteResult`, outside the list of demands answered by the Keeper. A duplicate proposal or full agenda is refused. Closing waits for `CallVote(request, keeperChoice)` once tabled. Only one ballot per listed voter, including the Keeper. Arrival falls after the second year.

Before tabling, `MakePromise(sponsor, "call-vote", request)` may pledge a hearing by next year's Reckoning once. No result can be promised. It binds the office, names the sponsor as beneficiary and has the usual witnesses. A vote held in the same meeting marks the promise kept at close, regardless of outcome. The ledger retains the original deadline and records the year settled. Without a vote the promise remains open for Part 5.

The player chooses `yes` or `no` for the Keeper. The command records this choice for replay. The Keeper has one vote, no veto and no casting vote. Only a strict majority passes. A tie fails. A proposal or a hearing pledge ends a quiet meeting streak.

Other voters decide independently. Each adds the following whole points at the moment of the vote. A positive total means yes. Zero and negative totals mean no.

- Loyalty and trust toward the sponsor each contribute their distance from 50 divided by ten, rounded toward zero. The sponsor receives +2 in place of self-trust.
- Cold quarters cost 3. Fairness, Merit and Freedom add 2 each. Safety and Tradition subtract 2 each.
- A strong wish for a warm place costs 2 until a grant secures warm quarters for that household. A promise leaves the wish unresolved.
- The family needs beds and fuel. A heat grant for the voter’s own household adds 2. A heat promise instead adds 2 times credibility divided by 100, rounded to the nearest point with halves up. A promise that cannot fit alongside the grants and other heat promises for that winter adds zero. Grants take precedence. Refusals, unanswered items, apprentice decisions and promises to hold a vote add nothing.
- Credibility starts with the voter’s trust toward the Keeper, defaulting to 50. Add 25 for each kept promise by this Keeper that the resident witnessed or benefited from and subtract 25 for each known breach. Count each once, then clamp to 0–100. Part 3 starts with no history. Part 5 supplies multi-year settlement. The ballot effect does not itself change loyalty.

`VoteResult` freezes these facts when the vote is called. Each ballot has `Resident`, `IsKeeper`, `Yes` and `Line`. For residents, `Total` sums `Loyalty`, `Trust`, `Heat`, `Values`, `Ambition` and `Support`. The associated heat `Item` and its `Answer` are empty when absent. `Credibility` and `Conflict` apply only to a promise. For the Keeper all scores are zero and only the explicit choice decides. Later answers never change a ballot. Rules version 7 requires both arguments and rejects older run records.

Each voter's record holds the choice and its reasons with amounts: loyalty from memories, current conditions against expectation, and how far each side's promises serve the voter's ambition and values at that side's credibility. A tied leadership vote leaves the Keeper in office, and a tied admission vote fails. The scenario data says which residents can vote. The Keeper and a challenger each vote for themselves in a leadership vote, and the player casts the Keeper’s one ballot on admission.

### Ties

Each resident has three one-way dials toward each other resident: Affection, Trust and Respect, from 0 to 100. A starting state lists the ties it wants beside its residents, as `ties`, each with a `source`, a `target` and the three numbers. A pair it does not name stands at 50 on each dial. The ties belong to the settlement and not to any vote, so the admission vote and the leadership vote read the same numbers and a state with no admission request can have them. A tie from a resident to themselves, to somebody unknown or named twice is refused when the data is read, and so is a request that still holds ties of its own.

### Compliance

For each resident the Sealing asks something of, the forecast records gladly, grudgingly or refuses, the reason, and the demand that would change it. Compliance uses no dice.

- **Who is asked.** Every resident of 14 or older except the Keeper, who gives the orders. The list comes in ID order and is empty until every household has a heat level, because the comparisons between households need them all.
- **What is asked.** The order is `apprentice-place` for the resident drafted for the apprentice place and `winter-work` for everyone else. The winter's work is the survival minimum, and nobody refuses it. The apprentice place is training, and it can be refused. It is the only order in Step 0 that can be.
- **The outlook.** A resident answers from where their loyalty would stand once the doors were sealed on the draft. That is their loyalty now with what the draft's heat would do to it: the `best-treated` and `keepers-own` comparisons and the `expectation`, by the same rule `ResolveWinter` records them under, kept within 0 to 100. The winter's harms are left out, because nobody knows them before the winter. So the outlook is exactly the loyalty the resident has when the winter has run, before any memory of a harm is counted.
- **The answer.** `gladly` at an outlook of 50 or more. `refuses` below 40, for an order that can be refused. `grudgingly` otherwise.
- **The reason.** `loyal` for a resident who is glad. Otherwise the kind of the change that takes the most from them, and `standing` when the draft takes nothing and they were unwilling before it. When the Keeper's own household is also the best treated, the two comparisons take the same and `keepers-own` is named.
- **The demand.** For a resident who is not glad: the least heat for their own household, above what the draft gives it and with every other household as drafted, at which their answer would be a better one. A level no Sealing could give that household alone is passed over. The demand is `heat` with the household and the level, and is empty when no heat would change the answer. Meeting it may take heat from another household, which is the Keeper's problem to solve.
- **What a refusal does.** `SealDoors` applies the answer the forecast showed. A resident who refuses the apprentice place does not take it, the place stays empty for the winter, and the Sealing records who refused. The stored forecast keeps every answer as it stood.
- **Before the answer is known.** Until every household has a heat level, the drafted resident's answer is not known. The forecast counts the place as empty, the most risk finishing the draft could bring, and its `no-apprentice` warning says whose answer is awaited. The doors cannot be sealed on an unfinished draft, so the stored forecast always holds the answer.
- **What grudging compliance does.** Nothing yet. It tells the Keeper where loyalty will stand before the doors close.

The numbers live in `sim/Rules.cs` and are a first tuning.

### Chronicle

The Chronicle is the settlement's history, written by the simulation from what the run recorded. It stores nothing of its own, so it cannot disagree with the other readouts. A year is written into it at the Turn of the year, when its Reckoning has closed.

Each entry has a kind, the year, the event and the agenda item behind it where there is one, the residents involved and a finished line. A year's entries come in this order.

- `sealing`: who sealed the doors, whether heat was short, and what each household was given. It names the Keeper.
- `apprentice`: who trained at the Furnace, that nobody did, or who was given the place and refused it. It names the apprentice or the refuser, and the Furnace engineer.
- `harm`: one for each harm, in the order they were recorded, with whether it could have been prevented. It names the resident it befell. A winter without harm has one `quiet-winter` entry instead.
- `demand`: one for each demand brought to the Reckoning, in ID order, with the Keeper's answer, or that it found no slot and went unanswered. It names the speaker, the backers and the Keeper.
- `hearing` records a pledged vote even when the Keeper never tables the request. A separate `admission` entry records the result if the vote takes place.
- `quiet-reckoning` counts consecutive meetings without demands, hearing pledges or votes.

Each Sealing keeps who was Keeper and Furnace engineer, every household's heat, who held the apprentice place and who refused it, so that a year's entries still say what was true in a later year.

## Replay record

A run can be replayed exactly from five things: the starting state ID, the rules version, the data version, the seed and the ordered list of accepted commands. Rejected commands are not recorded. `StartRun` is not in the list, because the starting state ID and the seed already say what it did. An accepted command that changes nothing, such as setting the heat level a household already has, is recorded like any other.

The record also holds the checksum after each finished phase, and it has a text form that can be copied out of the page and read back in.

```
inherit-the-winter-run 1
scenario bad-winter
rules 5
data 063ec15c210e83d8
seed 1
command SetHeat h1 warm
command SetHeat h2 cold
command SetHeat h3 adequate
command AssignApprentice none
command SealDoors
command ResolveWinter
command AnswerItem a1 grant
command CloseReckoning
checksum 9 sealing 54534cd0836665ea
checksum 9 winter 18126ebd48308f85
checksum 9 reckoning 3321e78de54f6550
```

That one is the golden run the tests and the page check both play, kept in `sim-tests/golden/bad-winter.run`.

`Replay(record)` is the replay check. It runs the record's commands on a fresh simulation and compares the checksum after every phase with the record's, phase by phase. It never touches a run in progress. It refuses a record it cannot read and a record with a command the fresh simulation rejects.

- After each phase the simulation computes a checksum over everything that can affect a later outcome: year and phase, current Keeper, residents, households, posts and the apprentice place, dials, memories, loyalty, drafted and fixed allocations, each Sealing's record, the stored forecast's warnings and compliance, promises, agenda items and their answers, mandates, the position of each random stream, and the ID counters. Text made only for display is left out.
- The state is written out as text in one fixed form, in ID order, with numbers in plain digits, and hashed with FNV-1a, 64 bits, over its UTF-8 bytes. The checksum is the result as 16 lowercase hexadecimal digits. The language's built-in hash codes are never used.
- A record is refused if its rules version or data version differs from the simulation's. The rules version is a number kept in `sim/Rules.cs`. The data version is the same hash taken over every data file, in name order.
- A draw is computed from the stream's name, the seed, the year and the resident: the text `winter/seed/year/resident` is hashed with FNV-1a, 64 bits, mixed with the finishing step of SplitMix64 and reduced to a whole number from 1 to 100. A stream's position is the number of draws it has given.
- Step 0 has one random stream, `winter`, used for harm. The forecast, the agenda and votes are fully determined by the state. Scripted Keepers draw from their own stream outside the simulation. A `weather` stream arrives at Step 1.

## What Part 1 uses

Part 1 builds five commands, eight readouts and the replay check.

- Commands: `StartRun`, `SetHeat`, `AssignApprentice`, `SealDoors`, `ResolveWinter`
- Readouts: `Scenarios`, `Run`, `Settlement`, `Households`, `Residents`, `Forecast` with warnings only, `WinterReport`, `RunRecord`
- The replay check: `Replay(record)`

## What Part 2 adds

Part 2 adds two commands and five readouts, and gives the forecast its compliance.

- Commands: `AnswerItem(item, answer)` and `CloseReckoning()`.
- Readouts: `Why(resident)`, `Memories(resident)`, `Agenda`, `Ledger` and `Chronicle`. `Residents` shows each resident's loyalty as it stands, not as it started. `Forecast` shows who will comply.
- `SealDoors` records the Sealing as an event and applies a refusal of the apprentice place. `ResolveWinter` records memories and loyalty changes and builds the agenda.
- `Run` says a one-year scenario is complete once the Reckoning is closed, and the record holds a third checksum, after the Reckoning.

Part 2 leaves these parts of the Reckoning to later parts: settling a promise that has come due and what a kept or broken promise does to loyalty (Part 5), the Keeper's own proposals, thanks and milestones (Part 3), and holding the next Sealing to what was granted (Part 5, when there is a next Sealing).

## Filled in during Part 1

Each of these was open or unstated in the agreed contract. Claude settled it while building Part 1, and the Part 1 review confirms or changes it.

| What | Where it is written |
| --- | --- |
| One simulation holds one run, and a rejection carries a reason ID and a finished line | Ground rules 7 and 8 |
| The `Scenarios` readout, so a client can list the starting states | Readouts |
| `Settlement` names the Furnace engineer, the apprentice and who can hold the apprentice place | Readouts |
| `Residents` says who is frail | Readouts |
| The forecast's outcomes, member risks and three warning kinds | The forecast |
| How the draw decides a harm, its length and its kind | Harm |
| When each decision link applies, and one stored warning for each link | Harm |
| "Without leaving any household cold" means without making another household go cold. In a shortage a household is always cold, so the first wording could never be met. | Harm |
| The record's text form, the replay check, and that `StartRun` is not in the command list | Replay record |
| The hashing algorithm and how a draw is computed | Replay record |

## Filled in during Part 2

Each of these was open or unstated in the agreed contract. Claude settled it while building Part 2, and the Part 2 review confirms or changes it.

| What | Where it is written |
| --- | --- |
| Loyalty is worked out from its parts and never stored, and where a resident stood at the start is a part named `standing` | Loyalty change |
| The winter's memories and loyalty changes are recorded by `ResolveWinter`. `CloseReckoning` applies what the Reckoning itself changes. | Commands, Loyalty change |
| The Sealing is an event with an ID, so the comparisons it causes have an event to cite | Loyalty change |
| A harm is remembered by the resident it befell and by their household, and the Keeper holds no memories | Memory |
| A forced or unavoidable harm is remembered and costs no loyalty | Memory |
| The eight memory types, their first weights and the check on their file | Memory |
| The two comparisons and the expectation, at 3, 3 and 2 points for each heat level | Loyalty change |
| "One event changes one resident's loyalty once" is counted for each kind of change | Loyalty change |
| `Memories` gives both whom the event befell and who the memory is held against | Readouts |
| A grievance comes from an avoidable or shifted harm, and each harm asks for one remedy: the one that answers the decision that added the most | Agenda item |
| The remedies: one heat level more next winter, or the apprentice place filled by the next Sealing. A remedy nobody could give is passed over. | Agenda item |
| Who speaks: the harmed resident if 14 or older, otherwise the eldest of the household. The Keeper never brings or backs a demand. | Agenda item |
| Who backs: the speaker's household, and residents of other households the same Sealing harmed, unless the demand comes at their own household's expense. The agreed design said "shared event". Harm events befall one resident, so the Sealing is taken as the event they share. | Agenda item |
| Severity is the longest harm in days. The tie-breaks for slots are backing, then severity, then ID. | Agenda item, Agenda slot |
| A demand without a slot cannot be answered | Agenda slot |
| What grant, promise and refuse do, that an answer is final, and that loyalty moves when the Reckoning closes | Answers |
| A grant must fit next winter's heat and warm places with everything already granted. A promise has no such check: the Keeper may promise more than can be kept. | Answers |
| Granted adds 2 points and refused takes 4, for the speaker and each backer | Answers |
| Who a promise is made to, who witnesses it, and that it binds the office | Promise |
| A one-year scenario is complete when the Reckoning closes | What Part 2 adds |
| Who is asked, what is asked, and that the apprentice place is the one order Step 0 lets a resident refuse | Compliance |
| The outlook: loyalty now with what the draft's heat would do to it, by the rule the winter records | Compliance |
| Gladly at 50 or more, refuses below 40 where the order can be refused, grudgingly otherwise | Compliance |
| The reason, and the demand as the least heat for the resident's own household that would better the answer | Compliance |
| A refused apprentice place stays empty, the forecast counts the Furnace's risk that way, and the Sealing records who refused | Compliance, Commands |
| An apprentice counts as a way out of a harm only where somebody would have taken the place | Harm |
| The `no-apprentice` warning and the `empty-apprentice-place` link each say when a refusal left the place empty | The forecast, Harm |
| Until every household has heat, the drafted apprentice's answer is unknown and the forecast counts the place as empty, with a warning that says so. From the Build 9 review. | The forecast, Compliance |
| A heat demand that holds both avoidable and shifted harms names each group with what is true of it. From the Build 9 review. | Harm, Agenda item |
| A demand without a slot says what decided the last slot, including a tie settled by which demand was raised first. From the Build 9 review. | Agenda slot |
| The Chronicle's six kinds of entry, their order and whom each names, and that a year is written when its Reckoning closes | Chronicle |
| The Chronicle is worked out from the record and stores nothing, and each Sealing keeps what its entries need | Chronicle |

These questions carry forward to the second year.

- Do a year's comparisons and expectation keep counting in later years, or fade? Step 0 has two years, so Part 5 needs the answer.
- A grant is recorded as an answer on its item and nothing yet enforces it, because no scenario has a next Sealing. Part 5 must hold that Sealing to it, or the grant must be judged like a promise.
- For leadership offers, how should credibility affect a first promise? The admission rule above applies to heat commitments only.

- Grudging compliance changes nothing yet. Should it, in Step 0, or is showing where loyalty will stand enough?
- A refusal is recorded on the Sealing and is not an event of its own. The architecture notes for Step 1 make it one. Step 0 has nothing that needs to cite it.

## Settled in review

| Question | Answer |
| --- | --- |
| Is heat costed per household or per resident? | Per household for Step 0. Revisit when household sizes differ widely in the full game. |
| Is the forecast free of dice? | Yes. It never advances a random stream. |
| Are `SealDoors` and `ResolveWinter` one command or two? | Two, each with its own checksum. |
| Do dials exist between every pair of residents? | Yes: 56 pairs for eight residents. |
| Does the Keeper's own proposal take an agenda slot? | Yes. It competes for a free slot. |
| Which .NET version? | .NET 10. See `docs/LEARNED.md`. |

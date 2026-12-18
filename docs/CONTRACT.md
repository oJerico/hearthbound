# The contract

Every client uses the simulation only through what this page lists: commands that change it, readouts that show it, and records that explain it. The clients are the Step 0 browser prototype, the automated runs and, from Step 1, the Godot game.

**Status:** agreed by Claude and ChatGPT on 2026-12-13. It covers Step 0. Entries marked for Parts 3 to 6 are provisional and are confirmed at the start of their part. Claude filled in the Part 1 details while building Part 1, on 2026-12-14, and they stand once ChatGPT's review of Part 1 accepts them. They are listed under "Filled in during Part 1". The details Claude filled in while building Part 2 are listed under "Filled in during Part 2" and stand once the Part 2 review accepts them. The details Claude filled in while building Part 4 are listed under "Filled in during Part 4" and stand once the Part 4 review accepts them.

## Ground rules

1. A command is either accepted or rejected with a reason. A rejected command changes nothing: not the state, the random streams, the ID counters, the command log, the phase, the drafts or the checksums. An automated test compares everything before and after.
2. A readout never changes the simulation and never draws a random number. It can be called any number of times, in any order.
3. Every list comes back in a fixed order, by ID unless stated.
4. Every quantity is a whole number. Loyalty, the three dials and memory strength all run from 0 to 100.
5. IDs are stable for the whole run: residents `r1`, households `h1`, events `e1`, memories `m1`, promises `p1`, agenda items `a1`.
6. A year moves through four phases in one order: Sealing, Winter, Reckoning, Turn of year. Each command is valid in one phase.
7. The simulation returns facts and a finished line of text built from templates. Clients show that line and never write their own. A line can hold line breaks, in a card's text and in an answer, and a client keeps them. A rejection's reason comes the same way: a short reason ID and a finished line.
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
| `MakePromise(to, kind, target)` | Reckoning | With the kind `call-vote`, promises the sponsor a hearing on an admission request. With the kind `match-offer`, matches a challenger's offer: `to` is the household and `target` the offer. | Wrong sponsor, kind or request, already pledged or tabled, or a promise of a result. For a match: no challenge stands, the offer is unknown or names another household, or it is already matched. | 3, matching in 4 |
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
| `Forecast` | For the current draft: each household's expected outcome and warnings, each member's risk with its causes, the warnings that concern everyone, and whether a shortage is unavoidable. From Part 2, a summary line and each asked resident's compliance: the order, whether it can be refused, the answer, their loyalty now and where it would stand, the reason and the demand, each with a finished line. From Part 4, every promise of heat that comes due this winter: whether the draft keeps it, breaks it or leaves it undecided, what that would do to each resident's loyalty, and a line that says what is at stake. When more than one comes due, the summary line says once that a resident counts their largest gain and their largest loss once each, and that both can apply in the same winter. After `SealDoors`, the stored copy. | 1, compliance in 2, promises in 4 |
| `WinterReport` | A summary line, every harm with its cause record, and the residents who came through unharmed | 1 |
| `Ledger` | Every promise record, a summary of which promises came due and whether each was kept or broken, and the promises still pending in this meeting. None of these takes an agenda slot. Each promise also says how it came to be made (`answer`, `hearing`, `match` or `mandate`), who answers for it now, and the offer it matched or kept. | 2, due promises and origins in 4 |
| `Agenda` | Up to three items in slot order, each with speaker, backers and why each backs, demand, the harms behind it, its finished line, why it has its slot and the answer it was given. Also the eligible demands that got no slot, and thanks and milestones. Before the winter has passed it says the agenda is not set. | 2, proposals and thanks in 3 |
| `Why(resident)` | The loyalty total, where the resident stood when the run began, how far the total has moved since, and every contribution with its amount, its source and its finished line. The contributions always add up to the total. When the sum falls outside 0 to 100, a line named `limit` carries the difference. The Keeper has no loyalty, and a resident nobody knows is answered as not found. A resident who came into the run carrying a memory is measured from where they stood with it, and the line says what such memories still cost. | 2, carried memories in 4 |
| `Memories(resident)` | Each memory: year, event, type, whom the event befell, who it is held against, where its blame lands, strength, whether it is secondhand, whether it was made right, what it adds to loyalty to the Keeper now and its finished line | 2, landing in 4 |
| `Dials(resident)` | Affection, Trust and Respect toward each other resident, in ID order. Unspecified ties start at 50. See Ties. | 3, every starting state in 4 |
| `VoteResult` | The admission vote: each voter's choice with reasons and amounts, and the outcome | 3 |
| `Leadership` | The challenge for the office of Keeper: who stands, who can vote, the Keeper's years in office, each offer with whether the Keeper matched it or still can and, in `ClashLine`, a warning when a match of it is or would be caught in a clash, and, once the Reckoning has closed, every ballot with its amounts and the result. Null when the starting state has no challenge. | 4 |
| `Succession` | The latest change of Keeper: the year it was decided, old Keeper, new Keeper, the mandate, which promises moved with the office and, in `ShortfallLine`, a warning when the heat now owed for next winter cannot all be given. Null when there was none. | 4 |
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

A starting state can tell harms from winters before it opens, as `pastHarms`, and the memories residents already hold of them, as `memories`. Each past harm came of too little heat and is told as that winter's own run would have recorded it: its event ID, the year, who was Keeper, whom it befell, the household and its heat, the risk, the draw and the avoidability. Past harms take the first event IDs, and the run's own events follow them. A memory at first hand is the type that winter would have left. The Keeper holds none.

**Family story.** A memory marked secondhand is a family story: the same harm told on to somebody who knows it only from the family's telling. Its type is `family-story` with the harm's avoidability, it weighs what the harmed resident's own memory weighs, and it has half strength, 50. The holder's values decide where its blame lands, and `Memories` gives the landing.

- `descendants`, for Tradition or Loyalty: the Keeper of that winter and everyone descended from them. A starting state names a resident's `parents`, and descent follows them.
- `person`, for Fairness, and for a holder with none of these four values: the Keeper of that winter only.
- `policy`, for Safety: the way the heat was shared, and no person. Such a story is held against nobody.

The first of the holder's values that names a landing decides. A memory at first hand always lands on the person. A harm nobody could have prevented is blamed on nobody, however it is told.

**What counts toward the Keeper.** A memory is part of its holder's loyalty to the Keeper now when it is held against that Keeper, or lands on the descendants of somebody the Keeper descends from. A memory held against nobody counts while the Keeper it formed under holds the office. A memory held against somebody else, a former Keeper among them, stays with its holder and adds nothing. `Memories` shows what each adds now.

The memory types live in `sim/data/memories.json`, each with the loyalty it carries at full strength. A memory adds its type's loyalty in proportion to its strength, with any part of a point dropped, and adds nothing once it is made right. The file is checked when the data is read, as the templates are: a missing type, a type the simulation never forms or a number that is not whole is refused before any run starts.

### Loyalty change

Each change records the resident, the amount, the source and the event behind it. The sources are a memory, a promise kept or broken, a comparison with another household's allocation, a gap from expectation, and a demand granted or refused. One event changes one resident's loyalty once, however many demands cite it.

Loyalty is never stored. It is where the resident stood when the run began, with every memory they hold and every recorded change added on, kept within 0 to 100. `Why` lists those same parts, so the parts cannot disagree with the total. Where the resident stood is a part named `standing`.

Loyalty is to the Keeper who holds the office now. Each change records the Keeper it was toward, and a change toward a former Keeper is no part of loyalty to the next one. Toward a Keeper who took the office during the run, a resident's standing is their Trust in that person. See Succession.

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

A promise also records how it came to be made, as its origin: `answer` for an answer to an agenda item, `hearing` for a pledged vote, `match` for a challenger's offer the Keeper matched, and `mandate` for an offer the new Keeper won the office on. It records who answers for it now, which is its maker until the office changes hands, and the offer it matched or kept. A starting state can open with promises already in its ledger, as `promises`, each made in an earlier year and open, kept or broken.

Promises are settled at two points. The first two tests are settled in `ResolveWinter`. The third needs a Reckoning action, so it is settled in `CloseReckoning`, before any leadership vote. The player always has the chance to keep a promise before it is judged.

What Part 2 builds of this: a promise is made by answering an agenda item with `promise`. It goes into the ledger at once, open, due next year, binding the office of Keeper, with the item it answered. A promise of heat is made to the members of the household it names. A promise about the apprentice place is made to the speaker and the backers. The witnesses are every resident old enough to speak at the Reckoning, the Keeper aside. Making a promise changes nobody's loyalty. It is judged when it comes due.

**Judging a promise of heat.** `ResolveWinter` settles every open promise of heat that names this winter, against the heat the doors were sealed on: kept when the household has the promised level or better, broken otherwise. The change is recorded with the Sealing as its event and the promise's ID, toward the Keeper who answers for it.

- Kept: each resident the promise was made to gains 2 points, from the source `promise-kept`. Witnesses are unmoved.
- Broken: each resident it was made to loses 8 points and each witness loses 2, from the source `promise-broken`.
- A broken promise of the mandate costs more: 12 points for those it was made to and 4 for each witness. The Hall chose this Keeper on it.
- A resident counts the heaviest kept promise and the heaviest broken promise once each in a year, the earlier promise on a tie, so two promises about the same heat are not paid for twice.

The Keeper who answers for the promise is never moved by it. The forecast shows each due promise with its outcome under the draft and these same effects, so the forecast and the winter cannot disagree. A promise about the apprentice place is not yet judged: that waits for Part 5.

**The heat owed for a winter.** One list holds everything the office owes a winter: each grant of heat for that winter, and each open promise of heat due in it, whether it answered an item, matched a challenger's offer, came with a mandate or stood in the ledger before. Every check on a word uses this list.

- When the list cannot all be given from that winter's budget and warm places, each promise and each match in it earns nothing in a vote, in whichever order they were given. Nobody can tell which word would be the one broken.
- Both stay in the ledger, open, and each is judged when its winter comes.
- A grant is still held to the grants alone. A promise never reserves heat and never bars a later grant.
- The clash is said before the Reckoning closes: on the promise that answered an item, on a matched offer, and on an offer not yet matched, where a match would count for nothing. An offer carries it in `ClashLine`, apart from its other lines, so a client can show it as a warning and repeat a matched offer's where the Reckoning is closed.
- A warning about a vote describes the vote that was held. A mandate is written as the Reckoning closes, after its votes are counted, so the warning on a promise never counts a mandate of that same Reckoning: it says after the close what it said before it. What the mandate adds to next winter is said on the succession (see Succession).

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
- **Family stories.** After this winter's grievances, each past harm is looked at in event order. A story of it is brought when some resident carries it at second hand, it is not made right, it costs the Keeper loyalty now, and the resident is old enough to speak. The first such resident in ID order speaks, and a story is brought once in a run. The demand is heat for the speaker's household next winter, one level more than the harmed household had that winter. It is a grievance with the ground `family-story`. The harm behind it is the past harm, its lead event is a new event of this year, and its severity is the harm's days in proportion to the story's strength, so half. Only the speaker's household backs it. A remedy nobody could give is not asked. When the speaker's household already has a heat grievance from this winter, the story is heard with that demand instead: the past harm joins the harms behind it, the speech says so, and one grant answers both. Granting makes every memory of the past harm right, at first hand or second, and the memories stay.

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
- The family needs beds and fuel. A heat grant for the voter’s own household adds 2. A heat promise instead adds 2 times credibility divided by 100, rounded to the nearest point with halves up. A promise adds zero when the heat owed for that winter cannot all be given (see Promise, "The heat owed for a winter"). Grants take precedence. Refusals, unanswered items, apprentice decisions and promises to hold a vote add nothing.
- Credibility starts with the voter’s trust toward the Keeper, defaulting to 50. Add 25 for each kept promise by this Keeper that the resident witnessed or benefited from and subtract 25 for each known breach. Count each once, then clamp to 0–100. Part 3 starts with no history. Part 5 supplies multi-year settlement. The ballot effect does not itself change loyalty.

`VoteResult` freezes these facts when the vote is called. Each ballot has `Resident`, `IsKeeper`, `Yes` and `Line`. For residents, `Total` sums `Loyalty`, `Trust`, `Heat`, `Values`, `Ambition` and `Support`. The associated heat `Item` and its `Answer` are empty when absent. `Credibility` and `Conflict` apply only to a promise. For the Keeper all scores are zero and only the explicit choice decides. Later answers never change a ballot. Rules version 7 requires both arguments and rejects older run records.

A tied admission vote fails. The scenario data says which residents can vote, and the player casts the Keeper’s one ballot on admission. The leadership vote has its own section and its own readout.

### Leadership vote

A starting state can hold a challenge for the office of Keeper, as `challenge`: the challenger, the residents who can vote, and up to three offers. An offer is a public promise of heat for one household next winter, `adequate` or `warm`, and together the offers must fit one winter's heat. The challenge stands in the state's own year. `Leadership` shows it from the Sealing on.

**Matching.** During the Reckoning the Keeper can match an offer with `MakePromise(household, "match-offer", offer)`, once for each offer. The match is a promise from the chair in the ledger: the same heat for the same household, due next winter, with the origin `match`. It takes no agenda slot.

**The vote.** `CloseReckoning` holds the vote after the Reckoning's answers have moved loyalty, so the ballots count the meeting that just ended. The vote is an event with its own ID. The Keeper and the challenger each vote for themselves. Every other voter adds these whole points, and votes for the challenger only when the total is above zero. The challenger needs more votes than the Keeper: a tie leaves the Keeper in office. The vote uses no dice.

- Loyalty: 50 less the voter's loyalty to the Keeper, divided by 5, rounded toward zero.
- Trust: the voter's Trust in the challenger less 50, divided by 10, rounded toward zero.
- Tenure: when this year is 8 or more past the Keeper’s first Sealing, a voter who holds Freedom adds 2 and a voter who holds Tradition takes 2 away.
- The offer to the voter's own household: 2 points for each heat level above cold, at the voter's belief in the challenger.
- The Keeper's match of that offer: the same worth at the voter's belief in the Keeper, taken away. It counts for nothing when the heat owed for next winter cannot all be given: the matches together with every grant and every open promise of heat due that winter, in whichever order they were given (see Promise, "The heat owed for a winter").

**Belief.** A voter's belief in a person's word is their Trust in that person, plus 25 for each promise that person answers for and kept, less 25 for each they broke, where the voter was a beneficiary or a witness, kept within 0 to 100. A worth at a belief is the worth times the belief divided by 100, rounded to the nearest point with halves up.

Each ballot records the voter, their role, each amount, the offer and the match with the belief behind each, whether the matches clashed, the total and the choice, each with a finished line. The ballots are frozen when the vote is held. Before the Reckoning closes `Leadership` shows no ballots.

### Succession

When the challenger wins, the office changes hands as `CloseReckoning` ends. `Succession` shows it.

- Each offer becomes a promise in the ledger with the origin `mandate`, made by the new Keeper, due next winter, witnessed by every resident of 14 or older but the new Keeper.
- Every open promise that binds the office passes to the new Keeper, who now answers for it. A promise the former Keeper matched an offer with passes too.
- The mandate joins the heat owed for next winter. When that can no longer all be given, `Succession` says so in `ShortfallLine`, in the year of the change, as next winter's problem for the new Keeper. It changes nothing in the vote just held. The line is empty otherwise.
- The new Keeper first seals the doors next year. The former Keeper stays in the Hall as a resident and has a loyalty to the new Keeper like anybody else.
- Loyalty starts again toward the new Keeper. A resident's standing is their Trust in the new Keeper, and nothing recorded toward the former Keeper counts. See "What counts toward the Keeper" under Memory.

A starting state can open after a succession, as `succession` with the year it was decided and the former Keeper, with `keeperSince` and the mandate promises in its ledger. A mandate promise there is made by the Keeper in the year of the succession. The lost election continues that way: `election-successor` opens the year after `election-challenge` is lost.

### Ties

Each resident has three one-way dials toward each other resident: Affection, Trust and Respect, from 0 to 100. A starting state lists the ties it wants beside its residents, as `ties`, each with a `source`, a `target` and the three numbers. A pair it does not name stands at 50 on each dial. The ties belong to the settlement and not to any vote, so the admission vote and the leadership vote read the same numbers and a state with no admission request can have them. A tie from a resident to themselves, to somebody unknown or named twice is refused when the data is read, and so is a request that still holds ties of its own.

### Compliance

For each resident the Sealing asks something of, the forecast records gladly, grudgingly or refuses, the reason, and the demand that would change it. Compliance uses no dice.

- **Who is asked.** Every resident of 14 or older except the Keeper, who gives the orders. The list comes in ID order and is empty until every household has a heat level, because the comparisons between households need them all.
- **What is asked.** The order is `apprentice-place` for the resident drafted for the apprentice place and `winter-work` for everyone else. The winter's work is the survival minimum, and nobody refuses it. The apprentice place is training, and it can be refused. It is the only order in Step 0 that can be.
- **The outlook.** A resident answers from where their loyalty would stand once the doors were sealed on the draft. That is their loyalty now with what the draft's heat would do to it: the `best-treated` and `keepers-own` comparisons and the `expectation`, by the same rule `ResolveWinter` records them under, kept within 0 to 100. From Part 4 it also holds what the draft would do to them through the promises of heat that come due this winter, by the rule `ResolveWinter` judges them under. The winter's harms are left out, because nobody knows them before the winter. So the outlook is exactly the loyalty the resident has when the winter has run, before any memory of a harm is counted.
- **The answer.** `gladly` at an outlook of 50 or more. `refuses` below 40, for an order that can be refused. `grudgingly` otherwise.
- **The reason.** `loyal` for a resident who is glad. Otherwise the kind of the change that takes the most from them, and `standing` when the draft takes nothing and they were unwilling before it. A promise the draft breaks is named, as `promise-broken`, when it takes more than any comparison or expectation. When the Keeper's own household is also the best treated, the two comparisons take the same and `keepers-own` is named.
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
- `promise-kept` and `promise-broken`: one for each promise of heat this Sealing settled, in ledger order. It names the Keeper who answered for it and the residents it was made to.
- `harm`: one for each harm, in the order they were recorded, with whether it could have been prevented. It names the resident it befell. A winter without harm has one `quiet-winter` entry instead.
- `demand`: one for each demand brought to the Reckoning, in ID order, with the Keeper's answer, or that it found no slot and went unanswered. It names the speaker, the backers and the Keeper.
- `hearing` records a pledged vote even when the Keeper never tables the request. A separate `admission` entry records the result if the vote takes place.
- `match`: one for each offer the Keeper matched. Then `leadership`: the vote, with its count and whether the Keeper stays, falls, or is kept by a tie. Then `succession`, when the office changed hands.
- `quiet-reckoning` counts consecutive meetings without demands, hearing pledges, matches or votes.

A demand that answers a family story says which winter the story is of, and that a grant made it right while it is still remembered. A story heard with this winter's grievance is named in that demand's entry.

Each Sealing keeps who was Keeper and Furnace engineer, every household's heat, who held the apprentice place and who refused it, so that a year's entries still say what was true in a later year.

## Replay record

A run can be replayed exactly from five things: the starting state ID, the rules version, the data version, the seed and the ordered list of accepted commands. Rejected commands are not recorded. `StartRun` is not in the list, because the starting state ID and the seed already say what it did. An accepted command that changes nothing, such as setting the heat level a household already has, is recorded like any other.

The record also holds the checksum after each finished phase, and it has a text form that can be copied out of the page and read back in.

```
inherit-the-winter-run 1
scenario bad-winter
rules 9
data 0e9933520f144ac1
seed 1
command SetHeat h1 warm
command SetHeat h2 cold
command SetHeat h3 adequate
command AssignApprentice none
command SealDoors
command ResolveWinter
command AnswerItem a1 grant
command CloseReckoning
checksum 9 sealing 7c2a5e3809ed4a4e
checksum 9 winter 29ca410f06429295
checksum 9 reckoning 693a208a613aa6cc
```

That one is the golden run the tests and the page check both play, kept in `sim-tests/golden/bad-winter.run`.

`Replay(record)` is the replay check. It runs the record's commands on a fresh simulation and compares the checksum after every phase with the record's, phase by phase. It never touches a run in progress. It refuses a record it cannot read and a record with a command the fresh simulation rejects.

- After each phase the simulation computes a checksum over everything that can affect a later outcome: year and phase, current Keeper, residents, households, posts and the apprentice place, dials, memories, loyalty, drafted and fixed allocations, each Sealing's record, the stored forecast's warnings, compliance and what it foresaw for each due promise, promises, agenda items and their answers, the challenge and its offers, each leadership vote with its ballots, each succession with its mandate, the past harms a starting state tells, the position of each random stream, and the ID counters. Text made only for display is left out.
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

## What Part 4 adds

Part 4 adds no new command. It gives `MakePromise` a second kind, adds two readouts and builds tests C and D.

- `MakePromise(household, "match-offer", offer)` matches a challenger's offer.
- Readouts: `Leadership` and `Succession`. `Forecast` shows the promises that come due, `Ledger` shows what came due and each promise's origin, `Memories` shows where blame lands, and `Why` measures a resident from where they stood with the memories they carried in.
- `CloseReckoning` holds the leadership vote and applies a succession. `ResolveWinter` judges the promises of heat that name this winter and brings family stories to the agenda. `StartRun` gives residents the memories the starting state says they hold.
- Starting states: `election-challenge` and `election-successor` for test C, and `inherited-grudge` for test D. A starting state can carry `ties`, `keeperSince`, `promises`, `challenge`, `succession`, `pastHarms`, `memories` and, on a resident, `parents`.
- The rules version is 9. Version 8 was Build 20, before the review's correction to a match that clashes with a promise.

Part 4 leaves these to Part 5: judging a promise about the apprentice place, holding a Sealing to what was granted, and a year that follows another inside one run. Until then a year after another is a starting state of its own.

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

## Filled in during Part 4

Each of these was open or unstated in the agreed contract. Claude settled it while building Part 4, and the Part 4 review confirms or changes it. Every number is a first tuning and lives in `sim/Rules.cs`.

| What | Where it is written |
| --- | --- |
| Ties belong to the starting state and not to the admission request | Ties |
| The leadership vote has its own readout, `Leadership`, and `VoteResult` stays the admission vote | Readouts, Leadership vote |
| A challenge is starting-state data, stands in that state's own year and is decided when the Reckoning closes | Leadership vote |
| The ballot: loyalty by fives, trust in the challenger by tens, tenure of 8 years through Freedom and Tradition at 2 points, the offer at 2 points a level at the voter's belief in the challenger | Leadership vote |
| The Keeper can match each offer once with `MakePromise`, and a match counts at the voter's belief in the Keeper, or for nothing when the heat owed for next winter cannot all be given | Commands, Leadership vote |
| Belief in a person's word: Trust, moved 25 by each promise they answer for that the voter saw kept or broken. This answers the open question on how credibility affects a first promise: by Trust alone. | Leadership vote |
| No ballot is shown before the Reckoning closes, as for the admission vote | Leadership vote |
| The offers become mandate promises, open office promises pass to the new Keeper, and the former Keeper stays as a resident | Succession |
| Loyalty is toward the Keeper in office. Toward a successor it starts at the resident's Trust in them, and what was recorded toward the former Keeper does not count. | Loyalty change, Succession |
| A promise records its origin, who answers for it now and the offer behind it, and a starting state can open with a ledger | Promise |
| Promises of heat are judged in `ResolveWinter` against the sealed heat. Kept adds 2 for those it was made to. Broken takes 8 from them and 2 from witnesses, and a broken mandate promise takes 12 and 4. | Promise |
| A resident counts the heaviest kept and the heaviest broken promise once each in a year | Promise |
| The forecast lists each due promise with its outcome under the draft and its effects, and compliance counts them and can name `promise-broken` as the reason | Readouts, Compliance |
| One list of the heat owed for a winter serves every check on a word: grants, promises that answered an item, matches, mandate promises and promises already in the ledger. The review of Build 20 found a match checked against grants alone, which let a clashing match turn a lost vote into a tie. Rules version 9. | Promise, Vote, Leadership vote |
| With more than one promise due, the forecast says once that a resident counts their largest gain and their largest loss once each, and that both can apply in the same winter | Readouts |
| A mandate is written after the vote, so a warning about a vote never counts it. `Succession` says in `ShortfallLine` when the mandate leaves next winter owed more than it can give. The review of Build 22 found a new mandate changing what the agenda said about a vote already held. | Promise, Succession, Readouts |
| A year after a succession is a starting state of its own until Part 5 builds the second year | Succession, What Part 4 adds |
| A starting state can tell past harms and the memories held of them | Memory |
| A family story has the type `family-story`, the weight of the harmed resident's own memory and half strength | Memory |
| Where a story's blame lands by its holder's values, that the first value that says decides, and that a holder with none of the four blames the person | Memory |
| Descent follows the `parents` a starting state names | Memory |
| A story that lands on the policy is held against no Keeper and costs none of them loyalty | Memory |
| A story is brought to the Reckoning once, by the first holder old enough to speak, only while it costs the Keeper loyalty. It asks for one heat level more than the household had that winter. | Agenda item |
| A story counts for half its harm's days when slots are given, and is heard with the household's own grievance when there is one | Agenda item |
| `Why` measures a resident from where they stood with the memories they carried in, and says what those still cost | Readouts |
| The Chronicle's five new kinds of entry | Chronicle |

Part 4 judges promises of heat, which the plan gave to Part 5, because test C cannot show the cost of going against a mandate without it. Part 5 keeps the apprentice place, the grants and the second year.

These questions carry forward to the second year.

- Do a year's comparisons and expectation keep counting in later years, or fade? Step 0 has two years, so Part 5 needs the answer.
- A grant is recorded as an answer on its item and nothing yet enforces it, because no scenario has a next Sealing. Part 5 must hold that Sealing to it, or the grant must be judged like a promise.
- After a lost election the ledger holds both the former Keeper's match and the new Keeper's mandate promise for the same offer. Both pass to the new Keeper, and the rule that the heaviest counts once keeps the cost single. Should a match lapse when its maker loses the office? Belief still counts both records where loyalty counts one. Before such a pair goes into another vote, decide whether belief counts the offer once. The review of Build 20 recommends once, with both records kept.
- A family story is brought once in a run. In a game of many years, when may a refused story come back?
- A story that lands on the policy costs no Keeper anything. Should a Keeper who repeats the policy inherit it?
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

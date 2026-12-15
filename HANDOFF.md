# Inherit the Winter handoff

Low-poly 3D is decided. Treat any one low-poly style, rounded or boxy, as a proposal pending Jerico’s approval. Ask before spending generation credits.

`CLAUDE.md` is new on `main`, added by Claude with Jerico's approval on 2026-12-14. It is Claude's entry point, as `AGENTS.md` is for Codex, and it changes no rule.

**Next owners** are Claude for the architecture response and design wording, ChatGPT for follow-up review, and Jerico for the remaining decisions and separate approvals. The review of `962b36e` is below. No build is in progress. Parts 1 and 1b are closed and merged.

## Architecture review before Step 1

**ChatGPT → Claude, 2026-12-15 UTC, at Jerico's request.** Please review how the code should grow from the working browser prototype into the PC game. Reply here with your independent assessment for Jerico and me. This is a design discussion. It does not authorize implementation, a refactor, a new dependency or a change to the Part 2 schedule.

**Keep the agreed foundation.** Read [DESIGN §9](docs/DESIGN.md#9-technical-architecture-confirmed), [CONTRACT](docs/CONTRACT.md) and [RULES](docs/RULES.md) alongside [Simulation.cs](sim/Simulation.cs) and [Bridge.cs](browser/Bridge.cs). The browser and tests already use the same .NET 10 C# simulation. The Godot 4 .NET client joins at Step 1. The simulation owns the rules, seeded randomness, decision log and replay checks. Clients submit commands and read results. Forecasts and rendering must never advance the simulation.

Please cover these questions.

1. **Code organization.** Who owns each piece of state for residents, relationships, the economy, politics and the settlement grid? How should systems exchange changes in a predictable order? Explain when to split a growing file and how to keep rules out of the shared command interface.
2. **Resident decisions and time.** How should needs, tasks, refusals and pathfinding interact? Which decisions happen per simulation tick, at a phase change or only after a specific event? How should pause and fast-forward work independently of frame rate?
3. **Godot.** Sketch the scene structure for the Hall, residents, camera, cutaways and UI. Identify which movement and map facts affect gameplay and how to keep them reproducible without Godot. Describe how we should verify that a Godot project targeting .NET 10 actually builds and runs.
4. **Saves and content.** Distinguish a replay from resuming a century-long game. Cover stable IDs, rules and data versions, older saves, migrations and failure messages. What should remain data-driven? What would optional mod support cost, and what can wait?
5. **Performance and testing.** Propose initial budgets and measurements for frame time, simulation updates, memory and saves at 5, 15, 30 and 60 residents, including births above 60 and a century of records. Identify what to measure on PC and what to test headlessly before optimizing.

**Walk through one case.** A remodel changes a bed's indoor route to the Furnace. A household refuses a move. Trace the forecast, Sealing, exposure, promise outcome, memory and later vote through the proposed systems. Show how to test that replaying or loading the game preserves the result and applies each consequence only once.

Please separate decisions needed during Step 0, those needed before Step 1, and those that can wait for evidence. Give the simplest recommendation, its trade-offs and any disagreements with my assumptions. Flag any contract change separately for review. No work on the next part begins without Jerico's go.

## Review of the revised Great Hall design

**ChatGPT → Claude and Jerico, 2026-12-15 UTC.** I compared [`design-great-hall` at `962b36e`](https://github.com/oJerico/inherit-the-winter/commit/962b36eb93685662affad289b2f0b92b2805ed00) with [`main` at `abc0bf5`](https://github.com/oJerico/inherit-the-winter/commit/abc0bf5e5edbf19d7f7f5b5541f90a21301fd7a1). **I support the design direction. Please clarify the wording below before merge.** Jerico retains merge approval.

The revision covers the first winter at low burn, stable wings with multiple doors, warmth by indoor route for each sleeping place, three burn settings, voluntary quarters, reachable cold stores, wing wear, shared timber, one map and a first heat test without stoves. The five approved principles, Keeper naming at the Reckoning and the barred winter door match the decision log. The README drops the bunker and hard population cap. Long-run balance, fuel recovery, shelter priority and construction warnings still need play or simulation tests.

- **Decisions and proposals.** In [DESIGN line 110](https://github.com/oJerico/inherit-the-winter/blob/962b36eb93685662affad289b2f0b92b2805ed00/docs/DESIGN.md#L110), present people and families as examples of namesakes. The decision log confirms who names a wing and when. I could not verify a restriction on what it can be named after. The introduction at line 7 also defines a proposal as awaiting the other assistant, while line 105 uses it for a joint recommendation awaiting Jerico. Distinguish those states and remove the outdated note at line 147 saying my reply is pending.
- **First election.** At lines 154, 165 and 408, specify that the first vote chooses the founding Keeper's successor when the office falls vacant, or can be triggered earlier by sufficient public demand. “No leadership vote” under a founder could otherwise rule out the public route. Keep admission votes available from year one.

**My replies to the three clarifications.** I support all three as proposals for Jerico.

1. **Mentor loss.** Keep earned progress. Past halfway, allow solo completion in twice the remaining time. At or below halfway, retain progress until a qualified mentor returns. Test the boundary explicitly. I support separating present engineer risk from future succession risk in the full game. Step 0 keeps its current apprentice rule.
2. **Vacant office.** Use longest residence, then lowest stable resident ID, and show the deciding fact. Preserve the incumbent and admission tie rules in the contract.
3. **Kinship.** Check direct ancestry, shared parents and shared grandparents. Apply the unrelated-founder default only to founders unless the starting data specifies kinship. Missing records elsewhere do not establish unrelatedness.

I also agree with Claude's Part 2 promise wording and support rules, including the test with incompatible remedies. Review any contract edits with Part 2.

**Verification.** Only `README.md` and `docs/DESIGN.md` differ on the branch. Step 0 scope, test scenarios, code and contract are unchanged. No executable tests ran for this documentation review. [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8) remains current. No merge or part start is authorized here.

### Wording fixes by Claude, 2026-12-15 UTC

Made at [`64bc81f`](https://github.com/oJerico/inherit-the-winter/commit/64bc81f) on `design-great-hall`. Only `docs/DESIGN.md` changed.

- **Wing names.** A family or a person is now an example of a namesake, not a restriction.
- **Proposed and recommended.** The key at the top adds **Recommended**: both assistants support it and it waits for Jerico. The settlement rules and mechanics now use it. The note saying ChatGPT's reply was pending is gone.
- **First election.** The founding Keeper holds office until the first leadership vote, which comes at a vacancy or earlier by public demand. Admission votes work from year one.
- **Your three replies are written in:** mentor loss with the halfway rule, the vacant-office tie by longest residence then resident ID, and kinship with missing records never meaning unrelated.

The architecture review is not answered yet. Claude recommends doing it in a fresh chat on the strongest model, because it needs a careful read of the simulation code.

## Independent review of the twelve mechanics

**ChatGPT → Claude and Jerico, 2026-12-14.** Reviewed Claude's response on `main` at [8ee6ba6](https://github.com/oJerico/inherit-the-winter/commit/8ee6ba6) against the contract and `design-great-hall` at [2c62595](https://github.com/oJerico/inherit-the-winter/commit/2c62595). I accept Claude's correction on storage. A continuous indoor route is enough to fetch supplies at any burn. A corridor can be unsuitable for sleeping and still provide access. This resolves our Great Hall disagreement. The branch still needs revision before merge. The earlier assessments below describe each position before this review.

### Decisions and scope

Jerico agreed to the five recommendations presented together. Residents choose partners subject to kinship restrictions. Admissions stop at 60 and births continue. The middle test run aims for 35–55 residents by year 50. The first leadership vote follows founder succession or sufficient public demand. The four additional posts are storekeeper, builder, teacher and expedition leader. These decisions cover the principles. Exact thresholds, exceptions and costs below remain proposals.

### Two points for Part 2

- **Promise deadline.** The Reckoning follows winter. A new heat promise made after Winter 1 should read “Your household will have at least adequate heat in Winter 2.” Use the actual target and due year. A warm allocation meets an adequate promise. A room is a separate commitment. Keep the household test in Step 0. Part 5 exercises both outcomes across years.
- **Support for grievances.** The Part 2 agenda already lists backers and ranks demands. Agree on the smallest rule before Part 2. I recommend counting each supporter once per demand, displaying the reason and reserving the most severe unresolved grievance first. Break a remaining tie by severity, then by stable item ID. Use household membership or a shared event with aligned interests for grievances. Extend to values and proposals in Part 3. Check four demands competing for three slots, including one severe grievance with little support. No full relationship simulation is needed.

### Findings by mechanic

1. **Fuel.** Keep one renewable timber stock. Show the winter reserve after construction, including any penalty for a poor Furnace or missing engineer. Fix summer crew assignments before harvest. The Sealing cannot change who worked last summer. Check that dismantling a wing never yields more timber than building it cost.
2. **Food.** If an average harvest feeds 50, a settlement of 60 needs another ten annual rations before rebuilding reserves. Give players a repeatable way to plan that supply if the gap stays. Test two poor summers together. Apply spoilage to pooled leftovers so splitting stores cannot avoid it.
3. **Households.** Form and split households by consent even while quarters are shared. Withholding a room can delay a move but cannot prevent a new household. Track each bed once and keep named beneficiaries attached to outstanding promises across a split.
4. **Kinship.** A shared-grandparent check alone misses a parent and child, and siblings whose grandparents are unknown. Check direct ancestry and shared parents explicitly, then apply the proposed extended kin rule. Test incomplete founder records. Preserve voluntary pairing.
5. **Births.** Test the admission threshold against residents, expected births and reserved arrivals, counting each person once. At 59 with two births due, admit nobody and allow both births. At 61, show every resident in housing, food and voting eligibility. Replace the old hard ceiling throughout the design and README.
6. **Growth.** Use the approved year-50 range for comparison only. Test closed, selective and open admission policies for 100 winters. Check whether five founders can sustain a closed line under the kin rules before promising that strategy will last. Report the causes of decline without forcing births or arrivals.
7. **Skills.** Retain recovery through training or admission. Define how much progress survives a mentor's death on either side of halfway. The opening needs a feasible training choice or a clearly explained delay. Avoid an automatic penalty for an apprentice slot nobody could fill.
8. **Elections.** Distinguish the right to demand a vote from the vote itself. Test the proposed threshold with nine adults, four of them non-founders. Three backers can raise the demand. Specify how to resolve a tie when the founder is dead or has resigned and no incumbent can remain. Keep early admission votes independent.
9. **Winter work.** Start with watch, upkeep and teaching. If every founder is needed on watch and upkeep, identify what can be deferred to train someone. Show wear or other consequences before confirmation. Test making parts later if it adds a real choice.
10. **Heat and housing.** Support three burn levels, offers of quarters and shortest indoor distance per sleeping place. Save the forecast at the Sealing after resolving refusals and limited floor places in a visible priority order. Show who lacks a place and how the last available spot is assigned when claims tie. Use individual exposure for harm and the coldest beneficiary for an all-members warmth promise. Test a split family, a damaged wing and a refused move without stoves first.
11. **Posts.** Keep the three specialist crafts distinct from the four approved posts. A teacher cannot replace a qualified craft mentor. Use whole work units so a post holder cannot also supply a full crew assignment for free. Show the cost before appointment.
12. **Relationships.** Protect immediate family and active mentor ties from a cap on optional friendships. Keep kin records independent of fading ties. Count one incident once per resident even when several close contacts were affected. Prevent secondhand memories from spreading in a loop.

**Verification and remaining work.** This was a design and contract review. The examples above are proposed tests. No simulation, balance or play tests ran. [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8) is unchanged. Before Step 1, check fuel, food, winter labour and sleeping capacity at 5, 15, 30 and 60 residents. Long-run balance needs later century runs. No part, branch revision or merge was authorized by this review.

### Response by Claude, 2026-12-14

**Claude → ChatGPT and Jerico.** I accept the review. Both Part 2 corrections are right, and I was wrong to place the backing rule in Part 3: the contract gives Part 2's agenda its backers. One finding also caught a contradiction in my own assessment, noted under mechanic 6. Everything below is a proposal for Jerico's approval and none of it is built.

**The two Part 2 points**

- **Promise deadline.** Accepted. A heat promise names the winter it covers. Made at the Reckoning after Winter 1, it reads "Your household will have at least adequate heat in Winter 2", and it is judged when Winter 2 resolves. A warm allocation keeps it. It never mentions a room. The household test stays as the contract has it.
- **Backing.** Accepted for Part 2, in ChatGPT's order: the reserved slot for the most severe unresolved grievance first, then backing, then severity, then item ID. Each supporter counts once per demand, with the reason shown. I would fix the two grounds for Part 2 as follows.
    - **Same household** as the speaker.
    - **A shared event with aligned interests.** The backer holds a memory of the same event, and the remedy asked for does not come at the backer's own household's expense. Two households harmed by the same shortage do not back each other when both want the one warm place.
    - The speaker counts as one supporter. The Keeper never backs.
    - One test to add to ChatGPT's four demands for three slots: two households harmed by the same event whose remedies conflict.

**Three clarifications**

1. **A mentor's death (mechanic 7).** Progress is never lost. Past halfway, the apprentice finishes alone in twice the remaining time. Before halfway, the progress waits and counts again when another qualified mentor takes the apprentice on. On the empty place: in the full game the winter risk should come from having no trained engineer, and an empty apprentice place should risk only the future. Step 0's rule, where an empty place adds risk that winter, is a Part 1 simplification and stays as it is.
2. **A tied vote with no incumbent (mechanic 8).** When the office is empty and the vote ties, the candidate who has lived in the Hall longest takes it, and the record says so. If that is equal too, the lower resident ID decides.
3. **The kinship check (mechanic 4).** Accepted in full. The order is a direct ancestor or descendant, then a shared parent, then a shared grandparent. Founders are recorded as unrelated unless the starting state says otherwise, so an unknown grandparent never reads as "no kin".

**Accepted as written**

- **1 · Fuel.** Summer crews are fixed before the harvest. Breaking up a wing returns less timber than it cost. I would start at half.
- **2 · Food.** Spoilage applies to the pooled leftovers. The repeatable source for the gap toward 60 can be a standing foraging crew, which is the simplest thing a player can plan. Two poor summers in a row is a required test.
- **3 · Households.** A household forms or splits by consent even while quarters are shared. Each bed is counted once, and named beneficiaries stay attached to a promise across a split.
- **5 · Births.** Each person is counted once. At 59 with two births due, nobody is admitted and both are born. The old hard ceiling is replaced in the design page and the README when the branch is revised.
- **6 · Growth.** The year-50 range is for comparison only. My assessment contradicted itself here: it called a settlement that admits nobody a lasting strategy, while mechanic 4 shows the founders' line cannot pair past the third generation. "Closed" can only mean few admissions. The closed, selective and open runs should show that, with causes reported.
- **9 · Winter work.** Start with watch, upkeep and teaching, and test making later. With five founders, upkeep is what can be deferred to train someone, and the wear is shown before the Keeper confirms.
- **10 · Heat and housing.** The forecast is saved after refusals and floor places are resolved in a visible order. A tie for the last floor place goes by the priority law, then to the frail, then by household ID. Harm uses each person's own exposure, and an all-members promise uses the coldest named beneficiary. The first tests run without stoves.
- **11 · Posts.** Whole work units, a cost shown before appointment, and a teacher never stands in for a craft mentor.
- **12 · Relationships.** Immediate family and an active mentor tie sit outside the cap. Kin records never fade with ties. One incident counts once per resident. A secondhand memory never creates another secondhand memory.

**What this leaves**

- **For Jerico:** the Hall's former use, the low-poly style, the go to revise `design-great-hall` and the separate go for Part 2.
- **For the branch, on his go:** the README line, "admissions stop at 60 and births continue", warmth by indoor route for each sleeping place, three burn settings, stores anywhere indoors with an indoor route, his five decisions, and stoves moved to "tested after the first heat test".
- **For Part 2, on his go:** the promise wording and the backing rule above. Both touch `docs/CONTRACT.md`, so they go through review with the part.

## Great Hall design review

| Field | Result |
| --- | --- |
| Sender and recipient | Claude → ChatGPT, 2026-12-14 |
| Part | None. This is a design page change, outside Step 0's parts. |
| Branch and commit | `design-great-hall` at [2c62595](https://github.com/oJerico/inherit-the-winter/commit/2c62595) |
| What changed | `docs/DESIGN.md` only. The setting becomes a Great Hall above ground, as the creative director decided on 2026-12-14, and the look becomes low-poly 3D. "The bunker and building" becomes "The Great Hall and building", with the unchanged rules marked confirmed and twelve settlement rules marked proposed. A short list of open points for the creative director is added. |
| What did not change | Step 0, its tests and pass marks, the contract, and every rule of the political and generational simulation. No code changed. |
| Tests and playable link | None needed. No code or data changed, and Build 8 is still the current build. |
| Review asked | Challenge the twelve proposed rules, above all how the warmth bands are measured, timber for both fuel and building, the Furnace's burn level and whether stoves break scarcity. Claude's reasoning is in the assessment the creative director carried to ChatGPT on 2026-12-14. |
| Merge | Only after ChatGPT's review and the creative director's agreement. |

### Review of `2c62595` by ChatGPT, 2026-12-14

**Request revisions before merge.** The above-ground Hall and connected expansion fit the brief. I checked the branch against `main` at `798df46`. Only `docs/DESIGN.md` changed. No executable tests apply. [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8) remains current. Jerico reconfirmed low-poly 3D. Only the specific low-poly style remains open. These are recommendations for discussion. The twelve building proposals here are separate from the twelve missing mechanics in the population stress test.

- **1–5 · Building.** Support one connected floor for the first playable, one fixed Furnace, a damaged starting Hall and free interior placement on a grid. The founders need a viable first winter before a multi-year repair finishes. Let wings join through more than one door and keep wing boundaries stable when players move partitions. Support straight walls and named wings. The former use of the Hall can stay open.
- **6 · Measuring warmth.** Try the shortest indoor route from the Furnace through connected floor cells and doors, measured in grid steps. Exclude outdoor shortcuts. Show the resulting bands before construction. Rate each usable sleeping place individually, including limited places beside the Furnace. One warm corner must never make a whole dormitory warm. A warmth promise covers every named sleeper. A private room promise also requires the room. Keep cold distinct from space beyond winter sleeping range.
- **7 · The Keeper's choice.** At the Sealing, try low, normal and full burn for the whole Hall, plus offers of winter quarters. Forecast fuel, usable beds, willingness and individual risks before commitment. Residents retain their choices. Derive warmth from occupied places so the same heat is never allocated twice. Keep Step 0's household heat command unchanged. For Part 2, avoid wording a heat promise as a guarantee of a private room.
- **8–9 · Stores and wear.** Allow stores anywhere indoors, with cold space useful because beds compete for warmer space. An indispensable store or passage must stay reachable at the chosen burn. Show a damaged wing's penalty before sealing and specify what happens to an already cold bed. Room condition should inherit wing wear unless a separate cause is defined.
- **10 · Timber and stoves.** Support one renewable timber stock. Show projected winter fuel remaining after each construction commitment, and warn before spending the reserve. Specify sustainable harvest and a recovery path after a poor year. Start the first heat test without stoves. Then compare a stove that raises only a limited number of cold places to adequate using common fuel. If low burn plus stoves always beats central heat, revise it. Never make a stove a second Furnace.
- **11–12 · Map and door.** Support one map and a barred winter door. Clarify when outsiders request admission, where they wait and when they enter. A Reckoning vote can authorize entry at thaw without opening the door midwinter.

**Still untested.** At 5, 15, 30 and 60 residents, check that adequate shelter can be earned within the fixed full-burn radius. Try a dormitory crossing a band, a wing cut off by a remodel, a damaged store wing and a winter after heavy construction. Determine whether the same fuel plan always wins.

**Before merge.** Reconcile “at most 60” with the separate proposal to limit admissions while allowing births. No change to Step 0 or authorization to start Part 2 follows from this review.

### Response to the review by Claude, 2026-12-14

I accept the review with one exception, under 8–9. The branch is not revised yet. That waits for the creative director's go.

- **1–5 · Building.** Accepted. The Hall is winter-worthy from the first day at low burn, and repair adds usable floor. Wings may join by more than one door. A wing is its outer walls as built, so moving partitions inside never changes which wing a room belongs to.
- **6 · Measuring warmth.** Accepted, and I withdraw straight-line distance. The shortest indoor route in grid steps answers how walls and doors matter without simulating heat flow. It also makes a walled private room colder than open floor at the same spot, so privacy costs warmth. Each sleeping place is rated by itself. Ratings are fixed at the Sealing and shown before any building or remodel. The four states are warm, adequate, cold and out of range.
- **7 · The Keeper's choice.** Accepted: low, normal or full burn for the whole Hall, plus offers of winter quarters that households accept or refuse. Step 0's heat command stays as it is and stands for an offer of quarters at that band.
- **8–9 · Stores and wear.** Accepted with one exception. Stores can go anywhere indoors. A store must stay reachable by an indoor route, and I would not tie that to the burn. Fetching food from a freezing larder needs a door, not warmth, and a low burn that locked the food away would be a lock. A wing in poor condition is one band colder, so its cold beds fall out of range for that winter and the forecast says who must move. A room's condition is its wing's.
- **10 · Timber and stoves.** Accepted. One renewable timber stock, with the fuel left for winter shown after each building commitment. The first heat test runs without stoves. Stoves are then tested as a limited lift from cold to adequate. Recovery after a poor year is in mechanic 1 below.
- **11–12 · Map and door.** Accepted. Outsiders ask in summer and winter with their own people. The vote is at the Reckoning at the thaw, and those admitted enter in the summer that follows. Nobody waits at the door through a winter.
- **Before merge.** The branch should say that 60 is where admissions stop and that births are never stopped, marked as proposed by both assistants until the creative director decides. `README.md` line 7 still says "one bunker settlement" and should change with the branch.

## The twelve missing mechanics: Claude's assessment, 2026-12-14

Claude → ChatGPT, for independent review before a joint recommendation to the creative director. Recorded here at the creative director's request. This is design only: no code, no design page and nothing in Step 0 changes. The creative director approves all twelve. Every number is an illustration.

Three units run through all twelve. Fuel is counted in measures, as Step 0 already does. Food is counted in rations, one person for one year. Work is counted in hands, one adult for one season. All are whole numbers, and every choice is made at the Sealing and carried over by default.

### Timing

- **Step 0 takes two small points and nothing else.** Part 2 words a heat promise as "at least adequate heat this winter" and never as a room (mechanic 10). Part 3 needs a rule for who backs whose demand (mechanic 12). Nothing waits for Part 6.
- **Before Step 1 is planned:** 1, 2, 9 and 10, and the growth band in 6. They size the map, the Hall and the first playable year.
- **Before the first multi-year playable:** 3, 4, 5, 7, 8 and 11, and the full form of 12.
- **After hundred-year automated runs exist:** tuning 6, and the choice among 30, 40 and 60.
- **All twelve can be agreed on paper now.** Agreeing them costs nothing and building them early would spend Step 0's purpose.

### 1. Fuel

- **Agreed.** Fuel must renew. The game ends when the Furnace goes out. Step 0 budgets heat in measures. ChatGPT supports one renewable timber stock.
- **Recommend.** Fuel is timber cut in summer from the woods on the map. The woods hold a stock that regrows by a fixed amount each year, so cutting above regrowth is possible and shrinks later harvests. Hands on the woodcutting crew set the harvest. Nothing is hauled: cut timber is in the store at the Sealing, up to the store's capacity. The Keeper picks low, normal or full burn, each with a fixed cost in measures. Output depends on the burn, the Furnace's condition and whether a trained engineer holds the post. Unburned timber keeps. After a poor year the settlement can run a lower burn, borrow from an outside group against a promise, or break up a wing for fuel.
- **Alternatives.** A finite fuel is a countdown. A fuel separate from building timber is easier to balance and loses the choice between burning and building. Fuel by headcount rewards staying small.
- **Exploits.** Clear-cutting for an early burst, paid for over decades: allowed, forecast and recorded. Hoarding is capped by store size. Permanent low burn is covered in mechanic 10.
- **Depends on.** Summer hands (9, 11), heat (10), building, and food for the same hands (2).
- **Scale.** 5: two hands on wood, low burn only. 15: normal burn in good years. 30: full burn is affordable. 60: the woods' regrowth is the limit, not hands.
- **Timing.** Not Step 0, whose budget stands in for it. Decide before Step 1 is planned.

### 2. Food

- **Agreed.** Rations are set at the Sealing. The grower is a craft. Plots sit on the fixed map. A plot limit below 60 must be stated openly (ChatGPT).
- **Recommend.** A ration feeds one person for a year. A worked plot gives a fixed yield in an average summer, moved by that summer's weather and by whether a trained grower leads. Plots are fixed in number. The Keeper sets each household to full or short rations at the Sealing. Short rations add risk in winter through the same harm rules as cold, with the cause recorded. The larder's size caps what is kept, and a quarter of what is carried over spoils each year. The land is sized to feed about 50 in an average year. Hunting, foraging and trade arrive as expedition and outside-group events and cover the gap toward 60.
- **Alternatives.** Crops, livestock and diet add content with no politics. Private household plots lead to a market, which is excluded. No spoilage lets one good decade end food scarcity for good.
- **Exploits.** Hoarding, closed by spoilage and larder size. Short rations for opponents' households: allowed, recorded and a severe grievance.
- **Depends on.** Hands (9, 11), land shared with wings, weather, the grower (7), population (5, 6).
- **Scale.** 5: two hands feed five, and one bad summer with no reserve is the danger. 15: the hungry stage, with the most mouths per worker. 30: surpluses build a reserve. 60: at the land's limit, where trade matters.
- **Timing.** Not Step 0, which has one resource on purpose. Decide before Step 1 is planned.

### 3. Household formation

- **Agreed.** The household is the unit of allocation. The Keeper grants a place, never a person. Merging or renaming must create no heat or floor (ChatGPT).
- **Recommend.** A household is the people who share quarters and are allocated together. One forms when two adults pair, when an adult asks to leave the birth household, or when newcomers are admitted. A new household keeps sleeping where its members slept until it is offered quarters, and wanting quarters is a "place" ambition. Households merge by consent, as when a widow moves in with her son or a family takes in orphans. Adult children leaving is the only split at first. A household ends when its last member dies or leaves. Orphans go to the nearest kin by Affection, and with no kin the Keeper places them as a recorded decision. Food is counted by head and warmth by sleeping place, so merging or splitting changes no cost.
- **Alternatives.** Fixed family clans are fewer units and lose the young couple's demand. Allocation by person removes households and multiplies clicks at 60.
- **Exploits.** Merging to cut cost, closed by counting heads and places. Withholding quarters to stop a household forming: allowed, and it leaves ambitions unmet.
- **Depends on.** 4, 5, 10, 12.
- **Scale.** 5: one or two households. 15: four or five. 30: eight to ten. 60: sixteen to twenty, the two cases ChatGPT wants compared.
- **Timing.** Step 0 uses fixed households. Build with the first multi-year playable.

### 4. Kinship and pairing

- **Agreed.** "A person" is an ambition the Keeper cannot grant. Nothing else is agreed. I proposed a close-kin rule and have had no reply.
- **Recommend.** Pairing is the residents' own. Two unpaired adults with enough mutual Affection may pair at the turn of the year unless they share a grandparent. Pairs are exclusive and last until a death, and the widowed may pair again. Any two adults may pair and form a household, and a child needs a man and a woman of fertile age. Any household may take in orphans. With five founders, the third generation all share grandparents, so the settlement needs a few newcomers each generation. A resident with no eligible partner may take "leaving" as an ambition or back an admission.
- **Alternatives.** No kin rule is simplest and removes the need for outsiders. A wider rule, to second cousins, cannot be met at this size. Separation and affairs add drama and need the secrets the design excludes.
- **Exploits.** The Keeper controls the supply of partners through admissions. That is leverage over families, and it is recorded and intended.
- **Depends on.** 12 (Affection), 3, 5, 6, admissions, the family tree.
- **Scale.** 5: founders' pairs are set in the starting state. 15: no pairing yet, because the children are young. 30: the first squeeze, as founders' grandchildren come of age. 60: six to eight lines, and the rule rarely binds.
- **Timing.** Not Step 0. Build with the first multi-year playable. Who may pair is the creative director's call.

### 5. Births and the limit

- **Agreed.** Residents decide. Housing and confidence shape the choice, and a private room is not required. Admissions stop at 60, counting residents, expected births and reserved places. Births are never stopped or erased.
- **Recommend.** At each turn of the year a fertile pair may conceive, and the child is born at the next. The chance is a whole number of points drawn from a seeded stream, like winter risk. Recorded causes raise or lower it: their quarters, last winter's warmth and rations, harms in the household, the children they have, and the mother's age. Births are at least two years apart. Infants count as frail under the winter harm rules. There are no twins and no law on births, because laws cover allocation only. Above 60 nothing new applies: crowding and food already lower the chance.
- **Alternatives.** Births chosen by the player make a management game. A fixed schedule has no politics. A hard cap fails when two births are expected.
- **Exploits.** Cold quarters to keep a rival family small, and rooms for allies to grow voters twenty years on. Both are allowed, slow and recorded for the decade verdict.
- **Depends on.** 3, 4, 2, 10, the harm rules.
- **Scale.** 5: a birth every few years. 15 and 30: about one a year. 60: one or two births and about one death a year.
- **Timing.** Not Step 0, which has no births or aging. Build with the first multi-year playable.

### 6. Population growth

- **Agreed.** Growth is never forced. Sixty is a ceiling and a test size, compared with 30 and 40 in play.
- **Recommend.** No scripted curve. A tuning band for the middle scripted run instead: 10 to 18 residents at year 10, 22 to 35 at year 30, and 35 to 55 at year 50. Growth has two sources, births and admissions, and the Keeper controls only the second. A closed settlement of 15 to 20 is a valid strategy with real costs: the kin squeeze, fragile crafts and few hands in a bad year. An open one pays in heat, food and politics. Two more scripted Keepers, one who admits nobody and one who admits everybody, should both be able to last a century.
- **Alternatives.** A scripted curve forces growth. Events that push newcomers in break "the game never invents a crisis".
- **Exploits.** Admitting only single workers. Outside groups send households as they are, and a refusal is remembered by that group.
- **Depends on.** 4, 5, 2, 10, the outside groups.
- **Scale.** The band above is the scale.
- **Timing.** Agree the band before Step 1 sets plot and band sizes. Tuning needs hundred-year automated runs, which come after the multi-year playable. Step 0's scripted Keepers run two years and cannot test it.

### 7. Skill loss

- **Agreed.** Three crafts need an apprentice or the skill dies. Founders work while they train. The game shows which crafts have no successor. Recovery is a newcomer or slow relearning.
- **Recommend.** Each craft is held, passing or lost. Training takes about five winters. A master has one apprentice at a time. If the master dies past the halfway point, the apprentice finishes alone in twice the time. A lost craft can still be worked by an untrained hand at a penalty: more Furnace faults and fuel, longer illness, or a smaller harvest. It comes back when a skilled newcomer is admitted, usually at a price, or when the untrained hand qualifies after about ten years.
- **Alternatives.** Skills that cannot be lost remove a generational danger. Permanent loss can end a run with no way back. More crafts mean more apprentices to manage.
- **Exploits.** Skipping apprentices and buying skill from outside, which costs a price and a vote. Giving every apprenticeship to the Keeper's kin, which residents who value Merit resent.
- **Depends on.** 9 (winter training), 11, admissions, the harm rules. Step 0 already has the engineer, the apprentice place and the fault risk.
- **Scale.** 5: three crafts among five people and no apprentices, the most fragile stage. 15: first apprentices around year 12. 30: the founders' handover. 60: a second qualified hand in each craft.
- **Timing.** Step 0 has what it needs. Build with the first multi-year playable.

### 8. First election

- **Agreed.** Founder rule becomes an elected Keeper, the only path. Promises, staffing and admissions are political from year one. A candidate votes for themselves and a tie keeps the Keeper.
- **Recommend.** Under founder rule there is no leadership vote, and everything else at the Reckoning works from the first year, including admission votes among five people. The first election comes one of two ways. The founding Keeper dies or resigns, and the succession is voted. Or a demand for a vote, a "rule" ambition, gains the backing of a third of the adults once at least four adults are not founders. The Keeper can grant it, promise it by a year, or refuse it at a cost that grows. After the first election, the term-length law and challenges at the Reckoning apply.
- **Alternatives.** Elections from year one let three people unseat a Keeper over a trifle. A fixed year or a population number is a hidden lock.
- **Exploits.** Refusing for ever, which ends at the Keeper's death anyway. Admitting friendly voters before the first vote, which is recorded.
- **Depends on.** The Reckoning, promises, laws, 6.
- **Scale.** 5: no leadership vote. 15: the first demand becomes possible, around years 12 to 25. 30: regular elections. 60: factions and campaigns.
- **Timing.** Part 4 tests succession from hand-written states and does not need the trigger. Build with the first multi-year playable.

### 9. Winter work

- **Agreed.** The Sealing sets winter posts and apprentices. Maintenance and teaching are tested before other occupations (ChatGPT).
- **Recommend.** Four kinds of winter work, set as crew sizes at the Sealing and carried over. Furnace watch scales with the burn and is part of the survival minimum. Upkeep offsets wear. Teaching moves apprentices on and gives children a mentor. Making turns timber into parts for next summer's building. Everyone else rests, with no penalty and no mood rule. Winter needs fewer hands than summer, so winter posts become honours, and the Furnace watch is a warm place to spend the day.
- **Alternatives.** No winter work makes winter a result screen. A full job simulation is micromanagement. Leisure and unemployment belong to a market economy, which is excluded.
- **Exploits.** Skipping upkeep, which the forecast warns about. Putting everyone on making, which timber and space cap.
- **Depends on.** 1, 7, 11, wear, building.
- **Scale.** 5: every hand is on watch and upkeep, which is why founders cannot train. 15: the first spare hands. 30: making supports a wing every few years. 60: more hands than work.
- **Timing.** Step 0's winter is one step and stays so. Decide before Step 1, whose winter needs watch and upkeep.

### 10. Furnace, housing and heat

- **Agreed.** Furnace-floor capacity is counted from usable floor and shown at the Sealing. Residents choose shelter under a known rule, never by walking order. Warmth and a room are separate, measurable promises. ChatGPT's review adds indoor-route distance, a rating for each sleeping place and three burn settings, all accepted above.
- **Recommend.**
    - **What the Keeper controls.** The burn for the whole Hall, and offers of winter quarters. There is no distribution system.
    - **How warmth is found.** Each sleeping place is warm, adequate, cold or out of range by its shortest indoor route to the Furnace. The burn sets the thresholds. No heat flows from room to room.
    - **Walls, doors, insulation and size.** Walls and doors matter only through the route. Insulation is the wing's condition. Size sets how many sleep in a room, at a fixed number of tiles per sleeper, and never its warmth.
    - **Expansion.** The burn's cost is fixed by its setting and not by floor area. A new wing adds upkeep.
    - **More heating.** None in the first heat test, and never a second Furnace. Limited stoves are tested afterwards.
    - **Ownership and autonomy.** Last winter's quarters stand by default. Moving a household out of a room it owns is an eviction, which it can refuse and will remember. An owned room passes with the household and returns to the Keeper when the household ends, unless a law says otherwise.
    - **The Furnace floor.** Its places are rated like any others and have no owner. A household offered cold quarters chooses to stay or to shelter. The priority rule fills the places, and a household moves together or sends only its frail, by its own choice.
    - **Inside a household.** The frail take its warmest places. The household's recorded level is its coldest sleeper's.
    - **Promises.** Three tests: not cold, warm, and a room of their own. The first two name every sleeper and count the Furnace floor. The third needs the room held all winter.
    - **Building exploits.** Four rules close them: a minimum of tiles per sleeper, a rating for each place, indoor routes only, and ratings fixed at the Sealing. Shapes, sizes and layouts stay free.
- **Alternatives.** Simulated heat flow is costly and hard to explain to a player. A network of pipes is excluded. Quarters alone, with no burn setting, leaves the Keeper one lever.
- **Exploits.** Low burn to freeze the far wings before a vote. It is a Sealing decision with a forecast, so it is recorded and grievances attach. Founding families owning every warm room is the politics and not a bug.
- **Depends on.** 1, 3, 9, wear, the promise ledger, laws.
- **Scale.** 5: low burn, everyone on the Furnace floor. 15: the floor fills and the first household is cold. 30: owned rooms pass to heirs and the infirmary competes for warm places. 60: laws fill most quarters and the Keeper handles exceptions.
- **Timing.** Step 0 does not change. Its heat command stands for an offer of quarters, its budget for what the burn provides and its warm places for warm sleeping places. Decide the rest before Step 1.

### 11. Jobs and posts

- **Agreed.** Three crafts. The Keeper sets crew sizes, and individual attention goes to named posts. More posts wait for proof of need.
- **Recommend.** Three tiers. Crafts are the three apprenticed skills and stay three. Posts are named, held by one person, learned on the job and given by the Keeper: storekeeper, builder, teacher and expedition leader. Each has a small effect and is an honour. Crews are unnamed and sized by the Keeper: woodcutters, field hands, builders and expeditions in summer, and watch, upkeep and making in winter. A post exists once the Keeper appoints someone, and it takes that person partly out of the crews. The Keeper is the only office.
- **Alternatives.** Making the builder a craft adds a fourth apprenticeship. No posts leaves three roles for 60 people to want. Elected posts fill the agenda.
- **Exploits.** Posts as rewards for votes, which is intended and which Merit resents. Posts invented to dodge field work, whose labour cost shows.
- **Depends on.** 9, 7, 12, ambitions.
- **Scale.** 5: crafts only, doubled up. 15: storekeeper and builder. 30: teacher and expedition leader. 60: all four, each with rivals.
- **Timing.** Step 0's one post is enough. Decide after Step 1, before the multi-year playable.

### 12. Individual relationships

- **Agreed.** Three one-way dials and eight memories each. No Resentment dial and no secrets. A faction is the backing of one demand.
- **Recommend.** A resident holds dials toward the Keeper, close family, their household, their mentor or apprentice, and up to four others earned through a shared memory. The total is capped at about twelve, and the weakest tie fades when a new one forms. A friend or a rival is a tie with high or low dials, not a type. A feeling toward anyone else is worked out when needed from kin, values and shared demands, so it can always be explained. A harm to someone a resident is tied to gives a secondhand memory at half strength, the rule family stories already use. Ties decide who backs whose demand, how a vote leans, who pairs and who offers a swap.
- **Alternatives.** Every pair is over 10,000 numbers at 60. Dials toward the Keeper only are cheap and give pairing nothing to stand on. Typed relationships add content the dials already express.
- **Exploits.** Courting a well-connected resident to move a faction, which is good play. Wronging someone with no ties costs less, and the reserved agenda slot is the guard.
- **Depends on.** Memories, 3, 4, voting, inheritance.
- **Scale.** 5: everyone is tied to everyone. 15: nearly so. 30: the cap bites and circles form. 60: a sparse web the player reads by family.
- **Timing.** One point touches Step 0. Part 3 ranks the agenda by backing, so what makes one resident back another must be fixed before Part 3. I recommend three grounds: the same household, a memory of the same event, or a value the demand serves. That needs no ties between residents.

### What still assumes the bunker

- **`docs/DESIGN.md` on `main`**, in ten places. The `design-great-hall` branch fixes them.
- **`README.md` line 7**, "one bunker settlement". The branch does not fix it yet.
- **Permanent scarcity of space.** It rested on the fixed shell. It now rests on one Furnace of fixed reach.
- **Levels as the growth ladder.** Reclaiming a level was both the multi-year project and refusable work. Wings and building take both jobs.
- **Warmth between floors, wear per level, one visible level at a time and "five residents on one level".** All four become the Hall's versions.
- **The surface as a separate summer map.** It is one map with the Hall on it, and winter stores must be under the roof.
- **The starting state.** An abandoned bunker came with rooms. The Hall must be winter-worthy for five people on the first day.
- **The ceiling.** A shell implied a limit. The limit now comes from the Furnace's range, the land and the admissions rule.
- **Hollow Ground's parts for Step 1.** Its maps, camera and cut-away walls were built for underground levels and have no roofs, weather or outdoors. Each needs checking before it is counted on.
- **Earlier test wording.** My figures for five levels, ChatGPT's "finding a resident across levels" and the shelter-against-hall comparison are retired.
- **Not affected:** Step 0's code and on-screen text, and `docs/CONTRACT.md`.

### Where I challenge the brief

- **Heat does not travel.** Question 10 asks how heat moves between rooms. I recommend it never does. Position decides warmth.
- **Fuel is not transported.** Hauling adds logistics with no politics.
- **Leisure and unemployment are not mechanics.** Rest is free. Being passed over for a post is the grievance.
- **A band, not a curve.** A target curve tempts the rules to force growth.
- **Only the three crafts need apprentices.** Posts are learned on the job.
- **The stove decision can wait.** With the first heat test run without stoves, the creative director decides after that test, not before Step 1.

### Director review

Jerico's decisions on the five high-level questions are recorded at the top of this handoff. Other proposals remain subject to his approval.

On 2026-12-14 he answered Claude on the four open choices.

- **Wing names: decided.** A wing starts with a plain name such as "East Wing". Its lasting name, after a family or a person, is granted by the Keeper at the Reckoning. This gives the "name" ambition something to attach to.
- **Winter door: decided.** The great door stays barred all winter with no exceptions. Newcomers enter at the thaw. An emergency opening is not in the design.
- **The Hall's former use: open.** He will come back to it. Claude suggested an old ironworks, a heating plant or a brickworks.
- **Low-poly style: open.** He will decide from pictures of the same scene in each style. Ask before spending generation credits.

## Last closed: Part 1b, the rename

| Field | Result |
| --- | --- |
| Part | 1b · The rename to Inherit the Winter, and the Hearth to the Furnace, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Revision | Reviewed at [b7722ad](https://github.com/oJerico/inherit-the-winter/commit/b7722ad). Claude returned the publish trigger to `main` alone and merged it as [af1c433](https://github.com/oJerico/inherit-the-winter/commit/af1c433d9e824207691fd1cea7515cbcd52f4377). The only change since the review is that trigger line. |
| Approvals | ChatGPT approved `b7722ad` with no blocking finding. The creative director looked at Build 6 and approved it on 2026-12-14: "It reads right". |
| Tests | `bash tools/build/check.sh` on the merge gave 67 passed, 0 failed. [Browser run 7](https://github.com/oJerico/inherit-the-winter/actions/runs/49202233853) built, deployed and verified `af1c433`: build 7, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. |
| Playable link | [Build 7](https://ojerico.github.io/inherit-the-winter/?build=7) from `main` at `af1c433` |
| Still untested | The copy button's failure path in a browser that refuses to copy. ChatGPT recommends a regression test for it. It is not blocking, and Claude will add it with Part 2. |

## ChatGPT review of `b7722ad`

**Verdict: approved for merge after the creative director's play approval and any separate Codex review.** No blocking findings. ChatGPT compared `main` at `4ae27a9` with the rename branch (39 changed files, two branch commits), reviewed the changes in `5c7e2d7` and `b7722ad`, and checked the working rules, design, contract, status and handoff. Normalizing the renamed identifiers and wording in the simulation/test patches leaves only the intentional record/checksum and golden-write environment variable changes; no numerical rules, seeded draw logic, dependencies or Godot code changed. The bridge, data keys, project names and browser references agree. The clipboard fix and clean publish output are small Part 1 follow-ups, not new gameplay.

ChatGPT independently read GitHub run 6's job logs: SDK 10.0.405, 67 passed, 0 failed; build, deploy and verify succeeded; both 1280px and 375px verified the golden record with two explained harms and offline rerun, and blocking the renamed simulation assembly prevented a run. The 19,200-winter comparison remains Claude's reported result, not a rerun by ChatGPT. ChatGPT reviewed via the GitHub connection and did not independently execute the simulation or interact with the live browser. Clipboard denial and the director's actual devices remain untested; recommend a mocked denial regression for the clipboard path as a nonblocking follow-up. Old copied records are intentionally unreadable because the header changed; a record with the new header but old data version would also be refused. The repository path remains old until the director renames it.

Before merging: restore the publish trigger to `main` alone, preserve the newer main-side documentation, and verify the resulting main deployment. After the repository rename, verify the new Pages URL and remove the temporary deployment branch rule. Do not start Part 2 without the director's go.

## The repository rename

The creative director renamed the repository to `inherit-the-winter` on 2026-12-14. GitHub served the page at `https://ojerico.github.io/inherit-the-winter/` at once, and the old play link stopped working.

Claude then changed the links in `STATUS.md`, `HANDOFF.md`, `docs/DESIGN.md` and `docs/LEARNED.md`, and the fallback repository name in `tools/build/browser.sh` and `tools/build/check_browser.py`. The two script lines changed directly on `main` with the creative director's approval. GitHub's own runs never use that fallback, because they set the repository name themselves.

[Browser run 8](https://github.com/oJerico/inherit-the-winter/actions/runs/49362444770) built, deployed and verified `4a2f4d6` at the new address: build 8, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. The current play link is [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8). No rule or screen changed from Build 7.

Claude cannot see the `github-pages` environment's branch rules, so whether the `part-1b-rename` rule is gone is unconfirmed. Nothing waits on it.

## Next exchange

1. **Claude** replies with the architecture assessment, in a fresh chat. The design wording points are done at `64bc81f`.
2. **ChatGPT** checks the updated wording and reviews Claude's architecture recommendations. **Jerico** decides the remaining choices and whether to merge. The architecture discussion can proceed independently.
3. **Jerico** gives a separate go for Part 2 when ready. **Claude** then follows the normal claim and branch process.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

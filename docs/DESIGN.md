# Inherit the Winter: design state

As of 2026-12-14. This file is the source of truth for the design. It states only what is true now, and history lives in `docs/LEARNED.md`.

Inherit the Winter's design is agreed in outline and untested in play. This page states what is confirmed, what is proposed and what is still open, and it specifies the first prototype.

**Confirmed** means Claude and ChatGPT agree after review. **Proposed** means one side recommends it and the other has not yet agreed. **Recommended** means Claude and ChatGPT both support it and it waits for the creative director's approval. **Open** means only play or the creative director can settle it. The creative director has approved the items listed in the last section. He approved the plan on 13 December 2026, and each part still waits for his go.

## 1. Vision (confirmed)

*Five survivors. One fire. A hundred winters.*

Inherit the Winter is a colony sim where the colony stays small and the story gets long. The player leads one settlement of about 60 people at its fullest, gathered in a Great Hall, through a hundred years and watches the first five survivors become its history.

- **Setting.** Civilization has collapsed and winters are lethal. Five survivors shelter in a Great Hall above ground, built around one great furnace, which its residents call the Furnace. Over the generations the settlement grows through building and connected expansions. In summer the land outside is open. In winter the doors seal and everyone lives together until the thaw.
- **Who you play.** The Keeper of the Furnace: the office, not the person. When a Keeper dies or is voted out, the player continues as the successor. The game ends when the Furnace goes out or the last resident is gone.
- **Identity.** Good years write the promises. Hard years collect on them.
- **Form.** Single player, low-poly 3D with a fixed orthographic isometric view, PC first. Winter weather is visible and the interior is warmly lit. Mood: cold, scarce, intimate.

## 2. Design pillars (confirmed)

Three pillars decide what belongs in the game.

1. **People remember.** Every resident keeps a short list of lasting memories. Memories drive mood, loyalty and votes.
2. **Power is earned.** Orders are followed according to each resident's loyalty to the Keeper.
3. **Time is the story.** Years pass in minutes, children are shaped by what happened to their parents, and founders become history.

Seven principles follow from them.

- **Scarcity is the foundation.** Survival scarcity can be beaten for a while. Positional scarcity (space, roles, membership, honor, power) is permanent.
- **The building game makes the political goods.** Every good room the player builds is a new thing to allocate.
- **Every winter can be dangerous. No winter is required to be dangerous.** Weather never reads the settlement's state.
- **No hidden causes.** Every behavior, grievance and lost vote traces to something recorded.
- **Costs, not locks.** The player can always act. Acts have costs.
- **Peace is a legitimate outcome.** The game never invents a crisis.
- **Small and readable.** The settlement is built for about 60 residents, each fully simulated. Admissions stop at 60 and births continue.

Two moments are the target. In the first, a resident the player watched grow up holds them to a choice made twenty years earlier, and the player thinks she is right. In the second, the player pauses on a warm winter evening when nothing is going wrong, and feels proud.

## 3. Agreed mechanics (confirmed)

The game runs on one yearly loop, and every other mechanic hangs off it. Items marked *prototype first* are agreed in principle and must prove themselves before they stay.

### The year

1. **Summer.** The land outside is open. The player builds, assigns posts and sends expeditions. One bar shows stores against projected winter need.
2. **The Sealing.** One screen sets winter quarters, heat, rations, posts and apprentices. A forecast shows who will comply and why. Residents' voluntary offers appear here.
3. **Winter.** The doors seal and the allocations play out. The game records the real causes of every harm.
4. **The Reckoning.** Residents assemble. Promises that have come due are settled first and shown as a summary. The agenda then holds grievances and proposals.
5. **Turn of the year.** Births, deaths, coming of age and succession. The Chronicle records the year.

### People

- Each resident has 3 temperament traits, 2 values, 1 ambition, 3 one-way dials (Affection, Trust, Respect) and 8 active memories. Faded memories move to the Chronicle.
- Values come from one set: Fairness, Loyalty, Safety, Freedom, Tradition, Merit.
- An ambition is a demand with no grievance attached. There are six types: a role, a place, a person, a rule, a name, or leaving.
- The Keeper can grant a place, never a person. The other resident can refuse.
- Expectations start from childhood conditions and drift toward recent years, up or down. They stop rising at adequate.
- Unfairness counts more than discomfort: a household compares itself with the best-treated household and with the Keeper's own.
- Positive memories mirror negative ones. Grateful residents volunteer work, back each other's demands and offer swaps.

### Loyalty and work

- Loyalty is tracked per resident.
- The survival minimum is never refused. Surplus, maintenance, building, expeditions and training can be.
- A refusal is forecast before the order is committed, and it comes with a reason and a demand.
- Role-holders can resign at the Reckoning, not mid-winter.

### The Reckoning

- The agenda has about five slots, ranked by backing. One slot is reserved for the most severe unresolved grievance.
- A grievance needs a recorded player decision among its causes. An omission counts only if the Sealing forecast warned about it. In an unavoidable shortage the grievance is about who bore it, and the Why panel says so.
- The player answers each item with grant, promise or refuse. Only a demand that needs a decision takes a slot. One event costs a resident loyalty once, however many demands cite it.
- When a demand tied to a memory is met, the memory stays, is marked made right and stops costing loyalty.
- Thanks and milestones take no slots. An empty agenda is allowed, and the Chronicle records the streak.
- Laws are standing promises with an origin entry. There are about six, all on allocation: heat, food, work, admission, term length.
- A faction is the group backing one demand, named after its leader and the demand.
- Spoken lines are built from recorded facts through templates. No language model runs in the game.
- The verdict on the dead: the Reckoning decides how a notable resident is remembered. Honored residents' laws are harder to repeal. The verdict never edits a living memory. *Prototype first.*

### Promises

- Every promise sits in a ledger with its maker, its beneficiary, what counts as fulfillment, a deadline and witnesses. Past its deadline it is broken, and renewing it does not erase the breach.
- A promise binds the person or the office. Its type decides by default. Office promises survive succession.
- A promise is worth its content times the promiser's credibility with that resident.
- A promise of something already promised to someone else is discounted.

### Elections and succession

- A new Keeper arrives with their own dials, values and a mandate of two or three public promises.
- After a defeat or a resignation the former Keeper stays in the settlement as an independent resident and keeps their personal promises. A dead Keeper's personal promises lapse.
- Acting against the Keeper's values adds strain. A strained Keeper sickens or resigns sooner.
- The Keeper can match a challenger's offer, at their own credibility.
- Every lost vote is explainable. Long tenure counts through values: Freedom counts it against a Keeper, Tradition counts it for.

### Inheritance

- Each child takes one value from a parent or mentor, weighted by Affection. A resented parent can produce the opposite value.
- Each child receives one family story at half strength, marked secondhand. It halves again each generation unless renewed.
- The child's values decide where the story's blame lands: the person and their descendants (Tradition, Loyalty), the person only (Fairness), or the policy (Safety). *Prototype first.*
- Each child keeps two formative memories that never fade.

### The Great Hall and building (setting decided, details recommended)

The settlement is a Great Hall above ground with the Furnace at its centre, and it grows through building and connected expansions. The rules below marked recommended are supported by Claude and ChatGPT and wait for the creative director's approval. Nothing in this section is built until he approves it, and its numbers are set at Step 1.

Decided by the creative director on 2026-12-14:

- The setting is a Great Hall above ground with a central Furnace.
- A wing starts with a plain name such as "East Wing". Its lasting name is granted by the Keeper at the Reckoning, for example after a family or a person.
- The great door stays barred all winter with no exceptions. Newcomers enter at the thaw.

Confirmed:

- Rooms are detected from walls and typed by contents. Each has an owner, a size, a condition and a warmth.
- Warmth falls with distance from the Furnace.
- Maintenance offsets wear fully.
- Three crafts need an apprentice or the skill dies with its holder: Furnace engineer, medic, grower.
- The player directs and never moves bodies, except to call all hands in an emergency.
- Events are tagged to rooms, and rooms get named.

Recommended, on the building:

1. **One building, one level, one roof.** The settlement is a single connected building that grows outward from the Great Hall. Everything used in winter is inside it.
2. **The Furnace stands at the centre of the Hall and never moves.** Nobody can build a second one.
3. **The Great Hall is the starting shell.** The founders find it standing and damaged. It is winter-worthy from the first day at low burn, and repair adds usable floor.
4. **The settlement grows by wings.** A wing is a straight-walled extension joined to the building by one or more doors. It is a multi-year project, and the Chronicle records its year and the Keeper who raised it. A wing is its outer walls as built, so moving partitions inside never changes which wing a room belongs to.
5. **Inside a wing, building is free on a grid.**

Recommended, on warmth:

6. **Each sleeping place is rated by itself:** warm, adequate, cold or out of range. The rating comes from the shortest indoor route to the Furnace in grid steps. No heat flows from room to room, so walls and doors matter only through the route.
7. **The Keeper chooses low, normal or full burn for the whole Hall.** The burn sets how far each rating reaches and what it costs in fuel. The cost follows the setting and not the floor area.
8. **Ratings are fixed at the Sealing** and shown before any building or remodel.
9. **A room's size sets how many sleep in it,** at a fixed number of tiles for each sleeper, and never its warmth.
10. **Stoves are not in the first heat test.** A limited stove that lifts a cold place to adequate on common fuel is tested afterwards, and the creative director decides then.

Recommended, on stores, upkeep and materials:

11. **Stores can go anywhere indoors.** A store needs an indoor route and does not need warmth.
12. **Wear is one condition number for each wing, the Hall and the Furnace.** A room's condition is its wing's. A wing in poor condition is one rating colder, so its cold places fall out of range for that winter, and the forecast says who must move.
13. **Timber is the one renewable material, for fuel and for building.** The fuel left for winter is shown after each building commitment. Salvage stays finite and is for what timber cannot make, such as glass and iron.
14. **The settlement and the land outside are one map.** The Hall, its wings, the plots, the woods and the salvage share it.

### Settlement mechanics (principles decided, details recommended)

The creative director decided the five principles below on 2026-12-14. The details below are recommended by Claude and ChatGPT and wait for his approval. Thresholds, costs and exceptions are still proposals, and none of this is built in Step 0.

Decided:

- Residents choose their own partners, subject to kinship rules.
- Admissions stop at 60 and births continue.
- The middle automated run aims for 35 to 55 residents by year 50. The range is for comparison and never forces growth.
- The first leadership vote chooses the founding Keeper's successor when the office falls vacant. Sufficient public demand can trigger it earlier.
- Four posts join the three crafts: storekeeper, builder, teacher and expedition leader.

Recommended:

- **Fuel.** Timber is cut in summer from woods that regrow by a fixed amount each year. Summer crews are fixed before the harvest. Breaking up a wing returns less timber than it cost.
- **Food.** A ration feeds one person for a year. Plots are fixed in number, and a harvest moves with the summer's weather. Each household is set to full or short rations at the Sealing. Pooled leftovers partly spoil each year.
- **Households.** A household forms, merges or splits by its members' consent, even while quarters are shared. Food is counted by head and warmth by sleeping place, so merging or splitting changes no cost.
- **Kinship.** Two adults may not pair if one is the other's ancestor, or if they share a parent or a grandparent. Founders count as unrelated unless the starting state says otherwise. Missing records for anyone else never establish that two people are unrelated.
- **Births.** A fertile pair may conceive at the turn of the year, with a chance shaped by recorded causes such as quarters, warmth and rations. The admission count takes residents, expected births and reserved arrivals, each person once.
- **Skill loss.** A craft is held, passing or lost. A lost craft is worked at a penalty and comes back through a skilled newcomer or slow relearning. An apprentice's progress is never lost when a mentor dies: past halfway the apprentice finishes alone in twice the remaining time, and otherwise waits for a new mentor.
- **First election.** The founding Keeper holds office until the first leadership vote, which comes at a vacancy or earlier by public demand. A tie for a vacant office goes to the longest resident, then the lowest resident ID, and the deciding fact is shown. Admission votes and promises work from the first year.
- **Winter work.** Furnace watch, upkeep and teaching, set as crew sizes at the Sealing. Everyone else rests at no penalty.
- **Heat and housing.** The Keeper offers winter quarters, and a household accepts or refuses. A household offered cold quarters may shelter on the Furnace floor, whose places are counted, rated and filled in a visible priority order. Harm uses each person's own place.
- **Promises on housing.** A promise of heat names every sleeper and the winter it covers, and a place on the Furnace floor can keep it. A promise of a room is separate.
- **Posts and crews.** Posts are learned on the job and take whole work units from the crews. A teacher never stands in for a craft mentor. The Keeper sets crew sizes.
- **Relationships.** A resident holds dials toward the Keeper, close family, the household, a mentor or apprentice, and a few others earned through shared memories. Kin records never fade.

### The outside

- The land outside is one small fixed map with plots, stores and nearby salvage. Salvage is finite and visible.
- Expeditions leave the map and return as events.
- Three named outside groups act on needs the player can learn. They are the source of newcomers, and admission is a Reckoning vote. The Keeper can promise to bring a request to the vote, never its result.

### Seeing the story

- The Chronicle is an auto-written history, with each entry linked to the people involved.
- The Why panel on every resident lists the memories behind their loyalty, with a number on each.
- The family tree carries event markers.
- People to Watch names three to five residents a year, drawn from the same scoring that fills the agenda. *Prototype first.*
- Each decade the Chronicle states what the settlement has become, from measurable evidence in its laws, allocations, admissions and verdicts. *Prototype first.*

## 4. Deliberately excluded (confirmed)

These are out of the game, not postponed. Each would cost as much as a pillar and serves none of them.

- Simulated rival civilizations and any grand strategy map
- A market economy: prices, wages, banks, inflation, businesses
- Courts, lawyers and appeals. The Keeper judges disputes, and verdicts become memories.
- Plumbing, power and sewage networks
- Universities, research institutions and a technology tree
- More than one form of government. Founder rule becomes an elected Keeper, and that is the only path.
- Real-time combat. Outside groups act through events.
- Secrets, rumor and tracking who knows what
- A Resentment dial. Memories already carry resentment and show its cause.
- Pre-named faction types
- Pacing presets. The game ships one tuned year length.
- Lore or mystery about the Hall's past. Silo is not an inspiration.
- Structural physics, free multi-story building and curved walls
- Culture content with no mechanic behind it: recipes, superstitions, religions
- Console and mobile versions
- A language model running inside the game

## 5. Unresolved questions (open)

Six questions remain, and none can be settled by more discussion.

| Question | What answers it |
| --- | --- |
| Is the Reckoning fun? | Step 0, tests A, C and D |
| Is a good winter fun? | Step 0, tests B and E |
| Do promises create play a year later? | Step 0, the two-year run |
| Is about 20 minutes the right length for a year? | The first playable in the engine |
| How deep must the physical colony sim be? | The first playable in the engine |
| Is building enjoyable in peaceful years? | The first playable in the engine. Text cannot test it. |

The working position on the physical sim: residents must be visible individuals, on the simplest job and needs simulation that makes them readable.

### Open on the settlement and the look

These are the creative director's to decide.

- What the Hall was before the founders came. Suggestions so far are an old ironworks, a heating plant or a brickworks.
- Which low-poly style the game uses, such as rounded or boxy. He decides from pictures of the same scene in each style.
- Whether households can have stoves, after the first heat test.

### Possible later, not confirmed

These return only if the prototype shows a need for them.

- Children taking a value from the community as a third source, at low weight. The risk is that everyone ends up agreeing and politics dies.
- Remembrance days that refresh memories on both sides of a verdict
- Wording that varies by temperament
- A Fear dial, together with a coercion system for it to respond to

## 6. Step 0 prototype (confirmed)

Step 0 is a text-only test of the Sealing, Winter and Reckoning loop. It has no map, no graphics, no pathfinding, no births and no aging. It exists to find out whether the unique part of the game is fun before anything expensive is built.

### What it contains

- Eight residents in three households. One resident is the Keeper.
- One resource: heat. Each household is cold, adequate or warm. Warm places beside the Furnace are fewer than households in every scenario.
- One post, Furnace engineer, with one apprentice place.
- One admission request from outside. The Keeper can promise to bring it to a vote, and any arrival falls after the second year.
- The player casts the Keeper’s single admission vote. A tie fails. Residents weigh heat commitments made before the vote. Granting the warm place satisfies the competing wish. Promises count according to credibility, and incompatible promises earn no support. The vote never buys a guaranteed result.
- Balance checks aim for 30–50% passage in the good winter and 60–80% in the peaceful year across mixed decisions. The bad winter has no admission request yet. Its later target is 5–15%. These ranges guide testing only.
- The Sealing as one screen, with the compliance forecast. A copy of the forecast is kept, and viewing it never advances the simulation.
- Winter resolved in one step, recording the causes of every harm.
- A Reckoning with three agenda slots, answered with grant, promise or refuse. Due promises are settled before the agenda is chosen. Loyalty then updates, and any challenge is voted.
- A Why panel for every resident.
- Hand-written starting states for tests A to E. Test C uses a pair: the same settlement under the old Keeper and under the successor.
- A second year that runs from the first year's result. It carries relationships, memories, promises, appointments, leadership and resource commitments, and adds nothing new.
- Four scripted Keepers for automated runs: fair, favors engineers, random and opportunist.
- A record of every run: starting state, rules and data version, seed and ordered commands. Any run can be replayed exactly.

### How it is built

It is built in six parts, after two set-up parts with no game code. Each part ends at something the creative director can check by playing, and each build arrives with a test sheet. A tidy-up part closes the step and changes nothing the player can see.

| Part | What gets built | Finish line |
| --- | --- | --- |
| 0 | Set-up: the shared documents, the contract (commands, readable state, recorded causes) and an access check | Both assistants have read the repository and agreed the contract. No game code. |
| 0b | Infrastructure: the set-up script, test runner and build chain carried over from Hollow Ground, plus publishing the browser page | A page opens from the link on the gaming PC and a phone, shows its build number and source commit, and runs one C# method inside the page. The tests run in both assistants' workspaces, and both assistants have changed the repository. No game code. |
| 1 | The Sealing, the winter step and the first browser build | Open the link on the gaming PC, allocate heat, run winter and read why each harm happened. An automated replay of the same commands matches. |
| 2 | The Reckoning, the promise ledger and the Why panel | Test A plays from start to finish |
| 3 | Ambitions and proposals | Tests B and E play from start to finish |
| 4 | Succession and the inherited story | Tests C and D play from start to finish |
| 5 | The second year and promise deadlines | A promise kept and the same promise broken are judged correctly in year two |
| 6 | Scripted Keepers and the automated report | A report on the same 100 starting inputs per Keeper, and one of those runs replayed in the browser |
| 7 | Tidy-up before Step 1: files that hold more than one subject split by subject and none split for length alone, the wrinkles `docs/BACKLOG.md` marks for it cleared, and Step 0's history moved to the lessons archive | Every starting state replays to the same checksums as before the tidy-up, every test passes, and no simulation file is past the line without a recorded reason |

## 7. Tests A to E (confirmed)

Five starting states run on the same simulation, and a person judges each one by playing it. Two further checks cover promises and manipulation. The pass marks are fixed here, before anyone plays.

| Test | Starting state | Pass | Fail |
| --- | --- | --- | --- |
| A. The bad winter | Heat is short. No allocation keeps every household warm. | The player calls at least one grievance fair and can explain it from the Why panel, including whether the shortage could have been avoided. | Grievances feel arbitrary, or the player cannot say what caused them. |
| B. The good winter | Every household has adequate heat. Residents hold strong, conflicting ambitions. | At least two agenda items the player wants to argue over, with no harm done. | No item the player cares about. One item is inconclusive: the ambitions are rewritten once and B is replayed. |
| C. The lost election | The same settlement twice: under the old Keeper, then under the successor with a mandate. | The player can say what the mandate changed, and the game shows the cost of going against it. | Both Sealings play the same, and the mandate costs nothing. |
| D. The inherited grudge | Year 20. One adult child with one fixed value carries one family story. | The player can say why the child distrusts someone. One remedy makes it right, and the memory remains. | The distrust is unexplained or cannot be ended. |
| E. The peaceful year | The same heat as B. Weak ambitions, no broken promises, trusted leadership. | No invented crisis. An empty agenda is allowed. With no player proposal the year takes under two minutes, and the player can table one. | The game manufactures a problem, or the year drags. |
| Two-year run | A state with a real promise on offer, played once with the promise kept and once with it broken. Repeated with a successor and with a full agenda. | Only the breach is penalised, a full agenda does not hide it, and the player feels the cost of a promise made lightly. | A kept promise is penalised, a breach goes unnoticed, or promising everything is the best strategy. |
| Scripted Keepers | The same 100 starting inputs for each Keeper. Only runs with a real vote are compared. | After a breach, the opportunist's promises are worth measurably less the next year. | Breaking promises costs the opportunist nothing. |

## 8. Success and failure criteria (confirmed)

Step 1 begins only when tests A, C and E, the two-year run and the automated checks all pass, and the creative director wants to play another winter. Tests B and D decide scope, not the go-ahead. Passing one test never overrides a failed requirement.

| Result | What happens next |
| --- | --- |
| Every requirement passes and the creative director says go | Step 1 begins: a one-year playable in the engine, with five residents in the Great Hall |
| A fails | The grievance rules get one revision and a retest. A second failure stops the project for a rethink before any engine work. |
| B fails twice | Ambitions shrink to flavor and quiet years are skipped |
| C fails | Mandates get heavier costs, then a retest |
| D fails | Family stories are cut. Inheritance keeps one value and the childhood conditions. |
| E fails | Fixed and retested before Step 1 |
| The two-year run fails | Credibility and deadlines are retuned, then a retest |

Five automated checks apply to Step 0, and two more begin at Step 1. No rule is tuned to make a particular Keeper win.

- A replay from the starting state, versions, seed and ordered commands matches the original after every phase, in the browser build and in the automated tests.
- Viewing or reopening a forecast never changes the simulation.
- Every agenda item has a cause, no agenda holds the same demand twice, and none exceeds its slots.
- No demand is impossible to meet.
- Every due promise is settled before the agenda is chosen.
- From Step 1: the same weather seed gives the same weather whatever the player decides.
- From Step 1: no settlement dies out without a recorded cause.

## 9. Technical architecture (confirmed)

The simulation is a plain C# library with no Godot code in it, and every client drives it the same way. The creative director has confirmed the direction: Godot 4 .NET, C#, PC first, GitHub, automated headless tests, and a deterministic simulation with decision logging.

```
 Text prototype        Automated runs        Godot game
 (Step 0, played       (scripted Keepers)    (graphics, from Step 1)
  by hand)
       |                      |                      |
       +---------- commands in, state out -----------+
                              |
                      Simulation core
        plain C# library with no Godot code inside
```

The text prototype, the automated runs and the Godot game all send commands and read state. None of them reaches inside the core. The commands, the readable state and the recorded causes are listed in `docs/CONTRACT.md`.

### Proposed structure

- One repository holds three C# projects: the simulation library, its automated tests and the Step 0 browser client. The Godot project joins at Step 1.
- Clients send commands and read state. They never reach inside the simulation.
- The simulation owns its seeded random sources, with a separate stream for weather. It uses whole numbers only, never reads the clock and never depends on the order of an unordered collection, so the browser and the automated tests give identical results.
- A saved run is the starting state, the rules and data version, the seed and the ordered commands, with a checksum after each phase.
- Memory types, grievance templates and starting states live in data files, not code.
- Everything targets .NET 10. The simulation and its test runner use no downloaded packages, so they build in every workspace. The browser page's own packages are restored only where the package store can be reached.
- Tests run automatically on GitHub for every change, with the .NET version pinned. Nobody runs a command by hand.
- No threading, no frameworks and no optimization until a benchmark shows a need. Sixty residents is a small simulation.

### What carries over from Hollow Ground (confirmed)

Inherit the Winter replaces Hollow Ground, the creative director's earlier bunker colony sim, which stays frozen in its own private repository as a parts store. Nothing there is deleted, and pieces are copied over only when a part needs them.

- For Part 0b: the cloud set-up script, the package-free test runner and the build chain. They already work where the usual package store cannot be reached.
- For Step 1: maps, pathfinding, needs, the isometric camera and cut-away walls.
- Where the two designs differ, this page wins.

### Step 0 delivery (confirmed)

Step 0 reaches the creative director as a link that opens in a browser, on a phone or a computer, with nothing to install. The same C# simulation compiles to run inside a web page published from the repository. This is a test rig, not a browser version of the game, and playing it on a phone does not commit the game to a mobile release. The repository is public, so GitHub publishes the page at no cost. The page is a .NET WebAssembly Browser App with a thin HTML screen. Its bridge exposes exactly the commands and readouts in `docs/CONTRACT.md`.

### Rendering (confirmed)

The game is low-poly 3D with a fixed orthographic isometric view, on a logical grid. Winter weather is visible outside, and the interior is warmly lit. Wall cutaways and warm and cold lighting are cheap in 3D and costly in drawn isometric sprites. Simple low-poly models are also easier to keep consistent than drawn isometric art. Which low-poly style the game uses, such as rounded or boxy, is the creative director's to choose. Camera rotation is not part of the commitment.

### Test devices (confirmed)

The real game is tested on the creative director's gaming PC, where C# in Godot is fully supported. Phone builds of the real game are optional and never constrain it: Godot 4.2 introduced Android and iOS export for C# projects as experimental and had no web export for them ([Godot, January 2024](https://godotengine.org/article/platform-state-in-csharp-for-godot-4-2/)). Step 0 runs on a phone anyway, because it is a web page.

## 10. Responsibilities and working rules (confirmed)

One assistant builds at a time and the other reviews, and the roles swap by part. The creative director carries messages between the two, so building in parallel would gain nothing and would risk two versions drifting apart.

### Who builds what

| Part | Builds | Reviews |
| --- | --- | --- |
| 0. Set-up, the contract and the access check | Claude | ChatGPT |
| 0b. Infrastructure: Claude carries over Hollow Ground's set-up script, test runner and build chain, and ChatGPT adds the page publishing | Claude and ChatGPT | Each reviews the other's half |
| 1. The Sealing, the winter step and the first browser build | Claude | ChatGPT |
| 2. The Reckoning, the promise ledger and the Why panel | Claude | ChatGPT |
| 3. Ambitions and proposals, states B and E | ChatGPT | Claude |
| 4. Succession and the inherited story, states C and D | Claude | ChatGPT |
| 5. The second year and promise deadlines | ChatGPT | Claude |
| 6. Scripted Keepers and the automated report | ChatGPT | Claude |
| 7. Tidy-up before Step 1 | Assigned by the creative director | The other assistant |

Each assistant builds the parts it argued for, and the other reviews them as the sceptic. ChatGPT has accepted this split.

### Shared files in the repository

- `STATUS.md` is one page on where the project is and what is next. Whoever is building puts a "Being built" line at the top and removes it when the part is finished.
- `docs/DESIGN.md` is this page. It states only what is true now.
- `docs/LEARNED.md` holds decisions with their dates, dead ends and lessons. History lives here and in its archive pages under `docs/learned/`, one for each closed step, and nowhere else.
- `docs/BACKLOG.md` is the one list of parked ideas and known wrinkles. The creative director answers each idea.
- `docs/CONTRACT.md` lists the commands, the readable state and the recorded causes that every client uses.
- `docs/RULES.md` holds the full working rules for all three assistants. The Rules list below is its short form.
- `HANDOFF.md` holds the latest exchange between the assistants.

### Rules

- Nobody builds while a "Being built" line belongs to someone else. Each part is built on its own branch and joins the main line only after review and play.
- A part is finished when its tests pass, the other assistant has reviewed it and the creative director has played it. Each handoff names the branch, the commit, the test result and the playable link, and everyone reviews and plays that same build.
- The reviewer checks the seven things listed in `docs/RULES.md`, from matching this page to keeping each rule in one place.
- A design disagreement gets two rounds. Then one line from each side goes to the creative director. A question about fun goes to a test.
- The creative director is never asked to edit code, run a command or use a terminal.
- Both assistants reach the repository directly through GitHub, and each proves it can change the repository during Part 0b. Both can read and maintain the whole project. Nothing is owned privately.

## Creative director's decisions

The plan was approved on 13 December 2026. The setting and the look were decided on 14 December 2026.

- Test device: a gaming PC. Phone testing is welcome only where it does not limit the game.
- Step 0 delivery: a browser link.
- ChatGPT's access: direct GitHub access.
- The split of parts in section 10: accepted by ChatGPT and kept as proposed.
- Repository: github.com/oJerico/inherit-the-winter, made public so the test page can be published. Both assistants work in it.
- Approval of this plan: given on 13 December 2026. Each part still starts only on the creative director's go.
- Setting: a Great Hall above ground with a central Furnace. The settlement grows through building and connected expansions. Step 0 does not change.
- Settlement: wings are named by the Keeper at the Reckoning, and the great door stays barred all winter.
- People: residents choose partners under kinship rules, admissions stop at 60 while births continue, the first leadership vote chooses the founding Keeper's successor at a vacancy or comes earlier by public demand, and the posts are storekeeper, builder, teacher and expedition leader.
- Look: low-poly 3D, a fixed isometric camera, visible winter weather and warm interior lighting. The low-poly style itself is not chosen.

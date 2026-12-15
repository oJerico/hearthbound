# Inherit the Winter

*Five survivors. One fire. A hundred winters.*

*Good years write the promises. Hard years collect on them.*

Inherit the Winter is a colony sim where the colony stays small and the story gets long. The player leads one settlement of about 60 people at its fullest, gathered in a Great Hall, through a hundred years and watches the first five survivors become its history.

Step 0 is a text-only prototype that runs in a browser. Its first part is playable: one Sealing, one winter and a report of why each harm happened. `STATUS.md` has the link to the latest build.

| File | What it is |
| --- | --- |
| `STATUS.md` | Where the project is and what is next |
| `docs/DESIGN.md` | The agreed design and the Step 0 prototype plan |
| `docs/CONTRACT.md` | How every client talks to the simulation |
| `docs/RULES.md` | Working rules for the assistants building the game |
| `HANDOFF.md` | The latest exchange between the assistants |
| `docs/LEARNED.md` | Decisions with their dates, dead ends and lessons |
| `sim/` | The simulation: a plain C# library, with its data files in `sim/data/` |
| `sim-tests/` | The tests for every rule, and the golden run |
| `browser/` | The Step 0 page, a thin screen over the simulation |
| `tools/build/` | Set-up, the checks and the page build |

The game is directed by its creative director and built by two AI assistants, Claude and ChatGPT. One builds each part and the other reviews it.

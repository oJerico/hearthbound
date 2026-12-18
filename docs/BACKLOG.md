# Backlog

One list of ideas that are parked and wrinkles that are known, so none is lost when a handoff is trimmed. Nothing here is a requirement.

## How this page is kept

- One line for each item. Add it in the handoff that raises it, or when the creative director raises it in a chat.
- **Only the creative director answers an idea.** *Yes* means he wants it, and it still needs a part and its own go. *Later* keeps it here. *No* goes into [LEARNED](LEARNED.md) as his decision and leaves this page.
- A wrinkle is something in the code or the documents that works and should be better. Each one names when it is dealt with.
- An item that is built or settled leaves this page. `LEARNED` keeps the record.
- Check an idea against the pillars in [DESIGN](DESIGN.md) section 2 before it is put to him, as for any idea.
- This page changes directly on `main`, like `STATUS.md`.

## Ideas for the creative director

| # | Idea | Raised | His answer |
| --- | --- | --- | --- |
| I1 | **A ballot preview.** Before the Reckoning closes, show how the Hall would vote on the Keeper. Today no ballot is shown until the vote is counted, as for the admission vote. | Part 4 handoff, 2026-12-18 | Not answered |
| I2 | **Who the player is in test D.** As built, the player is Ilse, the Keeper who left the Lindqvists cold, and the child blames only her. The rules also allow the other reading: the player is Mila, Ilse's daughter and the new Keeper, and the child values Tradition, so he blames Ilse and her descendants. A change to the starting state, with no new code. | Part 4 handoff, 2026-12-18 | Not answered |
| I3 | **The child's age in test D.** Elias is 14, the youngest age at which a resident speaks at the Reckoning. The design says an adult child. Make him older? A change to the starting state. | Part 4, 2026-12-18 | Not answered |
| I4 | **Strain.** The design says acting against the Keeper's own values adds strain, and a strained Keeper sickens or resigns sooner. Step 0 has no strain. Build it in Step 0, or leave it for the full game? | Part 4 handoff, 2026-12-18 | Not answered |
| I5 | **Reloading a save.** The same seed and the same choices always give the same winter, so reloading cannot change the dice. Keep that always, or offer a setting? It matters once Step 1 has saves. | Chat with the creative director, 2026-12-18 | Not answered |
| I6 | **A warning before a promise that would clash.** An offer now warns before a match that would count for nothing. An agenda item warns the same way only about grants, not about promises and matches already given. Warn there too? | Part 4 correction, 2026-12-18 | Not answered |

## Known wrinkles

| # | Wrinkle | Dealt with |
| --- | --- | --- |
| W1 | **Two long files.** With Part 4, `sim/GameData.cs` is about 660 lines and `sim/Describe.cs` about 630. Each holds several subjects. Split one only where the split leaves every piece clearer, never for length alone, and otherwise leave it whole. The line where a file must be looked at is 800. | Tidy-up part |
| W2 | **A year after another is a starting state of its own.** In Part 4, `election-successor` stands in for the winter after a lost election. | Part 5, which builds the second year |
| W3 | **A shared command table, and the heat checks inside `SetHeat`.** Both were put off on 2026-12-15. | Tidy-up part, if still worth it |
| W4 | **No standing check for the machine's language.** A run must not change with the language a PC is set to. Tried by hand on 2026-12-18: three starting states under Swedish, Turkish, Arabic, German and Persian gave the same state, record and lines. The browser page is built without language data, so it is not affected. Make it a test before the PC client. | Before Step 1 |
| W5 | **The lessons page is long.** `docs/LEARNED.md` passed 9,000 words in its first week. Its first move to the archive comes when Step 0 closes. | Tidy-up part |
| W6 | **A gap in the unordered-collection check.** Walking the keys or values of a dictionary through its interface, such as `IReadOnlyDictionary`, can pass `CodeRuleTests` unseen. Found in ChatGPT's review of `65c2691`. Close it and add a failing example. | With the `ARCHITECTURE.md` rebuild, which adds a test of its own |
| W7 | **Test C explanations.** Corrected in Build 23 at `6017090`: the forecast allows a gain and a loss together, and a new mandate no longer changes what the agenda says about a vote already held. [Answer](../HANDOFF.md#answer-to-the-review-of-build-22) | Take this row out once ChatGPT's recheck passes |

## Kept elsewhere

These lists stay where they are, and this page does not copy them.

- Rule questions for the second year: [CONTRACT](CONTRACT.md), the list that begins "These questions carry forward".
- Decisions waiting for the creative director, and the open design choices: [STATUS](../STATUS.md).
- Architecture decisions before Step 1: [ARCHITECTURE](../ARCHITECTURE.md).
- Tools still to be tried: [LEARNED](LEARNED.md#future-development-tools--pending-evaluation).

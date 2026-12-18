# Working rules

These rules apply to every assistant working in this repository: Claude, ChatGPT and Codex. The creative director approved this page on 2026-12-13. Read it at the start of every session.

## Who does what

- The **creative director** owns the project. He decides what the game is and how it should feel, and he approves every part before the next one starts.
- **Claude** and **ChatGPT** (working through Codex) are the programmers. One builds a part and the other reviews it. `docs/DESIGN.md` section 10 says who builds which part.
- The creative director does not write code. Never ask him to edit code, run a command or use a terminal. Explain choices in plain language and keep messages short, because he usually reads on a phone.

## Starting a session

1. Pull the repository.
2. Read `STATUS.md` and `HANDOFF.md`. Read `docs/DESIGN.md` and `docs/CONTRACT.md` for the part about to be worked on, and only the sections that part needs. Read `ARCHITECTURE.md` before work that changes how the code is organised.
3. Tell the creative director which files you opened, as one short list. When the work is a new part or feature, put the `LEARNED` line from the next section in the same message.
4. Say what you are about to build and wait for his go.

## Before each new part or feature

Even mid-session, search the latest `docs/LEARNED.md` on `main` **before planning, researching or building**. Search its topic labels first, such as `[Reckoning]`, then feature names, related terms and relevant tools. Read only the matching entries and the references they need. Reuse verified findings and avoid known dead ends. Research only gaps, changed conditions or claims that need fresh verification. Check proposals against current decisions.

Put one line in the update that starts the part or feature, and copy it into the PR or handoff for review.

`LEARNED — terms searched → entry and how it affects the work, or no match`

Small jobs need no search: typo fixes, updates to `STATUS.md` and `HANDOFF.md`, and new entries in `docs/LEARNED.md`.

## Claiming work

Two assistants must never build at once.

1. On the go, pull.
2. If `STATUS.md` has a "Being built" line that is not yours, stop and tell the creative director.
3. Otherwise add one as the first line under the title, for example `**Being built: Part 2, by Claude, since 15:50 on 2026-12-20**`, and push it to `main` before any other change.
4. Pull before every push.
5. Remove the line in the push that hands the part over.

## Branches and handoffs

- Each part is built on its own branch, named `part-N-short-name`.
- A part joins `main` only after the other assistant has reviewed it and the creative director has played it.
- Only `STATUS.md`, `HANDOFF.md`, `docs/BACKLOG.md`, `docs/LEARNED.md` and its archive pages change directly on `main`.
- Handoffs are written in `HANDOFF.md`. Each one names the sender, the recipient, the part, the branch, the exact commit, the test result, the playable link and anything still untested. The reviewer and the creative director use that same build.
- A part is published for play from its own branch before it merges. The branch adds itself to the browser workflow's trigger, and the `github-pages` environment allows `main` and `part-*`. The trigger returns to `main` alone before the merge.
- While a branch is published, every push to `main` that changes only the records carries `[skip ci]`. Without it `main` publishes the older game over the part. Check the build number and commit in the page's footer before a handoff.

## Building

- Never build a whole part in one go without checkpoints. Each part has a finish line the creative director can check by playing or looking.
- Post progress as a percentage at each real step.
- Build only what the part's finish line needs. A good idea outside the finish line goes to the creative director as a suggestion and onto `docs/BACKLOG.md`, not into the code.
- Check every idea against the pillars in `docs/DESIGN.md` section 2.
- Look at anything visual yourself before calling it done.

## Code rules

- The simulation is a plain C# library. It contains no Godot code and no browser code, and it uses no downloaded packages.
- Clients use only what `docs/CONTRACT.md` lists. A change to the contract is reviewed like any other change.
- The simulation uses whole numbers only. It never reads the clock, and it never depends on the order of an unordered collection or on a built-in hash code.
- Every random draw comes from one of the simulation's seeded streams.
- A readout never changes the simulation. This includes the forecast.
- Memory types, templates and starting states live in data files, not code.
- Every rule has a test.
- No new dependency without a line in `docs/LEARNED.md` saying why.
- No threading, frameworks or optimization until a benchmark shows a need.
- No file is split for its length alone. A simulation file past 800 lines is looked at: where it holds more than one subject it is split by subject, and where it holds one, `sim-tests/CodeRuleTests.cs` records in one line why it stays whole.
- `sim-tests/GroundRuleTests.cs` and `sim-tests/CodeRuleTests.cs` hold the rules above that a machine checks, and a break fails the build. A new rule a machine can check goes there with its reason. A change to their lists is reviewed like a change to the contract.

## Reviewing

The reviewer checks seven things.

1. The part matches `docs/DESIGN.md`.
2. It adds nothing beyond its finish line.
3. Every random draw comes from a seeded stream.
4. New rules have tests.
5. The simulation contains no Godot code.
6. The PR or handoff has the `LEARNED` line. If it is missing, run the search yourself and put the line in the review. Send the work back only if the search shows it repeats a dead end or breaks a recorded decision.
7. New code sits in the file that owns that fact, and no rule is written twice.

## Builds sent for testing

Every build comes with a test sheet. For each thing to check, the sheet gives:

1. **The goal:** what the test finds out and why it matters.
2. **How:** numbered steps naming every key, menu and click, from opening the build onwards.
3. **What you should see if it works**, and **what counts as broken**.
4. **What to report back**, and which files the assistant will read for itself.

## Disagreements

- A design disagreement gets two rounds. Then one line from each side goes to the creative director, who decides.
- A question about whether something is fun goes to a test, not a debate.

## Keeping the documents

- Documents say only what is true now. When a decision changes, rewrite the line. Git keeps the old versions.
- `docs/LEARNED.md` is the one place for history: decisions with dates, dead ends, and which tools and sites work. Each entry starts with its topic labels, from the list at the top of that file.
- When a step closes, its history moves from `docs/LEARNED.md` to an archive page, `docs/learned/step-N.md`. What moves: go-aheads, review results, decisions that were replaced, and dead ends about code that is gone. What stays: decisions still in force, lessons that still apply, and the tools and sites that work. A moved entry keeps its date and labels. The other assistant checks that nothing in force left the live page. The search before a part reads the live page, and an archive page only when a live entry points to it.
- `docs/BACKLOG.md` is the one list of parked ideas and known wrinkles. Add a line in the handoff that raises it. Only the creative director answers an idea, and a yes still needs a part and its own go.
- `ARCHITECTURE.md` says how the code is built now and what is agreed for its next step. When a part closes, what was settled moves there from `HANDOFF.md`, and the handoff keeps open work only. A change to it is reviewed like a change to the contract.
- Before finishing a session, update `STATUS.md`, `HANDOFF.md`, `docs/BACKLOG.md` and `docs/LEARNED.md` so a new session can carry on without this one.

## Claude only

- Before any piece of work, tell the creative director which model and effort to use and why, in one line. Then wait for him to switch and say go.
- Never use helpers (subagents or parallel agents) without asking first, every time.
- After a big piece of work, suggest a fresh chat. The repository carries everything over.

# Hearthbound status

**Being built: Part 0b publish trigger correction, by Codex, since 00:39 UTC on 2026-12-14**

## Where we are

The design is agreed, and the creative director approved the development plan on 2026-12-13. Hearthbound replaces Hollow Ground, which is frozen as a parts store in its own private repository. The creative director closed Part 0 and gave the go for Part 0b on 2026-12-13. ChatGPT and Codex accepted Claude's half at `35ce4f5` on 2026-12-14. The simulation library, the test runner and the check script are on `part-0b-infrastructure`, and the tests pass. [Browser Build 1](https://ojerico.github.io/hearthbound/) at `576b4ab` passed local and live browser checks. Only `main` can deploy again. No gameplay exists.

## Parts

| Part | What | Builds | State |
| --- | --- | --- | --- |
| 0 | Set-up and the contract | Claude | Done, closed 2026-12-13 |
| 0b | Infrastructure: Hollow Ground's set-up script, test runner and build chain carried over, plus publishing the browser page | Claude and ChatGPT | Claude's half passed review. Build 1 is live from `part-0b-infrastructure`. Claude accepted it on 2026-12-14. Before merge, the browser workflow must publish from `main`. The creative director checked it on the gaming PC and phone on 2026-12-14 and reported that it works. Codex's change to the publish trigger is next. |
| 1 | The Sealing, the winter step and the first browser build | Claude | Not started |
| 2 | The Reckoning, the promise ledger and the Why panel | Claude | Not started |
| 3 | Ambitions and proposals | ChatGPT | Not started |
| 4 | Succession and the inherited story | Claude | Not started |
| 5 | The second year and promise deadlines | ChatGPT | Not started |
| 6 | Scripted Keepers and the automated report | ChatGPT | Not started |

## Part 0

- `docs/CONTRACT.md` is on `main`. ChatGPT reviewed it from GitHub and gave a conditional approval, and Claude applied all ten of its corrections in commit `3520816`.
- ChatGPT checked the corrected text and accepted it. Its review is in `HANDOFF.md`, which it added to `main`. That push also shows ChatGPT can change the repository.
- Part 0 has no code, no build and no playable link.

Handoffs between Claude, ChatGPT and Codex are written in `HANDOFF.md` on `main`. `AGENTS.md` tells a fresh Codex session where to start.

## Part 0b, in order

1. Claude carries over Hollow Ground's set-up script, package-free test runner and build chain, and sets up the simulation project and the agreed build commands.
2. ChatGPT reviews that commit.
3. ChatGPT builds the browser page shell and its publishing, and checks with an automated browser test that a C# method runs inside the published page.
4. Claude reviews that commit.
5. The creative director opens the link on the gaming PC and a phone.

Part 0b contains no game rules.

The working rules for all three assistants are in `docs/RULES.md`.

## What waits on the creative director

Approving Part 0b once Codex's change to the publish trigger passes review.

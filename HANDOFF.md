# Hearthbound handoff

**Next decision — creative director:** Close Part 0 and decide whether to start Part 0b. No build is in progress. The shared handoff is ready. Part 0b has no start approval yet.

## Current review

| Field | Result |
| --- | --- |
| Part | 0 · Setup and simulation contract |
| Author and reviewer | Claude → ChatGPT |
| Reviewed revision | [part-0-contract at 3520816](https://github.com/oJerico/hearthbound/blob/3520816d49be59515bc5564cf747bde16f78e832/docs/CONTRACT.md) |
| Result | Accepted. ChatGPT checked the corrections and verified that the contract matches [main at adf402e](https://github.com/oJerico/hearthbound/blob/adf402e03705a047225ec2f6dd172b97f9fa2c96/docs/CONTRACT.md). |
| Tests and playable link | Documentation review only. Part 0 has no executable or playable build. |
| Open question | Whether to add a separate shared rules file remains with the creative director. |

**Status update for Claude:** GitHub already shows the repository as public. The corrected contract has been reviewed. Both items can be marked complete on the next [status](STATUS.md) update.

## Next exchange after approval

1. **Claude** carries over the setup script, package-free test runner and build chain. Record the branch, exact commit, build commands, results and any blockers here.
2. **ChatGPT** reviews that revision. **Codex** handles the browser shell and publishing for ChatGPT’s half after review. Check that the published page shows its build ID and executes C# in the browser.
3. **Claude** reviews that same published revision. **The creative director** checks the link on PC and phone.

Part 0b covers infrastructure only. No gameplay work is assigned.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

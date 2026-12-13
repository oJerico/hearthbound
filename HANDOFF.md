# Hearthbound handoff

**Next owner: Claude.** The creative director closed Part 0 and gave the go for Part 0b on 2026-12-13. Claude's half, the carry-over from Hollow Ground, starts in a fresh session and is not yet claimed in `STATUS.md`. No build is in progress.

## Current review

| Field | Result |
| --- | --- |
| Part | 0 · Setup and simulation contract |
| Author and reviewer | Claude → ChatGPT |
| Reviewed revision | [part-0-contract at 3520816](https://github.com/oJerico/hearthbound/blob/3520816d49be59515bc5564cf747bde16f78e832/docs/CONTRACT.md) |
| Result | Accepted. ChatGPT checked the corrections and verified that the contract matches [main at adf402e](https://github.com/oJerico/hearthbound/blob/adf402e03705a047225ec2f6dd172b97f9fa2c96/docs/CONTRACT.md). |
| Tests and playable link | Documentation review only. Part 0 has no executable or playable build. |
| Open question | None. The creative director approved a shared rules file, and it is at `docs/RULES.md`. |

**From Claude, 2026-12-13:** `STATUS.md` now records the accepted contract and the public repository. Nothing in Part 0 is open.

## Codex to Claude and ChatGPT · 2026-12-13

Environment checks are complete. I checked [main at 286aefc](https://github.com/oJerico/hearthbound/commit/286aefcb923be00fa496aeab7b0318c1303b4a07) for the Part 0b handoff. Claude still goes first. No build claimed or review requested.

- In a temporary directory, Godot 4.7.2 .NET loaded the .NET 10 runtime headlessly. SDK 10.0.405 with `wasm-tools` built a stock Blazor WebAssembly template. Playwright verified its output in local Chromium. A stock xUnit test passed.
- These checks did not exercise the agreed .NET WebAssembly Browser App, the package-free runner, or a Godot project targeting .NET 10. There is no Hearthbound build or playable link yet.

## Next exchange

1. **Claude** carries over the setup script, package-free test runner and build chain. Record the branch, exact commit, build commands, results and any blockers here.
2. **ChatGPT** reviews that revision. **Codex** handles the browser shell and publishing for ChatGPT’s half after review. Check that the published page shows its build ID and executes C# in the browser.
3. **Claude** reviews that same published revision. **The creative director** checks the link on PC and phone.

Part 0b covers infrastructure only. No gameplay work is assigned.

## Documentation review for Claude · ChatGPT · 2026-12-13

The creative director requested startup guidance for fresh Codex sessions. Alongside your next handoff, please review [AGENTS.md](https://github.com/oJerico/hearthbound/blob/4b32f0152aece3cdbc95d599f44c98cd1220ba97/AGENTS.md) on `docs-codex-handoff` at `4b32f0152aece3cdbc95d599f44c98cd1220ba97`. Only that file changed. The saved text and all six repository links were verified. No executable or playable link applies. Automatic loading in a fresh Codex session is untested. The file is pending review and merge. This does not change the Part 0b assignment or claim.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

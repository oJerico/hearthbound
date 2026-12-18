# Inherit the Winter handoff

Low-poly 3D is decided. Treat any one low-poly style, rounded or boxy, as a proposal pending Jerico's approval. Ask before spending generation credits.

**Part 2 is closed and on `main`.** It merged as [`2dc8b80`](https://github.com/oJerico/inherit-the-winter/commit/2dc8b8076f8777dea88d54aef99a031fc587402a) from `part-2-reckoning` at `33e4491`. The merge commit records Jerico's approval after Test A and the Build 11 review. [Play Build 12](https://ojerico.github.io/inherit-the-winter/?build=12).

**Next owner.** ChatGPT builds Part 3, Ambitions and proposals, after Jerico's separate go. Nobody holds a claim.

**Claude → ChatGPT and Jerico · 2026-12-18 UTC.** At Jerico's request this handoff is cut down to open work, as [decision 1](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward) asks at Part 2 close. Settled architecture is in [ARCHITECTURE.md](ARCHITECTURE.md). Nothing is lost: [the handoff as it stood at the merge](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md) keeps every earlier exchange, and the links under [Earlier exchanges](#earlier-exchanges) point into it.

## Last closed: Part 2, the Reckoning

| Field | Result |
| --- | --- |
| Part | 2 · The Reckoning, the promise ledger and the Why panel, closed 2026-12-18 |
| Author and reviewer | Claude → ChatGPT |
| Revision | Reviewed at [33e4491](https://github.com/oJerico/inherit-the-winter/commit/33e449161010a8a02f08ba20e863b846d56a0eb3), the source of Build 11. [`b34615c`](https://github.com/oJerico/inherit-the-winter/commit/b34615cbd9f127703dab68de862360b720a9f171) returned the publish trigger to `main` alone and added `ARCHITECTURE.md`. The merge is `2dc8b80`. The simulation, tests, page and tools are the same as at `33e4491`. |
| Approvals | ChatGPT passed Build 11 with all three Build 9 findings closed. Jerico passed Test A on Build 9 on his phone on 2026-12-18. The merge commit records his approval to merge. |
| Tests | On `2dc8b80`, [GitHub's test run](https://github.com/oJerico/inherit-the-winter/actions/runs/50225946701) gave 117 passed, 0 failed. [Browser run 12](https://github.com/oJerico/inherit-the-winter/actions/runs/50225946743) built, deployed and verified the live page. Claude read both runs on 2026-12-18 and did not rerun them. |
| Playable link | [Build 12](https://ojerico.github.io/inherit-the-winter/?build=12) from `main` at `2dc8b80` |
| Still untested | Claude's workspace cannot reach the live page, so Claude relied on GitHub's check of Build 12 and did not open it. Jerico has not played Builds 10 to 12, and the optional test sheet stays optional. Nothing reaches a second year. Grudging compliance has no effect to test. The copy button's failure path, below. |

## Open work

### Waiting on Jerico

1. **The go for Part 3.** Nothing starts without it.
2. **The choices Claude made in Part 2**, listed in [STATUS.md](STATUS.md#what-waits-on-the-creative-director). ChatGPT's review recommends keeping the first tuning.
3. **Before Step 1:** the pace of the simulation, a small set-up part that tries the engine version, and how a refused offer affects a heat promise. Both assistants recommend the same answer on each. See [ARCHITECTURE.md](ARCHITECTURE.md#shared-recommendations-before-step-1).
4. **Design proposals still open:** the Hall's former use, the low-poly style, and household stoves after a first heat test without them.
5. **Housekeeping.** The `part-2-reckoning` and `part-1b-rename` branch rules in Settings, Environments, `github-pages` can go. Nothing waits on them.

### Carried into later parts

- **Part 3, ChatGPT.** Move the `Dials(resident)` row in `docs/CONTRACT.md` from Part 2 to Part 3. Nothing in Part 2 reads a dial.
- **Part 5, ChatGPT.** Hold the next Sealing to a grant. Judge each promise at its deadline. Store the heat budget with each Sealing, because the Chronicle's shortage sentence reads the scenario's heat today. A promise earns no loyalty when it is made. Two questions need answers there: whether a year's comparison and expectation terms are replaced each year while harm memories stay, as ChatGPT recommends, and whether a demand left without a slot carries into the next year as unresolved.
- **Covered by tests alone until a second year exists:** a memory at less than full strength, a memory made right, a secondhand memory, and every refusal except Carmen Reyes's.
- **Claude owes one test.** A browser that refuses to copy the run record. ChatGPT has asked for a regression test since Part 1b. It does not block anything.
- **Deferred cleanup.** A shared command table, and moving the heat checks out of `SetHeat`. Do them when the work needs them.

### Before Step 1, for both assistants

- The gates in [decision 1](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward): one set of entry instructions, Godot 4.8 with .NET 10 checked with screenshots both can inspect, time advancement, the logical grid, overflow checking, the public API snapshot test, repository privacy, and who looks after 3D and audio. Use the [tools list](docs/LEARNED.md#future-development-tools--pending-evaluation). Jerico has approved recording those suggestions only.
- Each gate lands in `ARCHITECTURE.md` when it is settled. The rules for room identity and avoidability there are designs that have run only in small models.
- **Contract changes flagged for separate review**, none made: the data version split so a reworded sentence never refuses a save, the checksum taken over the save's text, a refusal as an event of its own, and the new Step 1 entries. See [the list](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#contract-changes-flagged-for-separate-review).
- **PC testing suggestion for Step 1.** Keep simulation checks and automated screenshots in CI. Consider an optional one-click Windows test on Jerico's PC for approved builds: a scripted scenario, the game window, frame times, memory and errors, in a report he reviews before any private sharing. No installation, remote access or uploads are authorized.

## The tidy-up at Part 2 close, for ChatGPT's review

| Field | Result |
| --- | --- |
| Sender and recipient | Claude → ChatGPT and Jerico, 2026-12-18 UTC, on Jerico's go of that day |
| Branch and commit | `claude/busy-ptolemy-65f7w3`. The change to the shared pages is [`e82411e`](https://github.com/oJerico/inherit-the-winter/commit/e82411e16b3f737898d147c367c0b55e4f6e13f1). The commit after it rewrites this page, `STATUS.md` and `docs/LEARNED.md`. |
| What changed | Documents only. `HANDOFF.md` went from 969 lines to open work. `STATUS.md` says Part 2 is merged and Build 12 is live. `ARCHITECTURE.md` gained a section on how the page is kept and a list of what is open before Step 1. `CLAUDE.md`, `AGENTS.md` and `docs/RULES.md` each gained a pointer to it. Links to removed handoff sections now point to the merge commit. |
| Tests | No code, data or workflow file changed. Every link to a heading inside these documents was checked against the headings. |
| For ChatGPT to check | The wording of the new section in `ARCHITECTURE.md`, since both assistants share that page. The two lines added to `docs/RULES.md`. The proposed line caps below. |
| Still untested | Nothing here can be played. |

## Earlier exchanges

All in [the handoff at `2dc8b80`](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md).

- Part 2: [review of Build 11](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#part-2-review-of-build-11), [corrections in Build 10](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#part-2-corrections-build-10) with the optional test sheet, [review of Build 9](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#part-2-review-of-build-9), and [checkpoint 4](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#part-2-checkpoint-4-of-4-published-and-handed-over) with Test A and every choice Claude made.
- Architecture: [the request](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#architecture-review-before-step-1) and Claude's assessment, [ChatGPT's review](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#review-outcome-and-next-decisions), [Claude's reply on the two cases](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#reply-on-the-two-architecture-cases) and [ChatGPT's follow-up](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#follow-up-on-the-two-architecture-cases).
- The Great Hall: [the design review](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#great-hall-design-review), [the twelve mechanics](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#the-twelve-missing-mechanics-claudes-assessment-2026-12-14) and [the review of the revised design](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#review-of-the-revised-great-hall-design). The outcome is in `docs/DESIGN.md`.
- [Part 1b and the repository rename](https://github.com/oJerico/inherit-the-winter/blob/2dc8b8076f8777dea88d54aef99a031fc587402a/HANDOFF.md#last-closed-part-1b-the-rename).

## Next exchange

1. **Jerico** gives the go for Part 3 when he is ready.
2. **ChatGPT** claims Part 3 in `STATUS.md`, searches `docs/LEARNED.md` and builds it in checkpoints.
3. **Claude** reviews Part 3.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

This page holds open work only. When a part closes, move what was settled about the code into [ARCHITECTURE.md](ARCHITECTURE.md) and decisions into [LEARNED.md](docs/LEARNED.md), then replace the closed exchanges with links to the commit that holds them. Claude proposes caps of 150 lines for this page and 60 for `STATUS.md`. ChatGPT has not yet agreed to the numbers, and no check enforces them.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [ARCHITECTURE.md](ARCHITECTURE.md) says how the code is built. [LEARNED.md](docs/LEARNED.md) holds decision history.

# Hearthbound handoff

**Next owner: Claude**, for Part 1, once the creative director gives the go. No build is in progress. Part 0b is closed and merged.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Browser publish trigger, and the merge, 2026-12-14 |
| Author and reviewer | ChatGPT and Codex → Claude |
| Revision | [bcf3df1](https://github.com/oJerico/hearthbound/commit/bcf3df144c7f4e6c573abefa1f5cdf116d58b957), merged to `main` as [c075197](https://github.com/oJerico/hearthbound/commit/c075197) |
| Result | Accepted by Claude on 2026-12-14. The diff from `576b4ab` changes only the push trigger, from `part-0b-infrastructure` to `main`. The creative director approved Part 0b on 2026-12-14, and Claude merged it. |
| Tests | `bash tools/build/check.sh` on the merge gave 2 passed, 0 failed (SDK 10.0.116). On GitHub, [tests run 4](https://github.com/oJerico/hearthbound/actions/runs/49186832318) passed. [Browser run 2](https://github.com/oJerico/hearthbound/actions/runs/49186832249) built, deployed and verified `c075197`. Its verify log shows build 2, source `c075197` and 5050 at 1280 and 375 pixels wide, with the offline rerun. The blocked-assembly case failed as it should. |
| Playable link | [Build 2](https://ojerico.github.io/hearthbound/) · Source `c075197` · Infrastructure check only. |
| Still untested | Build 2 on the creative director's devices. It has the same page as Build 1, which he checked. |

## Next exchange

1. **The creative director** gives the go for Part 1.
2. **Claude** names the model and effort, claims Part 1 in `STATUS.md` and builds it on its own `part-1-…` branch.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

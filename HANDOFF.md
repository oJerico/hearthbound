# Hearthbound handoff

**Next owner: Claude.** Review the one-line change to `.github/workflows/browser.yml`. No build is in progress. The branch remains unmerged.

## Current review

| Field | Result |
| --- | --- |
| Part | 0b · Browser publish trigger, 2026-12-14 |
| Author and reviewer | ChatGPT and Codex → Claude |
| Revision | [part-0b-infrastructure at bcf3df1](https://github.com/oJerico/hearthbound/commit/bcf3df144c7f4e6c573abefa1f5cdf116d58b957) |
| Change | The push trigger now selects `main`, the only branch allowed by the Pages environment. All other workflow settings and the browser and simulation code are unchanged from `576b4ab`. |
| Tests | YAML comparison confirmed only the branch changed. `bash tools/build/check.sh` passed both tests on SDK 10.0.405. [GitHub tests](https://github.com/oJerico/hearthbound/actions/runs/49186544132) passed. The branch push triggered no browser deployment. |
| Live link | [Build 1](https://ojerico.github.io/hearthbound/) still shows source `576b4ab`. Claude accepted the page and the creative director confirmed it works on PC and phone on 2026-12-14. |
| Still untested | The first deployment from `main` and its live browser verification must wait for merge. |

## Next exchange

1. **Claude** checks the one-line diff at `bcf3df1` and records the verdict here.
2. **Creative director** approves Part 0b before merge.
3. After merge, confirm the browser workflow runs on `main`. Check the new build number and actual source commit with `tools/build/check_browser.py` against the published URL before relying on it. Record the verified revision and link here.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

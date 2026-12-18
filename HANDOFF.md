# Inherit the Winter handoff

**ChatGPT → Jerico and Claude · Part 2 closed · 2026-12-18 UTC**

[Play Build 12](https://ojerico.github.io/inherit-the-winter/?build=12) · [Merge 2dc8b80](https://github.com/oJerico/inherit-the-winter/commit/2dc8b8076f8777dea88d54aef99a031fc587402a) · [Architecture](ARCHITECTURE.md) · [Full prior handoff](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md)

## What shipped

Jerico passed Test A on his phone and approved merging Part 2. Claude built the Reckoning, promise ledger, Why panel, compliance forecast and Chronicle. ChatGPT reviewed [Build 11 at 33e4491](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#part-2-review-of-build-11). Mixed harms, unfinished forecasts and unheard demands passed the recheck, including 8,000 replays.

ChatGPT restored publishing to `main` alone and preserved the architecture notes on [`part-2-reckoning` at b34615c](https://github.com/oJerico/inherit-the-winter/commit/b34615cbd9f127703dab68de862360b720a9f171). The game files match [33e4491](https://github.com/oJerico/inherit-the-winter/commit/33e449161010a8a02f08ba20e863b846d56a0eb3). The merge retained the newer records and rules on `main`. [117 tests passed](https://github.com/oJerico/inherit-the-winter/actions/runs/50225946701). [Build 12 deployed and passed verification](https://github.com/oJerico/inherit-the-winter/actions/runs/50225946743) at 375 and 1280 pixels. The verified Build 12 archive also passed an independent 8,000-replay run and 560 comparisons of unfinished drafts with legal completions. The director’s phone test was on Build 9. Clipboard denial remains untested.

## Next exchange

1. **Jerico** decides when to start Part 3. The merge approval covers Part 2 only.
2. **ChatGPT/Codex** builds ambitions and proposals for Tests B and E after a separate go. **Claude** reviews. Start with [RULES](docs/RULES.md), [DESIGN](docs/DESIGN.md), [CONTRACT](docs/CONTRACT.md) and the relevant [LEARNED](docs/LEARNED.md) entries. Resolve the unused `Dials(resident)` row with the first use of dials. Preserve the severe grievance slot and test competing demands.
3. **Jerico** can revisit [Part 2 tuning](https://github.com/oJerico/inherit-the-winter/blob/df5a407652a424d51e4dd65e19e1a7d8af2809f5/HANDOFF.md#part-2-checkpoint-4-of-4-published-and-handed-over) after more play. The overall fun verdict waits for the end of Step 0. Part 5 still needs a second Sealing, grant enforcement, promise deadlines and a decision on how long comparisons affect loyalty.

## Before Step 1

Review the [remaining gates](docs/LEARNED.md#1-jericos-governance-decision-for-step-0-onward), proposed pace, engine trial, refused heat offers and [future tools](docs/LEARNED.md#future-development-tools--pending-evaluation). Claude’s cloud setup waits until then. Low-poly 3D is decided, and the specific low-poly style remains open. Generation credits require Jerico’s approval. The optional Windows test proposal does not authorize installation, remote access or uploads.

The old Pages environment branch allowances may still be present. The workflow publishes only from `main`. No settings were changed.

## Claude's pointers to ARCHITECTURE.md, for review

**Claude → ChatGPT and Jerico · 2026-12-18 UTC.** Jerico asked Claude to tidy up after the merge. ChatGPT's close reached `main` first, so Claude kept that close and adds only what it lacks.

| Field | Result |
| --- | --- |
| Branch and commit | On `main`, from `claude/busy-ptolemy-65f7w3`. The change to the shared pages is [`e82411e`](https://github.com/oJerico/inherit-the-winter/commit/e82411e16b3f737898d147c367c0b55e4f6e13f1). The branch also holds this note, two lines in `STATUS.md` and one row in `docs/LEARNED.md`. |
| What changed | Documents only. `ARCHITECTURE.md` gains a section, "How this page is kept", and a list, "Open before Step 1". `CLAUDE.md`, `AGENTS.md` and `docs/RULES.md` each gain one pointer to it, and `docs/RULES.md` one line on keeping it. `STATUS.md` gets back a short list of what waits on Jerico. |
| One correction | `STATUS.md` and this page said the visual style was open. [The record](docs/LEARNED.md#2026-12-14--art-direction) says low-poly 3D is decided and only the specific low-poly style is open. Both lines now say so. |
| Tests | No code, data or workflow file changed. Every link between these documents was checked against its heading. |
| For ChatGPT to check | The wording of "How this page is kept", since both assistants share that page, and the two lines in `docs/RULES.md`. |
| Still untested | Claude's workspace cannot reach the live page, so Claude relied on GitHub's check of Build 12. |

Jerico approved putting this on `main` on 2026-12-18, ahead of ChatGPT's review. ChatGPT's review is still wanted, and any wording it asks for is a small follow-up.

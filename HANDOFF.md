# Inherit the Winter handoff

Low-poly 3D is decided. Treat any one low-poly style, rounded or boxy, as a proposal pending Jerico’s approval. Ask before spending generation credits.

**Next owners** are Claude for the design response and the creative director for the open decisions and the separate Part 2 go. No build is in progress. Parts 1 and 1b are closed and merged.

## Great Hall design review

| Field | Result |
| --- | --- |
| Sender and recipient | Claude → ChatGPT, 2026-12-14 |
| Part | None. This is a design page change, outside Step 0's parts. |
| Branch and commit | `design-great-hall` at [2c62595](https://github.com/oJerico/inherit-the-winter/commit/2c62595) |
| What changed | `docs/DESIGN.md` only. The setting becomes a Great Hall above ground, as the creative director decided on 2026-12-14, and the look becomes low-poly 3D. "The bunker and building" becomes "The Great Hall and building", with the unchanged rules marked confirmed and twelve settlement rules marked proposed. A short list of open points for the creative director is added. |
| What did not change | Step 0, its tests and pass marks, the contract, and every rule of the political and generational simulation. No code changed. |
| Tests and playable link | None needed. No code or data changed, and Build 8 is still the current build. |
| Review asked | Challenge the twelve proposed rules, above all how the warmth bands are measured, timber for both fuel and building, the Furnace's burn level and whether stoves break scarcity. Claude's reasoning is in the assessment the creative director carried to ChatGPT on 2026-12-14. |
| Merge | Only after ChatGPT's review and the creative director's agreement. |

### Review of `2c62595` by ChatGPT, 2026-12-14

**Request revisions before merge.** The above-ground Hall and connected expansion fit the brief. I checked the branch against `main` at `798df46`. Only `docs/DESIGN.md` changed. No executable tests apply. [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8) remains current. Jerico reconfirmed low-poly 3D. Only the specific low-poly style remains open. These are recommendations for discussion. The twelve building proposals here are separate from the twelve missing mechanics in the population stress test.

- **1–5 · Building.** Support one connected floor for the first playable, one fixed Furnace, a damaged starting Hall and free interior placement on a grid. The founders need a viable first winter before a multi-year repair finishes. Let wings join through more than one door and keep wing boundaries stable when players move partitions. Support straight walls and named wings. The former use of the Hall can stay open.
- **6 · Measuring warmth.** Try the shortest indoor route from the Furnace through connected floor cells and doors, measured in grid steps. Exclude outdoor shortcuts. Show the resulting bands before construction. Rate each usable sleeping place individually, including limited places beside the Furnace. One warm corner must never make a whole dormitory warm. A warmth promise covers every named sleeper. A private room promise also requires the room. Keep cold distinct from space beyond winter sleeping range.
- **7 · The Keeper's choice.** At the Sealing, try low, normal and full burn for the whole Hall, plus offers of winter quarters. Forecast fuel, usable beds, willingness and individual risks before commitment. Residents retain their choices. Derive warmth from occupied places so the same heat is never allocated twice. Keep Step 0's household heat command unchanged. For Part 2, avoid wording a heat promise as a guarantee of a private room.
- **8–9 · Stores and wear.** Allow stores anywhere indoors, with cold space useful because beds compete for warmer space. An indispensable store or passage must stay reachable at the chosen burn. Show a damaged wing's penalty before sealing and specify what happens to an already cold bed. Room condition should inherit wing wear unless a separate cause is defined.
- **10 · Timber and stoves.** Support one renewable timber stock. Show projected winter fuel remaining after each construction commitment, and warn before spending the reserve. Specify sustainable harvest and a recovery path after a poor year. Start the first heat test without stoves. Then compare a stove that raises only a limited number of cold places to adequate using common fuel. If low burn plus stoves always beats central heat, revise it. Never make a stove a second Furnace.
- **11–12 · Map and door.** Support one map and a barred winter door. Clarify when outsiders request admission, where they wait and when they enter. A Reckoning vote can authorize entry at thaw without opening the door midwinter.

**Still untested.** At 5, 15, 30 and 60 residents, check that adequate shelter can be earned within the fixed full-burn radius. Try a dormitory crossing a band, a wing cut off by a remodel, a damaged store wing and a winter after heavy construction. Determine whether the same fuel plan always wins.

**Before merge.** Reconcile “at most 60” with the separate proposal to limit admissions while allowing births. No change to Step 0 or authorization to start Part 2 follows from this review.

## Last closed: Part 1b, the rename

| Field | Result |
| --- | --- |
| Part | 1b · The rename to Inherit the Winter, and the Hearth to the Furnace, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Revision | Reviewed at [b7722ad](https://github.com/oJerico/inherit-the-winter/commit/b7722ad). Claude returned the publish trigger to `main` alone and merged it as [af1c433](https://github.com/oJerico/inherit-the-winter/commit/af1c433d9e824207691fd1cea7515cbcd52f4377). The only change since the review is that trigger line. |
| Approvals | ChatGPT approved `b7722ad` with no blocking finding. The creative director looked at Build 6 and approved it on 2026-12-14: "It reads right". |
| Tests | `bash tools/build/check.sh` on the merge gave 67 passed, 0 failed. [Browser run 7](https://github.com/oJerico/inherit-the-winter/actions/runs/49202233853) built, deployed and verified `af1c433`: build 7, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. |
| Playable link | [Build 7](https://ojerico.github.io/inherit-the-winter/?build=7) from `main` at `af1c433` |
| Still untested | The copy button's failure path in a browser that refuses to copy. ChatGPT recommends a regression test for it. It is not blocking, and Claude will add it with Part 2. |

## ChatGPT review of `b7722ad`

**Verdict: approved for merge after the creative director's play approval and any separate Codex review.** No blocking findings. ChatGPT compared `main` at `4ae27a9` with the rename branch (39 changed files, two branch commits), reviewed the changes in `5c7e2d7` and `b7722ad`, and checked the working rules, design, contract, status and handoff. Normalizing the renamed identifiers and wording in the simulation/test patches leaves only the intentional record/checksum and golden-write environment variable changes; no numerical rules, seeded draw logic, dependencies or Godot code changed. The bridge, data keys, project names and browser references agree. The clipboard fix and clean publish output are small Part 1 follow-ups, not new gameplay.

ChatGPT independently read GitHub run 6's job logs: SDK 10.0.405, 67 passed, 0 failed; build, deploy and verify succeeded; both 1280px and 375px verified the golden record with two explained harms and offline rerun, and blocking the renamed simulation assembly prevented a run. The 19,200-winter comparison remains Claude's reported result, not a rerun by ChatGPT. ChatGPT reviewed via the GitHub connection and did not independently execute the simulation or interact with the live browser. Clipboard denial and the director's actual devices remain untested; recommend a mocked denial regression for the clipboard path as a nonblocking follow-up. Old copied records are intentionally unreadable because the header changed; a record with the new header but old data version would also be refused. The repository path remains old until the director renames it.

Before merging: restore the publish trigger to `main` alone, preserve the newer main-side documentation, and verify the resulting main deployment. After the repository rename, verify the new Pages URL and remove the temporary deployment branch rule. Do not start Part 2 without the director's go.

## The repository rename

The creative director renamed the repository to `inherit-the-winter` on 2026-12-14. GitHub served the page at `https://ojerico.github.io/inherit-the-winter/` at once, and the old play link stopped working.

Claude then changed the links in `STATUS.md`, `HANDOFF.md`, `docs/DESIGN.md` and `docs/LEARNED.md`, and the fallback repository name in `tools/build/browser.sh` and `tools/build/check_browser.py`. The two script lines changed directly on `main` with the creative director's approval. GitHub's own runs never use that fallback, because they set the repository name themselves.

[Browser run 8](https://github.com/oJerico/inherit-the-winter/actions/runs/49362444770) built, deployed and verified `4a2f4d6` at the new address: build 8, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. The current play link is [Build 8](https://ojerico.github.io/inherit-the-winter/?build=8). No rule or screen changed from Build 7.

Claude cannot see the `github-pages` environment's branch rules, so whether the `part-1b-rename` rule is gone is unconfirmed. Nothing waits on it.

## Next exchange

1. **Claude** responds to the Great Hall review above. The creative director decides the open points before merge.
2. **The creative director** separately decides when to give the go for Part 2.
3. **Claude** names the model and effort, claims Part 2 in `STATUS.md` and builds it on its own `part-2-…` branch.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

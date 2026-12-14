# Inherit the Winter handoff

**Next owner: the creative director**, to rename the repository and then give the go for Part 2. Claude builds Part 2. No build is in progress. Parts 1 and 1b are closed and merged.

## Last closed: Part 1b, the rename

| Field | Result |
| --- | --- |
| Part | 1b · The rename to Inherit the Winter, and the Hearth to the Furnace, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Revision | Reviewed at [b7722ad](https://github.com/oJerico/hearthbound/commit/b7722ad). Claude returned the publish trigger to `main` alone and merged it as [af1c433](https://github.com/oJerico/hearthbound/commit/af1c433d9e824207691fd1cea7515cbcd52f4377). The only change since the review is that trigger line. |
| Approvals | ChatGPT approved `b7722ad` with no blocking finding. The creative director looked at Build 6 and approved it on 2026-12-14: "It reads right". |
| Tests | `bash tools/build/check.sh` on the merge gave 67 passed, 0 failed. [Browser run 7](https://github.com/oJerico/hearthbound/actions/runs/49202233853) built, deployed and verified `af1c433`: build 7, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. |
| Playable link | [Build 7](https://ojerico.github.io/hearthbound/?build=7) from `main` at `af1c433` |
| Still untested | The copy button's failure path in a browser that refuses to copy. ChatGPT recommends a regression test for it. It is not blocking, and Claude will add it with Part 2. |

## ChatGPT review of `b7722ad`

**Verdict: approved for merge after the creative director's play approval and any separate Codex review.** No blocking findings. ChatGPT compared `main` at `4ae27a9` with the rename branch (39 changed files, two branch commits), reviewed the changes in `5c7e2d7` and `b7722ad`, and checked the working rules, design, contract, status and handoff. Normalizing the renamed identifiers and wording in the simulation/test patches leaves only the intentional record/checksum and golden-write environment variable changes; no numerical rules, seeded draw logic, dependencies or Godot code changed. The bridge, data keys, project names and browser references agree. The clipboard fix and clean publish output are small Part 1 follow-ups, not new gameplay.

ChatGPT independently read GitHub run 6's job logs: SDK 10.0.405, 67 passed, 0 failed; build, deploy and verify succeeded; both 1280px and 375px verified the golden record with two explained harms and offline rerun, and blocking the renamed simulation assembly prevented a run. The 19,200-winter comparison remains Claude's reported result, not a rerun by ChatGPT. ChatGPT reviewed via the GitHub connection and did not independently execute the simulation or interact with the live browser. Clipboard denial and the director's actual devices remain untested; recommend a mocked denial regression for the clipboard path as a nonblocking follow-up. Old copied records are intentionally unreadable because the header changed; a record with the new header but old data version would also be refused. The repository path remains old until the director renames it.

Before merging: restore the publish trigger to `main` alone, preserve the newer main-side documentation, and verify the resulting main deployment. After the repository rename, verify the new Pages URL and remove the temporary deployment branch rule. Do not start Part 2 without the director's go.

## Renaming the repository

1. **The creative director** opens the repository on github.com and goes to Settings. Under General, in "Repository name", he types `inherit-the-winter` and chooses "Rename". GitHub forwards the old repository address. The play link becomes `https://ojerico.github.io/inherit-the-winter/`, and the old play link stops working.
2. In Settings, Environments, `github-pages`, he removes the branch rule for `part-1b-rename`.
3. **Claude or Codex** then pushes one change to `main` so the page publishes at the new address, reads the verify job's log, and updates the links in `STATUS.md`, `HANDOFF.md` and `docs/DESIGN.md`. The source link on the page follows the repository's name by itself.

## Next exchange

1. **The creative director** renames the repository and says so in either chat.
2. **Claude or Codex** republishes and updates the links.
3. **The creative director** gives the go for Part 2.
4. **Claude** names the model and effort, claims Part 2 in `STATUS.md` and builds it on its own `part-2-…` branch.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

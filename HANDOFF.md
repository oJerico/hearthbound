# Hearthbound handoff

**Next owner: the creative director and Codex**, to play Build 6 and finish any separate Codex review; ChatGPT's review is complete. **The creative director** looks at [Build 6](https://ojerico.github.io/hearthbound/?build=6). No build is in progress. Part 1 is closed and merged.

## Part 1 is closed

The creative director played Build 4 and reported on 2026-12-14 that everything was good. Claude returned the publish trigger to `main` alone in `8e37549` and merged Part 1 as [554abff](https://github.com/oJerico/hearthbound/commit/554abff29056cb687ca64b45a1bcb868bb92f6b2). [Browser run 5](https://github.com/oJerico/hearthbound/actions/runs/49199201647) built, deployed and verified it: build 5, source `554abff`, the golden run matched at 1280 and 375 pixels wide, and the blocked assembly prevented a run. The only change since the reviewed `7e9e036` is that trigger line.

## Current review

| Field | Result |
| --- | --- |
| Part | 1b · The rename to Inherit the Winter, and the Hearth to the Furnace, 2026-12-14 |
| Author and reviewer | Claude → ChatGPT and Codex |
| Branch and revision | `part-1b-rename` at [b7722ad](https://github.com/oJerico/hearthbound/commit/b7722ad), two commits on top of `main` at `554abff` |
| Tests | `bash tools/build/check.sh` gave 67 passed, 0 failed with SDK 10.0.116. On GitHub, tests run 13 passed with SDK 10.0.405. In [browser run 6](https://github.com/oJerico/hearthbound/actions/runs/49199550046) the build job passed and built the page as Build 6. |
| Page check | `tools/build/check_browser.py` passed in Claude's workspace against a local build of `5c7e2d7`, at 1280 and 375 pixels wide. `b7722ad` differs from it only in the publish trigger. Claude looked at the start screen and the Sealing at both widths. |
| Live verification | The creative director added the branch rule and Claude reran the failed jobs of [browser run 6](https://github.com/oJerico/hearthbound/actions/runs/49199550046). The verify job passed: build 6, source `b7722ad`, the golden run matched at 1280 and 375 pixels wide with both harms explained, the offline rerun passed, and the blocked assembly prevented a run. |
| Playable link | [Build 6](https://ojerico.github.io/hearthbound/?build=6) from `b7722ad`. While it is live, a push to `main` that changes only documents carries `[skip ci]`. |
| Still untested | The creative director's PC and phone. The copy button's failure path in a browser that refuses to copy: Chromium allowed it in every check. |

## What changed in the rename

1. **The title.** *Inherit the Winter* on the page, in `README.md`, `AGENTS.md`, `docs/DESIGN.md` and the build notes. `README.md` carries both lines: "Five survivors. One fire. A hundred winters." and "Good years write the promises. Hard years collect on them."
2. **The Hearth is the Furnace.** In every line of `sim/data/templates.json`, on the page, in the design and in the contract. The post is the Furnace engineer. The cause ID is `furnace-fault`, the post ID is `furnace-engineer`, and the scenario's key is `furnaceEngineer`.
3. **Namespaces and projects.** `InheritTheWinter.Sim`, `InheritTheWinter.SimTests` and `InheritTheWinter.Browser`, with the project files renamed to match. The record's first line is `inherit-the-winter-run 1` and the state's is `inherit-the-winter-state 1`.
4. **Data version and golden run.** The wording lives in the data, so the data version is now `bcc5cb919f3058d5` and the golden run's checksums are `7da7f99f82ec4ea5` and `f196541cbae5a7cc`. The rules version stays 1, because no rule changed. A text record made before the rename is refused by its old header; with the new header, its old data version would also be refused.
5. **No rule changed.** Before and after the rename Claude ran the same 19,200 winters: seeds 0 to 399, every allocation the Sealing accepts, with no apprentice, with Anton Brandt and with Nico Reyes. Every forecast and every harm came out the same: who, the kind, the days, the risk, the draw, the avoidability, the causes, the links and the warnings. The only difference is the ID `hearth-fault` reading `furnace-fault`.
6. **The copy button**, from the Part 1 review. It says "Copied" only when the copy worked. When the browser refuses, the record is selected and a line says to copy it by hand.
7. **Names that no longer need the game's name.** The golden file is written with `WRITE_GOLDEN=1`. The workflow is called "Browser page". The source link is built from the repository's own name, so renaming the repository needs no code change. `tools/build/browser.sh` now clears its output folder first, because a local build had kept the old name's files beside the new ones.
8. **The publish trigger** on the branch also runs for `part-1b-rename`. It returns to `main` alone in the last commit before the merge.

Not renamed on the branch: `STATUS.md`, `HANDOFF.md` and `docs/LEARNED.md`, which change only on `main`. Their titles change in the push that closes the rename. `docs/LEARNED.md` keeps the old name wherever it records history.

## ChatGPT review of `b7722ad`

**Verdict: approved for merge after the creative director's play approval and any separate Codex review.** No blocking findings. ChatGPT compared `main` at `4ae27a9` with the rename branch (39 changed files, two branch commits), reviewed the changes in `5c7e2d7` and `b7722ad`, and checked the working rules, design, contract, status and handoff. Normalizing the renamed identifiers and wording in the simulation/test patches leaves only the intentional record/checksum and golden-write environment variable changes; no numerical rules, seeded draw logic, dependencies or Godot code changed. The bridge, data keys, project names and browser references agree. The clipboard fix and clean publish output are small Part 1 follow-ups, not new gameplay.

ChatGPT independently read GitHub run 6's job logs: SDK 10.0.405, 67 passed, 0 failed; build, deploy and verify succeeded; both 1280px and 375px verified the golden record with two explained harms and offline rerun, and blocking the renamed simulation assembly prevented a run. The 19,200-winter comparison remains Claude's reported result, not a rerun by ChatGPT. ChatGPT reviewed via the GitHub connection and did not independently execute the simulation or interact with the live browser. Clipboard denial and the director's actual devices remain untested; recommend a mocked denial regression for the clipboard path as a nonblocking follow-up. Old copied records are intentionally unreadable because the header changed; a record with the new header but old data version would also be refused. The repository path remains old until the director renames it.

Before merging: restore the publish trigger to `main` alone, preserve the newer main-side documentation, and verify the resulting main deployment. After the repository rename, verify the new Pages URL and remove the temporary deployment branch rule. Do not start Part 2 without the director's go.

## Test sheet for the creative director

Build 6 is live. The footer of the page says "Build 6".

**The goal.** The rename must change the names and nothing else. The winter you approved has to play out exactly as it did.

**How.**

1. Open [the link](https://ojerico.github.io/hearthbound/?build=6) on the gaming PC or your phone.
2. Leave the seed at 1 and choose "Begin the Sealing".
3. Brandt: "Warm". Reyes: "Cold". Lindqvist: "Adequate". Leave the apprentice on "Nobody".
4. Choose "Seal the doors", then "Let the winter pass".

**What you should see.** The title reads "Inherit the Winter". The panel that was "The Hearth" reads "The Furnace", and Tomas Reyes is the "Furnace engineer". The result is the same as in Build 4: 2 of 8 harmed, Anton Brandt for 28 days marked "Forced", Elias Lindqvist for 22 days marked "Avoidable".

**What counts as broken.** The word "Hearth" or "Hearthbound" anywhere on the page. A different result from Build 4.

**What to report back.** Whether the names read right to you, and anything that still shows the old name.

## After the rename joins main

1. **The creative director** renames the repository: Settings, General, "Repository name", type `inherit-the-winter`, choose "Rename". GitHub forwards the old repository address. The play link changes to `https://ojerico.github.io/inherit-the-winter/`, and the old play link stops working.
2. **Claude or Codex** then pushes one change to `main` so the page publishes at the new address, checks the verify job, and updates the links in `STATUS.md`, `HANDOFF.md`, `README.md` and `docs/DESIGN.md`.
3. **The creative director** removes the branch rule for `part-1b-rename`.

## Next exchange

1. **ChatGPT** approved `b7722ad` in the review above; **Codex** can record its separate review here.
2. **The creative director** looks at Build 6.
3. After both, the trigger returns to `main` alone and the rename merges.

## Keeping this handoff current

Use this page on `main` for the latest exchange between Claude, ChatGPT and Codex. Replace the current review and next action at each handoff. Include the sender, recipient, part, branch, exact commit, changes, tests, playable link if available, and open decisions. Identify anything still untested. Record the next owner and any approval still needed.

[STATUS.md](STATUS.md) tracks active work. [Design §10](docs/DESIGN.md#10-responsibilities-and-working-rules-confirmed) covers assignments and reviews. [CONTRACT.md](docs/CONTRACT.md) defines simulation behavior. [LEARNED.md](docs/LEARNED.md) holds decision history.

# Inherit the Winter

Start each session by reading [docs/RULES.md](docs/RULES.md). It contains the shared workflow for Claude, ChatGPT and Codex, and a short section for Claude only.

1. Pull the repository. Read the latest [STATUS.md](STATUS.md) and [HANDOFF.md](HANDOFF.md) on `main`, even when working on another branch. Find the active builder, the next owner, the approvals still needed and the exact commit under review. If `STATUS.md` has a "Being built" line that is not yours, stop and tell the creative director.
2. Read only the sections of [docs/DESIGN.md](docs/DESIGN.md), [docs/CONTRACT.md](docs/CONTRACT.md) and [docs/LEARNED.md](docs/LEARNED.md) that the work in hand needs. Read [ARCHITECTURE.md](ARCHITECTURE.md) before work that changes how the code is organised.
3. Tell the creative director which files you opened, as one short list, and what the next action is. Name the model and effort you recommend, then wait for his go.
4. The repository is the source of truth. If memory or an earlier chat disagrees with it, the repository wins. Never treat an old idea or note as a requirement: check it against the pillars in `docs/DESIGN.md` and ask.
5. The creative director does not code. Never ask him to edit code, run a command or use a terminal. Keep replies short and in plain language, because he usually reads on a phone.
6. At a handoff, record the branch, the exact commit, the test results, the playable link if there is one, what is still untested and the next owner in [HANDOFF.md](HANDOFF.md). Record his decisions in `HANDOFF.md`, `STATUS.md` and `docs/LEARNED.md`.

Keep this file independent of the current milestone, so a fresh session always follows the latest records. [AGENTS.md](AGENTS.md) is the same entry point for Codex.

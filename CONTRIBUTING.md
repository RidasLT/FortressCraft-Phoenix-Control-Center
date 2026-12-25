# Contributing

**Project author: Ridas**

This is a private repository. Work starts only when Ridas asks for it. Development is suspended after 0.2.1: see [PROJECT_RESUME](PROJECT_RESUME.md).

1. Read [AGENTS](AGENTS.md). Its rules hold for people and for AI agents.
2. Check the open Issues and [KNOWN_ISSUES](docs/KNOWN_ISSUES.md). Do not repeat an investigation recorded in [docs/research](docs/research/README.md).
3. Run the baseline tests before a change and the same tests after it: [DEVELOPMENT](docs/DEVELOPMENT.md).
4. A defect shows first as a failing test. Report results with the labels PASS OFFLINE, PASS LIVE, PARTIAL, FAIL, BLOCKED, NOT TESTED. Only a run in the game is LIVE.
5. Write only the HDRP properties listed in [ARCHITECTURE](docs/ARCHITECTURE.md). The others belong to the game or to Phoenix Global Illumination.
6. Keep the Public Edition free of diagnostics, Live Tuning and network access.
7. Run `python tools/check-repository.py` before a commit.

## Never commit

Game files, Unity package sources, third-party DLLs, packages (ZIP), personal settings, saves, raw logs, tokens, referral links or QR codes.

## Authorship and rights

The project author is always **Ridas**. Work is done with the help of AI coding assistants. They are tools, not authors, and a `Co-Authored-By` line in a commit only documents such help. `InferSSD` is a technical identifier of the package, not an author.

There is no open-source license. All rights stay with the author. Access to this repository gives no right to copy, change or distribute its content. FortressCraft Phoenix, Unity and other names belong to their owners. No file of theirs is included.

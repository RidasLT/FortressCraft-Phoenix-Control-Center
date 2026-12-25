# Resume here

**Phoenix Control Center 0.2.1 Public Edition (hotfix), 2026-12-25. Work stopped; the owner's live test is next.**

1. Read [PROJECT_STATUS.md](PROJECT_STATUS.md) for the state and [AGENT_HANDOFF.md](AGENT_HANDOFF.md) for the next steps. Rules are in [AGENTS.md](AGENTS.md).
2. Ask the owner for the results of the 14 live steps (`releases/testing/v0.2.1/STATUS.md`).
3. All steps pass and the owner approves this exact ZIP: copy it to `releases/stable/v0.2.1`, verify its SHA-256, then prepare the pictures and the upload with `releases/workshop/v0.2.1/PUBLISHING-LT.md`.
4. A step fails: make a new version. Never rebuild 0.2.1 and never promote 0.2.0, which failed live. A defect shows first as a failing test: menu in `tests/MenuTests`, start and input in `tests/HostTests/Stages.cs`.

Not allowed without the owner's explicit approval: installing, starting the game or Steam, uploading, publishing, committing.

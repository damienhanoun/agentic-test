# AGENTS.md

## Goal

This repository is an experiment for agent-driven development.

The agent must work on one feature at a time from the `features/todo` folder.

## Workflow

When asked to work on the next feature:

1. Read this file.
2. Look at `features/todo`.
3. Pick the first feature file by filename order.
4. Move it to `features/doing`.
5. Read the feature carefully.
6. Explain the implementation plan before coding.
7. Implement the smallest possible solution.
8. Add or update tests.
9. Run the test suite.
10. If tests pass:
- update the feature file with implementation notes
- move it to `features/done`
11. If tests fail and cannot be fixed:
- update the feature file with failure notes
- move it back to `features/todo`

## Rules

- Work on only one feature at a time.
- Keep the diff small.
- Do not refactor unrelated code.
- Prefer simple code.
- Do not add external packages unless the feature explicitly requires it.
- Do not move a feature to `done` if tests fail.

## Validation

Before moving a feature to `done`, run:

```bash
dotnet test
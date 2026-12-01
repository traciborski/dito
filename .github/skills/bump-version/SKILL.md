---
name: bump-version
description: Release Dito by bumping its version and pushing to main.
disable-model-invocation: true
---

Follow the [release process](../../../README.md#release-process) from a clean, up-to-date `main`.

1. Bump `version.yaml` to the next minor and reset patch to zero. If the user explicitly requests a major bump, increment major and reset minor and patch to zero.
2. Move the `Unreleased` notes in `CHANGELOG.md` to the new `## X.Y.Z` section. Stop if there are no notes.
3. Commit only those two files as `Release vX.Y.Z` and push `main` to `origin`. GitHub Actions creates the tag.

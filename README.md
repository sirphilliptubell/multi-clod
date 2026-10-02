# URL protocols

Clicking a `multi-clod://` or `multiclod://` link launches (or activates) the app and performs an
action, such as importing a shared session transcript or starting a Batch Start from a workbook.
See [docs/url-protocols.md](docs/url-protocols.md) for the schemes, every action and its
parameters, error behavior and the security notes.

# Publishing a release

Releases are built and published automatically by `.github/workflows/release.yml`. Pushing a
`vX.Y.Z` tag to `main` triggers the workflow, which publishes the app, packs it with `vpk`, and
uploads the packages to a GitHub Release on this repo - the running app checks that same repo
(via Velopack's `GithubSource`) for updates.

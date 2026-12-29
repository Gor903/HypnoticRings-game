# The two repositories

| Repository | Holds |
| --- | --- |
| `Gor903/HypnoticRings-game` (this one) | the code, tests, build workflows and the privacy page's source |
| `Gor903/HypnoticRings` (public) | the privacy page, store pictures, and this repository as the `game` submodule |

The game and the store listing link to `gor903.github.io/HypnoticRings/privacy/`, served by
`Gor903/HypnoticRings`. Never rename it, make it private or turn its Pages off.

**Edit the privacy page here**, in `docs/publishing/privacy/`. The `publish` workflow copies it
to `Gor903/HypnoticRings` and moves the `game` submodule. Store pictures are kept only in `Gor903/HypnoticRings`.

That needs a deploy key which can write to `Gor903/HypnoticRings`: the public half added there with write
access, the private half stored here as the secret `PUBLIC_DEPLOY_KEY`. Without the secret the
workflow only warns.

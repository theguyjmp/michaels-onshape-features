# For agents

Working FeatureScript (Onshape) examples, indexed by technique.

1. Pick a tag in `tags/`. Each page lists files shortest first, with line numbers.
2. Open the shortest file that fits, at the lines given. Some files run past 6,000 lines: read ranges, not whole files.
3. `features/<slug>/README.md` has the description, tags, imports and Onshape link.
4. `catalog.json` holds the same data: `[].files[].tags` maps each tag to its line numbers.

Search it: `jq -r '.[].files[] | select(.tags.custom_tables and .tags.attributes) | .file' catalog.json`

## Know before you copy

- Files are exact copies from Onshape. `import(path : "<document>/<version>/<element>", version : "...")` only works inside Onshape; the feature README says what each one is. The import is pinned to a version, so the file here may be newer.
- `FeatureScript NNNN;` on the first lines is the language version. Older files may use older patterns. Check https://cad.onshape.com/FsDoc/ for the current API.
- Tags come from pattern matching on code, comments excluded. A tag means the technique is used, not that it is the best example.
- Read `NOTICE.md` before reusing code.

## Changing this repo

`README.md`, `catalog.json`, `tags/` and `features/*/README.md` are generated. Edit `tools/tags.json` or `tools/readme-header.md`, then run `node tools/build.mjs`. See `tools/README.md`.

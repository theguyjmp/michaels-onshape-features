# Tools

Node 20.11 or newer, no packages.

| File | Job |
|---|---|
| `tags.json` | Tag rules: `"tag": ["what it shows", "regex"]`. Add a tag here. |
| `build.mjs` | Writes every generated file. `--check` fails if one is stale, a feature has no tag, an import is unknown, code differs from Onshape, or a comment breaks `CONVENTIONS.md`. |
| `comment.mjs` | Applies comment edits and refuses anything that touches code. `--dry` only reports. |
| `lib/` | The FeatureScript reader and the comment style check, shared by all tools. |
| `external-documents.json` | Names for imported documents outside this repo. |
| `ingest.mjs` | Writes `features.json` and the `.fs` files from an Onshape export. Keeps the comments of files whose code did not change. |

## Refresh from Onshape

1. `elems.json`: one object per feature, `{name, description, developer, star, d, w, e, elements: [{id, name, type, data, mv}]}`, where `d/w/e` are the document, workspace and element ids. `elements` comes from `GET /api/v6/documents/d/{d}/w/{w}/elements` (`elementType`, `dataType`, `microversionId`).
2. `raw/<element id>.json`: the reply of `GET /api/v6/featurestudios/d/{d}/w/{w}/e/{e}` for each feature studio. Needs an Onshape login.
3. `node tools/ingest.mjs elems.json raw && node tools/build.mjs`

## Comment edits

`node tools/comment.mjs edits.ops` reads a plain text file. Line numbers are those before any edit; indent is added.

```
## features/grid/grid.fs
@@ 120 above
/**
 * Doc header or comment to insert above line 120.
 */
@@ 140-141 replace
// Replaces the whole comment lines 140 to 141.
@@ 150 trailing
// Replaces the comment at the end of code line 150.
@@ 160 delete
```

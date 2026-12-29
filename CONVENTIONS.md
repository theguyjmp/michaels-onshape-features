# Comment conventions

The model is [features/intersect-views](features/intersect-views/). Every file follows it exactly. Onshape's doc comment parser is picky and has bugs, and this format works around them: use only the shapes below, down to the spaces. `node tools/build.mjs --check` tests the parts a script can test.

**Comments may change. Code may not.** Each file's code has a fingerprint in `features.json`, and the check fails if it differs from Onshape.

## Doc header

Every function, predicate, enum and type has one, directly above it (above its `annotation`, if any).

```
/**
 * Returns a plane aligned with a specified axis of another plane.
 * Specified axis is string, can be: "x" or "y".
 *
 * @param originalPlane {Plane} : Original plane that is to be re-aligned.
 * @param alignmentAxis {string} : "x" or "y" will determine with axis the new plane is aligned with.
 *
 * @return {Plane} : Returns a plane that is aligned with the selected axis of the reference plane.
 */
```

- First line: a sentence that starts with a verb (Returns, Creates, Calculates, Groups) and says what it does.
- One `@param name {type} : Sentence.` per parameter, in order. Leave out `context` and `id`.
- `@return {type} : Sentence.` when it returns a value. Leave it out when it does not.
- Blank ` *` line before the first `@param` and before `@return`.
- Helpers that only serve their own feature start with `INTENDED FOR INTERNAL USE ONLY` and a blank ` *` line.

A returned map lists its fields:

```
 * @return {{
 *              @field topLeft {Plane} : Plane at the top left of the boundary.
 *              @field topRight {Plane} : Plane at the top right of the boundary.
 * }}
```

`@field` is indented 14 spaces after the `*`. Only `@return` uses `{{ }}`. A map parameter is one line: name its keys in the sentence.

Exact rules:

- Tags allowed: `@param`, `@return`, `@field`, `@value`. No others.
- One line per tag, never wrapped. The type is one word: `{query}`, `{map}`, `{string}`, `{boolean}`, `{array}`, `{number}`, `{length}`, or a FeatureScript type such as `{Plane}` or `{Vector}`. Always ` : ` with a space on both sides.
- No `{`, `}` or `@` inside the text.
- `/**` only for these headers. Everything else uses `//`.

Enums list every value:

```
/**
 * Enum for sub feature type.
 *
 * @value EXTRUDE : Extrude.
 * @value REVOLVE : Revolve.
 */
```

`defineFeature` and `defineTable` need no header: their `annotation` describes them.

## Comments in code

- On their own line above the step, at the same indent: `// Creates a bounding box.`
- One space after `//`, capital first, full stop last, verb in the "Creates / Finds / Loops through" form.
- One per logical step: each operation, loop, group of measurements and non-obvious branch. Not one per line.
- Say why when the reason is not obvious.
- In a feature's `precondition`, one per parameter group: `// Options parameters.`
- Above imports: `// Imports an icon.`, `// Imports functions for this feature studio.`
- Large groups of declarations may sit between `// Enums {` and `// Enums }`. No ruled banners (`// =====`, `//_____`).

## Never change

Copyright and licence headers, credits, thanks, and links to other people's work.

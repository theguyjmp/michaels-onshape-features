# Michael's Onshape Features

FeatureScript source of 70 custom Onshape features by Michael Pascoe (105 files), tagged by technique so people and AI agents can learn from them.

- **Find an example:** pick a tag below. Each tag page links to the exact lines, shortest file first.
- **Agents:** read [AGENTS.md](AGENTS.md); [catalog.json](catalog.json) has everything in one file.
- **Comments:** every function has a doc header in one style, see [CONVENTIONS.md](CONVENTIONS.md). The code is identical to Onshape.
- **Use a feature:** open its Onshape link and add it to your toolbar.
- **Licence:** source-available, not open source. No commercial redistribution without permission. See [NOTICE.md](NOTICE.md).

## Tags

| Tag | Files | What it shows |
|---|---|---|
| [custom_tables](tags/custom_tables.md) | 3 | Tables shown in the Onshape table panel (defineTable) and the helpers that fill them |
| [manipulators](tags/manipulators.md) | 18 | Drag handles, points and triads in the graphics area |
| [editing_logic](tags/editing_logic.md) | 60 | Fill in or change parameters while the dialog is open |
| [feature_name_template](tags/feature_name_template.md) | 13 | Feature names in the tree that show live values |
| [computed_parameters](tags/computed_parameters.md) | 12 | Values computed for the feature name or dialog |
| [dialog_buttons](tags/dialog_buttons.md) | 4 | Buttons in the feature dialog |
| [array_parameters](tags/array_parameters.md) | 30 | Repeating lists of inputs in the dialog |
| [driven_arrays](tags/driven_arrays.md) | 10 | Array items created from a selection |
| [query_variables](tags/query_variables.md) | 3 | Named, stored selections |
| [feature_list_parameters](tags/feature_list_parameters.md) | 5 | Features that take other features as input |
| [variables](tags/variables.md) | 23 | Read and write part studio variables |
| [attributes](tags/attributes.md) | 5 | Store data on geometry and find it again |
| [part_properties](tags/part_properties.md) | 30 | Set names, materials, colours and custom properties |
| [frames_cutlists](tags/frames_cutlists.md) | 6 | Frames, cut lists and their attributes |
| [sheet_metal](tags/sheet_metal.md) | 3 | Sheet metal aware code |
| [derive_instantiate](tags/derive_instantiate.md) | 11 | Bring in parts from other studios |
| [imported_data](tags/imported_data.md) | 15 | CSV, image, JSON or part studio inputs |
| [json_serialization](tags/json_serialization.md) | 3 | Turn maps into text and back |
| [string_formatting](tags/string_formatting.md) | 19 | Values and units to readable text, matching and replacing |
| [sketches](tags/sketches.md) | 18 | Sketches made in code |
| [text](tags/text.md) | 2 | Sketch text and custom fonts |
| [images](tags/images.md) | 1 | Images placed on geometry |
| [extrude](tags/extrude.md) | 15 | Extrudes |
| [revolve](tags/revolve.md) | 4 | Revolves |
| [sweep](tags/sweep.md) | 9 | Sweeps along paths |
| [loft](tags/loft.md) | 8 | Lofts |
| [booleans](tags/booleans.md) | 25 | Union, subtract, intersect |
| [fillets](tags/fillets.md) | 5 | Fillets, variable and full |
| [patterns](tags/patterns.md) | 22 | Copies and patterns |
| [transforms](tags/transforms.md) | 15 | Move bodies |
| [splitting](tags/splitting.md) | 15 | Split parts and faces |
| [face_editing](tags/face_editing.md) | 12 | Offset, move, delete or replace faces |
| [surfaces](tags/surfaces.md) | 17 | Fill, constrained, extracted and B-spline surfaces |
| [curves_splines](tags/curves_splines.md) | 21 | Splines, polylines and curves |
| [paths](tags/paths.md) | 3 | Chain edges into a path and walk along it |
| [composite_parts](tags/composite_parts.md) | 16 | Create, change and read composite parts |
| [mate_connectors](tags/mate_connectors.md) | 26 | Read and create mate connectors |
| [measuring](tags/measuring.md) | 34 | Distance, length, area and volume |
| [bounding_box](tags/bounding_box.md) | 19 | Bounding boxes |
| [raycast_collision](tags/raycast_collision.md) | 6 | Raycasts and collision tests |
| [curvature_tangency](tags/curvature_tangency.md) | 39 | Tangent planes, tangent lines and curvature |
| [robust_queries](tags/robust_queries.md) | 12 | References that survive later changes |
| [error_messages](tags/error_messages.md) | 33 | Errors, warnings and info for the user |
| [debug_preview](tags/debug_preview.md) | 43 | Coloured previews and debug entities |
| [function_library](tags/function_library.md) | 25 | Reusable functions with no feature or table of their own |

## Features

⭐ = the author's favourites.

| Feature | What it does | Tags |
|---|---|---|
| ⭐ [Cut List+](features/cut-list-plus/) | Frames cutlist but with part property and rounding options | array_parameters, booleans, bounding_box, composite_parts, curvature_tangency, curves_splines, custom_tables, editing_logic, error_messages, feature_list_parameters, frames_cutlists, function_library, measuring, part_properties, patterns, string_formatting |
| ⭐ [Deform (Pascoe)](features/deform/) | Deform a part or surface along a path (twist, curve, scale) | array_parameters, attributes, booleans, bounding_box, computed_parameters, curvature_tangency, curves_splines, debug_preview, editing_logic, error_messages, fillets, loft, manipulators, mate_connectors, measuring, paths, surfaces, transforms |
| ⭐ [Logic driven feature (Pascoe)](features/logic-driven-feature/) | Multi feature tool that can be suppressed by logic | booleans, composite_parts, curvature_tangency, debug_preview, derive_instantiate, editing_logic, error_messages, extrude, face_editing, feature_list_parameters, feature_name_template, fillets, imported_data, mate_connectors, measuring, part_properties, patterns, revolve, sweep, transforms |
| ⭐ [Property/Attribute (Pascoe)](features/property-attribute/) | Set or get properties, attributes, identity, and transientID | attributes, composite_parts, computed_parameters, dialog_buttons, editing_logic, error_messages, feature_name_template, frames_cutlists, function_library, json_serialization, part_properties, variables |
| ⭐ [Query Finder - Set Query Attribute (Pascoe)](features/query-finder-set-query-attribute/) | Quickly tag entities to be found by the query finder | attributes, computed_parameters, editing_logic, feature_name_template, query_variables, robust_queries, variables |
| ⭐ [Routing Curve + Pipe Routing + Assembly Imposters](features/routing-curve-plus-pipe-routing-plus-assembly-imposters/) | Route up to entities while maintaining references | array_parameters, computed_parameters, curvature_tangency, curves_splines, debug_preview, dialog_buttons, editing_logic, error_messages, feature_name_template, imported_data, manipulators, mate_connectors, measuring, paths |
| ⭐ [Table (Pascoe)](features/table/) | Creates a custom table or frame cutlist table | array_parameters, composite_parts, custom_tables, debug_preview, editing_logic, error_messages, feature_name_template, frames_cutlists, imported_data, part_properties, sketches, string_formatting, surfaces, text, variables |
| ⭐ [Texture (Pascoe)](features/texture/) | Adds texture to the selected face | array_parameters, booleans, curvature_tangency, curves_splines, debug_preview, dialog_buttons, driven_arrays, editing_logic, error_messages, imported_data, manipulators, measuring, patterns, raycast_collision, splitting |
| ⭐ [Variable to String (Pascoe)](features/variable-to-string/) | Converts a value with units to a readable string | computed_parameters, error_messages, feature_name_template, string_formatting, variables |
| ⭐ [Aligned bounding box (Pascoe)](features/aligned-bounding-box/) | Creates a bounding box aligned with the part selection | bounding_box, curvature_tangency, curves_splines, debug_preview, editing_logic, extrude, face_editing, function_library, mate_connectors, part_properties, robust_queries, sketches, surfaces, transforms, variables |
| ⭐ [Laser Measure](features/laser-measure/) | Measures up to an entity, optionally keep the laser spline | attributes, computed_parameters, curvature_tangency, curves_splines, debug_preview, editing_logic, error_messages, feature_name_template, mate_connectors, measuring, part_properties, raycast_collision, string_formatting, variables |
| [Analyze fillet (Pascoe)](features/analyze-fillet/) | Analyzes fillets by showing the falure regions | array_parameters, booleans, bounding_box, curvature_tangency, curves_splines, debug_preview, driven_arrays, editing_logic, error_messages, extrude, face_editing, fillets, function_library, loft, manipulators, mate_connectors, measuring, part_properties, patterns, robust_queries, sheet_metal, sketches, splitting, string_formatting, surfaces, sweep |
| [Approximate Face (Pascoe)](features/approximate-face/) | Creates an approximated surface from multiple face inputs | array_parameters, booleans, curvature_tangency, curves_splines, debug_preview, driven_arrays, editing_logic, face_editing, part_properties, robust_queries, splitting, surfaces |
| [Boolean Composites (Pascoe)](features/boolean-composites/) | A boolean tool for composite parts | booleans, composite_parts, editing_logic |
| [Boolean Groups (Pascoe)](features/boolean-groups/) | Boolean multiple groups of parts in one feature | array_parameters, booleans, editing_logic |
| [Capture Faces (Pascoe)](features/capture-faces/) | Capture faces + flood spread, for exporting then re-import performance boost | array_parameters, composite_parts, debug_preview, driven_arrays, editing_logic, part_properties, surfaces |
| [Chisel (Pascoe)](features/chisel/) | A freehand chisel tool for removing material | booleans, debug_preview, editing_logic, manipulators, patterns |
| [Compare (Pascoe)](features/compare/) | Compare parts and view the compare data | computed_parameters, debug_preview, derive_instantiate, editing_logic, error_messages, feature_name_template, imported_data, measuring, part_properties, string_formatting |
| [Composite+ (Pascoe)](features/composite-plus/) | Create composites using dynamic selections | composite_parts, debug_preview, editing_logic, part_properties |
| [Constrained Surface+ (Pascoe)](features/constrained-surface-plus/) | Creates a constrained surface from a query variable. | editing_logic, error_messages, surfaces |
| [Custom Import (Pascoe)](features/custom-import/) | A custom import tool in case you need to re-import | imported_data |
| [Decimal to fraction (Pascoe)](features/decimal-to-fraction/) | Convert decimals to fractions | variables |
| [Digits (Pascoe)](features/digits/) | Creates a sequence of numbers in a pattern or the order you select | array_parameters, bounding_box, curvature_tangency, driven_arrays, editing_logic, mate_connectors, variables |
| [Door (Pascoe)](features/door/) | Creates a portal to another dimension | array_parameters, curvature_tangency, derive_instantiate, editing_logic, imported_data, measuring, part_properties, patterns, robust_queries, sweep |
| [Draw (Pascoe)](features/draw/) | A freehand drawing tool | bounding_box, composite_parts, curvature_tangency, curves_splines, debug_preview, derive_instantiate, editing_logic, imported_data, loft, manipulators, mate_connectors, measuring, part_properties, patterns, sketches, surfaces, sweep, transforms |
| [Drawer Slides (Pascoe)](features/drawer-slides/) | Adds drawer slides to drawers | booleans, curvature_tangency, editing_logic, imported_data, measuring, patterns, transforms |
| [Fill voids (Pascoe)](features/fill-voids/) | Fills difficult to reach voids within a part | debug_preview, editing_logic, error_messages, face_editing |
| [(DEPRICATED) Frame+ (Pascoe)](features/frame-plus/) | A frame tool but with alignment options (DEPRICATED) | array_parameters, booleans, bounding_box, composite_parts, curvature_tangency, curves_splines, debug_preview, derive_instantiate, driven_arrays, editing_logic, error_messages, face_editing, frames_cutlists, imported_data, manipulators, mate_connectors, measuring, paths, patterns, raycast_collision, robust_queries, surfaces, sweep, transforms |
| [Functions feature (Pascoe)](features/functions-feature/) | Output a variable based on selection function. Loaded with tons of functions. | array_parameters, computed_parameters, error_messages, feature_name_template, json_serialization, sheet_metal, string_formatting, variables |
| [Functions Library (Pascoe)](features/functions-library/) | A collection of useful FeatureScript functions for devs | array_parameters, booleans, bounding_box, computed_parameters, curvature_tangency, curves_splines, debug_preview, derive_instantiate, editing_logic, error_messages, extrude, feature_name_template, function_library, imported_data, json_serialization, manipulators, mate_connectors, measuring, part_properties, patterns, sheet_metal, sketches, splitting, string_formatting, surfaces, transforms, variables |
| [Grid (Pascoe)](features/grid/) | Creates a grid (x,y, or z) in your part studio, for snapping | composite_parts, curvature_tangency, curves_splines, editing_logic, mate_connectors, part_properties, patterns, transforms |
| [Hinge (Pascoe)](features/hinge/) | Adds hinges to doors | booleans, curvature_tangency, editing_logic, imported_data, measuring, patterns, transforms |
| [Image (Pascoe)](features/image/) | Overlays images onto your part without manual sketches | debug_preview, editing_logic, images, imported_data, manipulators, mate_connectors, measuring, sketches, transforms |
| [Imprint (Pascoe)](features/imprint/) | Imprints a shape from your library into the part | booleans, bounding_box, composite_parts, curvature_tangency, debug_preview, derive_instantiate, editing_logic, error_messages, extrude, imported_data, manipulators, mate_connectors, part_properties, patterns, raycast_collision, splitting, string_formatting, surfaces |
| [Inputs (Pascoe)](features/inputs/) | A place for users to input data, really useful for mobile | array_parameters, attributes, dialog_buttons, driven_arrays, editing_logic, error_messages, query_variables, variables |
| [Intersect views (Pascoe)](features/intersect-views/) | Turn traditional 2d views into a 3d part | array_parameters, booleans, bounding_box, curvature_tangency, curves_splines, debug_preview, editing_logic, error_messages, extrude, function_library, mate_connectors, measuring, part_properties, revolve, splitting, transforms |
| [Island Extrude (Pascoe)](features/island-extrude/) | Extrude with an offset around the extruded face | booleans, curvature_tangency, editing_logic, extrude, face_editing |
| [Measure (Pascoe)](features/measure/) | Yet another measuring tool, I don't really use this one | array_parameters, curvature_tangency, curves_splines, debug_preview, editing_logic, measuring, string_formatting, variables |
| [Measure cut list (Pascoe)](features/measure-cut-list/) | Automatically measures selected parts and makes a cutlist | array_parameters, curvature_tangency, curves_splines, custom_tables, debug_preview, driven_arrays, editing_logic, error_messages, measuring, part_properties, patterns, string_formatting, variables |
| [Measure mate (Pascoe)](features/measure-mate/) | Sign aware measureing from a mate coordinate system | bounding_box, computed_parameters, curvature_tangency, debug_preview, editing_logic, error_messages, feature_name_template, mate_connectors, measuring, sketches, string_formatting, variables |
| [Modify composite (Pascoe)](features/modify-composite/) | Add or remove parts from an existing composite part | composite_parts, editing_logic |
| [Multi fillet (Pascoe)](features/multi-fillet/) | Automated fillets with solving iterations | array_parameters, debug_preview, error_messages, feature_list_parameters, fillets, measuring, robust_queries |
| [Offset Adjacent Faces (Pascoe)](features/offset-adjacent-faces/) | Moves all of the adjacent faces inward or outward | debug_preview, editing_logic, face_editing |
| [Pattern & Sweep (Pascoe)](features/pattern-and-sweep/) | Sweep one profile along multiple different paths at once | array_parameters, booleans, bounding_box, curvature_tangency, derive_instantiate, editing_logic, imported_data, mate_connectors, part_properties, patterns, robust_queries, surfaces, sweep, transforms |
| [Polyline (Pascoe)](features/polyline/) | A simple polyline tool for creating segmented polylines in 3D | array_parameters, composite_parts, curves_splines, debug_preview, driven_arrays, editing_logic, mate_connectors, part_properties |
| [Poly Loft (Pascoe)](features/poly-loft/) | Creates a series of zero tancency lofted surfaces between edges | booleans, editing_logic, loft |
| [Proximity pattern (Pascoe)](features/proximity-pattern/) | Creates a query feature pattern applied by proximity to target | editing_logic, feature_list_parameters, mate_connectors, patterns, query_variables, variables |
| [qThisSide (Pascoe)](features/q-this-side/) | Finds parts on one side of a mate connector (For developers) | debug_preview |
| [Reflected Ceiling Plan (Pascoe)](features/reflected-ceiling-plan/) | Creates a reflected ceiling plan by slicing and mirroring | booleans, bounding_box, editing_logic, extrude, manipulators, patterns, sketches |
| [Regen sim](features/regen-sim/) | Simulates part creation, for testing Onshape's regen time | error_messages, variables |
| [Revolve Separate (Pascoe)](features/revolve-separate/) | Revolves adjacent sketch faces as seperate bodies | editing_logic, part_properties, revolve |
| [Section (Pascoe)](features/section/) | Split the selected parts, like a section view | booleans, bounding_box, debug_preview, editing_logic, error_messages, extrude, manipulators, sketches, splitting |
| [Shape (Pascoe)](features/shape/) | Quickly insert primative shapes | array_parameters, editing_logic, extrude, loft, mate_connectors, measuring, part_properties, sketches |
| [Shelves (Pascoe)](features/shelves/) | Adds shelves and holes between two parts | array_parameters, booleans, bounding_box, curvature_tangency, curves_splines, editing_logic, extrude, measuring, part_properties, sketches |
| [Single Edge Fillet (Pascoe)](features/single-edge-fillet/) | Creates bulk single edge variable fillets. | curvature_tangency, editing_logic, fillets, measuring |
| [Spiral (Pascoe)](features/spiral/) | Creates a spiral part | booleans, curvature_tangency, curves_splines, editing_logic, extrude, face_editing, loft, manipulators, mate_connectors, revolve, sketches, splitting, surfaces, sweep |
| [Split Joints (Pascoe)](features/split-joints/) | Splits square empty "frame" like parts (DEPRICATED) | bounding_box, debug_preview, extrude, sketches, splitting |
| [Split Pattern (Pascoe)](features/split-pattern/) | Patterns a split along a part | array_parameters, curvature_tangency, measuring, splitting |
| [Spookify (Pascoe)](features/spookify/) | Creates a spookie environment (For iPhone AR View) | bounding_box, derive_instantiate, error_messages |
| [String Serializer (Pascoe)](features/string-serializer/) | Serialize and deserialize strings for passing data through non string parameters | error_messages, function_library, string_formatting, variables |
| [Surface Mate Connector (Pascoe)](features/surface-mate-connector/) | Creates a fake mate connector that can be referenced | composite_parts, editing_logic, mate_connectors, part_properties, sketches, surfaces |
| [Sweep blend (Pascoe)](features/sweep-blend/) | Blends two faces along an edge | array_parameters, booleans, curvature_tangency, curves_splines, debug_preview, editing_logic, error_messages, extrude, face_editing, function_library, loft, manipulators, measuring, part_properties, robust_queries, sketches, splitting, surfaces, sweep |
| [Sweep Separate (Pascoe)](features/sweep-separate/) | Sweeps adjacent sketch faces as separate bodies | editing_logic, part_properties, sweep |
| [Text (Pascoe)](features/text/) | Inserts text on a part | curvature_tangency, curves_splines, debug_preview, editing_logic, function_library, mate_connectors, measuring, part_properties, sketches, splitting, surfaces, text, transforms |
| [Thickness Analysis (Pascoe)](features/thickness-analysis/) | An analysis tool for measuring the thickness of two faces | curvature_tangency, curves_splines, debug_preview, editing_logic, error_messages, manipulators, measuring, part_properties, robust_queries, splitting, string_formatting, surfaces, variables |
| [Topographinator (Pascoe)](features/topographinator/) | Offsets and extrudes a given shape forming a neat shape | booleans, curvature_tangency, editing_logic, extrude, face_editing, loft, manipulators, sketches, splitting |
| [Validator (Pascoe)](features/validator/) | For checking if conditions are met | computed_parameters, debug_preview, editing_logic, error_messages, feature_name_template, measuring, variables |
| [Variable+ (Pascoe)](features/variable-plus/) | Like the variable feature, but with rounding | computed_parameters, debug_preview, editing_logic, feature_name_template, string_formatting, variables |
| [Volume optimizer (Pascoe)](features/volume-optimizer/) | Optimizes a part to match a specific volume or area | curvature_tangency, debug_preview, editing_logic, error_messages, feature_list_parameters, mate_connectors, measuring, part_properties, patterns, transforms, variables |
| [Zone Delete (Pascoe)](features/zone-delete/) | Deletes parts based on selected zones or regions | composite_parts, debug_preview, editing_logic, raycast_collision |

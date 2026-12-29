
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2105;
/* Automatically generated version */
// This module is part of the FeatureScript Standard Library and is distributed under the MIT License.
// See the LICENSE tab for the license text.
// Copyright (c) 2013-Present Onshape Inc.


// Imports an icon.
icon::import(path : "b186a13804634fd48b71cc10", version : "a1175f0bb01c69e49debddee");

// Imports the standard library and the functions this feature uses.
import(path : "onshape/std/booleanoperationtype.gen.fs", version : "2105.0");
import(path : "ab1d8cc4e09503bbdec46636", version : "f3f021b25ab8fedbe129b98d");
export import(path : "12312312345abcabcabcdeff/b61084c68a86eaf27d3b94ce/532a337c28a6fe5a6eacd744", version : "d227bb793dd0fa2074ee56c6");

import(path : "onshape/std/deleteBodies.fs", version : "2105.0");
import(path : "onshape/std/error.fs", version : "2105.0");
import(path : "onshape/std/feature.fs", version : "2105.0");
import(path : "onshape/std/frameAttributes.fs", version : "2105.0");
import(path : "onshape/std/frameUtils.fs", version : "2105.0");
import(path : "onshape/std/table.fs", version : "2105.0");
import(path : "onshape/std/topologyUtils.fs", version : "2105.0");
import(path : "onshape/std/transform.fs", version : "2105.0");

import(path : "12312312345abcabcabcdeff/332ed135b73048f1c7bc0a68/46edea06688f450f801961e1", version : "510f8726b8739d9c1bcf5506");

export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");
import(path : "488de86c47c8a94e6a0ff7bb/186e2d39342bb5ebf603b970/33da9adb161930c55b053b85", version : "bf5ad707ee5e2e8f117c0d7d");


/**
 * Enum for the unit of the lengths in names and descriptions.
 *
 * @value INCH : Inches.
 * @value FOOT : Feet.
 * @value MILLIMETER : Millimeters.
 * @value CENTIMETER : Centimeters.
 * @value METER : Meters.
 * @value YARD : Yards.
 */
export enum UnitsEnum
{
    annotation { "Name" : "in" }
    INCH,
    annotation { "Name" : "ft" }
    FOOT,
    annotation { "Name" : "mm" }
    MILLIMETER,
    annotation { "Name" : "cm" }
    CENTIMETER,
    annotation { "Name" : "m" }
    METER,
    annotation { "Name" : "yd" }
    YARD,
}


/**
 * Creates a complete column override by adding the default values to a partial one.
 *
 * @param override {map} : The column override fields. These replace the defaults.
 *
 * @return {map} : The override with isFirst, sameFramesAsPrevious and overrideAllFrames filled in.
 */
export function cutlistColumnOverride(override is map)
{
    return mergeMaps({
                "isFirst" : false, // Not used programatically by feature.
                "sameFramesAsPrevious" : false,
                "overrideAllFrames" : false
            }, override);
}

// Create a cut list from a set of frame selections.
annotation {
        "Feature Type Name" : "Cut list+",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a cutlist for frames. <br> <br> <b>Tip</b> <br> Cutlist tables can be inserted into drawings.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cutlistEditLogic"
    }
export const cutlist = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Frame selection parameters.
        annotation { "Name" : "Select all frames" }
        definition.selectAllFrames is boolean;

        if (!definition.selectAllFrames)
        {
            // BEL-172690: add filter for frames.
            annotation {
                        "Name" : "Frames",
                        "Filter" : (EntityType.BODY && BodyType.SOLID) || BodyType.COMPOSITE
                    }
            definition.frames is Query;

            annotation { "Name" : "Features" }
            definition.features is FeatureList;
        }

        annotation { "Name" : "Frames to exclude", "Filter" : EntityType.BODY }
        definition.framesToExclude is Query;

        // Assembly imposter parameters.
        annotation { "Name" : "Assembly Imposters" }
        definition.assemblyImposters is boolean;

        annotation { "Group Name" : "Imposters", "Driving Parameter" : "assemblyImposters", "Collapsed By Default" : false }
        {
            if (definition.assemblyImposters)
            {
                annotation { "Name" : "Part URL" }
                definition.framePartUrl is string;
                
                annotation { "Name" : "Config name (Profile_X)" }
                definition.configNameProfileX is string;
                
                annotation { "Name" : "Config name (Profile_Y)" }
                definition.configNameProfileY is string;

                annotation { "Name" : "Config name (Length)" }
                definition.configNameLength is string;
                
                annotation { "Name" : "Config name (Angle_1)" }
                definition.configNameAngle1 is string;
                
                annotation { "Name" : "Config name (Angle_2)" }
                definition.configNameAngle2 is string;
            }
        }

        // Part name parameters.
        annotation { "Name" : "Generate part names", "Default" : true }
        definition.generatePartNames is boolean;

        annotation { "Group Name" : "Names", "Driving Parameter" : "generatePartNames", "Collapsed By Default" : false }
        {
            if (definition.generatePartNames)
            {
                annotation { "Name" : "Delimiter", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : "_" }
                definition.nDelimiter is string;

                annotation { "Name" : "Prefix", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : "Frame" }
                definition.nPrefix is string;

                annotation { "Name" : "Item No", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : false }
                definition.nItemNo is boolean;

                annotation { "Name" : "Qty", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nQty is boolean;

                annotation { "Name" : "Standard", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nStandard is boolean;

                annotation { "Name" : "Description", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nDescription is boolean;

                annotation { "Name" : "Length", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nLength is boolean;

                annotation { "Name" : "Angle 1", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nAngle1 is boolean;

                annotation { "Name" : "Angle 2", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.nAngle2 is boolean;
            }
        }

        // Part description parameters.
        annotation { "Name" : "Generate part descriptions", "Default" : true }
        definition.generatePartDescriptions is boolean;

        annotation { "Group Name" : "Names", "Driving Parameter" : "generatePartDescriptions", "Collapsed By Default" : false }
        {
            if (definition.generatePartDescriptions)
            {
                annotation { "Name" : "Delimiter", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : "_" }
                definition.dDelimiter is string;

                annotation { "Name" : "Prefix", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : "Frame" }
                definition.dPrefix is string;

                annotation { "Name" : "Item No", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : false }
                definition.dItemNo is boolean;

                annotation { "Name" : "Qty", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dQty is boolean;

                annotation { "Name" : "Standard", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dStandard is boolean;

                annotation { "Name" : "Description", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dDescription is boolean;

                annotation { "Name" : "Length", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dLength is boolean;

                annotation { "Name" : "Angle 1", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dAngle1 is boolean;

                annotation { "Name" : "Angle 2", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.dAngle2 is boolean;
            }
        }

        // Unit, appearance and rounding parameters.
        annotation { "Name" : "Units", "UIHint" : UIHint.SHOW_LABEL }
        definition.units is UnitsEnum;

        annotation { "Name" : "Color parts", "Default" : true }
        definition.colorParts is boolean;

        annotation { "Name" : "Closed composite" }
        definition.closedComposite is boolean;

        annotation { "Name" : "Round to precision" }
        definition.roundToPrecision is boolean;

        annotation { "Group Name" : "Rounding", "Driving Parameter" : "roundToPrecision", "Collapsed By Default" : false }
        {
            if (definition.roundToPrecision)
            {
                annotation { "Name" : "(Length) Precision with units" }
                isLength(definition.lengthPrecision, { (inch) : [0, 0.001, 10000] } as LengthBoundSpec);

                annotation { "Name" : "(Angle) Precision with units" }
                isAngle(definition.anglePrecision, { (degree) : [0, 1, 10000] } as AngleBoundSpec);
            }
        }

        // Column override parameters.
        annotation {
                    "Name" : "Overrides",
                    "Item name" : "Column Override",
                    "Item label template" : "#column = #value",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER
                }
        definition.columnOverrides is array;
        for (var columnOverride in definition.columnOverrides)
        {
            // Set by editing logic and used in dialog only.  Feature should not rely on this parameter and should
            // instead just check use the array index of the override if needed.
            annotation {
                        "Name" : "Is first",
                        "UIHint" : UIHint.ALWAYS_HIDDEN
                    }
            columnOverride.isFirst is boolean;

            if (!columnOverride.isFirst)
            {
                annotation {
                            "Name" : "Same frames as previous",
                            "Default" : true
                        }
                columnOverride.sameFramesAsPrevious is boolean;
            }

            if (columnOverride.isFirst || !columnOverride.sameFramesAsPrevious)
            {
                annotation {
                            "Name" : "All frames",
                            "Default" : false
                        }
                columnOverride.overrideAllFrames is boolean;

                if (!columnOverride.overrideAllFrames)
                {
                    annotation {
                                "Name" : "Frames",
                                "Filter" : (EntityType.BODY && BodyType.SOLID) || BodyType.COMPOSITE
                            }
                    columnOverride.overrideFrames is Query;
                }
            }

            annotation {
                        "Name" : "Column",
                        "MaxLength" : 10000
                    }
            columnOverride.column is string;

            annotation {
                        "Name" : "Value",
                        "MaxLength" : 10000
                    }
            columnOverride.value is string;
        }

        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        doOneCutlist(context, id, definition);
    },
    {
            selectAllFrames : false,
            columnOverrides : []
        });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the cut list for the selected frames, then names, describes and colors the bodies.
 *
 * @param definition {map} : The feature definition.
 */
function doOneCutlist(context is Context, id is Id, definition is map)
{
    verify(!isInFeaturePattern(context), ErrorStringEnum.FRAME_CUTLIST_NO_FEATURE_PATTERN);
    // Collects temporary bodies so they can be deleted at the end.
    var bodiesToDelete = new box([]);
    // Resolves the frame selection and overrides.
    definition = modifyFramesSelection(context, definition);
    definition = adjustFramesAndOverrides(context, definition);
    // Builds the table and the composite part that carries it.
    const rows = getRows(context, id, definition, bodiesToDelete);
    const columns = getColumns(context, definition, rows);
    const compositeBody = createOpenComposite(context, id, definition.frames, { "rows" : rows, "columns" : columns }, definition.closedComposite);
    cleanUpBodies(context, id + "cleanup", bodiesToDelete);

    // Pascoe
    if (definition.generatePartNames || definition.generatePartDescriptions || definition.colorParts)
    {
        // Sets up the running total length, delimiters and composite text.
        var totalLength = 0 * inch;
        var d = isUndefinedOrEmptyString(definition.nDelimiter) ? " " : definition.nDelimiter;
        var compositeName;

        var dd = isUndefinedOrEmptyString(definition.dDelimiter) ? " " : definition.dDelimiter;
        var compositeDescription;

        // Gets the chosen unit and its abbreviation.
        var unitMultiplyer = switch (definition.units) {
                (UnitsEnum.INCH) : inch,
                (UnitsEnum.METER) : meter,
                (UnitsEnum.CENTIMETER) : centimeter,
                (UnitsEnum.MILLIMETER) : millimeter,
                (UnitsEnum.FOOT) : foot,
                (UnitsEnum.YARD) : yard,
            };

        var unitString = switch (definition.units) {
                (UnitsEnum.INCH) : "in",
                (UnitsEnum.METER) : "m",
                (UnitsEnum.CENTIMETER) : "cm",
                (UnitsEnum.MILLIMETER) : "mm",
                (UnitsEnum.FOOT) : "ft",
                (UnitsEnum.YARD) : "yd",
            };

        // Loops through each row to build the name and description of its parts.
        for (var i = 0; i < size(rows); i += 1)
        {
            const row = rows[i];
            var part = qEntityFilter(row.entities, EntityType.BODY);
            const qty = row.columnIdToCell.Qty->toString();
            const itemNo = row.columnIdToCell.Item->toString();
            const standard = row.columnIdToCell.Standard->toString();
            const description = row.columnIdToCell.Description;
            const length = roundToPrecision(row.columnIdToCell.Length.value * meter / unitMultiplyer, 3)->toString() ~ unitString;
            totalLength += row.columnIdToCell.Length * row.columnIdToCell.Qty;

            // Formats the angles. Rows without an angle keep the placeholder text.
            var angle1 = "A1Undefined";
            var angle2 = "A2Undefined";

            try silent
            {
                angle1 = roundToPrecision((row.columnIdToCell["Angle 1"].value * radian / degree), 2)->toString() ~ "°";
            }

            try silent
            {
                angle2 = roundToPrecision((row.columnIdToCell["Angle 2"].value * radian / degree), 2)->toString() ~ "°";
            }

            // Builds the part name from the selected fields.
            var name = "";
            var nameForComposite = "";
            if (definition.nItemNo)
                name ~= "[" ~ itemNo ~ "]";
            if (definition.nQty)
                name ~= (isUndefinedOrEmptyString(name) ? "" : " ") ~ "(" ~ toString(qty) ~ "X)";

            name = addToString(name, definition.nPrefix, d, !isUndefinedOrEmptyString(definition.nPrefix));
            name = addToString(name, standard, d, definition.nStandard);
            name = addToString(name, description, d, definition.nDescription);
            name = addToString(name, length, d, definition.nLength);
            name = addToString(name, angle1, d, definition.nAngle1);
            name = addToString(name, angle2, d, definition.nAngle2);

            nameForComposite = addToString(nameForComposite, definition.nPrefix, d, !isUndefinedOrEmptyString(definition.nPrefix));
            nameForComposite = addToString(nameForComposite, standard, d, definition.nStandard);
            nameForComposite = addToString(nameForComposite, description, d, definition.nDescription);
            compositeName = nameForComposite;

            // Builds the part description from the selected fields.
            var desc = "";
            var descForComposite = "";
            if (definition.dItemNo)
                desc ~= "[" ~ itemNo ~ "]";
            if (definition.dQty)
                desc ~= (isUndefinedOrEmptyString(desc) ? "" : " ") ~ "(" ~ toString(qty) ~ "X)";

            desc = addToString(desc, definition.dPrefix, d, !isUndefinedOrEmptyString(definition.dPrefix));
            desc = addToString(desc, standard, d, definition.dStandard);
            desc = addToString(desc, description, d, definition.dDescription);
            desc = addToString(desc, length, d, definition.dLength);
            desc = addToString(desc, angle1, d, definition.dAngle1);
            desc = addToString(desc, angle2, d, definition.dAngle2);

            descForComposite = addToString(descForComposite, definition.dPrefix, d, !isUndefinedOrEmptyString(definition.dPrefix));
            descForComposite = addToString(descForComposite, standard, d, definition.dStandard);
            descForComposite = addToString(descForComposite, description, d, definition.dDescription);
            compositeDescription = descForComposite;




            // Applies the name, description and color to the parts of the row.
            if (!definition.closedComposite)
            {

                if (definition.generatePartNames)
                {
                    setProperty(context, {
                                "entities" : part,
                                "propertyType" : PropertyType.NAME,
                                "value" : name
                            });
                }

                if (definition.generatePartDescriptions)
                {
                    setProperty(context, {
                                "entities" : part,
                                "propertyType" : PropertyType.DESCRIPTION,
                                "value" : desc
                            });
                }

                if (definition.colorParts)
                {
                    setProperty(context, {
                                "entities" : part,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : color(1, 1, 1)
                            });
                }
            }
        }

        // Appends the total length to the composite name and description.
        if (definition.nLength)
            compositeName ~= d ~ roundToPrecision(totalLength.value * meter / unitMultiplyer, 3)->toString() ~ unitString;
        if (definition.dLength)
            compositeDescription ~= d ~ roundToPrecision(totalLength.value * meter / unitMultiplyer, 3)->toString() ~ unitString;

        // Applies the name, description and color to the composite part.
        if (definition.generatePartNames)
        {
            setProperty(context, {
                        "entities" : compositeBody,
                        "propertyType" : PropertyType.NAME,
                        "value" : compositeName
                    });
        }

        if (definition.generatePartDescriptions)
        {
            setProperty(context, {
                        "entities" : compositeBody,
                        "propertyType" : PropertyType.DESCRIPTION,
                        "value" : compositeDescription
                    });
        }

        if (definition.colorParts)
        {
            setProperty(context, {
                        "entities" : compositeBody,
                        "propertyType" : PropertyType.APPEARANCE,
                        "value" : color(1, 1, 1)
                    });
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Appends a value and its delimiter to a string when the field is turned on.
 *
 * @param s {string} : The string to append to.
 * @param toAdd {string} : The value to add. "Undefined" is used when empty.
 * @param delimiter {string} : Placed before the value when the string is not empty.
 * @param activate {boolean} : False leaves the string unchanged.
 *
 * @return {string} : The resulting string.
 */
function addToString(s, toAdd, delimiter is string, activate is boolean)
{
    if (activate)
    {
        s ~= !isUndefinedOrEmptyString(s) ? delimiter : "";
        s ~= !isUndefinedOrEmptyString(toAdd) ? toAdd : "Undefined";
    }

    return s;
}


// Adjust inputs {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Resolves the frames to include: all frames or the selection, plus the solid bodies of selected features,
 * minus the excluded bodies.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {map} : The definition with frames updated.
 */
function modifyFramesSelection(context is Context, definition is map) returns map
{
    // Expands and decomposes the base frames selection.
    if (definition.selectAllFrames)
    {
        // Filter carefully to get only the composite body of closed composite frame segments.
        const frameClosedCompositeSegments = qFrameAllClosedCompositeSegments();
        const frameBodiesInClosedComposites = qContainedInCompositeParts(frameClosedCompositeSegments);
        const allFrameBodies = qFrameAllBodies();
        const nonCompositeFrameBodies = qSubtraction(allFrameBodies, frameBodiesInClosedComposites);
        const segments = qUnion(frameClosedCompositeSegments, nonCompositeFrameBodies);
        definition.frames = segments;
    }

    // Pascoe (Start)
    const featureBodies = qBodyType(qCreatedBy(definition.features, EntityType.BODY), BodyType.SOLID);
    definition.frames = qUnion([definition.frames, featureBodies]);
    definition.frames = qSubtraction(definition.frames, definition.framesToExclude);
    // Pascoe (End)

    verifyNonemptyQuery(context, definition, "frames", "Select frames to create a cutlist");
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the total length and end angles of a closed composite frame.
 * The length is undefined if any segment has an uncalculatable length (eg spline sweep path with no swept edges).
 *
 * @param topLevelId {Id} : The feature id.
 * @param createCurveId {function} : Returns a new id on each call.
 * @param frame {query} : The closed composite frame.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 * @param definition {map} : The feature definition.
 *
 * @return {{
 *              @field length {ValueWithUnits} : The sum of the segment lengths, or undefined.
 *              @field angle1 {ValueWithUnits} : The angle at the starting terminus, or undefined.
 *              @field angle2 {ValueWithUnits} : The angle at the ending terminus, or undefined.
 * }}
 */
function getClosedCompositeFrameLengthAndAngles(context is Context, topLevelId is Id, createCurveId is function, frame is Query, bodiesToDelete is box, definition) returns map
{
    const frameSegments = qContainedInCompositeParts(frame);
    var aggregateLength = 0 * meter;
    var startAngle = undefined;
    var endAngle = undefined;
    // Loops through each segment, adding lengths and keeping the angles at the two ends.
    for (var segment in evaluateQuery(context, frameSegments))
    {
        var lengthAndAngle = getCutlistLengthAndAngles(context, topLevelId, createCurveId(), segment, bodiesToDelete, definition);
        // If any length is undefined, the aggregate length is undefined.
        aggregateLength = (aggregateLength == undefined || lengthAndAngle.length == undefined)
            ? undefined
            : aggregateLength + lengthAndAngle.length;

        const startCompositeFrameTerminusQuery = qFrameCompositeTerminusStartFace(segment);
        if (!isQueryEmpty(context, startCompositeFrameTerminusQuery))
        {
            startAngle = lengthAndAngle.angle1;
        }
        const endCompositeFrameTerminusQuery = qFrameCompositeTerminusEndFace(segment);
        if (!isQueryEmpty(context, endCompositeFrameTerminusQuery))
        {
            endAngle = lengthAndAngle.angle2;
        }
    }

    return {
            "length" : aggregateLength,
            "angle1" : startAngle,
            "angle2" : endAngle
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Checks whether a column override reuses the frames of the override before it.
 *
 * @param overrideIndex {number} : The array index of the override.
 * @param override {map} : The column override.
 */
predicate columnOverrideIsSameFramesAsPrevious(overrideIndex is number, override is map)
{
    overrideIndex != 0; // First selection cannot be same as previous.
    override.sameFramesAsPrevious == true;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates definition.frames and each columnOverrides[i].overrideFrames to reflect the exact frames in question,
 * so that downstream code does not need to understand all the parameters in question.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {map} : The updated definition.
 */
function adjustFramesAndOverrides(context is Context, definition is map)
{
    definition.frames = decomposeNonCutlistCompositesOrderDependent(context, definition.frames);
    // Scan through manual override selections, adding them to the `definition.frames` in case these selections were
    // only made in override and not base selection.
    var explicitFrameSelections = [];
    for (var i, override in definition.columnOverrides)
    {
        if (!columnOverrideIsSameFramesAsPrevious(i, override) && !override.overrideAllFrames)
        {
            // Decompose in the same way we decompose base frame selection.
            const selection = decomposeNonCutlistCompositesOrderIndependent(definition.columnOverrides[i].overrideFrames);
            definition.columnOverrides[i].overrideFrames = selection;
            explicitFrameSelections = append(explicitFrameSelections, selection);
        }
    }
    definition.frames = qUnion([definition.frames, qUnion(explicitFrameSelections)]);

    // Handle `sameFramesAsPrevious` and `overrideAllFrames`
    for (var i, override in definition.columnOverrides)
    {
        if (columnOverrideIsSameFramesAsPrevious(i, override))
        {
            definition.columnOverrides[i].overrideFrames = definition.columnOverrides[i - 1].overrideFrames;
        }
        else if (override.overrideAllFrames)
        {
            // Doing this depends on first adding all `explicitFrameSelections` to `definition.frames`
            definition.columnOverrides[i].overrideFrames = definition.frames;
        }
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Replaces composites that are not cut lists or closed frame segments with their parts, keeping selection order.
 *
 * @param frames {query} : The selected frames.
 *
 * @return {query} : The decomposed frames.
 */
function decomposeNonCutlistCompositesOrderDependent(context is Context, frames is Query) returns Query
{
    // For loop is needed rather than set math so that we can maintain the order of the selections while decomposing
    // specific composites in-place.
    var framesToUse = [];
    for (var frame in evaluateQuery(context, frames))
    {
        if (isFrameCompositeSegment(context, frame))
        {
            // Closed composite frame segments should not be decomposed.
            framesToUse = append(framesToUse, frame);
            continue;
        }
        // Decompose non-cutlist composites into their constituent parts. Cutlists should remain a single line-item in
        // this cutlist.  Note that both a cutlist and some of its consituents could both be selected into the frames
        // QLV; in  this case there should be line items for both the cutlist and the frames themselves.
        if (!isQueryEmpty(context, qBodyType(frame, BodyType.COMPOSITE)) && isQueryEmpty(context, qFrameCutlist(frame)))
        {
            // If this is a composite that is not a cutlist, decompose it.
            framesToUse = append(framesToUse, qContainedInCompositeParts(frame));
        }
        else
        {
            framesToUse = append(framesToUse, frame);
        }
    }
    return qUnion(framesToUse);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Replaces composites that are not cut lists with their parts.
 * The same as the order dependent version, but without a for loop, as evaluation order does not matter here.
 *
 * @param frames {query} : The selected frames.
 *
 * @return {query} : The decomposed frames.
 */
function decomposeNonCutlistCompositesOrderIndependent(frames is Query) returns Query
{
    const composites = qBodyType(frames, BodyType.COMPOSITE);
    const nonCutlistComposites = qSubtraction(composites, qFrameCutlist(composites));
    return qUnion([
                qSubtraction(frames, nonCutlistComposites),
                qContainedInCompositeParts(nonCutlistComposites)
            ]);
}

// Adjust inputs }

// Gather rows {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the table rows of the cut list.
 *
 * @param topLevelId {Id} : The feature id.
 * @param definition {map} : The feature definition.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 *
 * @return {array} : Array of table rows.
 */
function getRows(context is Context, topLevelId is Id, definition is map, bodiesToDelete is box)
{
    const frameToRowInfo = buildUngroupedRows(context, definition);
    return groupRows(context, topLevelId, definition, frameToRowInfo, bodiesToDelete);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a map from individual frames to their row info.
 * Incorporates information from both the attributes attached to frames, and the column overrides present in the feature.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {map} : Each frame query maps to its index, a groupable flag and its cell data.
 */
function buildUngroupedRows(context is Context, definition is map) returns map
{
    var frameToRowInfo = {};
    // Creates one row info entry.
    const makeRowInfo = function(index is number, groupable is boolean, data is map)
        {
            return { "index" : index, "groupable" : groupable, "data" : data };
        };

    // From attribute only.
    for (var index, frame in evaluateQuery(context, definition.frames))
    {
        const frameProfileAttribute = try silent(getFrameProfileAttribute(context, frame));
        if (frameProfileAttribute != undefined)
        {
            const data = frameProfileAttribute as map; // Strip FrameProfileAttribute type tag for proper mapping.
            frameToRowInfo[frame] = makeRowInfo(index, true, data);
            continue;
        }

        const cutlistAttribute = try silent(getCutlistAttribute(context, frame));
        if (cutlistAttribute != undefined)
        {
            frameToRowInfo[frame] = makeRowInfo(index, false, { (CUTLIST_DESCRIPTION) : CUTLIST_DESCRIPTION_CUTLIST_ENTRY });
            continue;
        }

        // Non-frame, non-cutlist.
        frameToRowInfo[frame] = makeRowInfo(index, true, {});
    }

    // Incorporate overrides.
    for (var index, override in definition.columnOverrides)
    {
        const faultyColumn = { "faultyParameters" : [faultyArrayParameterId("columnOverrides", index, "column")] };
        verify(override.column != "", ErrorStringEnum.FRAME_CUTLIST_COLUMN_EMPTY, faultyColumn);

        for (var frame in evaluateQuery(context, override.overrideFrames))
        {
            // adjustFramesAndOverrides should ensure that all frames appear in this map
            verify(frameToRowInfo[frame] != undefined, "Frame not present in frameToRowInfo");

            // If value is left blank, unset the cell(s) in question rather than setting them to the empty string.
            const valueToUse = (override.value == "") ? undefined : override.value;
            frameToRowInfo[frame].data[override.column] = valueToUse;
        }
    }

    return frameToRowInfo;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups frames with matching row data and geometry and turns each group into a table row.
 *
 * @param topLevelId {Id} : The feature id.
 * @param definition {map} : The feature definition.
 * @param frameToRowInfo {map} : The result of buildUngroupedRows.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 *
 * @return {array} : Array of table rows.
 */
function groupRows(context is Context, topLevelId is Id, definition is map, frameToRowInfo is map, bodiesToDelete is box) returns array
{
    // Create candidate groups.
    // Reverses the map to pre-group by similar row data.
    var ungroupables = [];
    var groupableRowDataToFrames = {};
    for (var frame, rowInfo in frameToRowInfo)
    {
        if (!rowInfo.groupable)
        {
            ungroupables = append(ungroupables, frame);
            continue;
        }

        if (groupableRowDataToFrames[rowInfo.data] == undefined)
        {
            groupableRowDataToFrames[rowInfo.data] = [];
        }
        groupableRowDataToFrames[rowInfo.data] = append(groupableRowDataToFrames[rowInfo.data], frame);
    }

    // Determine group membership and sort.
    const unorderedGroups = finalizeGroupMembership(context, topLevelId, ungroupables, values(groupableRowDataToFrames), bodiesToDelete);
    const orderedGroups = sortGroups(frameToRowInfo, unorderedGroups);

    // Transform into table rows.
    var tableRows = [];
    const createCurveId = getUnstableIncrementingId(topLevelId + "lengthAndAngle");

    for (var index, group in orderedGroups)
    {
        const thisFrame = orderedGroups[index][0];

        var rowData = frameToRowInfo[group[0]].data; // Safe to use 0 because we partitioned groups by matching row data.

        // Adds the additional row data.
        const rowIndex = index + 1;

        rowData[CUTLIST_ITEM] = (index + 1);
        rowData[CUTLIST_QTY] = size(group);
        // Length and angle data.
        for (var frame in group)
        {
            // Pull length and angle data from the first beam that we find in the group, skip if there are no frames.
            var lengthAndAngle = undefined;
            if (isFrameCompositeSegment(context, frame))
            {
                lengthAndAngle = getClosedCompositeFrameLengthAndAngles(context, topLevelId, createCurveId, frame, bodiesToDelete, definition);
            }
            else if (try silent(getFrameProfileAttribute(context, frame) != undefined))
            {
                lengthAndAngle = getCutlistLengthAndAngles(context, topLevelId, createCurveId(), frame, bodiesToDelete, definition);
            }

            if (lengthAndAngle != undefined)
            {
                rowData[CUTLIST_LENGTH] = lengthAndAngle.length;
                rowData[CUTLIST_ANGLE_1] = lengthAndAngle.angle1;
                rowData[CUTLIST_ANGLE_2] = lengthAndAngle.angle2;
                break;
            }
        }

        // = Create row with entities from group
        // Creates a row whose entities are the bodies, edges and faces of the group.
        const allBodies = qUnion(group);
        const edgesAndFaces = qUnion([allBodies, qOwnedByBody(allBodies, EntityType.EDGE), qOwnedByBody(allBodies, EntityType.FACE)]);
        tableRows = append(tableRows, tableRow(rowData, edgesAndFaces));
    }
    return tableRows;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Splits the candidate groups by geometry and gives each ungroupable frame its own group.
 *
 * @param topLevelId {Id} : The feature id.
 * @param ungroupables {array} : Array of frame queries that are never grouped.
 * @param candidateGroups {array} : Arrays of frame queries with matching row data.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 *
 * @return {array} : Array of groups, each an array of frame queries.
 */
function finalizeGroupMembership(context is Context, topLevelId is Id, ungroupables is array, candidateGroups is array, bodiesToDelete is box) returns array
{
    var groups = [];

    // Each ungroupable gets its own group.
    for (var ungroupable in ungroupables)
    {
        groups = append(groups, [ungroupable]);
    }

    // Take the candidate groups and group by geometry.
    const booleanIdGenerator = getDisambiguatedIncrementingId(context, topLevelId + "tempBooleanBody");
    for (var frames in candidateGroups)
    {
        const groupsFromRowCandidate = groupFramesByGeometry(context, topLevelId, booleanIdGenerator, frames, bodiesToDelete);
        for (var groupFromRowCandidate in groupsFromRowCandidate)
        {
            groups = append(groups, groupFromRowCandidate);
        }
    }

    return groups;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Swaps each closed composite frame in a list for a temporary single body.
 *
 * @param createId {function} : Returns an id for a frame.
 * @param frames {array} : Array of frame queries.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 *
 * @return {array} : Array of frame queries in the same order.
 */
function replaceCompositeSegmentsWithBooleanBodies(context is Context, createId is function, frames is array, bodiesToDelete is box) returns array
{
    var modifiedFrames = [];
    for (var frame in frames)
    {
        if (isFrameCompositeSegment(context, frame))
        {
            frame = createClosedCompositeFrameTemporaryBody(context, createId(frame), frame, bodiesToDelete);
        }
        modifiedFrames = append(modifiedFrames, frame);
    }
    return modifiedFrames;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a temporary single body from a copy of the segments of a closed composite frame.
 *
 * @param tempId {Id} : The id for the temporary operations.
 * @param frame {query} : The closed composite frame.
 * @param bodiesToDelete {box} : Receives the new body.
 *
 * @return {query} : The unioned body.
 */
function createClosedCompositeFrameTemporaryBody(context is Context, tempId is Id, frame is Query, bodiesToDelete is box)
{
    // Creates a copy of the composite body and the constituent bodies.
    const patternId = tempId + "pattern";
    opPattern(context, patternId, {
                "entities" : frame,
                "transforms" : [identityTransform()],
                "instanceNames" : ["copy"]
            });
    // opDeleteBodies dissolves composite bodies but it deletes constituent bodies, so first filters.
    const dissolveId = tempId + "dissolve";
    const compositeCopy = qCreatedBy(patternId, EntityType.BODY)->qCompositePartTypeFilter(CompositePartType.CLOSED);
    const segmentCopy = qUnion(evaluateQuery(context, qContainedInCompositeParts(compositeCopy)));

    opDeleteBodies(context, dissolveId, {
                "entities" : compositeCopy,
                "compositePartOption" : CompositePartDeleteOptions.DISSOLVE
            });

    // Boolean the tracked bodies.
    const booleanId = tempId + "boolean";
    opBoolean(context, booleanId, {
                "tools" : segmentCopy,
                "operationType" : BooleanOperationType.UNION
            });

    const resultingBodies = evaluateQuery(context, segmentCopy);
    verify(size(resultingBodies) == 1, ErrorStringEnum.FRAME_BAD_COMPOSITE_SEGMENT, { "entities" : qContainedInCompositeParts(frame) });
    bodiesToDelete[] = append(bodiesToDelete[], resultingBodies[0]);
    return resultingBodies[0];
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns an array of arrays where each entry is an array of parts that are geometrically matched to each other.
 *
 * @param topLevelId {Id} : The feature id.
 * @param booleanIdGenerator {function} : Returns ids for temporary bodies.
 * @param frames {array} : Array of frame queries.
 * @param bodiesToDelete {box} : Collects temporary bodies to delete later.
 *
 * @return {array} : Array of groups.
 */
function groupFramesByGeometry(context is Context, topLevelId is Id, booleanIdGenerator is function, frames is array, bodiesToDelete is box) returns array
{
    // BEL-206510: Adding multiple composites to replace with composites caused id duplication errors.
    const createIdFn = isAtVersionOrLater(context, FeatureScriptVersionNumber.V2071_CUTLIST_ID_FIX)
        ? booleanIdGenerator
        : getDisambiguatedIncrementingId(context, topLevelId + "tempBooleanBody");

    // Clusters the bodies, using single bodies in place of closed composites.
    const substitutedFrames = replaceCompositeSegmentsWithBooleanBodies(context, createIdFn, frames, bodiesToDelete);
    const clusters = clusterBodies(context, { "bodies" : qUnion(substitutedFrames), "relativeTolerance" : 0.01 });
    // Maps each cluster of indices back to the original frames.
    var groups = [];
    for (var cluster in clusters)
    {
        const groupedParts = mapArray(cluster, function(x)
            {
                return frames[x];
            });
        groups = append(groups, groupedParts);
    }
    return groups;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sorts the groups by the earliest selection index of their frames.
 *
 * @param frameToRowInfo {map} : The result of buildUngroupedRows.
 * @param unorderedGroups {array} : Array of groups of frame queries.
 *
 * @return {array} : The sorted groups.
 */
function sortGroups(frameToRowInfo is map, unorderedGroups is array) returns array
{
    // Finds the smallest selection index in each group.
    var groupsWithIndexInfo = mapArray(unorderedGroups, function(group)
    {
        var smallestIndex = inf;
        for (var frame in group)
        {
            const index = frameToRowInfo[frame].index;
            smallestIndex = (index < smallestIndex) ? index : smallestIndex;
        }
        return { "group" : group, "smallestIndex" : smallestIndex };
    });

    // Sorts the groups by that index.
    const orderedGroupsWithIndexInfo = sort(groupsWithIndexInfo, function(groupA, groupB)
        {
            return groupA.smallestIndex - groupB.smallestIndex;
        });

    // Strip index info and return just the group itself.
    return mapArray(orderedGroupsWithIndexInfo, function(groupWithIndexInfo)
        {
            return groupWithIndexInfo.group;
        });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Deletes the temporary bodies, if there are any.
 *
 * @param cleanupId {Id} : The id for the delete operation.
 * @param bodiesToDelete {box} : Holds an array of body queries.
 */
function cleanUpBodies(context is Context, cleanupId is Id, bodiesToDelete is box)
{
    if (bodiesToDelete[] != [])
    {
        opDeleteBodies(context, cleanupId, {
                    "entities" : qUnion(bodiesToDelete[])
                });
    }
}

// Gather rows }

// Gather columns {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the table columns for the cells used by the rows, in display order.
 *
 * @param definition {map} : The feature definition.
 * @param rows {array} : Array of table rows.
 *
 * @return {array} : Array of table column definitions.
 */
function getColumns(context is Context, definition is map, rows is array) returns array
{
    // Item, Qty, Standard, and Description should come at the beginning of the table, if present.
    // Length and Angles should come at the end of the table, if present
    // Other custom columns should come in the middle.
    var startColumns = {
        (CUTLIST_ITEM) : { "index" : 0, "seen" : false },
        (CUTLIST_QTY) : { "index" : 1, "seen" : false },
        (CUTLIST_STANDARD) : { "index" : 2, "seen" : false },
        (CUTLIST_DESCRIPTION) : { "index" : 3, "seen" : false }
    };
    var endColumns = {
        (CUTLIST_LENGTH) : { "index" : 0, "seen" : false },
        (CUTLIST_ANGLE_1) : { "index" : 1, "seen" : false },
        (CUTLIST_ANGLE_2) : { "index" : 2, "seen" : false }
    };
    // Records which columns appear in any row.
    var midColumnSet = {};
    for (var row in rows)
    {
        for (var columnId, _ in row.columnIdToCell)
        {
            if (startColumns[columnId] != undefined)
            {
                startColumns[columnId].seen = true;
            }
            else if (endColumns[columnId] != undefined)
            {
                endColumns[columnId].seen = true;
            }
            else
            {
                midColumnSet[columnId] = true;
            }
        }
    }

    // Take only the seen columns and apply the proper ordering.
    const getSeenColumnNamesInOrder = function(columnMap is map)
        {
            // Take only seen columns.
            var unorderedColumns = [];
            for (var columnKeyValuePair in columnMap)
            {
                if (columnKeyValuePair.value.seen)
                {
                    unorderedColumns = append(unorderedColumns, columnKeyValuePair);
                }
            }
            // Order appropriately.
            const orderedColumns = sort(unorderedColumns, function(columnKeyValuePairA, columnKeyValuePairB)
                {
                    return columnKeyValuePairA.value.index - columnKeyValuePairB.value.index;
                });
            // Strip down to the name.
            return mapArray(orderedColumns, function(columnKeyValuePair)
                {
                    return columnKeyValuePair.key;
                });
        };

    var columns = getSeenColumnNamesInOrder(startColumns);
    // Adds the middle columns in map iteration order.
    for (var midColumnName, _ in midColumnSet)
    {
        columns = append(columns, midColumnName);
    }
    columns = concatenateArrays([columns, getSeenColumnNamesInOrder(endColumns)]);

    // Creates a column definition for each name.
    return mapArray(columns, function(column)
        {
            return tableColumnDefinition(column, column);
        });
}

// Gather columns }

// Finalize {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the composite part that contains the frames and attaches the cut list table to it.
 *
 * @param compositePartId {Id} : The id of the composite part operation.
 * @param frames {query} : The frames to include.
 * @param tableData {map} : The columns and rows of the table.
 * @param closed {boolean} : True makes the composite closed.
 *
 * @return {query} : The bodies created by the composite part operation.
 */
function createOpenComposite(context is Context, compositePartId is Id, frames is Query, tableData is map, closed is boolean) returns Query
{
    // Create open composite containing the frames.
    opCreateCompositePart(context, compositePartId, { "bodies" : frames, "closed" : closed });
    const compositePartQuery = qCreatedBy(compositePartId, EntityType.BODY)->qCompositePartTypeFilter(CompositePartType.OPEN);

    const bodyQuery = qCreatedBy(compositePartId, EntityType.BODY);
    const attribute = cutlistAttribute(compositePartId, table("Cutlist", tableData.columns, tableData.rows, compositePartQuery));
    setCutlistAttribute(context, bodyQuery, attribute);

    return bodyQuery;
}

// Finalize }

// Editing logic {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Marks the first column override and runs the CADSharp URL editing logic.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The new definition.
 * @param isCreating {boolean} : True while the feature is being created.
 *
 * @return {map} : The updated definition.
 */
export function cutlistEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean) returns map
{
    for (var i, _ in definition.columnOverrides)
    {
        // For proper display control of `sameFramesAsPrevious` checkbox
        definition.columnOverrides[i].isFirst = (i == 0);
    }

    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    return definition;
}

// Editing logic }

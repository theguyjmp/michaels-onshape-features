FeatureScript 2599;
import(path : "onshape/std/common.fs", version : "2599.0");

// Imports functions for this feature studio.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
export import(path : "b1d09c5e0246be7b23c22292/e3f9bfbec1e35fa974d361b9/b2fd066143872bf1cd73ced7", version : "236dfdc4f861d54ace668a7e");
export import(path : "12312312345abcabcabcdeff/2b6dbc70ad56e90f1930a5db/c286c303e24d4255bf459f53", version : "bab4693c85b2e4669ef7d068");
// Imports the feature's icon.
icon::import(path : "b8bd624a23da581c0c2a4c25", version : "b30dbe2c49cf09eef48a89c1");


/**
 * Enum for the pattern of the numbers.
 *
 * @value RADIAL : Radial.
 * @value SINGLE : Single.
 */
export enum Pattern
{
    annotation { "Name" : "Radial" }
    RADIAL,
    // annotation { "Name" : "Linear" }
    // LINEAR,
    annotation { "Name" : "Single" }
    SINGLE,
}

annotation {
        "Feature Type Name" : "Digits",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a sequence of numbers in a pattern or the order you place them. <br> <br>",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "editLogic2" }
export const digits = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Boolean and pattern parameters.
        annotation { "Name" : "Boolean enum", "Default" : BooleanScopeLocal.NEW, "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.booleanEnum is BooleanScopeLocal;

        annotation { "Name" : "Pattern", "UIHint" : UIHint.SHOW_LABEL }
        definition.pattern is Pattern;

        // Path parameters.
        annotation { "Name" : "Paths", "Item name" : "Path",
                    "Driven query" : "entity", "Item label template" : "#count", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
        definition.paths is array;
        for (var path in definition.paths)
        {
            annotation { "Name" : "Path", "Filter" : EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            path.entity is Query;

            annotation { "Name" : "Count", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isInteger(path.count, { (unitless) : [-10000, 1, 10000] } as IntegerBoundSpec);

            annotation { "Name" : "Rotation", "UIHint" : UIHint.MATCH_LAST_ARRAY_ITEM }
            isAngle(path.thisRotation, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

            annotation { "Name" : "Reorient secondary axis", "UIHint" : [UIHint.MATE_CONNECTOR_AXIS_TYPE, UIHint.MATCH_LAST_ARRAY_ITEM], "Default" : MateConnectorAxisType.PLUS_X }
            path.clocking is MateConnectorAxisType;

            annotation { "Name" : "Override defaults", "UIHint" : UIHint.MATCH_LAST_ARRAY_ITEM }
            path.overrideDefaults is boolean;

            if (path.overrideDefaults)
            {
                annotation { "Name" : "Size", "UIHint" : UIHint.MATCH_LAST_ARRAY_ITEM }
                isLength(path.thisSize, { (inch) : [0, 0.5, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Offset X", "UIHint" : UIHint.MATCH_LAST_ARRAY_ITEM }
                isLength(path.thisOffsetX, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Offset Y", "UIHint" : UIHint.MATCH_LAST_ARRAY_ITEM }
                isLength(path.thisOffsetY, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }
        }

        // Merge scope parameters.
        if (definition.booleanEnum != BooleanScopeLocal.NEW)
        {
            annotation { "Name" : "Merge scope", "Filter" : EntityType.FACE || EntityType.BODY }
            definition.mergeScope is Query;
        }

        // Text and count parameters.
        annotation { "Name" : "Text height", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.textHeight1, { (inch) : [0, 1, 10000] } as LengthBoundSpec);

        annotation { "Name" : "isOne", "UIHint" : UIHint.ALWAYS_HIDDEN }
        definition.isOne is boolean;

        annotation { "Name" : "isCylinder", "UIHint" : UIHint.ALWAYS_HIDDEN }
        definition.isCylinder is boolean;

        annotation { "Name" : "Remember count", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.rememberCount is boolean;

        // Numbering parameters.
        if (definition.pattern != Pattern.SINGLE)
        {
            if (!definition.rememberCount)
            {
                annotation { "Name" : "Starting number" }
                isInteger(definition.start, { (unitless) : [-10000, 0, 10000] } as IntegerBoundSpec);
            }

            if (definition.isOne)
            {
                annotation { "Name" : "Ending number" }
                isInteger(definition.end, { (unitless) : [-10000, 9, 10000] } as IntegerBoundSpec);
            }
        }

        // Location parameters.
        annotation { "Group Name" : "Location Settings", "Collapsed By Default" : true }
        {
            if (definition.booleanEnum != BooleanScopeLocal.SPLIT)
            {
                annotation { "Name" : "Depth", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isLength(definition.depth, { (inch) : [-10000, 0.1, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Opposite direction", "UIHint" : [UIHint.OPPOSITE_DIRECTION, UIHint.REMEMBER_PREVIOUS_VALUE] }
                definition.oppositeDirection is boolean;
            }

            if (!definition.isCylinder)
            {
                if (definition.pattern != Pattern.SINGLE)
                {
                    annotation { "Name" : "Auto size", "Default" : true }
                    definition.autoSize is boolean;

                    if (!definition.autoSize)
                    {
                        annotation { "Name" : "Total size" }
                        isLength(definition.size, { (inch) : [0, 5, 10000] } as LengthBoundSpec);
                    }
                }

                annotation { "Name" : "Offset X" }
                isLength(definition.offsetX, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Offset Y" }
                isLength(definition.offsetY, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }

            annotation { "Name" : "Rotation" }
            isAngle(definition.rotation, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

            if (definition.pattern != Pattern.SINGLE)
            {
                annotation { "Name" : "Reverse direction", "UIHint" : [UIHint.OPPOSITE_DIRECTION_CIRCULAR, UIHint.REMEMBER_PREVIOUS_VALUE] }
                definition.reverseDirection is boolean;
            }

            if (definition.isOne && definition.pattern != Pattern.SINGLE)
            {
                annotation { "Name" : "Text offset X" }
                isLength(definition.textOffsetX, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Text offset Y" }
                isLength(definition.textOffsetY, { (inch) : [-10000, 0.1, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Text rotation" }
                isAngle(definition.textRotation, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

                annotation { "Name" : "Align text", "Default" : true }
                definition.alignText is boolean;
            }
        }

        // Text settings parameters.
        TextSettingsPredicatePascoe(definition);
        
        // cadsharpUrlPredicate(definition);
    }
    {
        const sizePath = size(definition.paths);
        const countVariableName = "count";

        // Starts one below the first number, since the count increases before each use.
        var count = definition.rememberCount ? getVariable(context, countVariableName, definition.start - 1) : definition.start - 1;
        // Collects the text settings shared by every number.
        var textDef = {};
        textDef.booleanEnum = definition.booleanEnum;

        textDef.depth = definition.depth;
        textDef.oppositeDirection = definition.oppositeDirection;
        textDef.textHeight = definition.textHeight;
        textDef.font = definition.font;
        textDef.bold = definition.bold;
        textDef.italic = definition.italic;
        textDef.mirrorHorizontal = definition.mirrorHorizontal;
        textDef.mirrorVertical = definition.mirrorVertical;

        if (sizePath < 1)
            return;

        // Loops through the paths, creating one number or one pattern for each.
        for (var i = 0; i < sizePath; i += 1)
        {
            count += 1;
            const path = definition.paths[i];
            const thisPath = path.entity;
            const isFace = !isQueryEmpty(context, qEntityFilter(thisPath, EntityType.FACE));
            const isEdge = !isQueryEmpty(context, qEntityFilter(thisPath, EntityType.EDGE));
            const isMate = !isQueryEmpty(context, qBodyType(thisPath, BodyType.MATE_CONNECTOR));
            const isPlanar = !isQueryEmpty(context, qGeometry(thisPath, GeometryType.PLANE));
            const isCylinder = !isQueryEmpty(context, qGeometry(thisPath, GeometryType.CYLINDER));
            var location;
            var radius;

            // Finds the location and radius from a face.
            if (isFace)
            {
                if (definition.booleanEnum == BooleanScopeLocal.SPLIT)
                {
                    textDef.mergeScope = thisPath;
                }
                else
                {
                    textDef.mergeScope = qOwnerBody(thisPath);
                }

                const bb = evBox3d(context, {
                            "topology" : thisPath,
                            "tight" : true
                        });

                const difference = bb.maxCorner - bb.minCorner;

                if (!isCylinder)
                {
                    location = evFaceTangentPlane(context, {
                                "face" : thisPath,
                                "parameter" : vector(0.5, 0.5)
                            });

                    const centroid = evApproximateCentroid(context, {
                                "entities" : thisPath
                            });

                    location = plane(centroid, location.normal, location.x); // Ensure it is the centroid of the face not just the .5 .5 parameter.

                    const width = difference[0];
                    const height = difference[1];
                    const smallestSize = width < height ? width : height;
                    radius = smallestSize / 2;
                }
                else if (isCylinder)
                {
                    const axis = evAxis(context, {
                                "axis" : thisPath
                            });

                    location = plane(axis.origin, axis.direction);

                    const surfaceDef = evSurfaceDefinition(context, {
                                "face" : thisPath
                            });

                    radius = surfaceDef.radius;
                }
            }
            // Takes the location from a mate connector.
            else if (isMate)
            {
                location = evMateConnector(context, {
                                "mateConnector" : thisPath
                            })->plane();

                if (definition.booleanEnum == BooleanScopeLocal.SPLIT)
                {
                    textDef.mergeScope = qOwnedByBody(definition.mergeScope, EntityType.FACE);
                }

                radius = definition.size;
            }

            // Applies the offsets and rotation, using the path overrides when set.
            const offsetX = path.overrideDefaults ? path.thisOffsetX : definition.offsetX;
            const offsetY = path.overrideDefaults ? path.thisOffsetY : definition.offsetY;
            textDef.textHeight = path.overrideDefaults ? path.thisSize : definition.textHeight;

            location = rotationAround(line(location.origin, location.normal), definition.rotation) * location;

            if (!isCylinder)
                location = plane(planeToWorld(location, vector(offsetX, offsetY)), location.normal, location.x);

            // A single path with a pattern creates the whole number sequence.
            if (sizePath == 1 && definition.pattern != Pattern.SINGLE)
            {
                // Create and pattern planes.
                const qty = definition.end - definition.start + 1;

                if (!definition.autoSize)
                {
                    radius = definition.size;
                }

                radius = radius - (definition.textHeight / 2) - definition.textOffsetY;

                // Places the first number on the radius.
                var origin = planeToWorld(location, vector(definition.textOffsetX, radius));
                var firstPlane = plane(origin, location.normal, location.x);

                if (isCylinder)
                {
                    // origin = planeToWorld(location, vector(definition.textOffsetX, radius));
                    // firstPlane = plane(origin, location.normal, location.x);
                    firstPlane = evFaceTangentPlane(context, {
                                "face" : thisPath,
                                "parameter" : vector(0.5, 0.5)
                            });
                }

                if (definition.pattern == Pattern.RADIAL)
                {
                    for (var k = 0; k < qty; k += 1)
                    {
                        var angle = k * (360 / (qty)) * degree;

                        if (definition.reverseDirection)
                        {
                            angle = -angle;
                        }

                        var thisPlane = firstPlane;

                        // Rotate to pattern position.
                        if (!isCylinder)
                            thisPlane = rotationAround(line(location.origin, location.normal), angle) * thisPlane;
                        else
                            thisPlane = rotationAround(line(location.origin, location.normal), angle + definition.rotation) * thisPlane;

                        if (isCylinder)
                        {
                            thisPlane = plane(planeToWorld(thisPlane, vector(definition.textOffsetX, definition.textOffsetY)), thisPlane.normal, thisPlane.x);
                        }

                        if (!definition.alignText)
                        {
                            thisPlane = plane(thisPlane.origin, thisPlane.normal, firstPlane.x);
                        }

                        // Rotate locally.
                        thisPlane = rotationAround(line(thisPlane.origin, thisPlane.normal), definition.textRotation) * thisPlane;



                        textDef.location = thisPlane;
                        textDef.text = count->toString();

                        TextFunctionPascoe(
                            context,
                            id + "TextPattern" + count + k,
                            textDef.booleanEnum,
                            textDef.text,
                            textDef.location,
                            textDef.mergeScope,
                            textDef.depth,
                            textDef.oppositeDirection,
                            textDef.textHeight,
                            textDef.font,
                            textDef.bold,
                            textDef.italic,
                            textDef.mirrorHorizontal,
                            textDef.mirrorVertical);

                        // Re-use the count in this second loop, place at end to skip first instance since patterning will only support one selection.
                        count += 1;
                    }
                }
                else
                {

                }
            }
            else if (sizePath > 1 || definition.pattern == Pattern.SINGLE)
            {
                // Otherwise places one number at the path, turned by its secondary axis choice.
                var rotation = path.thisRotation;

                if (path.clocking == MateConnectorAxisType.PLUS_X)
                {
                    rotation += 0 * degree;
                }
                else if (path.clocking == MateConnectorAxisType.PLUS_Y)
                {
                    rotation += 90 * degree;
                }
                else if (path.clocking == MateConnectorAxisType.MINUS_X)
                {
                    rotation += 180 * degree;
                }
                else if (path.clocking == MateConnectorAxisType.MINUS_Y)
                {
                    rotation += 270 * degree;
                }

                location = rotationAround(line(location.origin, location.normal), rotation) * location;

                textDef.text = count->toString();
                textDef.location = location;

                TextFunctionPascoe(
                    context,
                    id + "Text" + count,
                    textDef.booleanEnum,
                    textDef.text,
                    textDef.location,
                    textDef.mergeScope,
                    textDef.depth,
                    textDef.oppositeDirection,
                    textDef.textHeight,
                    textDef.font,
                    textDef.bold,
                    textDef.italic,
                    textDef.mirrorHorizontal,
                    textDef.mirrorVertical);
            }
        }

        // Stores the last number for later features.
        if (definition.rememberCount)
        {
            setVariable(context, countVariableName, count);
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Editing logic function for the digits feature.
 * Numbers the paths, updates the pattern settings and keeps the two text height values equal.
 *
 * @param oldDefinition {map} : Previous feature definition.
 * @param definition {map} : Feature definition.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : Returns the updated definition.
 */
export function editLogic2(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    const sizePath = size(definition.paths);

    // Stores the index of each path for its item label.
    for (var i = 0; i < sizePath; i += 1)
    {
        definition.paths[i].count = i;
    }

    // Updates the pattern settings when the number of paths changes.
    if (sizePath != size(oldDefinition.paths))
    {
        if (sizePath <= 1)
        {
            if (sizePath == 1)
                definition.isCylinder = !isQueryEmpty(context, qGeometry(definition.paths[0].entity, GeometryType.CYLINDER));

            definition.isOne = true;
            // definition.pattern = Pattern.RADIAL;
        }
        else
        {
            definition.isOne = false;
            definition.pattern = Pattern.SINGLE;
        }
    }

    // Syncs the two text height parameters.
    if (oldDefinition.textHeight != definition.textHeight)
    {
        definition.textHeight1 = definition.textHeight;
    }
    else if (oldDefinition.textHeight1 != definition.textHeight1)
    {
        definition.textHeight = definition.textHeight1;
    }

    // if (sizePath == 1)
    // {
    //     definition.isOne = true;

    //     const isFace = !isQueryEmpty(context, qEntityFilter(definition.path, EntityType.FACE));
    //     const isEdge = !isQueryEmpty(context, qEntityFilter(definition.path, EntityType.EDGE));
    //     const isMate = !isQueryEmpty(context, qBodyType(definition.path, BodyType.MATE_CONNECTOR));

    //     if (sizePath == 1)
    //     {
    //         if (isFace)
    //         {

    //         }
    //         else if (isMate)
    //         {

    //         }
    //     }
    // }
    // else if (sizePath > 1)
    // {
    //     definition.isOne = false;
    //     definition.pattern = Pattern.LINEAR;
    // }
    // else
    // {
    //     definition.isOne = false;
    // }


    return definition;
}


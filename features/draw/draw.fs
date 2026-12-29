
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1576;
import(path : "onshape/std/common.fs", version : "2368.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Reference TransformCopy by Onshape: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
// Reference capture manipulator values by Ilya Baran: https://forum.onshape.com/discussion/16670/manipulator-change-and-editing-logic-working-together#6
// Reference Freeform Spline by Evan Reese: https://cad.onshape.com/documents/cd51f29c6937305f86a9df95/v/434140acea902a64b822f76d/e/27d79de4b4e2ddcdba150ebe

icon::import(path : "06239fd3b497cd26c89d1569", version : "f9c5c8c5f7ffb70e1c5fdde4");

// Color menu.
export enum ColorSelect
{
    annotation { "Name" : "White" }
    WHITE,
    annotation { "Name" : "Grey" }
    GREY,
    annotation { "Name" : "Black" }
    BLACK,
    annotation { "Name" : "Red" }
    RED,
    annotation { "Name" : "Orange" }
    ORANGE,
    annotation { "Name" : "Yellow" }
    YELLOW,
    annotation { "Name" : "Green" }
    GREEN,
    annotation { "Name" : "Cyan" }
    CYAN,
    annotation { "Name" : "Blue" }
    BLUE,
    annotation { "Name" : "Purple" }
    PURPLE
}

// Colors
export const COLOR =
{
        ColorSelect.BLACK : [1, 1, 1],
        ColorSelect.GREY : [77, 77, 77],
        ColorSelect.WHITE : [255, 255, 255],
        ColorSelect.RED : [226, 48, 11],
        ColorSelect.ORANGE : [248, 135, 1],
        ColorSelect.YELLOW : [255, 193, 14],
        ColorSelect.GREEN : [95, 167, 61],
        ColorSelect.CYAN : [0, 225, 248],
        ColorSelect.BLUE : [22, 81, 176],
        ColorSelect.PURPLE : [147, 0, 233]
    };


// Shape menu.
export enum Shape
{
    annotation { "Name" : "Line" }
    LINE,
    annotation { "Name" : "Circle" }
    CIRCLE,
    annotation { "Name" : "Square" }
    SQUARE,
    annotation { "Name" : "Spheres" }
    SPHERES,
    annotation { "Name" : "Custom" }
    CUSTOM
}

// Mode menu.
export enum Mode
{
    annotation { "Name" : "Spline" }
    SPLINE,
    annotation { "Name" : "Polyline" }
    POLYLINE
}

// Other studio origin system menu.
export enum otherStudioOrigin
{
    annotation { "Name" : "Part origin" }
    PART,
    annotation { "Name" : "World origin" }
    WORLD,
}

// Other studio origin location menu.
export enum otherOriginPlacement
{
    annotation { "Name" : "Bottom Left" }
    BOTTOM_LEFT,
    annotation { "Name" : "Top Left" }
    TOP_LEFT,
    annotation { "Name" : "Top Right" }
    TOP_RIGHT,
    annotation { "Name" : "Bottom Right" }
    BOTTOM_RIGHT,
}

// Required enum for flip & rotate buttons
export enum AxisType
{
    annotation { "Name" : "+X" }
    PLUS_X,
    annotation { "Name" : "+Y" }
    PLUS_Y,
    annotation { "Name" : "-X" }
    MINUS_X,
    annotation { "Name" : "-Y" }
    MINUS_Y
}

annotation { "Feature Type Name" : "Draw",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "manipulatorFunction",
        "Editing Logic Function" : "editLogic",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Freehand drawing for splines, sweeps, and lofts. <br>", }
export const draw = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Mode", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.mode is Mode;

        annotation { "Name" : "Start drawing", "Default" : true }
        definition.startDrawing is boolean;

        annotation { "Name" : "Reset" }
        definition.reset is boolean;

        annotation { "Name" : "Starting vertex", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
        definition.startEntity is Query;

        annotation { "Name" : "vertexArray", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "[]" }
        isAnything(definition.vertexArray);

        annotation { "Name" : "x" }
        isLength(definition.dx, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "y" }
        isLength(definition.dy, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "z" }
        isLength(definition.dz, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Group Name" : "Settings", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Shape", "Default" : Shape.LINE, "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            definition.shape is Shape;

            annotation { "Name" : "Color", "Default" : ColorSelect.RED, "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            definition.color is ColorSelect;

            //__________________________________________________________________________
            // Derive parameters.

            if (definition.shape == Shape.CUSTOM)
            {
                annotation { "Name" : "Same studio profile", "Default" : true }
                definition.sameStudio is boolean;

                if (definition.sameStudio == true)
                {
                    annotation { "Name" : "Profile to sweep", "Filter" : EntityType.FACE }
                    definition.profile is Query;

                    // When selecting mate connectors, I prefer having the default option to pick an existing mate connector, then a button to make a create a connector. See below:
                    annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                    definition.profileOrigin is Query;
                }
                else
                {
                    annotation { "Name" : "Profile to sweep" }
                    definition.otherStudioProfile is PartStudioData;

                    annotation { "Name" : "Profile Origin", "UIHint" : "HORIZONTAL_ENUM" }
                    definition.otherStudioOrigin is otherStudioOrigin;

                    if (definition.otherStudioOrigin == otherStudioOrigin.PART)
                    {
                        annotation { "Name" : "Origin Placement" }
                        definition.otherOriginPlacement is otherOriginPlacement;
                    }

                    annotation { "Name" : "Offset x" }
                    isLength(definition.offsetWidth, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                    annotation { "Name" : "Offset y" }
                    isLength(definition.offsetDepth, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
                }

                // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
                // to have the flip arrow on the next row use this: "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }

                annotation { "Name" : "Flip primary axis", "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }
                definition.oppositeDirectionMateAxis is boolean;

                annotation { "Name" : "Reorient secondary axis", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : AxisType.PLUS_X } // The default enum selection is PLUS_X.
                definition.secondaryAxisType is AxisType;
            }

            //__________________________________________________________________________

            if (definition.shape != Shape.CUSTOM && definition.shape != Shape.LINE)
            {
                annotation { "Name" : "Size", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isLength(definition.size, { (inch) : [0, .375, 1e5] } as LengthBoundSpec);
            }

            annotation { "Name" : "Sample Resolution", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            isLength(definition.sampleResolution, { (inch) : [0, 1, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Closed loop" }
            definition.closedLoop is boolean;

            if (!definition.closedLoop)
            {
                annotation { "Name" : "Loft to end point" }
                definition.loft is boolean;

                annotation { "Name" : "Override loft section count" }
                definition.overrideSectionCount is boolean;

                if (definition.overrideSectionCount)
                {
                    annotation { "Name" : "Loft section count" }
                    isInteger(definition.sectionCount, { (unitless) : [1, 10, 50] } as IntegerBoundSpec);
                }
            }

            annotation { "Name" : "Keep vertices" }
            definition.keepVertices is boolean;
        }

        cadsharpUrlPredicate(definition);
    }
    {
        var manipulatorMap = {};

        if (definition.shape != Shape.CUSTOM && definition.shape != Shape.LINE)
        {
            manipulatorMap.sizeManipulator = linearManipulator({
                        "base" : vector(definition.dx, definition.dy, definition.dz),
                        "direction" : vector(-1, -1, 0)->normalize(),
                        "offset" : definition.size
                    });
        }

        manipulatorMap.translateManipulator = triadManipulator({
                    "base" : vector(0 * inch, 0 * inch, 0 * inch),
                    "offset" : vector(definition.dx, definition.dy, definition.dz),
                });

        addManipulators(context, id, manipulatorMap);

        var sampledVertexArray = [];
        var sampleCount = 0;

        for (var i = 0; i < size(definition.vertexArray); i += 1)
        {
            if (i == 0)
            {
                var vect = definition.vertexArray[i];

                if (!isQueryEmpty(context, definition.startEntity))
                {
                    vect = evVertexPoint(context, {
                                "vertex" : definition.startEntity
                            });
                }

                sampledVertexArray = append(sampledVertexArray, vect);
                debug(context, vector(sampledVertexArray[sampleCount][0], sampledVertexArray[sampleCount][1], sampledVertexArray[sampleCount][2]), DebugColor.RED);
                sampleCount = sampleCount + 1;
            }
            else
            {
                const greaterThanXSample = abs(abs(sampledVertexArray[sampleCount - 1][0]) - abs(definition.vertexArray[i][0])) >= definition.sampleResolution;
                const greaterThanYSample = abs(abs(sampledVertexArray[sampleCount - 1][1]) - abs(definition.vertexArray[i][1])) >= definition.sampleResolution;
                const greaterThanZSample = abs(abs(sampledVertexArray[sampleCount - 1][2]) - abs(definition.vertexArray[i][2])) >= definition.sampleResolution;

                if (greaterThanXSample || greaterThanYSample || greaterThanZSample)
                {
                    sampledVertexArray = append(sampledVertexArray, definition.vertexArray[i]);
                    debug(context, vector(sampledVertexArray[sampleCount][0], sampledVertexArray[sampleCount][1], sampledVertexArray[sampleCount][2]), DebugColor.RED);
                    sampleCount = sampleCount + 1;
                }
            }
        }

        var startingPlane;
        var path;
        var profile;
        var transformProfile;
        var surfacesToDelete;

        if (definition.closedLoop)
        {
            sampledVertexArray = append(sampledVertexArray, sampledVertexArray[0]);
        }

        if (definition.shape != Shape.SPHERES)
        {
            if (definition.mode == Mode.SPLINE)
            {
                opFitSpline(context, id + "fitSpline1", {
                            "points" : sampledVertexArray
                        });

                path = qCreatedBy(id + "fitSpline1", EntityType.EDGE);

                const startPoint = evEdgeTangentLines(context, {
                            "edge" : path,
                            "parameters" : [0, 0]
                        });

                startingPlane = plane(startPoint[0].origin, startPoint[0].direction);
            }
            else
            {
                var lines = qNothing();

                for (var i = 0; i < size(sampledVertexArray); i += 1)
                {
                    if (i != 0)
                    {
                        opFitSpline(context, id + i + "fitSpline1", {
                                    "points" : [sampledVertexArray[i - 1], sampledVertexArray[i]]
                                });

                        const thisLine = qCreatedBy(id + i + "fitSpline1", EntityType.EDGE);

                        lines = isQueryEmpty(context, lines) ? thisLine : qUnion([lines, thisLine]);

                        if (i == 1)
                        {
                            const startPoint = evEdgeTangentLines(context, {
                                        "edge" : thisLine,
                                        "parameters" : [0, 0]
                                    });

                            startingPlane = plane(startPoint[0].origin, startPoint[0].direction);
                        }
                    }
                }

                opExtractWires(context, id + "opExtractWires1", {
                            "edges" : lines
                        });

                opDeleteBodies(context, id + "deleteBodies1", {
                            "entities" : lines
                        });

                path = qCreatedBy(id + "opExtractWires1", EntityType.EDGE);
            }

            if (definition.shape != Shape.LINE)
            {

                if (definition.shape != Shape.CUSTOM)
                {
                    var sketch1 = newSketchOnPlane(context, id + "sketch1", {
                            "sketchPlane" : startingPlane
                        });

                    if (definition.shape == Shape.CIRCLE)
                    {
                        skCircle(sketch1, "circle1", {
                                    "center" : vector(0, 0) * inch,
                                    "radius" : definition.size
                                });
                    }
                    if (definition.shape == Shape.SQUARE)
                    {
                        skRegularPolygon(sketch1, "polygon1", {
                                    "center" : vector(0, 0) * inch,
                                    "firstVertex" : vector(definition.size / 2, definition.size / 2),
                                    "sides" : 4
                                });
                    }

                    skSolve(sketch1);

                    profile = qCreatedBy(id + "sketch1", EntityType.FACE);
                    const sketchPoints = qCreatedBy(id + "sketch1", EntityType.VERTEX);

                    surfacesToDelete = qUnion([qCreatedBy(id + "sketch1", EntityType.EDGE), sketchPoints]);
                }

                if (definition.shape == Shape.CUSTOM)
                {

                    //___________________________________________________________________________________________________________
                    //
                    //                                         Prepare other studio profiles
                    //___________________________________________________________________________________________________________

                    var otherStudioProfile;
                    var otherStudioProfileOrigin = WORLD_COORD_SYSTEM;

                    if (!definition.sameStudio)
                    {
                        const instantiator = newInstantiator(id + "inst", {});
                        var queries = [];

                        var q = addInstance(instantiator, definition.otherStudioProfile, { "configuration" : {}, "transform" : transform(vector(0, 0, 0) * inch) });
                        queries = append(queries, q);
                        q = append(queries, q);
                        instantiate(context, instantiator);

                        otherStudioProfile = qOwnedByBody(q[0], EntityType.FACE);

                        if (definition.otherStudioOrigin == otherStudioOrigin.PART)
                        {
                            const evalPlane = evPlane(context, {
                                        "face" : otherStudioProfile
                                    });
                            const localCsys = planeToCSys(evalPlane);
                            const profileBox = evBox3d(context, {
                                        "topology" : otherStudioProfile,
                                        "tight" : true,
                                        "cSys" : localCsys
                                    });

                            var x;
                            var y;

                            if (definition.otherOriginPlacement == otherOriginPlacement.BOTTOM_LEFT)
                            {
                                x = profileBox.minCorner[0];
                                y = profileBox.minCorner[1];
                            }
                            if (definition.otherOriginPlacement == otherOriginPlacement.TOP_LEFT)
                            {
                                x = profileBox.minCorner[0];
                                y = profileBox.maxCorner[1];
                            }
                            if (definition.otherOriginPlacement == otherOriginPlacement.TOP_RIGHT)
                            {
                                x = profileBox.maxCorner[0];
                                y = profileBox.maxCorner[1];
                            }
                            if (definition.otherOriginPlacement == otherOriginPlacement.BOTTOM_RIGHT)
                            {
                                x = profileBox.maxCorner[0];
                                y = profileBox.minCorner[1];
                            }

                            // Reference Tim: https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92

                            var profileOrigin = toWorld(localCsys, vector(x, y, 0 * inch));
                            const profileOriginPlane = plane(profileOrigin, evalPlane.normal, evalPlane.x);
                            otherStudioProfileOrigin = coordSystem(profileOriginPlane);

                        }

                        opTransform(context, id + "transform1", {
                                    "bodies" : q[0],
                                    "transform" : transform(vector(definition.offsetWidth, definition.offsetDepth, 0 * inch))
                                });

                    }
                    //___________________________________________________________________________________________________________
                    //
                    //                                           Flip & rotate buttons
                    //___________________________________________________________________________________________________________

                    // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3

                    const c2 = definition.sameStudio == true ? evMateConnector(context, { "mateConnector" : definition.profileOrigin }) : otherStudioProfileOrigin;
                    var xAxis = c2.xAxis;
                    var zAxis = definition.oppositeDirectionMateAxis ? -c2.zAxis : c2.zAxis;

                    if (definition.secondaryAxisType == AxisType.PLUS_Y)
                    {
                        xAxis = cross(zAxis, xAxis);
                    }
                    else if (definition.secondaryAxisType == AxisType.MINUS_X)
                    {
                        xAxis = -xAxis;
                    }
                    else if (definition.secondaryAxisType == AxisType.MINUS_Y)
                    {
                        xAxis = -cross(zAxis, xAxis);
                    }

                    const originPlane = plane(c2.origin, zAxis, xAxis);

                    //___________________________________________________________________________________________________________
                    //
                    //                                               Prepare profiles
                    //___________________________________________________________________________________________________________

                    const profileDefinition = definition.sameStudio == true ? definition.profile : otherStudioProfile;
                    const evalProfile = evaluateQuery(context, profileDefinition);
                    var profileCount = -1;
                    var surfaceProfile;

                    for (var profiles in evalProfile)
                    {
                        profileCount = profileCount + 1;
                        const profileEdges = qLoopEdges(profiles);

                        opFillSurface(context, id + "opFillSurface1" + profileCount, {
                                    "edgesG0" : profileEdges,
                                });
                        const currentProfile = qCreatedBy(id + "opFillSurface1" + profileCount, EntityType.FACE);
                        const currentSurface = qCreatedBy(id + "opFillSurface1" + profileCount, EntityType.BODY);

                        surfaceProfile = profileCount == 0 ? currentProfile : qUnion([surfaceProfile, currentProfile]);
                        surfacesToDelete = profileCount == 0 ? currentSurface : qUnion([surfacesToDelete, currentSurface]);

                    }

                    transformProfile = transform(originPlane, startingPlane);

                    opPattern(context, id + "pattern1", {
                                "entities" : surfaceProfile,
                                "transforms" : [transformProfile],
                                "instanceNames" : ["profile1"]
                            });

                    profile = qPatternInstances(id + "pattern1", "profile1", EntityType.FACE);

                    surfacesToDelete = qUnion([surfacesToDelete, profile]);
                }

                //___________________________________________________________________________________________________________
                //
                //                                              Sweep profiles
                //___________________________________________________________________________________________________________

                try
                {
                    var part = 0;

                    if (!definition.loft)
                    {
                        opSweep(context, id + "sweep1", {
                                    "profiles" : profile,
                                    "path" : path
                                });

                        part = qCreatedBy(id + "sweep1", EntityType.BODY);
                    }
                    else if (!definition.closedLoop)
                    {
                        const points = qAdjacent(path, AdjacencyType.VERTEX, EntityType.VERTEX);
                        const arraySize = size(sampledVertexArray);
                        const endVectorX = sampledVertexArray[arraySize - 1][0];
                        const endVectorY = sampledVertexArray[arraySize - 1][1];
                        const endVectorZ = sampledVertexArray[arraySize - 1][2];
                        const endVector = vector(endVectorX, endVectorY, endVectorZ);
                        const endPoint = qClosestTo(points, endVector);
                        const evalProfile = evaluateQuery(context, profile);

                        for (var i = 0; i < size(evalProfile); i += 1)
                        {
                            opLoft(context, id + i + "loft1", {
                                        "profileSubqueries" : [evalProfile[i], endPoint],
                                        "addSections" : true,
                                        "sectionCount" : definition.overrideSectionCount ? definition.sectionCount : arraySize * 2,
                                        "spine" : path
                                    });

                            part = part == 0 ? qCreatedBy(id + i + "loft1", EntityType.BODY) : qUnion([part, qCreatedBy(id + i + "loft1", EntityType.BODY)]);
                        }
                    }

                    var colorUser = COLOR[definition.color];
                    const r = 1 / 256 * colorUser[0];
                    const g = 1 / 256 * colorUser[1];
                    const b = 1 / 256 * colorUser[2];

                    setProperty(context, {
                                "entities" : part,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : color(r, g, b)
                            });
                }

                opDeleteBodies(context, id + "deleteBodies2", {
                            "entities" : qUnion([surfacesToDelete, path])
                        });
            }
        }
        else if (definition.shape == Shape.SPHERES) // Spheres
        {
            opFitSpline(context, id + "fitSpline1", {
                        "points" : sampledVertexArray
                    });

            path = qCreatedBy(id + "fitSpline1", EntityType.EDGE);

            const startPoint = evEdgeTangentLines(context, {
                        "edge" : path,
                        "parameters" : [0, 0]
                    });

            startingPlane = plane(startPoint[0].origin, startPoint[0].direction);

            const pathLength = evLength(context, {
                        "entities" : path
                    });

            const qty = (pathLength / definition.sampleResolution);
            const spacingParameter = (1 / pathLength) * definition.sampleResolution;
            var parameters = [];

            for (var i = 0; i < qty; i += 1)
            {
                parameters = append(parameters, i * spacingParameter);
            }

            const edgeCurvatureResults = evEdgeCurvatures(context, {
                        "edge" : path,
                        "parameters" : parameters
                    });

            opSphere(context, id + "sphere", {
                        "radius" : definition.size,
                        "center" : startingPlane.origin
                    });

            const sphere = qCreatedBy(id + "sphere", EntityType.BODY);

            var transforms = [];
            var instanceNames = [];

            for (var i = 0; i < size(edgeCurvatureResults); i += 1)
            {
                const thisTransform = transform(startingPlane, plane(edgeCurvatureResults[i].frame));
                const thisName = "sphere" ~ i;

                transforms = append(transforms, thisTransform);
                instanceNames = append(instanceNames, thisName);
            }

            opPattern(context, id + "pattern1", {
                        "entities" : sphere,
                        "transforms" : transforms,
                        "instanceNames" : instanceNames
                    });

            const patternedSpheres = qCreatedBy(id + "pattern1", EntityType.BODY);
            var tools = qUnion([sphere, patternedSpheres]);
            // const targets = qSubtraction(qAllSolidBodies(), tools);

            opCreateCompositePart(context, id + "compositePart1", {
                        "bodies" : tools,
                        "closed" : true
                    });

            tools = qCreatedBy(id + "compositePart1", EntityType.BODY);

            var colorUser = COLOR[definition.color];
            const r = 1 / 256 * colorUser[0];
            const g = 1 / 256 * colorUser[1];
            const b = 1 / 256 * colorUser[2];

            setProperty(context, {
                        "entities" : tools,
                        "propertyType" : PropertyType.APPEARANCE,
                        "value" : color(r, g, b)
                    });

            setProperty(context, {
                        "entities" : tools,
                        "propertyType" : PropertyType.NAME,
                        "value" : "Spheres [Draw]"
                    });
        }

        if (definition.keepVertices)
        {

            for (var i = 0; i < size(sampledVertexArray); i += 1)
            {
                const pointId = id + "point" + i;
                opPoint(context, pointId, {
                            "point" : sampledVertexArray[i]
                        });
            }
        }


    });

export function manipulatorFunction(context is Context, output is map, input is map) returns map
{
    if (input["translateManipulator"] is map)
    {
        const offset = input["translateManipulator"].offset;

        output.dx = offset[0];
        output.dy = offset[1];
        output.dz = offset[2];

        if (output.startDrawing)
        {
            var vert = vector(output.dx, output.dy, output.dz);

            output.vertexArray = output.vertexArray == 0 ? [vert] : append(output.vertexArray, vert);
        }
    }

    if (input["sizeManipulator"] is map)
    {
        // Size manipulator.
        var thisSize = input["sizeManipulator"].offset;
        output.size = abs(thisSize);
    }

    return output;
}

export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    var vert = vector(definition.dx, definition.dy, definition.dz);

    if (oldDefinition.startEntity != definition.startEntity)
    {
        if (!isQueryEmpty(context, definition.startEntity))
        {
            vert = evVertexPoint(context, {
                        "vertex" : definition.startEntity
                    });

            definition.dx = vert[0];
            definition.dy = vert[1];
            definition.dz = vert[2];
        }
    }

    if (oldDefinition.reset != definition.reset && definition.reset)
    {
        definition.startEntity = qNothing();
        definition.vertexArray = [];
        definition.reset = false;
    }

    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    return definition;
}

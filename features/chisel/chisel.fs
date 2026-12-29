
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1576;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2368.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Reference TransformCopy by Onshape: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
// Reference capture manipulator values by Ilya Baran: https://forum.onshape.com/discussion/16670/manipulator-change-and-editing-logic-working-together#6
// Reference Freeform Spline by Evan Reese: https://cad.onshape.com/documents/cd51f29c6937305f86a9df95/v/434140acea902a64b822f76d/e/27d79de4b4e2ddcdba150ebe

// Imports an icon.
icon::import(path : "c0539ad227fa7550051e7656", version : "8ea7a84c19422f0480f579be");

/**
 * Enum for the chisel tool shape.
 *
 * @value SPHERE : Sphere.
 */
export enum Shape
{
    annotation { "Name" : "Sphere" }
    SPHERE,
    // annotation { "Name" : "Custom" }
    // CUSTOM
}

/**
 * Enum for how dragging adds points to the chisel path.
 *
 * @value APPLY : Apply.
 * @value OFF : Off.
 * @value ALWAYS_ON : Always On.
 */
export enum Mode
{
    annotation { "Name" : "Apply" }
    APPLY,
    annotation { "Name" : "Off" }
    OFF,
    annotation { "Name" : "Always On" }
    ALWAYS_ON
}

// Required enum for flip & rotate buttons
/**
 * Required enum for the flip and rotate buttons, sets the secondary axis direction.
 *
 * @value PLUS_X : Positive X.
 * @value PLUS_Y : Positive Y.
 * @value MINUS_X : Negative X.
 * @value MINUS_Y : Negative Y.
 */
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

annotation { "Feature Type Name" : "Chisel",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "manipulatorFunction",
        "Editing Logic Function" : "editLogic",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Chisel your part to get that chiseled look. <br>", }
export const chisel = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Mode and start parameters.
        annotation { "Name" : "Mode", "Default" : Mode.OFF, "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.mode is Mode;

        annotation { "Name" : "Reset" }
        definition.reset is boolean;

        annotation { "Name" : "Starting vertex", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
        definition.startEntity is Query;

        // Hidden path points and manipulator position.
        annotation { "Name" : "vertexArray", "Default" : "[]", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isAnything(definition.vertexArray);

        annotation { "Name" : "x", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.dx, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "y", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.dy, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "z", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.dz, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        // Tool parameters.
        annotation { "Name" : "Size" }
        isLength(definition.size, { (inch) : [0, 2, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "Sample Rate" }
        isLength(definition.sampleResolution, { (inch) : [0, 0.1, 1e5] } as LengthBoundSpec);

        // Adds the CADSharp link to the dialog.
        cadsharpUrlPredicate(definition);
    }
    {
        // Adds the size and translate manipulators.
        var manipulatorMap = {};

        manipulatorMap.sizeManipulator = linearManipulator({
                    "base" : vector(definition.dx, definition.dy, definition.dz),
                    "direction" : -XY_PLANE.normal,
                    "offset" : definition.size / 2
                });

        manipulatorMap.translateManipulator = triadManipulator({
                    "base" : vector(0 * inch, 0 * inch, 0 * inch),
                    "offset" : vector(definition.dx, definition.dy, definition.dz),
                });

        addManipulators(context, id, manipulatorMap);

        var sampledVertexArray = [];
        var sampleCount = 0;

        // Samples the path points, keeping those far enough from the last kept one.
        for (var i = 0; i < size(definition.vertexArray); i += 1)
        {
            // The starting vertex, when picked, replaces the first point.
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

        // if (definition.closedLoop)
        // {
        //     sampledVertexArray = append(sampledVertexArray, sampledVertexArray[0]);
        // }

        // if (definition.mode == Mode.SPLINE)
        // {
        //     opFitSpline(context, id + "fitSpline1", {
        //                 "points" : sampledVertexArray
        //             });

        //     path = qCreatedBy(id + "fitSpline1", EntityType.EDGE);

        //     const startPoint = evEdgeTangentLines(context, {
        //                 "edge" : path,
        //                 "parameters" : [0, 0]
        //             });

        //     startingPlane = plane(startPoint[0].origin, startPoint[0].direction);
        // }
        // else // Polyline
        // {
        //     var lines = qNothing();

        //     for (var i = 0; i < size(sampledVertexArray); i += 1)
        //     {
        //         if (i != 0)
        //         {
        //             opFitSpline(context, id + i + "fitSpline1", {
        //                         "points" : [sampledVertexArray[i - 1], sampledVertexArray[i]]
        //                     });

        //             const thisLine = qCreatedBy(id + i + "fitSpline1", EntityType.EDGE);

        //             lines = isQueryEmpty(context, lines) ? thisLine : qUnion([lines, thisLine]);

        //             if (i == 1)
        //             {
        //                 const startPoint = evEdgeTangentLines(context, {
        //                             "edge" : thisLine,
        //                             "parameters" : [0, 0]
        //                         });

        //                 startingPlane = plane(startPoint[0].origin, startPoint[0].direction);
        //             }
        //         }
        //     }

        //     opExtractWires(context, id + "opExtractWires1", {
        //                 "edges" : lines
        //             });

        //     opDeleteBodies(context, id + "deleteBodies1", {
        //                 "entities" : lines
        //             });

        //     path = qCreatedBy(id + "opExtractWires1", EntityType.EDGE);
        // }

        // Creates the sphere tool.
        opSphere(context, id + "sphere", {
                    "radius" : definition.size / 2,
                    "center" : vector(definition.dx, definition.dy, definition.dz)
                });

        const sphere = qCreatedBy(id + "sphere", EntityType.BODY);

        addDebugEntities(context, sphere, DebugColor.CYAN);
        // Patterns the sphere to every sampled point.
        var transforms = [];
        var instanceNames = [];

        for (var i = 0; i < size(sampledVertexArray); i += 1)
        {
            const thisTransform = transform(plane(vector(definition.dx, definition.dy, definition.dz), XY_PLANE.normal), plane(sampledVertexArray[i] as Vector, XY_PLANE.normal));
            const thisName = "sphere" ~ i;

            transforms = append(transforms, thisTransform);
            instanceNames = append(instanceNames, thisName);
        }

        opPattern(context, id + "pattern1", {
                    "entities" : sphere,
                    "transforms" : transforms,
                    "instanceNames" : instanceNames
                });

        // Subtracts all spheres from the other solid bodies.
        const patternedSpheres = qCreatedBy(id + "pattern1", EntityType.BODY);
        const tools = qUnion([sphere, patternedSpheres]);
        const targets = qSubtraction(qAllSolidBodies(), tools);

        opBoolean(context, id + "boolean1", {
                    "tools" : tools,
                    "targets" : targets,
                    "operationType" : BooleanOperationType.SUBTRACTION
                });


        // Sweep profiles.

        // try
        // {
        //     var part = 0;

        //     if (!definition.loft)
        //     {
        //         opSweep(context, id + "sweep1", {
        //                     "profiles" : profile,
        //                     "path" : path
        //                 });

        //         part = qCreatedBy(id + "sweep1", EntityType.BODY);
        //     }
        //     else if (!definition.closedLoop)
        //     {
        //         const points = qAdjacent(path, AdjacencyType.VERTEX, EntityType.VERTEX);
        //         const arraySize = size(sampledVertexArray);
        //         const endVectorX = sampledVertexArray[arraySize - 1][0];
        //         const endVectorY = sampledVertexArray[arraySize - 1][1];
        //         const endVectorZ = sampledVertexArray[arraySize - 1][2];
        //         const endVector = vector(endVectorX, endVectorY, endVectorZ);
        //         const endPoint = qClosestTo(points, endVector);
        //         const evalProfile = evaluateQuery(context, profile);

        //         for (var i = 0; i < size(evalProfile); i += 1)
        //         {
        //             opLoft(context, id + i + "loft1", {
        //                         "profileSubqueries" : [evalProfile[i], endPoint],
        //                         "addSections" : true,
        //                         "sectionCount" : definition.overrideSectionCount ? definition.sectionCount : arraySize * 2,
        //                         "spine" : path
        //                     });

        //             part = part == 0 ? qCreatedBy(id + i + "loft1", EntityType.BODY) : qUnion([part, qCreatedBy(id + i + "loft1", EntityType.BODY)]);
        //         }
        //     }
        // }

        // opDeleteBodies(context, id + "deleteBodies2", {
        //             "entities" : qUnion([surfacesToDelete, path])
        //         });


    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Moves or resizes the tool from the manipulators, recording a path point in the always on mode.
 *
 * @param output {map} : Feature definition to update.
 * @param input {map} : Changed manipulators.
 *
 * @return {map} : The updated definition.
 */
export function manipulatorFunction(context is Context, output is map, input is map) returns map
{
    if (input["translateManipulator"] is map)
    {
        const offset = input["translateManipulator"].offset;

        output.dx = offset[0];
        output.dy = offset[1];
        output.dz = offset[2];

        if (output.mode == Mode.ALWAYS_ON) // output.startDrawing)
        {
            var vert = vector(output.dx, output.dy, output.dz);

            output.vertexArray = output.vertexArray == 0 ? [vert] : append(output.vertexArray, vert);
        }
    }

    if (input["sizeManipulator"] is map)
    {
        // Size manipulator.
        var thisSize = input["sizeManipulator"].offset;
        output.size = abs(thisSize) * 2;
    }

    return output;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles the starting vertex, the apply mode and the reset button.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Definition after the change.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : The updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    var vert = vector(definition.dx, definition.dy, definition.dz);

    // Moves the tool to a newly picked starting vertex.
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

    // Adds the current position to the path, then turns the mode off.
    if (oldDefinition.mode != definition.mode && definition.mode == Mode.APPLY)
    {
        var vert = vector(definition.dx, definition.dy, definition.dz);
        definition.vertexArray = append(definition.vertexArray, vert);
        definition.mode = Mode.OFF;
    }

    // Clears the path.
    if (oldDefinition.reset != definition.reset && definition.reset)
    {
        definition.startEntity = qNothing();
        definition.vertexArray = [];
        definition.reset = false;
    }

    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    return definition;
}

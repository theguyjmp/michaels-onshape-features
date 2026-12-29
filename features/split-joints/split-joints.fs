
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1420;
// Imports the standard library and an icon.
import(path : "onshape/std/geometry.fs", version : "1420.0");
icon::import(path : "0a90f250e585a5d9e96d9f3b", version : "228b65b343f92ad25e2effca");

annotation { "Feature Type Name" : "Split Joints BETA", "Icon" : icon::BLOB_DATA, }
export const myFeature = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Body type parameter.
        annotation { "Name" : "Body Type", "UIHint" : "HORIZONTAL_ENUM" } // Required to create a horizontal tab menu.
        definition.bodyType is Type;

        // Parameters for closed rectangular frames.
        if (definition.bodyType == Type.CLOSED_FRAME)
        {
            annotation { "Name" : "Parts to split", "Filter" : EntityType.BODY }
            definition.parts is Query;
        }

        // Parameters for open frames.
        if (definition.bodyType == Type.OPEN)
        {
            annotation { "Name" : "Top Face", "Filter" : EntityType.FACE }
            definition.face is Query;

        }

    }
    {

        const parts = evaluateQuery(context, definition.parts);

        // Builds a pair of diagonal cutting surfaces for every part.
        if (definition.bodyType == Type.CLOSED_FRAME)
        {
            var partLoopCount = -1;
            var splitTools = [];

            for (var i = 0; i < size(parts); i += 1)
            {
                partLoopCount = partLoopCount + 1;

                var bbox = evBox3d(context, {
                        "topology" : parts[i],
                        "tight" : true,
                    });
                // debug(context, bbox, cSys);
                // debug(context, bbox, DebugColor.RED);

                // Measures the bounding box sizes and corner points of the part.
                var bboxX = bbox.maxCorner[0] - bbox.minCorner[0];
                var bboxY = bbox.maxCorner[1] - bbox.minCorner[1];
                var bboxZ = bbox.maxCorner[2] - bbox.minCorner[2];

                var point1 = vector(bbox.maxCorner[0], bbox.maxCorner[1], bbox.maxCorner[2]);
                var point2 = vector(bbox.minCorner[0], bbox.maxCorner[1], bbox.maxCorner[2]);
                var point3 = vector(bbox.maxCorner[0], bbox.maxCorner[1], bbox.minCorner[2]);
                var point4 = vector(bbox.minCorner[0], bbox.maxCorner[1], bbox.minCorner[2]);
                var point5 = vector(bbox.maxCorner[0], bbox.minCorner[1], bbox.maxCorner[2]);
                var point6 = vector(bbox.minCorner[0], bbox.minCorner[1], bbox.maxCorner[2]);
                var point7 = vector(bbox.maxCorner[0], bbox.minCorner[1], bbox.minCorner[2]);
                var point8 = vector(bbox.minCorner[0], bbox.minCorner[1], bbox.minCorner[2]);

                // debug(context, point1, DebugColor.RED);
                // debug(context, point2, DebugColor.BLUE);
                // debug(context, point3, DebugColor.GREEN);
                // debug(context, point4, DebugColor.BLACK);
                // debug(context, point5, DebugColor.MAGENTA);
                // debug(context, point6, DebugColor.CYAN);
                // debug(context, point7, DebugColor.RED);
                // debug(context, point8, DebugColor.YELLOW);

                // Picks the sketch plane and corners from the thinnest direction of the part.
                var evalPlane;
                var bboxPoints = [];
                var smallestWidth;
                var thickness;

                if (bboxX < bboxY && bboxX < bboxZ)
                {
                    evalPlane = plane(point7, YZ_PLANE.normal);
                    bboxPoints = [point7, point5, point1, point3];
                    smallestWidth = bboxY < bboxZ ? bboxY / 2 : bboxZ / 2;
                    thickness = bboxX;
                }
                if (bboxY < bboxX && bboxY < bboxZ)
                {
                    evalPlane = plane(point8, -XZ_PLANE.normal, vector(1, 0, 0));
                    bboxPoints = [point8, point6, point5, point7];
                    smallestWidth = bboxX < bboxZ ? bboxX / 2 : bboxZ / 2;
                    thickness = bboxY;
                }
                if (bboxZ < bboxX && bboxZ < bboxY)
                {
                    evalPlane = plane(point6, XY_PLANE.normal);
                    bboxPoints = [point6, point2, point1, point5];
                    smallestWidth = bboxX < bboxY ? bboxX / 2 : bboxY / 2;
                    thickness = bboxZ;
                }

                // Calculates the diagonal offset at each corner.
                var secondPointXYDirection = [1, 1, -1, -1];
                var sectondPointZDirection = [1, -1, -1, 1];
                var secondPoints = [];

                for (var i = 0; i < 4; i += 1)
                {
                    var secondPoint = vector(smallestWidth * secondPointXYDirection[i], smallestWidth * sectondPointZDirection[i]);
                    secondPoints = append(secondPoints, secondPoint);
                }

                // Sketches a diagonal line at each corner.
                var sketchDiagonals = newSketchOnPlane(context, id + partLoopCount + "sketchDiagonals", {
                        "sketchPlane" : evalPlane
                    });

                for (var i = 0; i < 4; i += 1)
                {
                    skLineSegment(sketchDiagonals, "lineDiagonal" ~ i, {
                                "start" : worldToPlane(evalPlane, bboxPoints[i]),
                                "end" : worldToPlane(evalPlane, bboxPoints[i]) + secondPoints[i]
                            });
                }
                skSolve(sketchDiagonals);

                // Extrudes the diagonals into two splitting surfaces, one per pair of lines.
                var cutLines = qCreatedBy(id + partLoopCount + "sketchDiagonals", EntityType.EDGE);
                var cutLinesEval = evaluateQuery(context, cutLines);
                var cutLinePairs = [qUnion([cutLinesEval[0], cutLinesEval[1]]), qUnion([cutLinesEval[2], cutLinesEval[3]])];
                var splitToolPairs = [];

                for (var i = 0; i < size(cutLinePairs); i += 1)
                {
                    opExtrude(context, id + partLoopCount + "extrude1" + i, {
                                "entities" : cutLinePairs[i],
                                "direction" : evalPlane.normal,
                                "endBound" : BoundingType.BLIND,
                                "endDepth" : thickness,
                                "isStartBoundOpposite" : true,
                                "startBound" : BoundingType.BLIND,
                                "startDepth" : thickness
                            });

                    var tool = qCreatedBy(id + partLoopCount + "extrude1" + i, EntityType.BODY);
                    splitToolPairs = append(splitToolPairs, tool);

                }

                // Deletes the sketched lines.
                opDeleteBodies(context, id + i + "deleteBodies1", {
                            "entities" : cutLines
                        });

                splitTools = append(splitTools, splitToolPairs);

            }


            // Splits each part with both of its tools.
            for (var i = 0; i < size(parts); i += 1)
            {

                var querySplitBodies;

                for (var k = 0; k < 2; k += 1)
                {

                    opSplitPart(context, id + partLoopCount + i + k + "splitPart1", {
                                "targets" : k == 0 ? parts[i] : querySplitBodies,
                                "tool" : splitTools[i][k]
                            });

                    querySplitBodies = qSplitBy(id + partLoopCount + i + k + "splitPart1", EntityType.BODY, false);

                }
            }


            // forEachEntity(context, id + "operation", query, function(entity is Query, id is Id)
            // {
            //     // perform operations with the entity
            // });

        }

        // Open frames only highlight the edges of the picked face.
        if (definition.bodyType == Type.OPEN)
        {
            var edges = qAdjacent(definition.face, AdjacencyType.EDGE, EntityType.EDGE);
            debug(context, edges, DebugColor.RED);

            
        }


    });

/**
 * Enum for the body type.
 *
 * @value CLOSED_FRAME : Closed Rectangular.
 * @value OPEN : Open.
 */
export enum Type // Required to create a horizontal tab menu.
{
    annotation { "Name" : "Closed Rectangular" }
    CLOSED_FRAME,

    annotation { "Name" : "Open" }
    OPEN
}


//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1378;
import(path : "onshape/std/geometry.fs", version : "1378.0");

icon::import(path : "8a3bcd40d4e3b2607cf99ec9", version : "4ec6c080cb7bfbf9bb299987");


annotation { "Feature Type Name" : "Split Pattern (BETA)", "Icon" : icon::BLOB_DATA }
export const splitPattern = defineFeature(function(context is Context, id is Id, definition is map)

    precondition
    {
        // Required to create a horizontal tab menu.
        annotation { "Name" : "Spiral Type", "UIHint" : "HORIZONTAL_ENUM" }
        definition.splitType is splitType;

        // Required to create a drop down menu.
        annotation { "Name" : "Split Method", "UIHint" : "HORIZONTAL_ENUM" }
        definition.splitMethod is splitMethod;

        if (definition.splitType == splitType.PANELS)
        {
            annotation { "Name" : "Stile Width" }
            isLength(definition.stileWidth, { (inch) : [0, 3, 1e5] } as LengthBoundSpec);
        }


        if (definition.splitType == splitType.PANELS || definition.splitType == splitType.STANDARD)
        {

            annotation { "Name" : "Group", "Item name" : "Group", "Item label template" : "Faces" }
            definition.groups is array;
            for (var group in definition.groups)
            {

                annotation { "Name" : "Faces to Split", "Filter" : EntityType.FACE }
                group.faceToSplit is Query;

                // Required to create a drop down menu.
                annotation { "Name" : "Split Direction" }
                group.splitDirection is splitDirection;

                annotation { "Name" : "Split Quantity" }
                isInteger(group.splitPartsQuantity, POSITIVE_COUNT_BOUNDS);

                annotation { "Name" : "Exclude Ends" }
                group.excludeEnds is boolean;

            }

        }

        if (definition.splitType == splitType.PLANE_POINTS)
        {
            annotation { "Name" : "Reference plane or face", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            definition.referencePlane is Query;

            annotation { "Name" : "Points", "Filter" : EntityType.VERTEX }
            definition.points is Query;

            if (definition.splitMethod == splitMethod.PART)
            {
                annotation { "Name" : "Merge scope", "Filter" : EntityType.BODY }
                definition.mergeScope is Query;
            }
            if (definition.splitMethod == splitMethod.FACE)
            {
                annotation { "Name" : "Merge scope", "Filter" : EntityType.FACE }
                definition.mergeScopeFaces is Query;
            }
        }
    }
    {

        try // silent
        {

            var bodiesToDelete;

            for (var g = 0; g < size(definition.groups); g += 1)
            {

                //___________________________________________________________________________________________________________
                //
                //                                   Finds the bottom edge of selected face.
                //___________________________________________________________________________________________________________

                if (definition.splitType == splitType.PANELS)
                {
                    var facesToSplit = evaluateQuery(context, definition.groups[g].faceToSplit);

                    for (var i = 0; i < size(facesToSplit); i += 1)
                    {

                        var edges = qAdjacent(facesToSplit[i], AdjacencyType.EDGE, EntityType.EDGE);
                        var centroid = evApproximateCentroid(context, {
                                "entities" : facesToSplit[i]
                            });
                        var centerPlane = plane(centroid, vector(0, 0, -1));
                        var abyss = centroid + vector(0, 0, -1000) * inch;
                        var bottomEdge = qClosestTo(edges, abyss);
                        var bottomPlane = evFaceTangentPlaneAtEdge(context, {
                                "edge" : bottomEdge,
                                "face" : facesToSplit[i],
                                "parameter" : 0
                            });
                        var parallelEdges = qParallelEdges(edges, bottomPlane.x);
                        var topOrBottomEdges = evaluateQuery(context, qSubtraction(edges, parallelEdges));

                        if (definition.groups[g].splitDirection == splitDirection.HORIZONTAL)
                        {
                            bottomEdge = topOrBottomEdges[0];
                        }
                        var bottomEdgeLength = evLength(context, {
                                "entities" : bottomEdge
                            });

                        //___________________________________________________________________________________________________________
                        //
                        //                                              Calculates Widths
                        //___________________________________________________________________________________________________________

                        var panelWidth = (bottomEdgeLength - (definition.groups[g].splitPartsQuantity + 1) * definition.stileWidth) / definition.groups[g].splitPartsQuantity;

                        if (definition.groups[g].excludeEnds)
                        {
                            panelWidth = (bottomEdgeLength - (definition.groups[g].splitPartsQuantity - 1) * definition.stileWidth) / definition.groups[g].splitPartsQuantity;
                        }

                        var panelWidthPercentage = panelWidth / bottomEdgeLength;
                        var transformDistancePercentage = (panelWidth + definition.stileWidth) / bottomEdgeLength;
                        var stileWidthPercentage = definition.stileWidth / bottomEdgeLength;

                        var queryPoints = [];

                        for (var i = 0; i < definition.groups[g].splitPartsQuantity; i += 1)
                        {
                            var curvatureResult1 = evEdgeCurvature(context, {
                                    "edge" : bottomEdge,
                                    "parameter" : i == 0 ? stileWidthPercentage : stileWidthPercentage + transformDistancePercentage * i
                                });
                            var curvatureValue = curvatureResult1.curvature;
                            var point1 = curvatureResult1.frame;

                            var curvatureResult2 = evEdgeCurvature(context, {
                                    "edge" : bottomEdge,
                                    "parameter" : i == 0 ? stileWidthPercentage + panelWidthPercentage : stileWidthPercentage + panelWidthPercentage + transformDistancePercentage * i
                                });
                            var curvatureValue2 = curvatureResult2.curvature;
                            var point2 = curvatureResult2.frame;

                            if (definition.groups[g].excludeEnds)
                            {

                                curvatureResult1 = evEdgeCurvature(context, {
                                            "edge" : bottomEdge,
                                            "parameter" : transformDistancePercentage * i + panelWidthPercentage
                                        });
                                curvatureValue = curvatureResult1.curvature;
                                point1 = curvatureResult1.frame;

                                curvatureResult2 = evEdgeCurvature(context, {
                                            "edge" : bottomEdge,
                                            "parameter" : stileWidthPercentage + transformDistancePercentage * i + panelWidthPercentage
                                        });
                                curvatureValue2 = curvatureResult2.curvature;
                                point2 = curvatureResult2.frame;
                            }

                            queryPoints = append(queryPoints, point1);
                            queryPoints = append(queryPoints, point2);
                        }

                        var count = -1;
                        var querySplitPlanes = [];

                        for (var points in queryPoints)
                        {
                            count = count + 1;

                            opPlane(context, id + g + i + "plane1" + count, {
                                        "plane" : plane(queryPoints[count])
                                    });

                            var pointPlane = qCreatedBy(id + g + i + "plane1" + count, EntityType.FACE);
                            querySplitPlanes = append(querySplitPlanes, pointPlane);

                            // debug(context, pointPlane, DebugColor.RED);
                        }


                        var count2 = -1;
                        var querySplitBodies = [];
                        querySplitBodies = append(querySplitBodies, qOwnerBody(facesToSplit[i]));
                        var targets = definition.splitMethod == splitMethod.FACE ? facesToSplit[i] : qOwnerBody(facesToSplit[i]);

                        for (var points in queryPoints)
                        {
                            count2 = count2 + 1;

                            bodiesToDelete = g == 0 && i == 0 && count2 == 0 ? querySplitPlanes[count2] : qUnion([bodiesToDelete, querySplitPlanes[count2]]);

                            if (definition.splitMethod == splitMethod.FACE)
                            {
                                opSplitFace(context, id + g + ("splitFace1" ~ i) + count2, {
                                            "faceTargets" : targets,
                                            "planeTools" : querySplitPlanes[count2]
                                        });

                                targets = qUnion([
                                            targets,
                                            qSplitBy(id + g + ("splitFace1" ~ i) + count2, EntityType.FACE, false),
                                            qSplitBy(id + g + ("splitFace1" ~ i) + count2, EntityType.FACE, true)
                                        ]);
                            }

                            if (definition.splitMethod == splitMethod.PART)
                            {

                                opSplitPart(context, id + g + (("splitPart1" ~ i) ~ count2), {
                                            "targets" : targets,
                                            "tool" : querySplitPlanes[count2],
                                        });

                                targets = qUnion([
                                            targets,
                                            qSplitBy(id + g + (("splitPart1" ~ i) ~ count2), EntityType.BODY, false),
                                            qSplitBy(id + g + (("splitPart1" ~ i) ~ count2), EntityType.BODY, true)
                                        ]);
                            }
                        }
                    }
                }

                opDeleteBodies(context, id + g + "deleteBodies1", {
                            "entities" : bodiesToDelete,
                        });
            }
        }

        catch
        {
        }

        if (definition.splitType == splitType.PLANE_POINTS)
        {
            const direction = extractDirection(context, definition.referencePlane);
            const refPlane = plane(vector(0, 0, 0) * inch, direction);
            const evalPoints = evaluateQuery(context, definition.points);
            var pointPlanes = [];
            var splitPlanes = [];
            var bodiesToDelete;

            for (var i = 0; i < size(evaluateQuery(context, definition.points)); i += 1)
            {

                const vertexPoint = evVertexPoint(context, {
                            "vertex" : evalPoints[i]
                        });

                opPlane(context, id + i + "splitPlane", {
                            "plane" : plane(vertexPoint, refPlane.normal)
                        });

                const plane = qCreatedBy(id + i + "splitPlane", EntityType.FACE);

                bodiesToDelete = i == 0 ? plane : qUnion(bodiesToDelete, plane);
                pointPlanes = append(pointPlanes, plane);


            }

            // Reference: Split by multiple https://cad.onshape.com/documents/662e386c200259a46881f90a/w/24bc83d66828ea278b4ee0f3/e/247da13faa338afd10758055

            var targets = definition.mergeScope;
            var tools = pointPlanes;


            for (var i = 0; i < size(pointPlanes); i += 1)
            {

                if (definition.splitMethod == splitMethod.PART)
                {
                    opSplitPart(context, id + ("split" ~ i), {
                                "targets" : targets,
                                "tool" : pointPlanes[i]
                            });

                    targets = qUnion([
                                targets,
                                qSplitBy(id + ("split" ~ i), EntityType.BODY, false),
                                qSplitBy(id + ("split" ~ i), EntityType.BODY, true)
                            ]);
                }

                if (definition.splitMethod == splitMethod.FACE)
                {
                    targets = definition.mergeScopeFaces;

                    opSplitFace(context, id + ("splitFacesByPlanes" ~ i), {
                                "faceTargets" : targets,
                                "planeTools" : pointPlanes[i]
                            });
                }
            }

            opDeleteBodies(context, id + "deleteBodies1", {
                        "entities" : bodiesToDelete
                    });

        }


    });

// Required to create a horizontal tab menu.
export enum splitType
{
    annotation { "Name" : "Standard" }
    STANDARD,

    annotation { "Name" : "Stiles & Rails" }
    PANELS,

    annotation { "Name" : "Plane points" }
    PLANE_POINTS
}

// Required to create a drop down menu.
export enum splitMethod
{
    annotation { "Name" : "Part" }
    PART,

    annotation { "Name" : "Face" }
    FACE
}

// Required to create a drop down menu.
export enum splitDirection
{
    annotation { "Name" : "Vertical" }
    VERTICAL,

    annotation { "Name" : "Horizontal" }
    HORIZONTAL
}


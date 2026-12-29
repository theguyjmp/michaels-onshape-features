
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1847;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1847.0");

// Imports CADSharp functions.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

import(path : "19e7a186cb8a33aa7d8a3a8e", version : "c0fe4a9af9220cf970b077a4");
// Imports the feature icon.
icon::import(path : "720c87808b3aa30908f34ffd", version : "87d90e5df44e2f4d879c290e");
// Imports the description image.
descImage::import(path : "9e31caafcbfbdbdd10c6dba9", version : "ae02ee123c79810dd17a094d");

/**
 * Enum for the profile shape.
 *
 * @value RECTANGULAR : Rectangular.
 * @value ELLIPSOIDE : Ellipsoid.
 */
export enum Shape
{
    annotation { "Name" : "Rectangular" }
    RECTANGULAR,
    annotation { "Name" : "Ellipsoid" }
    ELLIPSOIDE,
}

/**
 * Enum for the continuity of the fill surface edges.
 *
 * @value TANGENT : Match tangent.
 * @value CURVATURE : Match curvature.
 * @value NONE : None.
 */
export enum FillEdgeCondition
{
    annotation { "Name" : "Match tangent" }
    TANGENT,
    annotation { "Name" : "Match curvature" }
    CURVATURE,
    annotation { "Name" : "None" }
    NONE
}

/**
 * Enum for how the ends of the loft are finished.
 *
 * @value NONE : Leave the ends open.
 * @value CAP : Cap the ends.
 */
export enum LoftEndConditions
{
    annotation { "Name" : "None" }
    NONE,
    annotation { "Name" : "Cap" }
    CAP,
    // annotation { "Name" : "Tangent" }
    // Tangent,
}

annotation {
        "Feature Type Name" : "Sweep blend",
        "Manipulator Change Function" : "manipulatorChange1",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "Blend or remove faces along selected edges. <br><br> Uses: <br> - Clean up non tangent edges after a fillet. <br> - Removing sliver faces before a fillet operation.",
        "Description Image" : descImage::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const sweepBlend = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Selection parameters.
        annotation { "Name" : "Edges", "Filter" : EntityType.EDGE, "UIHint" : UIHint.ALLOW_QUERY_ORDER }
        definition.edges is Query;

        annotation { "Name" : "Remove all faces", "Default" : false }
        definition.splitAll is boolean;

        if (!definition.splitAll)
        {
            annotation { "Name" : "Target faces", "Filter" : EntityType.FACE && BodyType.SOLID || EntityType.FACE && BodyType.SHEET }
            definition.targets is Query;
        }

        // Size parameters.
        annotation { "Name" : "From edge distance" }
        isLength(definition.distance, { (millimeter) : [-10000, 3, 10000] } as LengthBoundSpec);

        annotation { "Name" : "End offset 1" }
        isLength(definition.offset1, { (millimeter) : [-10000, 0, 10000] } as LengthBoundSpec);

        annotation { "Name" : "End offset 2" }
        isLength(definition.offset2, { (millimeter) : [-10000, 0, 10000] } as LengthBoundSpec);

        // Loft and fill parameters.
        annotation { "Name" : "Closed loop" }
        definition.closedLoop is boolean;

        annotation { "Name" : "Create loft fillet" }
        definition.createFillet is boolean;

        // For future use.

        if (definition.createFillet)
        {
            annotation { "Group Name" : "Merge", "Driving Parameter" : "createFillet", "Collapsed By Default" : false }
            {
                annotation { "Name" : "Merge with existing part" }
                definition.mergeLoft is boolean;

                annotation { "Name" : "End conditions", "UIHint" : UIHint.SHOW_LABEL }
                definition.loftEndConditions is LoftEndConditions;
            }
        }

        if (!definition.createFillet)
        {
            annotation { "Name" : "Fill" }
            definition.fill is boolean;

            if (definition.fill)
            {
                annotation { "Group Name" : "Fill", "Driving Parameter" : "fill", "Collapsed By Default" : false }
                {
                    annotation { "Name" : "Edge condition" }
                    definition.fillEdgeCondition is FillEdgeCondition;

                    annotation { "Name" : "Merge with existing part" }
                    definition.mergeFill is boolean;
                }
            }
        }

        // Spline approximation parameters.
        annotation { "Name" : "Approximate edges" }
        definition.approximateEdges is boolean;

        if (definition.approximateEdges)
        {
            annotation { "Group Name" : "Approximate edges", "Driving Parameter" : "approximateEdges", "Collapsed By Default" : false }
            {
                annotation { "Name" : "Spline points per edge" }
                isInteger(definition.points, { (unitless) : [0, 10, 10000] } as IntegerBoundSpec);

                annotation { "Name" : "Override spline points", "Item name" : "spline points", "Item label template" : "Parameter" }
                definition.parameters is array;
                for (var parameter in definition.parameters)
                {
                    annotation { "Name" : "Edges", "Filter" : EntityType.EDGE }
                    parameter.edge is Query;

                    annotation { "Name" : "Spline points" }
                    isInteger(parameter.point, { (unitless) : [0, 10, 10000] } as IntegerBoundSpec);
                }
            }
        }

        cadsharpUrlPredicate(definition);
    }
    {
        // Records whether the edges belong to a solid.
        const isSolid = evaluateQuery(context, qBodyType(qOwnerBody(definition.edges), BodyType.SOLID))->size() > 0;
        const originalEdges = definition.edges;
        var toDelete = qNothing();

        // Replaces the edges with an approximated spline.
        if (definition.approximateEdges)
        {
            const approxSpline = approximateSplinePascoe(context, id, definition.edges, definition.points, definition.parameters, true);
            toDelete = qUnion([toDelete, approxSpline.body]);
            definition.edges = approxSpline.edge;
        }

        // Creates the variables shared by the steps below.
        var tools = qNothing();
        var targets = qNothing();
        var sweepPath = definition.edges;
        var startPlane;
        var endPlane;
        var startFace;
        var endFace;
        const closedLoop = definition.closedLoop;

        // Sketches a circle at the middle of the first edge.
        const line = evEdgeTangentLine(context, {
                    "edge" : evaluateQuery(context, definition.edges)[0],
                    "parameter" : .5,
                    "archLengthParameterization" : true
                });

        const plane = plane(line.origin, line.direction);

        const sketch1 = newSketchOnPlane(context, id + "sketch1", {
                    "sketchPlane" : plane
                });

        skCircle(sketch1, "circle1", {
                    "center" : vector(0, 0) * inch,
                    "radius" : definition.distance
                });

        skSolve(sketch1);

        const profile = qSketchRegion(id + "sketch1", true);

        // Sweeps the circle along the edges.
        try
        {
            opSweep(context, id + "sweep1", {
                        "profiles" : profile,
                        "path" : sweepPath
                    });
        }
        catch
        {
            reportFeatureWarning(context, id, "Sweep failed!");
            return;
        }

        // Finds the swept faces and the faces to split.
        tools = qCreatedBy(id + "sweep1", EntityType.BODY);
        var startCap = qCapEntity(id + "sweep1", CapType.START, EntityType.FACE);
        var endCap = qCapEntity(id + "sweep1", CapType.END, EntityType.FACE);
        const sweptFaces = qCreatedBy(id + "sweep1", EntityType.FACE);
        const ownerBody = qOwnerBody(originalEdges); // definition.createFillet ? targetBody : qOwnerBody(originalEdges);
        const ownerFaces = qOwnedByBody(ownerBody, EntityType.FACE); // qAdjacent(ownerBody, AdjacencyType.VERTEX, EntityType.FACE);
        targets = definition.splitAll ? ownerFaces : definition.targets;
        var manipulatorDef = {};

        // Creates the distance manipulator.
        const firstEdge = evaluateQuery(context, originalEdges)[0];
        const startVector = evEdgeTangentLine(context, {
                        "edge" : firstEdge,
                        "parameter" : 0
                    }).origin;
        const adjFaces = qAdjacent(firstEdge, AdjacencyType.EDGE, EntityType.FACE);
        const closestFace = qClosestTo(adjFaces, startVector);

        const tanPlane = evFaceTangentPlaneAtEdge(context, {
                    "edge" : firstEdge,
                    "face" : closestFace,
                    "parameter" : .5
                });

        const linearManip0 = linearManipulator({
                    "base" : tanPlane.origin,
                    "direction" : yAxis(tanPlane),
                    "offset" : definition.distance
                });

        manipulatorDef.linearManip0 = linearManip0;

        // Offsets the ends of an open sweep.
        if (!closedLoop)
        {
            try
            {
                const originPlane1 = evFaceTangentPlane(context, {
                            "face" : startCap,
                            "parameter" : vector(0.5, 0.5)
                        });

                const originPlane2 = evFaceTangentPlane(context, {
                            "face" : endCap,
                            "parameter" : vector(0.5, 0.5)
                        });

                // Creates the end offset manipulators.
                const linearManip1 = linearManipulator({
                            "base" : originPlane1.origin,
                            "direction" : originPlane1.normal,
                            "offset" : definition.offset1
                        });

                const linearManip2 = linearManipulator({
                            "base" : originPlane2.origin,
                            "direction" : originPlane2.normal,
                            "offset" : definition.offset2
                        });

                manipulatorDef.linearManip1 = linearManip1;
                manipulatorDef.linearManip2 = linearManip2;

                // Extends each end outward, or offsets it inward, and unions the extensions.
                var toBoolean = qNothing();

                if (definition.offset1 > 0 * inch)
                {
                    opExtrude(context, id + "extrude1", {
                                "entities" : startCap,
                                "direction" : originPlane1.normal,
                                "endBound" : BoundingType.BLIND,
                                "endDepth" : definition.offset1
                            });

                    toBoolean = qUnion([toBoolean, qCreatedBy(id + "extrude1", EntityType.BODY)]);
                    startCap = qCapEntity(id + "extrude1", CapType.END, EntityType.FACE);
                }
                else if (definition.offset1 < 0 * inch)
                {
                    opOffsetFace(context, id + "offsetFace1", {
                                "moveFaces" : startCap,
                                "offsetDistance" : definition.offset1
                            });
                }

                if (definition.offset2 > 0 * inch)
                {
                    opExtrude(context, id + "extrude2", {
                                "entities" : endCap,
                                "direction" : originPlane2.normal,
                                "endBound" : BoundingType.BLIND,
                                "endDepth" : definition.offset2
                            });

                    toBoolean = qUnion([toBoolean, qCreatedBy(id + "extrude2", EntityType.BODY)]);
                    endCap = qCapEntity(id + "extrude2", CapType.END, EntityType.FACE);
                }
                else if (definition.offset2 < 0 * inch)
                {
                    opOffsetFace(context, id + "offsetFace2", {
                                "moveFaces" : endCap,
                                "offsetDistance" : definition.offset2
                            });
                }

                if (!isQueryEmpty(context, toBoolean))
                {
                    opBoolean(context, id + "boolean1", {
                                "tools" : qUnion([tools, toBoolean]),
                                "operationType" : BooleanOperationType.UNION
                            });
                }

                // Records the end planes of the sweep.
                startPlane = evFaceTangentPlane(context, {
                            "face" : startCap,
                            "parameter" : vector(0.5, 0.5)
                        });

                endPlane = evFaceTangentPlane(context, {
                            "face" : endCap,
                            "parameter" : vector(0.5, 0.5)
                        });
            }
        }

        addManipulators(context, id, manipulatorDef);

        // Splits the target faces with the sweep faces.
        toDelete = qUnion([toDelete, tools, qCreatedBy(id + "sketch1", EntityType.EDGE), qCreatedBy(id + "sketch1", EntityType.VERTEX)]);

        // opSplitFace(context, id + "splitFace1", {
        //             "faceTargets" : targets,
        //             "bodyTools" : tools
        //         });

        opSplitFace(context, id + "splitFace1", {
                    "faceTargets" : targets,
                    "faceTools" : qCreatedBy(id + "sweep1", EntityType.FACE)
                });

        // Separates the split edges into the two sides of the blend.
        const splitFaces = qSplitBy(id + "splitFace1", EntityType.FACE, true);
        const splitEdges = qCreatedBy(id + "splitFace1", EntityType.EDGE);
        const loopedEdges = qLoopEdges(splitFaces);
        var startEdges = closedLoop ? qNothing() : makeRobustQuery(context, qCoincidesWithPlane(loopedEdges, startPlane));
        var endEdges = closedLoop ? qNothing() : makeRobustQuery(context, qCoincidesWithPlane(loopedEdges, endPlane));
        var allEndEdges = qUnion([startEdges, endEdges]);
        const tangentEdges = qSubtraction(loopedEdges, qUnion([startEdges, endEdges]));
        const noEnds = qSubtraction(splitEdges, allEndEdges);

        // var edgeChains = getEdgeChains(context, tangentEdges, 30 * degree);
        var connectedEdgesA = makeRobustQuery(context, connectedComponents(context, noEnds, AdjacencyType.VERTEX)[0]->qUnion());
        connectedEdgesA = qSubtraction(noEnds, connectedEdgesA);
        var connectedEdgesB = qSubtraction(noEnds, connectedEdgesA);
        const adjacentFacesA = qAdjacent(connectedEdgesA, AdjacencyType.EDGE, EntityType.FACE);
        const adjacentFacesB = qAdjacent(connectedEdgesB, AdjacencyType.EDGE, EntityType.FACE);
        var part;
        var loftEdges;
        var loftFace;

        // Deletes the split faces.
        opDeleteFace(context, id + "deleteFace1", {
                    "deleteFaces" : splitFaces,
                    "includeFillet" : false,
                    "capVoid" : false,
                    "leaveOpen" : true
                });

        // Bridges the gap with a loft or a fill surface.
        if (definition.createFillet)
        {
            try
            {
                opLoft(context, id + "loft1", {
                            "bodyType" : ToolBodyType.SURFACE,
                            "profileSubqueries" : [connectedEdgesA, connectedEdgesB],
                            "derivativeInfo" : [{
                                    "profileIndex" : 0,
                                    "magnitude" : 1.6,
                                    "matchCurvature" : false,
                                    "adjacentFaces" : adjacentFacesA }, {
                                    "profileIndex" : 1,
                                    "magnitude" : 1.6,
                                    "matchCurvature" : false,
                                    "adjacentFaces" : adjacentFacesB }]
                        });

                part = qCreatedBy(id + "loft1", EntityType.BODY);
                loftEdges = qCreatedBy(id + "loft1", EntityType.EDGE);
                loftFace = qCreatedBy(id + "loft1", EntityType.FACE);

                setProperty(context, {
                            "entities" : part,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(.2, .75, 1)
                        });
            }
            catch
            {
                reportFeatureWarning(context, id, "Loft failed!");
            }
        }
        else if (definition.fill)
        {
            // Fills the gap with the chosen edge condition.
            try
            {
                if (definition.fillEdgeCondition == FillEdgeCondition.TANGENT)
                {
                    opFillSurface(context, id + "opFillSurface1", {
                                "edgesG0" : qNothing(),
                                "edgesG1" : splitEdges,
                                "edgesG2" : qNothing(),
                                "guideVertices" : qNothing()
                            });

                    part = qCreatedBy(id + "opFillSurface1", EntityType.BODY);
                }
                else if (definition.fillEdgeCondition == FillEdgeCondition.CURVATURE)
                {
                    opFillSurface(context, id + "opFillSurface1", {
                                "edgesG0" : qNothing(),
                                "edgesG1" : qNothing(),
                                "edgesG2" : splitEdges,
                                "guideVertices" : qNothing()
                            });

                    part = qCreatedBy(id + "opFillSurface1", EntityType.BODY);
                }
                else if (definition.fillEdgeCondition == FillEdgeCondition.NONE)
                {
                    opFillSurface(context, id + "opFillSurface1", {
                                "edgesG0" : splitEdges,
                                "edgesG1" : qNothing(),
                                "edgesG2" : qNothing(),
                                "guideVertices" : qNothing()
                            });

                    part = qCreatedBy(id + "opFillSurface1", EntityType.BODY);
                }

                setProperty(context, {
                            "entities" : part,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(.2, .75, 1)
                        });
            }
            catch
            {
                reportFeatureWarning(context, id, "Fill failed!");
            }
        }

        // Remove island faces.
        try silent
        {
            opBoolean(context, id + "booleanRemoveIslandFaces", {
                        "tools" : tools,
                        "targets" : definition.splitAll ? ownerBody : definition.targets,
                        "operationType" : BooleanOperationType.SUBTRACTION
                    });
        }

        // Merge with all.
        if (definition.createFillet || definition.fill)
        {
            if (definition.mergeFill && definition.fill || definition.createFillet && definition.mergeLoft)
            {
                opBoolean(context, id + "booleanFillOrLoft", {
                            "tools" : qUnion([qOwnerBody(splitEdges), part]),
                            "operationType" : BooleanOperationType.UNION,
                            "makeSolid" : isSolid ? true : false,
                        });

                // Cap ends.
                if (definition.loftEndConditions == LoftEndConditions.CAP && definition.createFillet)
                {
                    try
                    {
                        const adjFaces = qAdjacent(loftFace, AdjacencyType.EDGE, EntityType.FACE);
                        const adjEdges = qSubtraction(loftEdges, qAdjacent(adjFaces, AdjacencyType.EDGE, EntityType.EDGE));
                        const evAdjEdges = evaluateQuery(context, adjEdges);
                        const capEdges1 = qLoopEdges(evAdjEdges[0]);
                        const capEdges2 = qLoopEdges(evAdjEdges[1]);

                        opFillSurface(context, id + "end1", {
                                    "edgesG0" : capEdges1,
                                    "edgesG1" : qNothing(),
                                    "edgesG2" : qNothing(),
                                    "guideVertices" : qNothing()
                                });

                        opFillSurface(context, id + "end2", {
                                    "edgesG0" : capEdges2,
                                    "edgesG1" : qNothing(),
                                    "edgesG2" : qNothing(),
                                    "guideVertices" : qNothing()
                                });

                        const capFace1 = qCreatedBy(id + "end1", EntityType.BODY);
                        const capFace2 = qCreatedBy(id + "end2", EntityType.BODY);

                        // debug(context, end1, DebugColor.RED);
                        part = qUnion([part, capFace1, capFace2]);

                        opBoolean(context, id + "capEndsBoolean", {
                                    "tools" : qUnion([qOwnerBody(splitEdges), part]),
                                    "operationType" : BooleanOperationType.UNION,
                                    "makeSolid" : isSolid ? true : false,
                                });
                    }
                    catch
                    {
                        reportFeatureWarning(context, id, "Cap ends failed!");
                    }
                }
            }
        }

        // Delete tools.
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });

    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the distance and end offsets from the manipulators.
 *
 * @param definition {map} : The feature definition.
 * @param newManipulators {map} : The changed manipulators.
 *
 * @return {map} : The updated definition.
 */
export function manipulatorChange1(context is Context, definition is map, newManipulators is map) returns map
{
    if (newManipulators["linearManip0"] is map)
    {
        var newDepth is ValueWithUnits = newManipulators["linearManip0"].offset;
        definition.distance = newDepth;
    }

    if (newManipulators["linearManip1"] is map)
    {
        var newDepth is ValueWithUnits = newManipulators["linearManip1"].offset;
        definition.offset1 = newDepth;
    }

    if (newManipulators["linearManip2"] is map)
    {
        var newDepth is ValueWithUnits = newManipulators["linearManip2"].offset;
        definition.offset2 = newDepth;
    }

    return definition;
}

// Deprecated. Use "connectedComponents" instead.

// export function qConnectedEdges(context, startingEdge, queryToSearch)
// {
//     var connectedEdges = startingEdge;

//     for (var i = 0; i < size(evaluateQuery(context, connectedEdges)); i += 1)
//     {
//         const adjacentEdges = qAdjacent(evaluateQuery(context, connectedEdges)[i], AdjacencyType.VERTEX, EntityType.EDGE);
//         connectedEdges = qUnion([connectedEdges, qIntersection(adjacentEdges, queryToSearch)]);
//     }

//     return connectedEdges;
// }



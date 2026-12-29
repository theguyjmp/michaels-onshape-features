FeatureScript 1758;
import(path : "onshape/std/geometry.fs", version : "1758.0");
// Imports the spline approximation functions.
import(path : "c9843a93b580017fb7548abd", version : "ed828e6635619cc83ea58bec");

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


annotation { 
    "Feature Type Name" : "Split sweep", 
    "Manipulator Change Function" : "manipulatorChange",
    "Feature Type Description" : "Analyzes a fillet to find the failing segments. <br>", }
export const splitSweep = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Edge and spline approximation parameters.
        annotation { "Name" : "Edges", "Filter" : EntityType.EDGE }
        definition.edges is Query;

        annotation { "Name" : "Approximate edges" }
        definition.approximateEdges is boolean;

        if (definition.approximateEdges)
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

        // Offset and target parameters.
        annotation { "Name" : "Offset distance" }
        isLength(definition.distance, { (millimeter) : [-10000, 3, 10000] } as LengthBoundSpec);

        annotation { "Name" : "Split all", "Default" : true }
        definition.splitAll is boolean;

        if (!definition.splitAll)
        {
            annotation { "Name" : "Target faces", "Filter" : EntityType.FACE }
            definition.targets is Query;
        }

        annotation { "Name" : "Offset 1" }
        isLength(definition.offset1, { (millimeter) : [-10000, 0, 10000] } as LengthBoundSpec);

        annotation { "Name" : "Offset 2" }
        isLength(definition.offset2, { (millimeter) : [-10000, 0, 10000] } as LengthBoundSpec);

        annotation { "Name" : "Create loft fillet" }
        definition.createFillet is boolean;
    }
    {
        // Replaces the edges with an approximated spline if selected.
        const originalEdges = definition.edges;
        var toDelete = qNothing();
        
        if (definition.approximateEdges)
        {
            const approxSpline = approximateSplinePascoe(context, id, definition.edges, definition.points, definition.parameters, false);
            toDelete = qUnion([toDelete, approxSpline.body]);            
            definition.edges = approxSpline.edge;
        }

        var tools = qNothing();
        var targets = qNothing();
        var sweepPath = definition.edges;
        var startPlane;
        var endPlane;
        var startFace;
        var endFace;
        var targetBody = qNothing();
        var targetFaces = qNothing();
        const closedLoop = isClosed(context, definition.edges);

        // Copies the owner body to use as the target of the loft fillet.
        if (definition.createFillet)
        {
            opPattern(context, id + "pattern1", {
                        "entities" : qOwnerBody(originalEdges),
                        "transforms" : [transform(XY_PLANE, XY_PLANE)],
                        "instanceNames" : ["targetBody"]
                    });

            targetBody = qCreatedBy(id + "pattern1", EntityType.BODY);
            targetFaces = qCreatedBy(id + "pattern1", EntityType.FACE);
        }

        // Creates a circle profile at the middle of the path and sweeps it.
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

        // Gets the swept bodies, cap faces and target faces.
        tools = qCreatedBy(id + "sweep1", EntityType.BODY);
        var startCap = qCapEntity(id + "sweep1", CapType.START, EntityType.FACE);
        var endCap = qCapEntity(id + "sweep1", CapType.END, EntityType.FACE);
        const sweptFaces = qCreatedBy(id + "sweep1", EntityType.FACE);
        const ownerBody = definition.createFillet ? targetBody : qOwnerBody(originalEdges);
        const ownerFaces = qOwnedByBody(ownerBody, EntityType.FACE); // qAdjacent(ownerBody, AdjacencyType.VERTEX, EntityType.FACE);
        targets = definition.splitAll ? ownerFaces : definition.targets;
        var manipulatorDef = {};

        // Creates a manipulator for the offset distance.
        if (definition.createFillet)
        {

            const firstEdge = evaluateQuery(context, definition.edges)[0];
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
        }

        // Extends or trims the ends of the sweep when the path is open.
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

                // Creates a linear manipulator for each end offset.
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

                // Finds the planes of the end caps.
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

        toDelete = qUnion([toDelete, tools, qCreatedBy(id + "sketch1", EntityType.EDGE), qCreatedBy(id + "sketch1", EntityType.VERTEX)]);

        if (!definition.createFillet)
        {

        }

        // Splits the target faces with the sweep.
        opSplitFace(context, id + "splitFace1", {
                    "faceTargets" : targets,
                    "bodyTools" : tools
                });

        // Separates the split edges into the two tangent chains.
        const splitFaces = qSplitBy(id + "splitFace1", EntityType.FACE, true);
        const splitEdges = qCreatedBy(id + "splitFace1", EntityType.EDGE);
        const loopedEdges = qLoopEdges(splitFaces);
        const startEdges = closedLoop ? qNothing() : makeRobustQuery(context, qCoincidesWithPlane(loopedEdges, startPlane));
        const endEdges = closedLoop ? qNothing() : makeRobustQuery(context, qCoincidesWithPlane(loopedEdges, endPlane));
        const tangentEdges = qSubtraction(loopedEdges, qUnion([startEdges, endEdges]));

        // var edgeChains = getEdgeChains(context, tangentEdges, 30 * degree);
        const connectedEdgesA = makeRobustQuery(context, qConnectedEdges(context, evaluateQuery(context, tangentEdges)[0], tangentEdges));
        const connectedEdgesB = makeRobustQuery(context, qSubtraction(tangentEdges, connectedEdgesA));

        // Deletes the faces between the chains.
        opDeleteFace(context, id + "deleteFace1", {
                    "deleteFaces" : splitFaces,
                    "includeFillet" : false,
                    "capVoid" : false,
                    "leaveOpen" : true
                });

        // Lofts between the two edge chains.
        if (definition.createFillet)
        {
            const adjacentFacesA = qAdjacent(connectedEdgesA, AdjacencyType.EDGE, EntityType.FACE);
            const adjacentFacesB = qAdjacent(connectedEdgesB, AdjacencyType.EDGE, EntityType.FACE);
            var loftedPart;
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

                loftedPart = qCreatedBy(id + "loft1", EntityType.BODY);
                toDelete = qUnion([toDelete, loftedPart]);
            }
            catch
            {
                reportFeatureWarning(context, id, "Loft failed!");
            }

            const edges = qCreatedBy(id + "loft1", EntityType.EDGE);
            var endCaps = qNothing();
            var enclosed;

            // Fills the end caps of an open loft.
            if (!closedLoop)
            {
                const endA = qClosestTo(edges, startPlane.origin);
                const endB = qClosestTo(edges, endPlane.origin);

                try
                {
                    fill(context, id + "fill1", {
                                "surfaceOperationType" : NewSurfaceOperationType.NEW,
                                "edges" : [{
                                        "entities" : qUnion([startEdges, endA]),
                                        "continuity" : GeometricContinuity.G0
                                    }],
                                "defaultSurfaceScope" : false // <-- "merge with all"
                            });

                    fill(context, id + "fill2", {
                                "surfaceOperationType" : NewSurfaceOperationType.NEW,
                                "edges" : [{
                                        "entities" : qUnion([endEdges, endB]),
                                        "continuity" : GeometricContinuity.G0
                                    }],
                                "defaultSurfaceScope" : false // <-- "merge with all"
                            });

                    endCaps = qUnion([qCreatedBy(id + "fill1", EntityType.BODY), qCreatedBy(id + "fill2", EntityType.BODY)]);
                    toDelete = qUnion([toDelete, endCaps]);
                }
                catch
                {
                    reportFeatureWarning(context, id, "Fill end caps failed!");
                }
            }

            // Encloses the fillet volume and unions it with the original body.
            try
            {
                opEnclose(context, id + "enclose", {
                            "entities" : qUnion([qOwnerBody(qUnion([connectedEdgesA, connectedEdgesB])), loftedPart, endCaps]),
                            "mergeResults" : false,
                            "keepTools" : true
                        });

                enclosed = qCreatedBy(id + "enclose", EntityType.BODY);
                toDelete = qUnion([toDelete, qOwnerBody(connectedEdgesA)]);
            }
            catch
            {
                reportFeatureWarning(context, id, "Enclose failed!");
            }

            try
            {
                opBoolean(context, id + "booleanFinal", {
                            "tools" : qUnion([qOwnerBody(originalEdges), enclosed]),
                            "operationType" : BooleanOperationType.UNION
                        });
            }
            catch
            {
                reportFeatureWarning(context, id, "Enclose failed!");
            }
        }

        // Deletes the temporary bodies.
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });

    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the offset distance and end offsets from the dragged manipulators.
 *
 * @param definition {map} : The feature definition.
 * @param newManipulators {map} : New manipulator values keyed by manipulator id.
 *
 * @return {map} : Returns the updated definition.
 */
export function manipulatorChange(context is Context, definition is map, newManipulators is map) returns map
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

/**
 * Returns the edges in a query that are connected by vertices to a starting edge.
 *
 * @param startingEdge {query} : Edge to start from.
 * @param queryToSearch {query} : Edges that may be added to the chain.
 *
 * @return {query} : Returns the starting edge and the connected edges.
 */
export function qConnectedEdges(context, startingEdge, queryToSearch)
{
    var connectedEdges = startingEdge;

    for (var i = 0; i < size(evaluateQuery(context, connectedEdges)); i += 1)
    {
        const adjacentEdges = qAdjacent(evaluateQuery(context, connectedEdges)[i], AdjacencyType.VERTEX, EntityType.EDGE);
        connectedEdges = qUnion([connectedEdges, qIntersection(adjacentEdges, queryToSearch)]);
    }

    return connectedEdges;
}


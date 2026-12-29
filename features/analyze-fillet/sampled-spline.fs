FeatureScript 1777;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1777.0");

annotation {
        "Feature Type Name" : "Sampled spline",
        "Feature Type Description" : "Creates a spline from sampling points along another spline or eddge. <br>", }
export const approximateSpline = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Edge and spline parameters.
        annotation { "Name" : "Edges", "Filter" : EntityType.EDGE }
        definition.edges is Query;

        annotation { "Name" : "Spline points per edge" }
        isInteger(definition.points, { (unitless) : [0, 10, 10000] } as IntegerBoundSpec);

        annotation { "Name" : "Close spline" }
        definition.closeSpline is boolean;

        // Point count overrides.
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
    {
        approximateSplinePascoe(context, id, definition.edges, definition.points, definition.parameters, definition.closeSpline);
    });

/**
 * Creates a fit spline through points sampled along a chain of edges.
 *
 * @param edges {query} : The edges to sample, in chain order.
 * @param splinePointsPerEdge {number} : Sample points per edge.
 * @param additionalParameters {array} : Per edge overrides with the keys edge and point.
 * @param closed {boolean} : Close the spline.
 *
 * @return {{
 *              @field edge {query} : The spline edge.
 *              @field body {query} : The spline body.
 * }}
 */
export function approximateSplinePascoe(context, id, edges, splinePointsPerEdge, additionalParameters is array, closed is boolean)
{
    const evEdges = evaluateQuery(context, edges);
    var splineVectors = [];

    // Get additional edges initially for checking.
    var additionalEdges = qNothing();
    for (var i = 0; i < size(additionalParameters); i += 1)
    {
        additionalEdges = qUnion([additionalEdges, additionalParameters[i].edge]);
    }

    var previousStartVertex;
    var previousEndVertex;

    // Samples each edge.
    for (var i = 0; i < size(evEdges); i += 1)
    {
        // Check if opposite direction is needed.
        var oppositeDirection = false;
        const startVertex = qEdgeVertex(evEdges[i], true);
        const endVertex = qEdgeVertex(evEdges[i], false);

        if (i == 0 && size(evEdges) > 1)
        {
            const nextStartVertex = qEdgeVertex(evEdges[i + 1], true);

            // const evNextStart = evVertexPoint(context, {
            //         "vertex" : nextStartVertex
            // });
            // const closest = qClosestTo(qUnion([startVertex, endVertex]), evNextStart);
            // const startIsClosest = evaluateQuery(context, qIntersection([closest, startVertex])) -> size() > 0;

            // if (startIsClosest)
            // {
            //     oppositeDirection = true;
            // }

            const toStart = evDistance(context, {
                            "side0" : startVertex,
                            "side1" : nextStartVertex
                        }).distance;

            const toEnd = evDistance(context, {
                            "side0" : endVertex,
                            "side1" : nextStartVertex
                        }).distance;

            if (toStart < toEnd)
            {
                oppositeDirection = true;
            }

        }
        else if (i > 0)
        {
            const endToStart = evDistance(context, {
                            "side0" : previousEndVertex,
                            "side1" : startVertex
                        }).distance;
            const endToEnd = evDistance(context, {
                            "side0" : endVertex,
                            "side1" : previousEndVertex
                        }).distance;

            if (endToEnd < endToStart)
            {
                oppositeDirection = true;
            }
        }
        previousStartVertex = startVertex;
        previousEndVertex = endVertex;

        // Per edge spline points if selected.
        const isAdditionalEdge = evaluateQuery(context, qIntersection([evEdges[i], additionalEdges]))->size() > 0;
        var parameterStep = 1 / (splinePointsPerEdge - 1);
        var splinePoints = splinePointsPerEdge;

        if (isAdditionalEdge)
        {
            for (var k = 0; k < size(additionalParameters); k += 1)
            {
                const thisIsTheEdge = evaluateQuery(context, qIntersection([evEdges[i], additionalParameters[k].edge]))->size() > 0;

                if (thisIsTheEdge)
                {
                    parameterStep = 1 / (additionalParameters[k].point - 1);
                    splinePoints = additionalParameters[k].point;
                }
            }
        }

        // Create parameter array.
        var parameterArray = [];
        for (var k = 0; k < splinePoints; k += 1)
        {
            if (k != splinePoints - 1)
            {
                parameterArray = append(parameterArray, parameterStep * k);
            }
        }


        // If this is the last edge, use the end of the edge as well.
        if (i == size(evEdges) - 1)
        {
            parameterArray = append(parameterArray, 1);
        }

        // Reverse direction of points if needed.
        parameterArray = oppositeDirection ? reverse(parameterArray) : parameterArray;

        // Evaluates the points.
        const results = evEdgeCurvatures(context, {
                    "edge" : evEdges[i],
                    "parameters" : parameterArray
                });

        for (var k = 0; k < size(results); k += 1)
        {
            splineVectors = append(splineVectors, results[k].frame.origin);
            // debug(context, results[k].frame.origin, DebugColor.RED);

            addDebugPoint(context, results[k].frame.origin, DebugColor.GREEN);
        }
    }

    // Repeats the first point to close the spline.
    if (closed)
    {
        splineVectors = append(splineVectors, splineVectors[0]);
    }

    // Creates the spline.
    opFitSpline(context, id + "fitSpline1", {
                "points" : splineVectors
            });

    var toReturn = {};

    toReturn.edge = qCreatedBy(id + "fitSpline1", EntityType.EDGE);
    toReturn.body = qCreatedBy(id + "fitSpline1", EntityType.BODY);

    return toReturn;
}


FeatureScript 1634;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1634.0");

/**
 * Returns the edge whose midpoint is closest to a point.
 *
 * @param evEdges {array} : Array of edge queries to check.
 * @param closestToVector {Vector} : The point to measure to.
 *
 * @return {query} : The closest edge, or an empty query when the array is empty.
 */
export function closestEdgePascoe(id is Id, context is Context, evEdges, closestToVector)
{
    var closest = qNothing();
    var d1;

    // Measures from the midpoint of each edge and keeps the nearest one.
    for (var i = 0; i < size(evEdges); i += 1)
    {
        const midPoint = evEdgeTangentLine(context, {
                        "edge" : evEdges[i],
                        "parameter" : .5
                    }).origin;

        const distance = evDistance(context, {
                        "side0" : midPoint,
                        "side1" : closestToVector
                    }).distance;

        if (isQueryEmpty(context, closest))
        {
            closest = evEdges[i];
            d1 = distance;
        }
        else
        {
            d1 = d1 < distance ? d1 : distance;
            closest = d1 < distance ? closest : evEdges[i];
        }
    }

    return closest;
}
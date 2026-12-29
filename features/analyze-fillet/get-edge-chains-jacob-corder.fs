//____________________________________________
//
// This function was written by Jacob Corder
//____________________________________________

FeatureScript 1777;
import(path : "onshape/std/geometry.fs", version : "1777.0");

export function getEdgeChains(context is Context, edges is Query, maxAngleDeviation is ValueWithUnits)
{
    var ret = [];
    edges =qEdgesOrWireBodyEdges(edges);
    var remainingEdges =evaluateQuery(context, edges);
    var foundNext =true;
    var qRet = [];
    var remLoopAttempt =size(remainingEdges);
    while(foundNext)
    {
        remLoopAttempt-=1;         
        foundNext=false;
        remainingEdges =evaluateQuery(context, qSubtraction(edges, qUnion(qRet)));           
        if(size(remainingEdges)>0)
        { 
            var remainingPath = [remainingEdges[0]];
            GetEdgeChain(context, remainingPath,qUnion(remainingEdges), maxAngleDeviation);
            remainingPath = GetEdgeChain(context, reverse(remainingPath),qUnion(remainingEdges), maxAngleDeviation);
            foundNext=true;
            ret =append(ret, remainingPath);
            qRet = append(qRet, qUnion(remainingPath));             
        }
        else
        {
            break;
        }
        if(remLoopAttempt<0) break;
    }  
    return ret;
}
function qEdgesOrWireBodyEdges(query is Query)
{
    return qUnion([
        query->qEntityFilter(EntityType.EDGE),
        query->qEntityFilter( EntityType.BODY)->qBodyType( BodyType.WIRE)->qOwnedByBody( EntityType.EDGE)]);
}
/**Returns The Edges along with connected edges that are <= maxAngleBetween from the supplied availableEdges.
 *
 */
export function GetEdgeChain(context is Context, edges is array, availableEdges is Query, maxAngleBetween is ValueWithUnits) returns array
{
    var retEdges = edges;
    var nextEdge = qNothing();
    var countdown = size(evaluateQuery(context, qUnion([qUnion(edges), availableEdges])));
    while (nextEdge != undefined)
    {
        var nextEdge = GetNextConnectedEdge(context, retEdges, maxAngleBetween, qSubtraction(availableEdges, qUnion(retEdges)));
        if (size(evaluateQuery(context, nextEdge)) > 0)
        {
            retEdges = append(retEdges, nextEdge);
        }
        else
        {
            return retEdges;
        }
        countdown = countdown - 1;
        if (countdown < 0)
        {
            println("exceeded maximum while loop count get edge chain");
            return retEdges;
        }
    }
    return retEdges;
}
export function GetNextConnectedEdge(context is Context, edgeArray is array, maxAngleBetween is ValueWithUnits, minAngleBetween is ValueWithUnits, availableEdges is Query) returns Query
{
    return GetNextConnectedEdge(context, edgeArray, maxAngleBetween, minAngleBetween, availableEdges, false);
}
export function GetNextConnectedEdge(context is Context, edgeArray is array, maxAngleBetween is ValueWithUnits, minAngleBetween is ValueWithUnits, availableEdges is Query,allowNonConnectedByVertex is boolean) returns Query
{
    if(size(edgeArray)==0) return qNothing();
    availableEdges = qSubtraction(availableEdges, qUnion(edgeArray));
    var adjEdges = evaluateQuery(context, qIntersection([qSubtraction(qAdjacent(edgeArray[size(edgeArray) - 1], AdjacencyType.VERTEX, EntityType.EDGE), qUnion(edgeArray)), availableEdges]));
    if (size(adjEdges) == 0)
    {
        if (size(evaluateQuery(context, qAdjacent(edgeArray[size(edgeArray) - 1], AdjacencyType.VERTEX, EntityType.EDGE))) == 0)
        {
            adjEdges = evaluateQuery(context, availableEdges);
        }
        else if(allowNonConnectedByVertex==true)
        {
            adjEdges = evaluateQuery(context, availableEdges);
        }
    }
    if(size(adjEdges)==0) return qNothing();
    var angles = makeArray(size(adjEdges), undefined);
    var smallestIndex = -1;

    for (var i = 0; i < size(adjEdges); i += 1)
    {
        angles[i] = GetAngleBetweenEdges(context, edgeArray[size(edgeArray) - 1], adjEdges[i]);
        if (angles[i] == undefined)
        {
            if (size(adjEdges) == 1)

                return adjEdges[i];
            continue;
        }
        if (angles[i] > maxAngleBetween)
        {
            adjEdges[i] = qNothing();
            continue;
        }
        if (angles[i] < minAngleBetween)
        {
            adjEdges[i] = qNothing();
            continue;
        }
        if (smallestIndex == -1)
        {
            smallestIndex = i;
        }
        else if (angles[i] < angles[smallestIndex])
        {
            smallestIndex = i;
        }
    }
    if (smallestIndex >= 0)
    {
        return adjEdges[smallestIndex];
    }
    return qNothing();
}


export function GetNextConnectedEdge(context is Context, edgeArray is array, maxAngleBetween is ValueWithUnits, availableEdges is Query) returns Query
{
    return GetNextConnectedEdge(context, edgeArray, maxAngleBetween, 0 * degree, availableEdges);
}

export function GetNextConnectedEdge(context is Context, edgeArray is array, maxAngleBetween is ValueWithUnits) returns Query
{
    return GetNextConnectedEdge(context, edgeArray, maxAngleBetween, qAdjacent(edgeArray[size(edgeArray) - 1], AdjacencyType.VERTEX, EntityType.EDGE));
}
export function GetAngleBetweenEdges(context is Context, sourceEdge is Query, toEdge is Query)
{

    var dist = evDistance(context, {
            "side0" : sourceEdge,
            "side1" : toEdge
        });
    var sLineIndex = dist.sides[0].parameter;
    var toLineIndex = dist.sides[1].parameter;
    if (toLineIndex < 0 && toLineIndex >= -0.001)
        toLineIndex = 0;
    if (sLineIndex < 0 && sLineIndex >= -0.001)
        sLineIndex = 0;
    if (sLineIndex < -.001 || sLineIndex > 1.01)
    {
        // println("Resolving error in returned parameter for start edge");
        var verts = evaluateQuery(context, qAdjacent(sourceEdge, AdjacencyType.VERTEX, EntityType.VERTEX));
        for (var i = 0; i < size(verts); i += 1)
        {
            var testDist = evDistance(context, {
                    "side0" : verts[i],
                    "side1" : sourceEdge
                });
            if (testDist.sides[1].parameter >= 0)
            {
                if (testDist.sides[1].parameter - .1 < 0)
                {
                    sLineIndex = 1;
                    // println("Start line parameter using is 1 since 0 resolved");
                }
                else if (testDist.sides[1].parameter + .1 > 1)
                {
                    sLineIndex = 0;
                    // println("Start line parameter using is 0 since 1 resolved");
                }
            }
        }

    }
    if (toLineIndex < -.001 || toLineIndex > 1.01)
    {
        //  println("Resolving error in returned parameter for To edge");
        var verts = evaluateQuery(context, qAdjacent(toEdge, AdjacencyType.VERTEX, EntityType.VERTEX));
        for (var i = 0; i < size(verts); i += 1)
        {
            var testDist = evDistance(context, {
                    "side0" : verts[i],
                    "side1" : toEdge
                });
            if (testDist.sides[1].parameter >= 0)
            {
                if (testDist.sides[1].parameter - .1 < 0)
                {
                    // println("To line parameter using is 1 since 0 resolved");
                    toLineIndex = 1;

                }
                else if (testDist.sides[1].parameter + .1 > 1)
                {
                    // println("To line parameter using is 0 since 1 resolved");
                    toLineIndex = 0;

                }
            }
        }

    }
    sLineIndex = roundToPrecision(sLineIndex, 8);
    toLineIndex = roundToPrecision(toLineIndex, 8);
    var sLines = evEdgeTangentLines(context, {
            "edge" : sourceEdge,
            "parameters" : [0, 1]
        });
    var toLines = evEdgeTangentLines(context, {
            "edge" : toEdge,
            "parameters" : [0, 1]
        });
    if (sLineIndex != 0 && sLineIndex != 1)
    {
        if (sLineIndex >= 0 && sLineIndex - .1 < 0)
        {
            sLineIndex = 0;
        }
        else if (sLineIndex <= 1.1 && sLineIndex + .1 > 1)
        {
            sLineIndex = 1;
        }
        else
        {
            var points = [sLines[0].origin, sLines[1].origin];
            var srceDist = evDistance(context, {
                    "side0" : dist.sides[0].point,
                    "side1" : points
                });
            if (srceDist.distance < 0.001 * millimeter)
            {
                sLineIndex = srceDist.sides[1].index;
            } 
        }
    }
    if (toLineIndex != 0 && toLineIndex != 1)
    {
        if (toLineIndex >= 0 && toLineIndex - .1 < 0)
        {
            toLineIndex = 0;
        }
        else if (toLineIndex <= 1.1 && toLineIndex + .1 > 1)
        {
            toLineIndex = 1;
        }
        else
        {

            var points = [toLines[0].origin, toLines[1].origin];
            var srceDist = evDistance(context, {
                    "side0" : dist.sides[1].point,
                    "side1" : points
                });
            if (srceDist.distance < 0.001 * millimeter)
            {
                toLineIndex = srceDist.sides[1].index;
            }
            
        }
    }
    //    "arcLengthParameterization":false for speed purposes

    if (toLineIndex == 0 && sLineIndex == 0) // Both start at connection. reverse one of them.
    {
        return angleBetween(toLines[toLineIndex].direction, sLines[sLineIndex].direction * -1);
    }
    if (toLineIndex == 0 && sLineIndex == 1) // Lined up correctly.
    {
        return angleBetween(toLines[toLineIndex].direction, sLines[sLineIndex].direction);
    }
    if (toLineIndex == 1 && sLineIndex == 0) // To line end touches source line start reverse start and end.
    {
        return angleBetween(sLines[sLineIndex].direction, toLines[toLineIndex].direction);
    }
    if (toLineIndex == 1 && sLineIndex == 1)
    {
        return angleBetween(toLines[toLineIndex].direction * -1, sLines[sLineIndex].direction);
    }
    

}

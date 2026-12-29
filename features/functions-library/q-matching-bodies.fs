FeatureScript 2368;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2368.0");


/**
 * Groups like bodies into queries within an array.
 *
 * @param definition {map} : Keys: entities, the bodies to search, and tolerance, the relative tolerance for matching.
 *
 * @return {array} : Array of queries, one per group.
 */
export function qMatchingBodies(context is Context, definition is map) returns array
{
    // Clusters the bodies.
    var entitiesArray = evaluateQuery(context, definition.entities);
    var clusterQueries = [];

    var clusters = clusterBodies(context, {
            "bodies" : definition.entities,
            "relativeTolerance" : definition.tolerance
        });


    // Builds a query for each cluster from the body indices.
    for (var i = 0; i < size(clusters); i += 1)
    {
        var thisClusterQuery = qNothing();

        for (var k = 0; k < size(clusters[i]); k += 1)
        {
            var index = clusters[i][k];
            thisClusterQuery = qUnion([thisClusterQuery, entitiesArray[index]]);
        }

        clusterQueries = append(clusterQueries, thisClusterQuery);
    }
    
    return clusterQueries;
}


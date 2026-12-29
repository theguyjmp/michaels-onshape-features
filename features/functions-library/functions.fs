FeatureScript 1948;
import(path : "onshape/std/common.fs", version : "1948.0");

// annotation { "Feature Type Name" : "My Feature" }
// export const myFeature = defineFeature(function(context is Context, id is Id, definition is map)
//     precondition
//     {
//         annotation { "Name" : "Boolean enum", "UIHint" : UIHint.HORIZONTAL_ENUM }
//         definition.booleanEnum is BooleonScopeEnumPascoe;

//     }
//     {
//         // Define the function's action
//     });


/**
 * Applies the selected boolean scope to the tool bodies against the merge scope.
 * "NEW" does nothing, "SPLIT" splits the faces of the merge scope with the faces of the tools,
 * and the other scopes run a boolean operation. A failing boolean operation is ignored.
 *
 * @param booleanScope {string} : Name of the boolean scope to apply, such as "ADD" or "SPLIT".
 * @param tools {query} : Tool bodies.
 * @param mergeScope {query} : Target bodies.
 * @param keepTools {boolean} : Not used. Subtract and intersect always keep the tools.
 */
export function BooleanFunctionPascoe(context is Context, id is Id, booleanScope, tools, mergeScope, keepTools)
{
    if (booleanScope != "SPLIT")
    {
        // Runs a boolean operation for the subtract, add and intersect scopes.
        if (booleanScope != "NEW")
        {
            var boolType;
            var boolDef;

            // Subtracts the tools from the merge scope.
            if (booleanScope == "SUBTRACT")
            {
                // debug(context, tools, DebugColor.YELLOW); //Show what is being removed

                boolType = BooleanOperationType.SUBTRACTION;
                boolDef = {
                        "tools" : tools,
                        "targets" : mergeScope,
                        "operationType" : boolType,
                        "targetsAndToolsNeedGrouping" : true,
                        "keepTools" : true
                    };
            }

            // Unions the tools with the merge scope.
            else if (booleanScope == "ADD")
            {
                boolType = BooleanOperationType.UNION;

                if (size(evaluateQuery(context, mergeScope)) != 0)
                {
                    boolDef = {
                            "tools" : tools,
                            "targets" : mergeScope,
                            "operationType" : boolType,
                            "targetsAndToolsNeedGrouping" : true
                        };
                }
                else
                {
                    // With an empty merge scope, the first tool body becomes the target of the others.
                    boolDef = {
                            "tools" : qSubtraction(tools, evaluateQuery(context, tools)[0]),
                            "targets" : evaluateQuery(context, tools)[0],
                            "operationType" : boolType,
                            "targetsAndToolsNeedGrouping" : true
                        };
                }
            }
            else if (booleanScope == "INTERSECT")
            {
                // Reference Onshape library source
                // https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/4eea9f271b60454e84089e38

                // Copies the merge scope so that the intersect runs on the copy.
                opPattern(context, id + "bodyCopy", {
                            "entities" : mergeScope,
                            "transforms" : [identityTransform()],
                            "instanceNames" : ["copy"]
                        });

                const copy = qCreatedBy(id + "bodyCopy", EntityType.BODY);

                // debug(context, tools, DebugColor.YELLOW); //Show what is being intersected

                boolType = BooleanOperationType.SUBTRACT_COMPLEMENT;
                boolDef = {
                        "tools" : tools,
                        "targets" : copy,
                        "operationType" : boolType,
                        "targetsAndToolsNeedGrouping" : true,
                        "keepTools" : true
                    };
            }

            // Performs the boolean, ignoring any failure.
            try
            {
                opBoolean(context, id + "boolean999", boolDef);
            }
        }
    }
    else
    {
        // Splits the faces of the merge scope with the faces of the tool bodies.
        const faceTools = qOwnedByBody(tools, EntityType.FACE);

        // Reference: Wood Grain by Tim Rice, Thanks Tim!
        // https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92

        opSplitFace(context, id + "splitFace1", {
                    "faceTargets" : qEntityFilter(mergeScope, EntityType.FACE),
                    "faceTools" : faceTools
                });
    }
}

/**
 * Returns the faces of a body that connect through shared edges to the face furthest toward a distant point.
 *
 * @param body {query} : The body to check.
 *
 * @return {query} : Returns the external faces.
 */
export function qExternalFaces(context, id, body)
{
    // Creates a point far away from the model.
    opPoint(context, id + "point1", {
                "point" : vector(10000, 0, 0) * inch
            });

    // Finds the face closest to the far point. It is taken to be an external face.
    const veryFarAway = vector(10000, 0, 0) * inch;
    const allPartFaces = qAdjacent(body, AdjacencyType.VERTEX, EntityType.FACE);
    const allPartFacesArray = evaluateQuery(context, allPartFaces);
    const closestExternalFace = qClosestTo(allPartFaces, veryFarAway);

    // Creates the search list, starting from that face.
    var externalFaces = closestExternalFace;
    var facesToSearch = [closestExternalFace];
    var alreadySearched = qNothing();

    // Loops through the search list, adding every edge adjacent face that has not been searched.
    for (var i = 0; i < size(facesToSearch); i += 1)
    {
        const thisFace = facesToSearch[i];

        alreadySearched = qUnion([alreadySearched, thisFace]);

        var adjFaces = qAdjacent(thisFace, AdjacencyType.EDGE, EntityType.FACE);
        adjFaces = qSubtraction(adjFaces, alreadySearched);
        externalFaces = qUnion([externalFaces, adjFaces]);
        const adjFacesArray = evaluateQuery(context, adjFaces);

        facesToSearch = concatenateArrays([facesToSearch, adjFacesArray]);
    }

    return externalFaces;
}

/**
 * Returns the faces of a body that do not connect through shared edges to its external faces,
 * such as the faces of an internal void.
 *
 * @param body {query} : The body to check.
 *
 * @return {query} : Returns the internal faces.
 */
export function qInternalFaces(context, id, body)
{
    // Creates a point far away from the model.
    opPoint(context, id + "point1", {
                "point" : vector(10000, 0, 0) * inch
            });

    // Finds the face closest to the far point. It is taken to be an external face.
    const veryFarAway = vector(10000, 0, 0) * inch;
    const allPartFaces = qAdjacent(body, AdjacencyType.VERTEX, EntityType.FACE);
    const allPartFacesArray = evaluateQuery(context, allPartFaces);
    const closestExternalFace = qClosestTo(allPartFaces, veryFarAway);

    // Creates the search list, starting from that face.
    var externalFaces = closestExternalFace;
    var facesToSearch = [closestExternalFace];
    var alreadySearched = qNothing();

    // Loops through the search list, adding every edge adjacent face that has not been searched.
    for (var i = 0; i < size(facesToSearch); i += 1)
    {
        const thisFace = facesToSearch[i];

        alreadySearched = qUnion([alreadySearched, thisFace]);

        var adjFaces = qAdjacent(thisFace, AdjacencyType.EDGE, EntityType.FACE);
        adjFaces = qSubtraction(adjFaces, alreadySearched);
        externalFaces = qUnion([externalFaces, adjFaces]);
        const adjFacesArray = evaluateQuery(context, adjFaces);

        facesToSearch = concatenateArrays([facesToSearch, adjFacesArray]);
    }

    // Removes the external faces from all faces of the body.
    const internalFaces = qSubtraction(allPartFaces, externalFaces);

    return internalFaces;
}

/**
 * Returns the vector of an array that is closest to a target vector.
 *
 * @param vectors {array} : Array of vectors to compare.
 * @param target {Vector} : Vector to measure the distance from.
 *
 * @return {Vector} : Returns the closest vector, or undefined if the array is empty.
 */
export function qClosestVector(vectors is array, target is Vector)
{
    var closest = undefined;
    var closestDist = undefined;

    // Loops through the vectors, keeping the one with the smallest distance.
    for (var v in vectors)
    {
        var d = v - target;
        var dist2 = dot(d, d); // Squared distance.

        if (closest == undefined || dist2 < closestDist)
        {
            closest = v;
            closestDist = dist2;
        }
    }

    return closest;
}

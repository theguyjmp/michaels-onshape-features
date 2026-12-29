
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1930;
import(path : "onshape/std/common.fs", version : "1930.0");

// Test feature that highlights the solid bodies on one side of a plane.
annotation { "Feature Type Name" : "testFeature" }
export const testFeature = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Plane parameters.
        annotation { "Name" : "Plane", "Filter" : QueryFilterCompound.ALLOWS_PLANE, "MaxNumberOfPicks" : 1 }
        definition.plane is Query;

        annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirection is boolean;
    }
    {
        // Finds every solid body that is not a mesh.
        var everything = qAllNonMeshSolidBodies();

        // Evaluates the selected plane.
        const evalPlane = evPlane(context, {
                    "face" : definition.plane
                });

        // Keeps the bodies on the chosen side and highlights them.
        const entities = qThisSidePascoe(context, everything, evalPlane, definition.oppositeDirection);

        debug(context, entities, DebugColor.CYAN);
    });

/**
 * Returns the entities of a query whose approximate centroid lies on one side of a plane.
 * Centroids that lie on the plane are included.
 *
 * @param query {query} : Entities to filter.
 * @param plane {Plane} : Plane that separates the two sides.
 * @param oppositeDirection {boolean} : If true, keeps the side opposite the plane normal instead of the normal side.
 *
 * @return {query} : Union of the entities on the chosen side.
 */
export function qThisSidePascoe(context is Context, query is Query, plane is Plane, oppositeDirection is boolean)
{
    // Creates an empty query to be updated.
    var entities = qNothing();

    // Loops through the entities and tests each centroid.
    for (var i = 0; i < size(query); i += 1)
    {
        const everything = evaluateQuery(context, query);

        const centroid = evApproximateCentroid(context, {
                    "entities" : everything[i]
                });

        // Expresses the centroid in plane coordinates, so z is the signed distance from the plane.
        const localVector = worldToPlane3D(plane, centroid);

        const sign = oppositeDirection ? -1 : 1;

        // Keeps the entity if it is on the chosen side.
        if (localVector[2] * sign >= 0)
        {
            entities = qUnion([entities, everything[i]]);
        }
    }

    return entities;
}


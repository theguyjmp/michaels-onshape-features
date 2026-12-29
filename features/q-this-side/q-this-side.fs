
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1930;
import(path : "onshape/std/common.fs", version : "1930.0");

annotation { "Feature Type Name" : "testFeature" }
export const testFeature = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Plane", "Filter" : QueryFilterCompound.ALLOWS_PLANE, "MaxNumberOfPicks" : 1 }
        definition.plane is Query;

        annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirection is boolean;
    }
    {
        var everything = qAllNonMeshSolidBodies();

        const evalPlane = evPlane(context, {
                    "face" : definition.plane
                });

        const entities = qThisSidePascoe(context, everything, evalPlane, definition.oppositeDirection);

        debug(context, entities, DebugColor.CYAN);
    });

export function qThisSidePascoe(context is Context, query is Query, plane is Plane, oppositeDirection is boolean)
{
    var entities = qNothing();

    for (var i = 0; i < size(query); i += 1)
    {
        const everything = evaluateQuery(context, query);

        const centroid = evApproximateCentroid(context, {
                    "entities" : everything[i]
                });

        const localVector = worldToPlane3D(plane, centroid);

        const sign = oppositeDirection ? -1 : 1;

        if (localVector[2] * sign >= 0)
        {
            entities = qUnion([entities, everything[i]]);
        }
    }

    return entities;
}


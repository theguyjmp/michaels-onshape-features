FeatureScript 2599;
import(path : "onshape/std/common.fs", version : "2878.0");

export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
icon::import(path : "9c122df895378e84dd3fb78b", version : "a09e39e78347a103b25827ef");


annotation {
        "Feature Type Name" : "Constrained surface+",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a constrained surface from a query variable. <br> <br>",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "editLogic" }
export const constrainedSurfacePlus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Points", "Filter" : EntityType.VERTEX }
        definition.entities is Query;

        annotation { "Name" : "Set tolerance" }
        definition.useTolerance is boolean;
        if (definition.useTolerance)
        {
            annotation { "Name" : "Tolerance" }
            isLength(definition.tolerance, { (millimeter) : [0, 0.1, 1e5] } as LengthBoundSpec);
        }

        cadsharpUrlPredicate(definition);
    }
    {
        const entities = evaluateQuery(context, qUniqueVertices(definition.entities));
        var constrainedSurfaceDefinition = { "points" : [], "tolerance" : definition.useTolerance ? definition.tolerance : undefined };

        constrainedSurfaceDefinition.points = entities->mapArray(function(v)
            {
                const p = evVertexPoint(context, { "vertex" : v });

                return { "point" : p };
            });

        if (size(constrainedSurfaceDefinition.points) < 3)
        {
            throw regenError(ErrorStringEnum.CONSTRAINED_SURFACE_TOO_FEW_POINTS, ["vertices"]);
        }
        opConstrainedSurface(context, id + "constrainedSurface1", constrainedSurfaceDefinition);
    });

export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);



    return definition;
}


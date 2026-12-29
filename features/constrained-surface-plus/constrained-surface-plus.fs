FeatureScript 2599;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2878.0");

// Imports functions for this feature studio.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
// Imports an icon.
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
        // Surface parameters.
        annotation { "Name" : "Points", "Filter" : EntityType.VERTEX }
        definition.entities is Query;

        annotation { "Name" : "Set tolerance" }
        definition.useTolerance is boolean;
        if (definition.useTolerance)
        {
            annotation { "Name" : "Tolerance" }
            isLength(definition.tolerance, { (millimeter) : [0, 0.1, 1e5] } as LengthBoundSpec);
        }

        // CADSharp link.
        cadsharpUrlPredicate(definition);
    }
    {
        // Converts each unique vertex into a surface point.
        const entities = evaluateQuery(context, qUniqueVertices(definition.entities));
        var constrainedSurfaceDefinition = { "points" : [], "tolerance" : definition.useTolerance ? definition.tolerance : undefined };

        constrainedSurfaceDefinition.points = entities->mapArray(function(v)
            {
                const p = evVertexPoint(context, { "vertex" : v });

                return { "point" : p };
            });

        // Requires at least three points.
        if (size(constrainedSurfaceDefinition.points) < 3)
        {
            throw regenError(ErrorStringEnum.CONSTRAINED_SURFACE_TOO_FEW_POINTS, ["vertices"]);
        }
        // Creates the surface.
        opConstrainedSurface(context, id + "constrainedSurface1", constrainedSurfaceDefinition);
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calls the CADSharp link editing logic and returns the definition.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : Returns the updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);



    return definition;
}



//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1549;
import(path : "onshape/std/geometry.fs", version : "1549.0");

// Imports functions for this feature studio.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Reference: measure value by Konstantin Shiriazdanov, Thanks Konstantin!
// https://cad.onshape.com/documents/77baa8153589a7fc5f289829/v/33ba34fba75bf5f4ba08ed63/e/181cb871f3008e6b885df46a

// Reference: measure multiple by Jason G, Thanks Jason!
// https://cad.onshape.com/documents/ae5a7898d688af24f3831820/v/944bb5d5b4dcf1591689be91/e/d41b87348a35784df8a45f08

// Custom library function by Alex Kempen.
import(path : "4c21d0c3c89c0a81aadfdac6/636ff98c3710f0d81fcecbf8/3732a1478a38cc5723a9801f", version : "17c016200f841487aca7f892");

// Imports the feature's icon.
icon::import(path : "6bd3f12c5960af60fdf0d0eb", version : "18208f20c7ececed5fa3bd94");

// Measure the distance between two sets of entities and set the result to a variable.
annotation { "Feature Type Name" : "Measure",
        "UIHint" : "NO_PREVIEW_PROVIDED",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Imprints a sketch via extrude. <br>",
        "Editing Logic Function" : "measureLogic" }
export const measure = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Settings parameters.
        annotation { "Group Name" : "Settings", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Prefix", "Default" : "" }
            definition.prefixName is string;

            annotation { "Name" : "Offset" }
            isLength(definition.initialLengthOffset, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Round" }
            definition.round is boolean;

            if (definition.round)
                annotation { "Name" : "Rounding multiple" }
                definition.roundingPrecision->isReal({ (unitless) : [10e-6, 0.001, 10e6] } as RealBoundSpec);

            annotation { "Name" : "Invisible length", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isLength(definition.lengthUnit, {
                            (inch) : [-10000, 1.0, 10000],
                            (meter) : 1,
                            (centimeter) : 1,
                            (millimeter) : 1,
                            (foot) : 1,
                            (yard) : 1 } as LengthBoundSpec);
        }

        // Measurement parameters.
        annotation {
                    "Name" : "Measurements",
                    "Item name" : "Measurement",
                    "Item label template" :
                        "#name", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
        definition.groups is array;
        for (var group in definition.groups)
        {
            annotation { "Name" : "Item group name", "Default" : "Loading...", "UIHint" : UIHint.ALWAYS_HIDDEN } // Hidden name to combign itemName and prefix.
            group.name is string;

            annotation { "Name" : "Name", "Default" : "Measurement" }
            group.itemName is string;

            annotation { "Name" : "Entity to measure", "Filter" : EntityType.FACE || EntityType.EDGE || EntityType.VERTEX, "MaxNumberOfPicks" : 2 }
            group.lengthEntities is Query;

        }
        
        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {

        var groups = {};
        var g = -1;

        for (var group in definition.groups)
        {
            g = g + 1;

            // Placed in a function in order to return distances to array names.
            measureEntity(id, context,
                g,
                definition.groups[g].lengthEntities,
                definition.initialLengthOffset,
                definition.prefixName,
                definition.round,
                definition.lengthUnit,
                definition.roundingPrecision,
                definition.groups[g].itemName);
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Measures one edge, or the distance between two entities, and stores it in a variable.
 * The distance is 0 if the measurement fails.
 *
 * @param g {number} : Index of the measurement.
 * @param lengthEntities {query} : One edge or two entities to measure.
 * @param initialLengthOffset {length} : Offset added to the distance.
 * @param prefixName {string} : Prefix of the variable name, may be empty.
 * @param rounding {boolean} : Rounds the distance if true.
 * @param lengthUnit {length} : One unit of the workspace length units.
 * @param roundingPrecision {number} : Multiple to round to.
 * @param itemName {string} : Name of the measurement.
 *
 * @return {map} : Returns a map whose distanceName holds the distance and unit as text.
 */
function measureEntity(id is Id, context is Context,
g,
lengthEntities,
initialLengthOffset,
prefixName,
rounding,
lengthUnit,
roundingPrecision,
itemName)
{

    var toDelete = [];
    var measure;
    var distance;
    var entities =
    lengthEntities;


    try silent
    {
        var colorEntity;
        const entitiesThisLoop = entities;


        // Single edge.
        if (size(evaluateQuery(context, entities)) == 1)
        {
            measure = evLength(context, {
                        "entities" : entities
                    });
            distance = measure;
            colorEntity = entities;
        }
        else
        {
            var entity0 = evaluateQuery(context, entitiesThisLoop)[0];

            const entity0EdgeLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.EDGE))) == 1;
            const entity0PointLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.VERTEX))) == 1;
            const entity0FaceLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.FACE))) == 1;
            var entity0Origin;

            var entity1 = evaluateQuery(context, entitiesThisLoop)[1];
            const entity1EdgeLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.EDGE))) == 1;
            const entity1PointLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.VERTEX))) == 1;
            const entity1FaceLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.FACE))) == 1;
            var entity1Origin;

            // Parallel to face distance.
            if (entity0FaceLogic == true)
            {
                const plane0 = evFaceTangentPlane(context, {
                            "face" : entity0,
                            "parameter" : vector(0.5, 0.5)
                        });
                entity0 = plane0;
            }
            if (entity1FaceLogic == true)
            {
                const plane1 = evFaceTangentPlane(context, {
                            "face" : entity1,
                            "parameter" : vector(0.5, 0.5)
                        });
                entity1 = plane1;
            }

            // Measures between the two entities and draws a line between the closest points.
            measure = evDistance(context, {
                        "side0" : entity0,
                        "side1" : entity1
                    });

            opFitSpline(context, id + g + "fitSpline", {
                        "points" : [measure.sides[0].point, measure.sides[1].point]
                    });
            const spline = qCreatedBy(id + g + "fitSpline", EntityType.BODY);

            distance = measure.distance;
            colorEntity = spline;

            toDelete = append(toDelete, spline);
        }

        debug(context, colorEntity, DebugColor.GREEN); // Show a visual of results.

        // offsets
        distance = distance + initialLengthOffset;

    }
    catch (error)
    {
        distance = 0 * inch;
    }

    // Get document units.
    var resultUnit = switch (lengthUnit) {
            (inch) : inch,
            (meter) : meter,
            (centimeter) : centimeter,
            (millimeter) : millimeter,
            (foot) : foot,
            (yard) : yard,
        };

    var unitlessResult = distance / resultUnit;

    // Rounds in the workspace units.
    if (rounding)
    {
        distance = round(unitlessResult, roundingPrecision) * resultUnit;
    }

    // Distance array name work around.
    var arrayNameUnit;

    if (resultUnit == 0.025400000000000002 * meter)
    {
        arrayNameUnit = "in";
    }
    if (resultUnit == 1 * meter)
    {
        arrayNameUnit = "m";
    }
    if (resultUnit == 0.01 * meter)
    {
        arrayNameUnit = "cm";
    }
    if (resultUnit == 0.001 * meter)
    {
        arrayNameUnit = "mm";
    }
    if (resultUnit == 0.3048 * meter)
    {
        arrayNameUnit = "ft";
    }
    if (resultUnit == 0.9144000000000001 * meter)
    {
        arrayNameUnit = "yd";
    }

    var arrayDistanceName = roundToPrecision(unitlessResult, 2);

    // Export variables

    // Stores the distance, with the prefix in the name if there is one.
    if (prefixName != "")
    {
        setVariable(context, prefixName ~ "_" ~ itemName, distance);
        println("false");
    }
    else
    {
        println("true");
        setVariable(context, itemName, distance);
    }


    // Deletes the temporary lines.
    for (var i = 0; i < size(toDelete); i += 1)
    {
        opDeleteBodies(context, id + g + "deleteBodies1" + i, {
                    "entities" : toDelete[i]
                });
    }

    // Distance array name work around.
    var measureEntityMap = {};
    measureEntityMap.distanceName = toString(arrayDistanceName) ~ " " ~ arrayNameUnit;
    return measureEntityMap;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Editing logic function for the measure feature.
 * Writes each measured distance into the name of its array item.
 *
 * @param oldDefinition {map} : Previous feature definition.
 * @param definition {map} : Feature definition.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : Returns the updated definition.
 */
export function measureLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    
    if (arrayParameterChanges(oldDefinition.groups, definition.groups))
    {
        for (var g = 0; g < size(definition.groups); g += 1)
        {
            // if partQuery changes, and partQuery is a solid body which does not evaluate to nothing (i.e. a solid part is selected):
            // this condition is used because we don't need to update the material unless the user changes which parts they've selected.
            if (oldDefinition.groups[g].lengthInputMethod != definition.groups[g].lengthInputMethod)
            {
                definition.groups[g].lengthInputReturned = definition.groups[g].lengthInputMethod;
            }
        }
    }

    // Measures every item and updates its name.
    var groups = {};
    var g = -1;

    for (var group in definition.groups)
    {
        g = g + 1;

        var measureEntityMap = measureEntity(id, context,
        g,
        definition.groups[g].lengthEntities,
        definition.initialLengthOffset,
        definition.prefixName,
        definition.round,
        definition.lengthUnit,
        definition.roundingPrecision,
        definition.groups[g].itemName);




        if (definition.prefixName != "" || definition.prefixName != " " || definition.prefixName != "  ")
        {
            definition.groups[g].name = definition.prefixName ~ " " ~ definition.groups[g].itemName ~ " " ~ toString(measureEntityMap.distanceName);
        }
        if (definition.prefixName == "" || definition.prefixName == " " || definition.prefixName == "  ")
        {
            definition.groups[g].name = definition.groups[g].itemName ~ " " ~ toString(measureEntityMap.distanceName);
        }
    }

    return definition;
}


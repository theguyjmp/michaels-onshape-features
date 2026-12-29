FeatureScript 2878;
import(path : "onshape/std/common.fs", version : "2878.0");

// Imports the CADSharp logo and link functions.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
// Imports an icon.
icon::import(path : "a76a995de447903cdc557313", version : "81abcba6a2088f9f1b7eed24");
// Imports the query variable functions.
QV::import(path : "12312312345abcabcabcdeff/30b599ee13557baf7abe062a/2f3802712bd8620b3f97f4d3", version : "74e4142ccc37b35a390b8e2c");

annotation {
        "Feature Type Name" : "Proximity pattern",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Iterates through selected entities based on proximity to target. <br> <br>",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "editLogic" }
export const proximityPattern = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Proximity parameters.
        annotation { "Name" : "Proximity origin", "Filter" : BodyType.MATE_CONNECTOR }
        definition.proximityOrigin is Query;

        // Variable name parameters.
        annotation { "Name" : "Iterating counter name" }
        definition.iteratingCounterName is string;

        annotation { "Name" : "Initial query name" }
        definition.initialQueryName is string;

        // Pattern parameters.
        annotation { "Name" : "Entities", "Filter" : EntityType.VERTEX || EntityType.EDGE || EntityType.FACE || EntityType.BODY }
        definition.entities is Query;

        annotation { "Name" : "Features to apply" }
        definition.featuresToApply is FeatureList;

        // Counter parameters.
        annotation { "Name" : "Reset count" }
        definition.resetCount is boolean;

        annotation { "Group Name" : "Reset count", "Driving Parameter" : "resetCount", "Collapsed By Default" : false }
        {
            if (definition.resetCount)
            {
                annotation { "Name" : "Starting count" } // , "UIHint" : UIHint.DISPLAY_SHORT }
                isInteger(definition.startingCount, { (unitless) : [0, 0, 10000] } as IntegerBoundSpec);
            }
        }

        // Link to CADSharp.
        cadsharpUrlPredicate(definition);
    }
    {
        // Starts from the given count, or continues from the current value of the counter variable.
        const initialCounterValue = definition.resetCount ? definition.startingCount - 1 : getVariable(context, definition.iteratingCounterName);
        const entities = evaluateQuery(context, definition.entities);
        // Finds the proximity origin and sorts the entities by their distance to it.
        const seedQuery = QV::getQueryVariable(context, definition.initialQueryName);
        const proximityOrigin = evMateConnector(context, { "mateConnector" : definition.proximityOrigin });
        const sortedEntities = sortByDistance(context, definition.entities, proximityOrigin.origin);

        // Loops through the sorted entities, setting the query and counter variables before applying the features.
        for (var i = 0; i < size(sortedEntities); i += 1)
        {
            const targetQuery = sortedEntities[i];
            QV::setQueryVariable(context, definition.initialQueryName, targetQuery);
            setVariable(context, definition.iteratingCounterName, initialCounterValue + i + 1);

            // Re-applies the selected features in place. A failing instance is skipped.
            try
            {
                applyPattern(context, id + i + "pattern", {
                            "patternType" : PatternType.FEATURE,
                            "instanceFunction" : definition.featuresToApply,
                            "fullFeaturePattern" : true,
                            "transforms" : [identityTransform()],
                            "instanceNames" : ["instanceName"],
                            "sketchPatternInfo" : "Some sketch pattern info" // Hidden parameter of new feature pattern.
                        }, identityTransform());
            }
        }
    });

/**
 * Returns the entities of a query ordered from closest to furthest from a point.
 *
 * @param entities {query} : The entities to sort.
 * @param targetVector {Vector} : Point to measure the distance from.
 *
 * @return {array} : Returns an array of entity queries.
 */
function sortByDistance(context is Context, entities is Query, targetVector is Vector)
{
    var evEntities = evaluateQuery(context, entities);

    const qty = size(evEntities);
    var sortedArray = [];

    // Takes the closest remaining entity, then removes it from the query.
    for (var i = 0; i < qty; i += 1)
    {
        const closestEntity = qClosestTo(entities, targetVector)->qNthElement(0);
        sortedArray = append(sortedArray, closestEntity);
        entities = qSubtraction(entities, closestEntity);
    }

    return sortedArray;
}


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


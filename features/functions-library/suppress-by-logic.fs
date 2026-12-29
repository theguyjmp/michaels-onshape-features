FeatureScript 1605;
import(path : "onshape/std/geometry.fs", version : "1605.0");

// Place the following predicate in the precondition of your feature:
// like this:
// suppressedByLogicPredicatePascoe(definition);


/**
 * Adds the suppress by logic parameters to a precondition.
 *
 * @param definition {map} : Feature definition.
 */
export predicate suppressedByLogicPredicatePascoe(definition)
{
    annotation { "Group Name" : "Suppress by logic", "Collapsed By Default" : true }
    {
        annotation { "Name" : "Suppress by logic (1 or 0)" }
        isReal(definition.suppressed, { (unitless) : [0, 1, 1] } as RealBoundSpec);

        annotation { "Name" : "Reverse logic", "Default" : false, "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.DISPLAY_SHORT] }
        definition.reverseLogic is boolean;

        annotation { "Name" : "Status", "Default" : "Status: Unsuppressed", "UIHint" : [UIHint.READ_ONLY, UIHint.DISPLAY_SHORT] }
        definition.status is string;
    }
}


/**
 * Returns whether the feature is suppressed, based on the logic value and the reverse option.
 * A logic value of 1 leaves the feature unsuppressed unless reversed.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns a map with a boolean named bool, true when suppressed, and a status text.
 */
export function suppressByLogicFunctionPascoe(id is Id, context is Context, definition)

{
    var suppressed = {};
    suppressed.bool = definition.suppressed == 1 ? false : true;

    if (definition.reverseLogic)
    {
        suppressed.bool = suppressed.bool ? false : true;
    }

    suppressed.status = suppressed.bool ? "Status: Suppressed" : "Status: Unsuppressed";

    return suppressed;
}

// Place this in the edit logic of your feature:

// definition.status = suppressByLogicFunctionPascoe(id, context, definition).status;

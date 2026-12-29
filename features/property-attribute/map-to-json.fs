FeatureScript 2641;
import(path : "onshape/std/common.fs", version : "2641.0");

import(path : "d1fca40def5aed812c059adf", version : "971ee170bbb930f0c095d1a3");


annotation { "Feature Type Name" : "Map to json string", "Feature Type Description" : "A map to json string converter." }
export const mapToJsonString = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Variable name" }
        definition.variableName is string;

        annotation { "Name" : "Map" }
        isAnything(definition.mapValue);
    }
    {
        const myJsonString = toJson(definition.mapValue);
        setVariable(context, definition.variableName, myJsonString);
    });

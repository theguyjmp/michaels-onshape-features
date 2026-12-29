FeatureScript 2641;
import(path : "onshape/std/common.fs", version : "2641.0");

// Imports the query finder functions.
export import(path : "0abb9be049d15f1839c40841", version : "83ff8b30eefa22b6d8f5932b");

// Suffixes of the query finder parameters.
export const suffix = "TEST";
export const suffix2 = "TEST2";

annotation { "Feature Type Name" : "qFinderTester", "Feature Type Description" : "", "Editing Logic Function" : "editLogic" }
export const myFeature = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Query finder parameters.
        QFinderStartPredicate(definition);

        annotation { "Name" : "a", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
        definition.a is Query;

        QFinderPredicate(definition, suffix, " Test");

        // Query finder parameters for each widget.
        annotation { "Name" : "Widgets", "Item name" : "Widget", "Item label template" : "#myParameter" }
        definition.myWidgets is array;
        for (var widget in definition.myWidgets)
        {
            annotation { "Name" : "q", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            widget.q is Query;

            QFinderArrayPredicate(definition, widget, suffix2, "Test");
        }
    }
    {
        // Applies the query finder results and highlights them.
        definition = QFinderSetQueryParameter(context, definition, suffix, "a", true, false);
        definition = QFinderSetArrayParameterQueries(context, definition, "myWidgets", suffix2, "q", true, false);

        debug(context, definition.a, DebugColor.RED);

        if (size(definition.myWidgets) > 0)
            debug(context, definition.myWidgets[0].q, DebugColor.RED);
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the query finder defaults and visibility for the single and array parameters.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has specified.
 *
 * @return {map} : Returns the updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showFilterEntities" : true,
                "showIncludeConstructionEntities" : true,
                "showIncludeSketchEntities" : true,
                "showWires" : true,
                "showVertices" : true,
                "showEdges" : true,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.EVERYTHING,
                "filterEntities" : false,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffix);

    definition = QFinderSetDefaultsAndVisibilityArray(context, definition, "myWidgets", oldDefinition, {
                "showExclude" : true,
                "showFilterEntities" : true,
                "showIncludeConstructionEntities" : true,
                "showIncludeSketchEntities" : true,
                "showWires" : true,
                "showVertices" : true,
                "showEdges" : true,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : true
            }, {
                "queryFinder" : true,
                "searchType" : SearchType.EVERYTHING,
                "filterEntities" : false,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffix2);


    return definition;
}


//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2155;
import(path : "onshape/std/common.fs", version : "2155.0");

icon::import(path : "50e5e72eea0523039c4fa443", version : "e9b09c8c168126e449817847");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
export import(path : "c7c08274a0d273b9a5f5b47d/428044aea156e30f43a38edf/0abb9be049d15f1839c40841", version : "222ae82e6f1a0410eb2aa619");

export enum Behaviour
{
    annotation { "Name" : "Exclusive" }
    EXCLUSIVE,
    annotation { "Name" : "Inclusive" }
    INCLUSIVE,
}

export const suffixZone = "Zone";
export const suffix = "ToDelete";

annotation {
        "Feature Type Name" : "Zone delete",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Deletes parts based on a defined zone.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "myEditLogic"
    }
export const zoneDelete = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Zone behaviour", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.zoneBehaviour is Behaviour;

        annotation { "Name" : "Use zone", "Default" : true }
        definition.useZone is boolean;

        annotation { "Group Name" : "Zone", "Driving Parameter" : "useZone", "Collapsed By Default" : false }
        {
            if (definition.useZone)
            {
                annotation { "Name" : "Zone", "Filter" : EntityType.BODY }
                definition.zone is Query;

                QFinderPredicate(definition, suffixZone, "Zone");
            }
        }

        annotation { "Name" : "To delete", "Filter" : EntityType.BODY }
        definition.toDelete is Query;

        QFinderPredicate(definition, suffix, "To delete");

        annotation { "Name" : "Do not delete", "Filter" : EntityType.BODY }
        definition.doNotDelete is Query;

        annotation { "Name" : "Invert selection" }
        definition.invert is boolean;

        annotation { "Name" : "Delete zone tools", "Default" : true, "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.deleteZoneTools is boolean;

        annotation { "Name" : "Pause regeneration" }
        definition.pauseRegeneration is boolean;

        cadsharpUrlPredicate(definition);
    }
    {
        definition.zone = qUnion([definition.zone, QFinderFunction(context, definition, suffixZone)]);
        var debugEntites = qOwnedByBody(definition.zone, EntityType.EDGE);
        var everything = QFinderFunction(context, definition, suffix)->qEntityFilter(EntityType.BODY);
        everything = qUnion([everything, definition.toDelete]);

        var toDelete = qNothing();
        var dColor;
        var qExclusive = qNothing();
        var qInclusive = qNothing();

        if (!definition.useZone)
        {
            everything = qEverything(EntityType.BODY);
            everything = qSubtraction(everything, qSketchFilter(everything, SketchObject.YES));
            everything = qSubtraction(everything, qConstructionFilter(everything, ConstructionObject.YES));

            toDelete = everything;
            qExclusive = everything;
            qInclusive = everything;
            debugEntites = everything;
        }
        else
        {
            const collisions = evCollision(context, {
                        "tools" : definition.zone,
                        "targets" : everything
                    });

            for (var i = 0; i < size(collisions); i += 1)
            {
                if (collisions[i]["type"] == ClashType.INTERFERE || collisions[i]["type"] == ClashType.TARGET_IN_TOOL || collisions[i]["type"] == ClashType.TOOL_IN_TARGET)
                {
                    qExclusive = qUnion([qExclusive, collisions[i].target->qOwnerBody()]);
                }

                if (collisions[i]["type"] == ClashType.TARGET_IN_TOOL)
                {
                    qInclusive = qUnion([qInclusive, collisions[i].target->qOwnerBody()]);
                }
            }
        }

        if (definition.zoneBehaviour == Behaviour.EXCLUSIVE)
        {
            dColor = DebugColor.ORANGE;
            toDelete = qUnion([toDelete, qExclusive]);
        }
        else if (definition.zoneBehaviour == Behaviour.INCLUSIVE)
        {
            dColor = DebugColor.CYAN;
            toDelete = qUnion([toDelete, qInclusive]);
        }

        if (definition.invert)
        {
            toDelete = qSubtraction(qAllNonMeshSolidBodies(), toDelete);
        }

        if (!isQueryEmpty(context, definition.doNotDelete))
        {
            const compositeParts = qBodyType(definition.doNotDelete, BodyType.COMPOSITE);
            definition.doNotDelete = qUnion([definition.doNotDelete, qContainedInCompositeParts(compositeParts)]);
        }

        toDelete = qSubtraction(toDelete, definition.zone);
        toDelete = qSubtraction(toDelete, definition.doNotDelete);

        try silent
        {
            addDebugEntities(context, qUnion([toDelete, qOwnedByBody(toDelete, EntityType.EDGE)]), DebugColor.RED);
        }

        try silent
        {
            // Debug color.
            for (var i = 0; i < 4; i += 1)
            {
                addDebugEntities(context, debugEntites, dColor);
            }
        }

        // Delete tools.
        if (definition.deleteZoneTools)
        {
            toDelete = qUnion([toDelete, definition.zone]);
        }


        if (!isQueryEmpty(context, toDelete) && !definition.pauseRegeneration)
        {
            opDeleteBodies(context, id + "deleteBodiesZone", {
                        "entities" : toDelete
                    });
        }
    });

export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showFilterEntities" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : false,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : false,
                "showMateConnectors" : false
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
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixZone);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : false,
                "showFilterEntities" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : true
            }, {
                "queryFinder" : true,
                "searchType" : SearchType.EVERYTHING,
                "filterEntities" : true,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : true,
                "vertices" : false,
                "edges" : false,
                "surfaces" : true,
                "faces" : false,
                "solids" : true,
                "composites" : true,
                "mateConnectors" : true
            }, suffix);

    return definition;
}

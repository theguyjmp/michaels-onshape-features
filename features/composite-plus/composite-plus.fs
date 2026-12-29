
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2599;
import(path : "onshape/std/common.fs", version : "2599.0");

import(path : "12312312345abcabcabcdeff/6d687e87817d06354132c94a/434d48af701685a970ed4547", version : "9eddbf8ee0e1f76989c6409a");
export import(path : "c7c08274a0d273b9a5f5b47d/251c70da58e70a0ce6282d15/0abb9be049d15f1839c40841", version : "5edb21665078267cde055f8f");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

icon::import(path : "5b503aec08777d72b3991b9d", version : "ad5bdded1a00fbf6aaf58f45");

export enum Scope
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Remove" }
    REMOVE
}

export const suffix = "CADSharp";

annotation {
        "Feature Type Name" : "Composite+",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates or modifies a composite part.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "myEditLogic" }
export const compositePlus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Modify type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.scope is Scope;

        if (definition.scope != Scope.NEW)
        {
            annotation { "Name" : "Composite", "Filter" : BodyType.COMPOSITE, "MaxNumberOfPicks" : 1 }
            definition.composite is Query;
        }
        else
        {
            annotation { "Name" : "Closed" }
            definition.closed is boolean;
        }

        annotation { "Name" : "Entities", "Filter" : EntityType.BODY && (BodyType.SOLID || BodyType.SHEET || BodyType.WIRE || BodyType.COMPOSITE) }
        definition.entities is Query;

        QFinderPredicate(definition, suffix);

        cadsharpUrlPredicate(definition);
    }
    {
        var opModifyDef = {};
        opModifyDef.composite = definition.composite;

        var toComposite = QFinderFunction(context, definition, suffix);
        toComposite = qUnion([toComposite, definition.entities]);

        if (!isQueryEmpty(context, toComposite))
        {
            addDebugEntities(context, toComposite, DebugColor.CYAN);

            try silent
            {
                addDebugEntities(context, qContainedInCompositeParts(toComposite), DebugColor.CYAN);
            }
        }

        if (definition.scope == Scope.NEW)
        {
            opCreateCompositePart(context, id + "compositePart1", {
                        "bodies" : toComposite,
                        "closed" : definition.closed
                    });

            const composite = qCreatedBy(id + "compositePart1", EntityType.BODY);

            if (definition.closed)
            {
                setProperty(context, {
                            "entities" : composite,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(1, .15, .1)
                        });
            }
        }
        else
        {

            if (definition.scope == Scope.ADD)
            {
                opModifyDef.toAdd = toComposite;
            }
            else if (definition.scope == Scope.REMOVE)
            {
                opModifyDef.toRemove = toComposite;
            }

            opModifyCompositePart(context, id + "modifyCompositePart1", opModifyDef);
        }
    });

export function qAllSurfaces()
{
    const allBodies = qEverything(EntityType.BODY);
    var surfaces = qBodyType(allBodies, BodyType.SHEET);
    surfaces = qSubtraction(surfaces, qConstructionFilter(surfaces, ConstructionObject.YES));
    surfaces = qSubtraction(surfaces, qSketchFilter(surfaces, SketchObject.YES));

    return surfaces;
}

export function qAllWires()
{
    const allBodies = qEverything(EntityType.BODY);
    var surfaces = qBodyType(allBodies, BodyType.WIRE);
    surfaces = qSubtraction(surfaces, qConstructionFilter(surfaces, ConstructionObject.YES));
    surfaces = qSubtraction(surfaces, qSketchFilter(surfaces, SketchObject.YES));

    return surfaces;
}

export function qAllComposites()
{
    const allBodies = qEverything(EntityType.BODY);
    var surfaces = qBodyType(allBodies, BodyType.COMPOSITE);

    return surfaces;
}

export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.EVERYTHING,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : true,
                "edges" : false,
                "surfaces" : true,
                "faces" : false,
                "solids" : true,
                "composites" : true,
                "mateConnectors" : false
            }, suffix);

    return definition;
}


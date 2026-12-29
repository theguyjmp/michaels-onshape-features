
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2091;
import(path : "onshape/std/common.fs", version : "2091.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

icon::import(path : "efd2435658feb2dac05308f9", version : "0ba4236008f57fcc56c68b06");

export enum ModifyType
{
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Remove" }
    REMOVE
}

annotation {
        "Feature Type Name" : "Modify composite",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Modifies the entries of a composite part.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const modifyComposite = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Modify type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.modifyType is ModifyType;

        annotation { "Name" : "Composite", "Filter" : BodyType.COMPOSITE, "MaxNumberOfPicks" : 1 }
        definition.composite is Query;

        annotation { "Name" : "Entities to add", "Filter" : EntityType.BODY }
        definition.entities is Query;

        cadsharpUrlPredicate(definition);
    }
    {
        var opModifyDef = {};

        opModifyDef.composite = definition.composite;

        if (definition.modifyType == ModifyType.ADD)
        {
            opModifyDef.toAdd = definition.entities;
        }
        else if (definition.modifyType == ModifyType.REMOVE)
        {
            opModifyDef.toRemove = definition.entities;
        }

        opModifyCompositePart(context, id + "modifyCompositePart1", opModifyDef);
    });

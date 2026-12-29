
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1420;
import(path : "onshape/std/geometry.fs", version : "1420.0");
// Imports an icon.
icon::import(path : "0f7d915f0f44e8d20f1d5c8a", version : "13c3d9a6798c22ebfbb4437e");

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

annotation {
        "Feature Type Name" : "Boolean Groups",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Boolean more than one group at a time. <br>",
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const booleanGroups = defineFeature(function(context is Context, id is Id, definition is map)

    precondition
    {
        // Sources for precondition arrays:
        // Wood Grain by Tim Rice https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/e15f879c66222ea59c108b8a/e/4626b80fb148952bd0b75c92
        // Mahir https://forum.onshape.com/discussion/comment/68636#Comment_68636

        annotation { "Name" : "Groups", "Item name" : "Group", "Item label template" : "Group" }
        definition.groups is array;
        for (var group in definition.groups)
        {
            annotation { "Name" : "Parts", "Filter" : EntityType.BODY, "UIHint" : UIHint.ALLOW_QUERY_ORDER }
            group.parts is Query;
        }

        cadsharpUrlPredicate(definition);
    }
    {
        // Unions the parts of each group. A group that fails is skipped.
        for (var i = 0; i < size(definition.groups); i += 1)
        {
            try silent
            {
                opBoolean(context, id + i + "boolean1", {
                            "tools" : definition.groups[i].parts, // group[i],
                            "operationType" : BooleanOperationType.UNION
                        });
            }
            catch
            {
            }
        }
    });

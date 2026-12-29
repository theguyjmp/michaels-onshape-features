//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________

FeatureScript 2878;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2878.0");
// Imports an icon.
icon::import(path : "06e6adccfd78c3abb127644d", version : "22609d37bb9cd657d6df86c3");
// Imports functions for this feature studio.
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");


annotation { "Feature Type Name" : "Poly loft", "Feature Type Description" : "<b> Summary </b> <br> Creates a series of 0 tangency lofts. <br>", "Icon" : icon::BLOB_DATA, "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const polyloft = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Loft parameters.
        annotation { "Name" : "Edges", "Filter" : EntityType.EDGE, "UIHint" : UIHint.ALLOW_QUERY_ORDER }
        definition.entities is Query;

        annotation { "Name" : "Closed" }
        definition.closed is boolean;

        annotation { "Name" : "Segmented" }
        definition.segmented is boolean;

        // annotation { "Name" : "Bend radius" }
        // isLength(definition.bendRadius, { (inch) : [0, 0, 10000] } as LengthBoundSpec);

        // CADSharp link.
        cadsharpUrlPredicate(definition);
    }
    {
        var entities = evaluateQuery(context, definition.entities);
        var qty = size(entities);

        // Repeats the first edge to close the loop.
        if (definition.closed)
        {
            entities = append(entities, entities[0]);
            qty += 1;
        }

        var p = qNothing();

        // Creates a surface loft between each pair of neighboring edges.
        for (var i = 0; i < qty; i += 1)
        {
            if (i < qty - 1)
            {
                opLoft(context, id + i + "loft1", {
                            "profileSubqueries" : [entities[i], entities[i + 1]],
                            "bodyType" : ToolBodyType.SURFACE
                        });

                p = qUnion([p, qCreatedBy(id + i + "loft1", EntityType.BODY)]);
            }
        }

        // Joins the lofts unless separate segments are wanted.
        if (!definition.segmented)
        {
            opBoolean(context, id + "boolean1", {
                        "tools" : p,
                        "operationType" : BooleanOperationType.UNION
                    });
        }


        // setProperty(context, {
        //             "entities" : composite,
        //             "propertyType" : PropertyType.NAME,
        //             "value" : "Polyline"
        //         });
    });

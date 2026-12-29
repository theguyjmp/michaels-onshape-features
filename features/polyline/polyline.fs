//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________

FeatureScript 2878;
import(path : "onshape/std/common.fs", version : "2878.0");
// Imports an icon.
icon::import(path : "29233fe42b832a4ce6b6ffdd", version : "d2f53c4616fe617cb46a768f");
// Imports the CADSharp logo and link functions.
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");


annotation { "Feature Type Name" : "Polyline", "Feature Type Description" : "<b> Summary </b> <br> Creates a simple polyline quickly. <br>", "Icon" : icon::BLOB_DATA, "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const polyline = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Vertex list parameters.
        annotation { "Name" : "Vertices", "Item name" : "Vertex",
                    "Driven query" : "vertex", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
        definition.vertices is array;
        for (var widget in definition.vertices)
        {
            annotation { "Name" : "Vertices", "Filter" : EntityType.VERTEX || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            widget.vertex is Query;
        }

        // Options parameters.
        annotation { "Name" : "Closed" }
        definition.closed is boolean;

        annotation { "Name" : "Segmented" }
        definition.segmented is boolean;

        // annotation { "Name" : "Bend radius" }
        // isLength(definition.bendRadius, { (inch) : [0, 0, 10000] } as LengthBoundSpec);

        // Link to CADSharp.
        cadsharpUrlPredicate(definition);
    }
    {
        // Gets the point of each selected vertex or mate connector.
        const evVertices = definition.vertices;
        const qty = size(evVertices);
        var vectors = [];

        for (var i = 0; i < qty; i += 1)
        {
            const thisEntity = evVertices[i].vertex;
            var thisVector;
            if (!isQueryEmpty(context, qBodyType(thisEntity, BodyType.MATE_CONNECTOR)))
            {
                thisVector = evMateConnector(context, {
                                "mateConnector" : thisEntity
                            }).origin;
            }
            else
            {
                thisVector = evVertexPoint(context, {
                            "vertex" : thisEntity
                        });
            }

            vectors = append(vectors, thisVector);
        }

        // Repeats the first point at the end to close the shape.
        if (definition.closed)
        {
            vectors = append(vectors, vectors[0]);
        }

        var p = qNothing();

        // Creates one polyline for each segment, or a single polyline through all points.
        if (definition.segmented)
        {
            for (var i = 0; i < qty; i += 1)
            {
                if (i < qty - 1)
                {
                    opPolyline(context, id + i + "polyline", {
                                "points" : [vectors[i], vectors[i + 1]],
                            // "bendRadii" : makeArray(qty, definition.bendRadius)
                            });

                    p = qUnion([p, qCreatedBy(id + i + "polyline", EntityType.BODY)]);
                }
            }
        }
        else
        {
            opPolyline(context, id + "polyline1", {
                        "points" : vectors,
                    // "bendRadii" : makeArray(qty, definition.bendRadius)
                    });

            p = qUnion([p, qCreatedBy(id + "polyline1", EntityType.BODY)]);
        }

        // Groups the lines into one composite part.
        opCreateCompositePart(context, id + "compositePart1", {
                    "bodies" : p
                });

        const composite = qCreatedBy(id + "compositePart1", EntityType.BODY);

        // Highlights the lines three times.
        for (var i = 0; i < 3; i += 1)
        {
            addDebugEntities(context, p, DebugColor.CYAN);
        }

        // Names the composite part.
        setProperty(context, {
                    "entities" : composite,
                    "propertyType" : PropertyType.NAME,
                    "value" : "Polyline"
                });
    });

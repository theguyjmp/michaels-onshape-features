
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________

FeatureScript 2796;
// Imports the standard library, an icon and shared functions.
import(path : "onshape/std/common.fs", version : "2796.0");
icon::import(path : "ca97d4dc71afe943d7681118", version : "d43e099940f321c3ee2ce770");
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

annotation { "Feature Type Name" : "Single edge fillet", "Feature Type Description" : "<b> Summary </b> <br> Creates a variable fillet along each selected edge. Useful for bulk fillet operations that require variable fillets. <br>", "Icon" : icon::BLOB_DATA, "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const singleEdgeFillet = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Edge and radius parameters.
        annotation { "Name" : "Edges", "Filter" : EntityType.EDGE }
        definition.edges is Query;

        annotation { "Name" : "Start radius", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.startRadius, { (inch) : [-10000, 0.1, 10000] } as LengthBoundSpec);

        annotation { "Name" : "End radius", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.endRadius, { (inch) : [-10000, 0.1, 10000] } as LengthBoundSpec);

        // Direction parameters.
        annotation { "Name" : "Reverse direction" }
        definition.reverseDirection is boolean;

        annotation { "Name" : "Reference vertex", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
        definition.referenceVertex is Query;

        // Adds the CADSharp link to the dialog.
        cadsharpUrlPredicate(definition);
    }
    {
        // Stops when no edges are selected.
        const edges = evaluateQuery(context, definition.edges);
        const qty = size(edges);

        if (qty == 0)
            return;

        var vertexSettings = [];

        // Creates a radius setting for both end vertices of every edge.
        for (var i = 0; i < qty; i += 1)
        {
            const thisEdge = edges[i];
            const verts = evaluateQuery(context, qAdjacent(thisEdge, AdjacencyType.VERTEX, EntityType.VERTEX));
            var startParam = 0;
            var endParam = 1;

            // Starts each edge at its end closest to the reference vertex.
            if (!isQueryEmpty(context, definition.referenceVertex))
            {
                const edgeCurvatures = evEdgeCurvatures(context, {
                            "edge" : thisEdge,
                            "parameters" : [0, 1]
                        });

                var zeroDistance = 10000 * inch;
                var count = 0;
                for (var c in edgeCurvatures)
                {
                    const thisVector = c.frame.origin;
                    const thisDistance = evDistance(context, {
                                    "side0" : definition.referenceVertex,
                                    "side1" : thisVector
                                }).distance;

                    if (count == 0)
                    {
                        zeroDistance = thisDistance;
                    }
                    else if (zeroDistance > thisDistance)
                    {
                        startParam = 1;
                        endParam = 0;
                    }

                    count += 1;
                }
            }

            // Expecting exactly two end vertices.
            if (size(verts) != 2)
                continue;

            // Assigns the radius of each end.
            var startR = definition.startRadius;
            var endR = definition.endRadius;

            if (definition.reverseDirection)
            {
                // Swap which end gets which radius.
                const tmp = startR;
                startR = endR;
                endR = tmp;
            }

            // First vertex (start)
            var vs0 = {};
            vs0.vertex = verts[startParam];
            vs0.vertexRadius = startR;
            vertexSettings = append(vertexSettings, vs0);

            // Second vertex (end)
            var vs1 = {};
            vs1.vertex = verts[endParam];
            vs1.vertexRadius = endR;
            vertexSettings = append(vertexSettings, vs1);
        }

        // Fillets all edges with their variable radii.
        opFillet(context, id + "fillet1", {
                    "entities" : definition.edges,
                    // base radius (used if variable data missing – can just use start)
                    "radius" : definition.startRadius,
                    "isVariable" : true,
                    "vertexSettings" : vertexSettings,
                    // Optional but usually nice.
                    "smoothTransition" : true
                });
    });

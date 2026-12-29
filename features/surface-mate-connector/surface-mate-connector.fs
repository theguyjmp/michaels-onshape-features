
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1963;
import(path : "onshape/std/common.fs", version : "1963.0");
export import(path : "c7c08274a0d273b9a5f5b47d/8a40b26f418abfe28b0aafbc/0abb9be049d15f1839c40841", version : "0cced8da0f22793d4960153b");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

icon::import(path : "53be35fd8c722c9bcdcbb5b9", version : "2070fccae32736a25733a56a");

export const suffixLocations = "Locations";

annotation {
        "Feature Type Name" : "Surface mate connector",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Creates a surface that can be used like a mate connector. <br>",
        "Editing Logic Function" : "thisEditLogic" }
export const surfaceMateConnector = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Locations", "Filter" : BodyType.MATE_CONNECTOR }
        definition.locations is Query;

        QFinderPredicate(definition, suffixLocations, "Locations");

        annotation { "Name" : "Size", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.size, LENGTH_BOUNDS);

        annotation { "Name" : "Composite parts", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.composite is boolean;

        cadsharpUrlPredicate(definition);
    }
    {
        var toDelete = qNothing();
        var bodies = qNothing();

        definition.locations = qUnion([definition.locations, QFinderFunction(context, definition, suffixLocations)]);

        const remainingTransform = getRemainderPatternTransform(context, {
                    "references" : definition.locations
                });

        const evalMates = evaluateQuery(context, definition.locations);

        for (var i = 0; i < size(evalMates); i += 1)
        {
            const localCsys = evMateConnector(context, {
                        "mateConnector" : evalMates[i]
                    });

            const sketch1 = newSketchOnPlane(context, id + i + "sketch1", {
                        "sketchPlane" : plane(localCsys)
                    });

            skCircle(sketch1, "circle1", {
                        "center" : vector(0, 0) * inch,
                        "radius" : definition.size / 2
                    });

            skLineSegment(sketch1, "line1", {
                        "start" : vector(definition.size / 2, 0 * inch),
                        "end" : vector(0, 0) * inch,
                    });

            skLineSegment(sketch1, "line2", {
                        "start" : vector(0 * inch, definition.size / 2),
                        "end" : vector(0, 0) * inch,
                    });

            skSolve(sketch1);

            const face = qCreatedBy(id + i + "sketch1", EntityType.FACE);
            var sketchEntities = qCreatedBy(id + i + "sketch1", EntityType.EDGE);
            sketchEntities = qUnion([sketchEntities, qCreatedBy(id + i + "sketch1", EntityType.VERTEX)]);
            toDelete = qUnion([toDelete, sketchEntities]);

            opExtractSurface(context, id + i + "extractFaces", { "faces" : face });
            var body = qCreatedBy(id + i + "extractFaces", EntityType.BODY);
            bodies = qUnion([bodies, body]);

            opMateConnector(context, id + i + "mateConnector1", {
                        "coordSystem" : localCsys,
                        "owner" : body
                    });

            transformResultIfNecessary(context, id, remainingTransform);
        }

        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });

        if (definition.composite)
        {
            opCreateCompositePart(context, id + "compositePart1", {
                        "bodies" : bodies,
                        "closed" : true
                    });

            bodies = qCreatedBy(id + "compositePart1", EntityType.BODY);
        }

        // Part color.
        setProperty(context, {
                    "entities" : bodies,
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(0, 0, 0, .25)
                });

        // Part name.
        setProperty(context, {
                    "entities" : bodies,
                    "propertyType" : PropertyType.NAME,
                    "value" : "Surface mate connector"
                });

        // Not revision managed.
        setProperty(context, {
                    "entities" : bodies,
                    "propertyType" : PropertyType.CUSTOM,
                    "customPropertyId" : "57f3fb8efa3416c06701d61d",
                    "value" : "true"
                });

        // Exclude from BOM.
        setProperty(context, {
                    "entities" : bodies,
                    "propertyType" : PropertyType.EXCLUDE_FROM_BOM,
                    "value" : true
                });

    });

export function thisEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : false,
                "showFaces" : false,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : true
            }, suffixLocations);


    return definition;
}

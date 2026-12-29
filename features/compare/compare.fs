//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2025 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________

FeatureScript 2559;
import(path : "onshape/std/common.fs", version : "2559.0");

export import(path : "c7c08274a0d273b9a5f5b47d/251c70da58e70a0ce6282d15/0abb9be049d15f1839c40841", version : "5edb21665078267cde055f8f");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
Icon::import(path : "30cff2150d7252ea272c2563", version : "f3d5a597ba0b17154eea21da");

export const suffixA = "Group A";
export const suffixB = "Group B";

export enum ThisCompareType
{
    Entity,
    Variable,
}

export enum Scope
{
    annotation { "Name" : "Current studio" }
    CURRENT_STUDIO,
    annotation { "Name" : "Other studio" }
    OTHER_STUDIO,
}


annotation {
        "Feature Type Name" : "Compare",
        "Feature Type Description" : "Compares the likeness between two entities and returns a percentate likeness.",
        "Icon" : Icon::BLOB_DATA,
        "Feature Name Template" : "#computedMeasurement",
        "Editing Logic Function" : "myEditLogic"
    }
export const compare = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Compare type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.compareType is ThisCompareType;

        if (definition.compareType == ThisCompareType.Entity)
        {
            annotation { "Group Name" : "Settings", "Collapsed By Default" : true }
            {
                annotation { "Name" : "Total", "Default" : true }
                definition.total is boolean;

                annotation { "Name" : "Volume", "Default" : true }
                definition.volume is boolean;

                annotation { "Name" : "Area", "Default" : true }
                definition.area is boolean;

                annotation { "Name" : "Edges", "Default" : true }
                definition.edges is boolean;

                annotation { "Name" : "Vertices", "Default" : true }
                definition.vertices is boolean;
            }

            annotation { "Group Name" : "Group A", "Collapsed By Default" : false }
            {
                annotation { "Name" : "Scope", "UIHint" : UIHint.HORIZONTAL_ENUM }
                definition.scopeA is Scope;

                if (definition.scopeA == Scope.CURRENT_STUDIO)
                {
                    annotation { "Name" : "Entities A", "Filter" : EntityType.BODY }
                    definition.entitiesA is Query;

                    QFinderPredicate(definition, suffixA);
                }
                else
                {
                    annotation { "Name" : "Entities A", "UIHint" : UIHint.DISPLAY_SHORT }
                    definition.derivedEntitiesA is PartStudioData;

                    annotation { "Name" : "Keep parts" }
                    definition.keepPartsA is boolean;
                }
            }

            annotation { "Group Name" : "Group B", "Collapsed By Default" : false }
            {
                annotation { "Name" : "Scope", "UIHint" : UIHint.HORIZONTAL_ENUM }
                definition.scopeB is Scope;

                if (definition.scopeB == Scope.CURRENT_STUDIO)
                {
                    annotation { "Name" : "Entities B", "Filter" : EntityType.BODY }
                    definition.entitiesB is Query;

                    QFinderPredicate(definition, suffixB);
                }
                else
                {
                    annotation { "Name" : "Entities B", "UIHint" : UIHint.DISPLAY_SHORT }
                    definition.derivedEntitiesB is PartStudioData;

                    annotation { "Name" : "Keep parts" }
                    definition.keepPartsB is boolean;
                }
            }
        }
        else if (definition.compareType == ThisCompareType.Variable)
        {
            annotation { "Name" : "Result name" }
            definition.resultName is string;

            annotation { "Name" : "Value A", "Default" : "" }
            isAnything(definition.valueA);

            annotation { "Name" : "Value B", "Default" : "" }
            isAnything(definition.valueB);
        }

        cadsharpUrlPredicate(definition);
    }
    {
        var toDelete = qNothing();
        var results = "";

        definition.entitiesA = qUnion([definition.entitiesA, QFinderFunction(context, definition, suffixA)]);
        definition.entitiesB = qUnion([definition.entitiesB, QFinderFunction(context, definition, suffixB)]);

        if (definition.compareType == ThisCompareType.Entity)
        {
            if (definition.scopeA == Scope.OTHER_STUDIO)
            {
                const instantiator = newInstantiator(id + "inst", {});
                const instantiatedEntities = addInstance(instantiator, definition.derivedEntitiesA, { "configuration" : {}, "transform" : transform(vector(0, 0, 0) * inch) });
                instantiate(context, instantiator);
                definition.entitiesA = instantiatedEntities;

                if (!definition.keepPartsA)
                {
                    toDelete = qUnion([toDelete, instantiatedEntities]);
                }
                else
                {
                    setProperty(context, {
                                "entities" : instantiatedEntities,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : color(1, 1, 1)
                            });
                }
            }

            if (definition.scopeB == Scope.OTHER_STUDIO)
            {
                const instantiator = newInstantiator(id + "inst", {});
                const instantiatedEntities = addInstance(instantiator, definition.derivedEntitiesB, { "configuration" : {}, "transform" : transform(vector(0, 0, 0) * inch) });
                instantiate(context, instantiator);
                definition.entitiesB = instantiatedEntities;

                if (!definition.keepPartsB)
                {
                    toDelete = qUnion([toDelete, instantiatedEntities]);
                }
                else
                {
                    setProperty(context, {
                                "entities" : instantiatedEntities,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : color(1, 1, 1)
                            });
                }
            }

            addDebugEntities(context, definition.entitiesA, DebugColor.CYAN);
            addDebugEntities(context, definition.entitiesB, DebugColor.RED);

            const volumeA = evVolume(context, {
                        "entities" : definition.entitiesA,
                        "accuracy" : VolumeAccuracy.HIGH
                    });

            const volumeB = evVolume(context, {
                        "entities" : definition.entitiesB,
                        "accuracy" : VolumeAccuracy.HIGH
                    });

            const areaA = evArea(context, {
                        "entities" : qOwnedByBody(definition.entitiesA, EntityType.FACE)
                    });

            const areaB = evArea(context, {
                        "entities" : qOwnedByBody(definition.entitiesB, EntityType.FACE)
                    });

            const edgeLengthsA = evLength(context, {
                        "entities" : qOwnedByBody(definition.entitiesA, EntityType.EDGE)
                    });

            const edgeLengthsB = evLength(context, {
                        "entities" : qOwnedByBody(definition.entitiesB, EntityType.EDGE)
                    });

            const vertexCountA = size(evaluateQuery(context, qOwnedByBody(definition.entitiesA, EntityType.VERTEX)));
            const vertexCountB = size(evaluateQuery(context, qOwnedByBody(definition.entitiesB, EntityType.VERTEX)));

            const volumeDifferencePercent = abs(volumeA - volumeB) / ((volumeA + volumeB) / 2) * 100;
            const areaDifferencePercent = abs(areaA - areaB) / ((areaA + areaB) / 2) * 100;
            const edgeDifferencePercent = abs(edgeLengthsA - edgeLengthsB) / ((edgeLengthsA + edgeLengthsB) / 2) * 100;

            debug(context, vertexCountA, DebugColor.RED);
            debug(context, vertexCountB, DebugColor.RED);
            // Account for 0 vertices.
            var vertexDifferencePercent = 100;
            if (vertexCountA > 0 && vertexCountB > 0)
                vertexDifferencePercent = abs(vertexCountA - vertexCountB) / ((vertexCountA + vertexCountB) / 2) * 100;

            // Calculate match percentages using smaller-to-larger ratio logic.
            var volumeMatchPercent = roundToPrecision(min(volumeA, volumeB) / max(volumeA, volumeB) * 100, 1);
            var areaMatchPercent = roundToPrecision(min(areaA, areaB) / max(areaA, areaB) * 100, 1);
            var edgeMatchPercent = roundToPrecision(min(edgeLengthsA, edgeLengthsB) / max(edgeLengthsA, edgeLengthsB) * 100, 1);

            var vertexMatchPercent = 0;

            if ((vertexCountA == 0 || vertexCountB == 0) && vertexCountA != vertexCountB)
                vertexMatchPercent = 0;
            else if (vertexCountA == vertexCountB)
                vertexMatchPercent = 100;
            else
                vertexMatchPercent = roundToPrecision(min(vertexCountA, vertexCountB) / max(vertexCountA, vertexCountB) * 100, 1);

            volumeMatchPercent = roundToPrecision(volumeMatchPercent, 2);
            areaMatchPercent = roundToPrecision(areaMatchPercent, 2);
            edgeMatchPercent = roundToPrecision(edgeMatchPercent, 2);
            vertexMatchPercent = roundToPrecision(vertexMatchPercent, 2);

            var differencesMap = {};
            var count = 0;
            var total = 0;

            if (definition.volume)
            {
                differencesMap.volume = volumeMatchPercent;
                total += volumeMatchPercent;
                count += 1;
            }

            if (definition.area)
            {
                differencesMap.area = areaMatchPercent;
                total += areaMatchPercent;
                count += 1;
            }

            if (definition.edges)
            {
                differencesMap.edges = edgeMatchPercent;
                total += edgeMatchPercent;
                count += 1;
            }

            if (definition.vertices)
            {
                differencesMap.vertices = vertexMatchPercent;
                total += vertexMatchPercent;
                count += 1;
            }

            results = definition.total ? "[Total: " ~ roundToPrecision(total / count, 2) ~ "%]" : results;
            results = definition.volume ? results ~ " [Volume: " ~ volumeMatchPercent ~ "%]" : results;
            results = definition.area ? results ~ " [Area: " ~ areaMatchPercent ~ "%]" : results;
            results = definition.edges ? results ~ " [Edge: " ~ edgeMatchPercent ~ "%]" : results;
            results = definition.vertices ? results ~ " [Vertex: " ~ vertexMatchPercent ~ "%]" : results;

            if (!isQueryEmpty(context, toDelete))
            {
                opDeleteBodies(context, id + "deleteBodies1", {
                            "entities" : toDelete
                        });
            }
        }
        else if (definition.compareType == ThisCompareType.Variable)
        {
            var valueA = definition.valueA;
            var valueB = definition.valueB;
            var valueMatchPercent;

            // Ensure no division by zero and calculate likeness.
            if (valueA > 0 && valueB > 0)
            {
                const smallerValue = min(valueA, valueB);
                const largerValue = max(valueA, valueB);

                valueMatchPercent = (smallerValue / largerValue) * 100;
                valueMatchPercent = roundToPrecision(valueMatchPercent, 2);
            }
            else
            {
                valueMatchPercent = 0; // Handle cases where one or both values are zero.
            }

            results = "[" ~ definition.resultName ~ ": " ~ valueMatchPercent ~ "%]";
        }

        reportFeatureInfo(context, id, results);

        setFeatureComputedParameter(context, id, {
                    "name" : "computedMeasurement",
                    "value" : results
                });
    });

export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showEdges" : true,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixA);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showEdges" : true,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixB);

    return definition;
}

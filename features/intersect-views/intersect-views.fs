
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1675;
import(path : "onshape/std/geometry.fs", version : "1675.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Imports an icon.
icon::import(path : "38d6d04bd614c65542893a78", version : "8f96c3d662d86f8167b5a16c");

// Imports description image.
descriptionImage::import(path : "4347891e5a8f3931dc231b12", version : "269ff1702f48c2df914e75da");

// Imports functions for this feature studio.
export import(path : "62d6fd41e2de780af28efcfe", version : "e9cb1483a765a65af6eaf98d");
export import(path : "62d6fd41e2de780af28efcfe", version : "e9cb1483a765a65af6eaf98d");

annotation {
        "Feature Type Name" : "Intersect Views",
        "Feature Type Description" : "<b> Summary </b> <br> Creates a part by extruding and intersecting the selected 3rd angle views. Supported views include: front, right, and top.",
        "Editing Logic Function" : "editLogic",
        "Description Image" : descriptionImage::BLOB_DATA,
        "Icon" : icon::BLOB_DATA }
export const intersectViews = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // View parameters.
        annotation { "Group Name" : "Views", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Front View", "Filter" : EntityType.FACE }
            definition.front is Query;

            annotation { "Name" : "Side View", "Filter" : EntityType.FACE }
            definition.side is Query;

            annotation { "Name" : "Top View", "Filter" : EntityType.FACE }
            definition.top is Query;
        }

        // Options parameters.
        annotation { "Group Name" : "Options", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Hide reference origins" }
            definition.hideReferenceOrigins is boolean;

            if (definition.hideReferenceOrigins)
            {
                annotation { "Name" : "Keep Front origin", "Default" : false }
                definition.hideOriginsNoFront is boolean;
            }

            annotation { "Name" : "Hide reference lines", "Default" : false }
            definition.hideDashedLines is boolean;

            annotation { "Name" : "Replace reference origins" }
            definition.referenceOrigins is boolean;

            // Reference origin parameters.
            if (definition.referenceOrigins)
            {
                annotation { "Name" : "Front origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.frontOrigin is Query;

                annotation { "Name" : "Side origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.sideOrigin is Query;

                annotation { "Name" : "Top origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.topOrigin is Query;
            }

            annotation { "Name" : "Create reference surfaces" }
            definition.referenceSurfaces is boolean;
        }

        // Sub feature array parameter.
        annotation { "Name" : "Features", "Item name" : "Feature", "Item label template" : "#name" }
        definition.features is array;
        for (var feature in definition.features)
        {
            // Hidden parameter for re-naming the array item using editing logic.
            annotation { "Name" : "Item group name", "Default" : "Loading...", "UIHint" : UIHint.ALWAYS_HIDDEN }
            feature.name is string;

            annotation { "Name" : "Feature type", "UIHint" : UIHint.HORIZONTAL_ENUM }
            feature.featureType is FeatureType;

            annotation { "Name" : "Boolean type", "UIHint" : UIHint.HORIZONTAL_ENUM }
            feature.featureBool is FeatureBool;

            annotation { "Name" : "Face to extrude or revolute", "Filter" : EntityType.FACE }
            feature.face is Query;

            if (feature.featureType == FeatureType.EXTRUDE)
            {
                annotation { "Name" : "End depth vertex", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
                feature.endDepth is Query;

                annotation { "Name" : "Start depth vertex", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
                feature.startDepth is Query;
            }
            else if (feature.featureType == FeatureType.REVOLVE)
            {
                annotation { "Name" : "Revolute axis", "Filter" : QueryFilterCompound.ALLOWS_AXIS, "MaxNumberOfPicks" : 1 }
                feature.revoluteAxis is Query;

                annotation { "Name" : "Axis reference", "Default" : false }
                feature.axisReference is boolean;

                if (feature.axisReference)
                {
                    annotation { "Name" : "Axis depth reference", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
                    feature.axisDepthReference is Query;
                }

                annotation { "Name" : "Full revolution", "Default" : true }
                feature.revoluteFull is boolean;

                if (!feature.revoluteFull)
                {
                    annotation { "Name" : "Angle" }
                    isAngle(feature.revoluteAngle, ANGLE_360_BOUNDS);

                    annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION_CIRCULAR }
                    feature.revoluteOppositeDirection is boolean;
                }
            }

        }
        
        cadsharpUrlPredicate(definition);
    }
    {
        // viewMap is a map that contains a sub map for each view.
        // Each sub map stores useful info that can be updated if necessary for that view.
        var viewMap = {
            "front" : { "id" : 1, "face" : definition.front, "origin" : definition.frontOrigin },
            "side" : { "id" : 2, "face" : definition.side, "origin" : definition.sideOrigin },
            "top" : { "id" : 3, "face" : definition.top, "origin" : definition.topOrigin }
        };

        // Reports errors for main inputs.
        const inputErrors = errorReport(context, id, viewMap);

        if (!inputErrors)
        {
            // Creates dashed lines.
            const dash = loopDashedLines(context, id, viewMap, definition.hideDashedLines);

            // Creates parts to intersect.
            const partsMap = partsToIntersect(context, id, viewMap, definition.referenceOrigins, definition.referenceSurfaces, definition.hideReferenceOrigins, definition.hideOriginsNoFront);
            viewMap = mergeMaps(viewMap, partsMap);

            // Intersects viewMap.partsToIntersect to create one solid part.
            try
            {
                opBoolean(context, id + "booleanIntersect", {
                            "tools" : viewMap.partsToIntersect,
                            "operationType" : BooleanOperationType.INTERSECTION
                        });

                const intersectedPart = qCreatedBy(id + "booleanIntersect", EntityType.BODY);

                // Creates sub features.
                const subFeatures = subFeature(context, id, viewMap, definition.features, intersectedPart);
                viewMap.toDelete = qUnion([viewMap.toDelete, subFeatures.toDelete]);

                var toColor = intersectedPart;

                if (subFeatures.toNew != undefined && !isQueryEmpty(context, subFeatures.toNew))
                    toColor = qUnion([toColor, subFeatures.toNew]);

                // Sets the color to white.
                setProperty(context, {
                            "entities" : toColor,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(1, 1, 1)
                        });
            }
            catch
            {
                reportFeatureWarning(context, id, "Intersection failed. Make sure faces are adjacent.");
            }

            // Deletes items in viewMap.toDelete if query is not empty.
            viewMap.toDelete = qUnion([viewMap.toDelete, dash]);

            if (!isQueryEmpty(context, viewMap.toDelete))
            {
                // Ensures the original face selection does not get deleted.
                const originalSelection = qUnion([definition.front, definition.side, definition.top]);
                viewMap.toDelete = qSubtraction(viewMap.toDelete, originalSelection);

                // Deletes items.
                opDeleteBodies(context, id + "deleteTools", {
                            "entities" : viewMap.toDelete
                        });
            }
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the sub feature array names for the user and sorts pre-selected queries if there are any.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The definition after the change.
 * @param isCreating {boolean} : True when the feature is being created.
 * @param specifiedParameters {map} : The parameters the user has set.
 *
 * @return {map} : Returns the updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    
    // Updates sub feature array names.
    try silent // Improves re-naming performance.
    {
        if (size(definition.features) != 0 || size(oldDefinition.features) != size(definition.features))
        {
            for (var g = 0; g < size(definition.features); g += 1)
            {
                var prefix = "";

                if (definition.features[g].featureType == FeatureType.EXTRUDE)
                {
                    prefix = "Extrude ";
                }
                else if (definition.features[g].featureType == FeatureType.REVOLVE)
                {
                    prefix = "Revolve ";
                }

                definition.features[g].name = prefix ~ toString(g + 1);
            }
        }
    }

    // Only do anything on preselection.
    // Reference: Alex Kempen - https://forum.onshape.com/discussion/comment/71047#Comment_71047
    // Thanks Alex!
    if (oldDefinition != {})
        return definition;

    const groups = groupFaces(context, definition.front);
    const sortedGroups = sortGroups3rdAngle(context, groups, definition.front);

    definition.front = sortedGroups.front;
    definition.side = sortedGroups.right;
    definition.top = sortedGroups.top;

    debug(context, groups, DebugColor.RED);

    // Return the definition.
    return definition;
}

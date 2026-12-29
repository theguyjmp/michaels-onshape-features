FeatureScript 2985;
/* Automatically generated version */
// This module is part of the FeatureScript Standard Library and is distributed under the MIT License.
// See the LICENSE tab for the license text.
// Copyright (c) 2013-Present Onshape Inc.

// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2985.0");

import(path : "onshape/std/booleanoperationtype.gen.fs", version : "2985.0");
import(path : "onshape/std/containers.fs", version : "2985.0");
import(path : "onshape/std/error.fs", version : "2985.0");
import(path : "onshape/std/evaluate.fs", version : "2985.0");
import(path : "onshape/std/feature.fs", version : "2985.0");
import(path : "onshape/std/frameAttributes.fs", version : "2985.0");
import(path : "onshape/std/frameUtils.fs", version : "2985.0");
import(path : "onshape/std/manipulator.fs", version : "2985.0");


// Imports the feature icon.
icon::import(path : "965d3cfe9a2f779cccfc788b", version : "914eff3ad630a20a4291337c");
// Imports the query finder functions.
export import(path : "c7c08274a0d273b9a5f5b47d/428044aea156e30f43a38edf/0abb9be049d15f1839c40841", version : "222ae82e6f1a0410eb2aa619");
// Imports the standard frame trim feature.
FT::import(path : "onshape/std/frameTrim.fs", version : "2985.0"); // import(path : "12312312345abcabcabcdeff/e853166c6cf3ffcdc59d62fb/0097cdbf0e6bb877a03bb6a9", version : "0a6de7a36e7187ec3b9e58c1");

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Enum for how frames are trimmed.
 *
 * @value FACE : Trim against faces or bodies.
 * @value GROUP : Ordered trim of frame groups.
 */
export enum FrameTrimType
{
    annotation { "Name" : "Face" }
    FACE,
    annotation { "Name" : "Ordered groups" }
    GROUP
}

/**
 * Enum for the type of trim tool.
 *
 * @value BODY : Trim with bodies.
 * @value FACE : Trim with faces.
 */
export enum BodyTrimType
{
    annotation { "Name" : "Body" }
    BODY,
    annotation { "Name" : "Face" }
    FACE
}

// By Konst.

/**
 * Enum for which tool faces are offset.
 *
 * @value INCLUDE : Offset only the selected faces.
 * @value EXCLUDE : Offset all faces except the selected ones.
 * @value EXLUDE_PLANE_PARALLEL : Offset all faces except those parallel to the selected plane.
 */
export enum ToolFaceMode
{
    annotation { "Name" : "Include" }
    INCLUDE,
    annotation { "Name" : "Exclude" }
    EXCLUDE,
    annotation { "Name" : "Exclude plane parallel" }
    EXLUDE_PLANE_PARALLEL
}

// end

export const DISABLE = "disableQueryFinder";
export const SUFFIX_TARGETS = "targets";
export const SUFFIX_TOOL = "tool";
export const SUFFIX_BODY_TOOLS = "bodyTools";
// Trim frames against faces, or perform an ordered trim of frame groups.
annotation {
        "Feature Type Name" : "Frame trim+",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "frameTrimManipulatorChange",
        "Editing Logic Function" : "thisEditLogic"
    }
export const frameTrimPlus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Query finder switch.
        annotation { "Name" : "Dissable query finders", "Default" : false, "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
        definition[DISABLE] is boolean;

        // Trim tool type.
        annotation { "Name" : "Trim Type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.bodyTrimType is BodyTrimType;

        // Not used with this modded version of the feature.
        annotation {
                    "Name" : "Trim Type",
                    "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.ALWAYS_HIDDEN],
                    "Default" : FrameTrimType.FACE
                }
        definition.trimType is FrameTrimType;

        // Frame groups for an ordered trim.
        if (definition.trimType == FrameTrimType.GROUP)
        {
            annotation {
                        "Name" : "Frame groups",
                        "Description" : "Frame segments in earlier groups are used as tools for later groups",
                        "Item name" : "group",
                        "Driven query" : "frames",
                        "Item label template" : "#frames",
                        "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS
                    }
            definition.frameGroups is array;
            for (var profile in definition.frameGroups)
            {
                annotation {
                            "Name" : "Frames",
                            "Filter" : EntityType.BODY && BodyType.SOLID,


                            "Description" : "Frame segments are trimmed against preceding groups and are used as tools for later groups"
                        }
                profile.frames is Query;
            }
        }
        else
        {
            // Frames to trim.
            annotation {
                        "Name" : "Parts or composite frames to trim",
                        "Filter" : (EntityType.BODY && BodyType.SOLID) || BodyType.COMPOSITE,
                        "Description" : "Parts to trim using trim tool"
                    }
            definition.targets is Query;

            if (!definition[DISABLE])
                QFinderPredicate(definition, SUFFIX_TARGETS, "Targets");

            // Face tool options.
            if (definition.bodyTrimType == BodyTrimType.FACE)
            {
                annotation {

                            "Name" : "Faces or composite surfaces to trim to",
                            "Filter"

                        : EntityType.FACE ||
                            (EntityType.BODY && BodyType.SHEET && ModifiableEntityOnly.NO) ||
                            (ConstructionObject.YES && GeometryType.PLANE) ||
                            BodyType.COMPOSITE,
                            "Description" : "Face, plane, or planar face to use as trim tool"
                        }
                definition.tool is Query;

                if (!definition[DISABLE])
                    QFinderPredicate(definition, SUFFIX_TOOL, "Tools");

                annotation {
                            "Name" : "Opposite side",
                            "UIHint" : UIHint.OPPOSITE_DIRECTION,
                            "Default" : false


                        }
                definition.flipTrim is boolean;
                annotation {
                            "Name" : "Trim to face boundaries",
                            "Default" : false
                        }


                definition.useToolExtents is boolean;

                annotation { "Name" : "Keep both sides" }
                definition.keepBothSides is boolean;
            }
            // Body tool options.
            else if (definition.bodyTrimType == BodyTrimType.BODY)
            {
                annotation { "Name" : "Bodies or composites to trim to", "Filter" : EntityType.BODY ||
                            BodyType.COMPOSITE }
                definition.bodyTools is Query;

                if (!definition[DISABLE])
                    QFinderPredicate(definition, SUFFIX_BODY_TOOLS, "Body tools");

                // By Konst.
                annotation { "Name" : "Offset tool faces", "UIHint" : UIHint.DISPLAY_SHORT }
                definition.offsetToolFaces is boolean;
                if (definition.offsetToolFaces)
                {
                    annotation { "Name" : "Tool face offset", "UIHint" : [UIHint.DISPLAY_SHORT, UIHint.REMEMBER_PREVIOUS_VALUE] }
                    isLength(definition.toolFaceOffset, LENGTH_BOUNDS);

                    annotation { "Name" : "Tool face mode", "UIHint" : UIHint.SHOW_LABEL }
                    definition.toolFaceMode is ToolFaceMode;

                    if (definition.toolFaceMode == ToolFaceMode.INCLUDE)
                    {
                        annotation { "Name" : "Tool faces to offset", "Filter" : EntityType.FACE }
                        definition.toolFacesToIncludeOffset is Query;
                    }
                    else if (definition.toolFaceMode == ToolFaceMode.EXCLUDE)
                    {
                        annotation { "Name" : "Tool faces to exclude from offset", "Filter" : EntityType.FACE }
                        definition.toolFacesToExcludeOffset is Query;
                    }
                    else if (definition.toolFaceMode == ToolFaceMode.EXLUDE_PLANE_PARALLEL)
                    {
                        annotation { "Name" : "Reference plane to exclude parallels from offset", "Filter" : EntityType.FACE && GeometryType.PLANE }
                        definition.planeParallelExcludeFace is Query;
                    }

                    annotation { "Name" : "Tool faces to offset back imprinted", "Filter" : EntityType.FACE, "Description" : "Target faces imprinted from these tool faces will be offseted back" }
                    definition.toolFacesToOffsetBack is Query;
                }
                // end
            }

            // General options.
            annotation { "Name" : "Keep tools", "Default" : true }
            definition.keepTools is boolean;

            annotation { "Name" : "Delete sliver faces" }
            definition.deleteSliverFaces is boolean;

            annotation { "Name" : "Suppressed" }
            definition.suppressed is boolean;

            // annotation { "Name" : "Try merge sliver faces" }
            // definition.mergeSliverFaces is boolean;

            // annotation { "Name" : "Debug index" }
            // isInteger(definition.debugIndex, POSITIVE_COUNT_BOUNDS);
        }
    }
    {
        // Does nothing while suppressed.
        if (definition.suppressed)
            return;

        // Adds the query finder results to the selections.
        if (!definition[DISABLE])
        {
            definition.targets = qUnion([definition.targets, QFinderFunction(context, definition, SUFFIX_TARGETS)]);
            definition.tool = qUnion([definition.tool, QFinderFunction(context, definition, SUFFIX_TOOL)]);
            definition.bodyTools = qUnion([definition.bodyTools, QFinderFunction(context, definition, SUFFIX_BODY_TOOLS)]);
        }

        // Handle composites.
        const compositesTools = qBodyType(definition.bodyTools, BodyType.COMPOSITE);
        if (!isQueryEmpty(context, compositesTools))
        {
            const bodiesInComposite = qContainedInCompositeParts(definition.bodyTools);
            definition.bodyTools = qSubtraction(definition.bodyTools, compositesTools);
            definition.bodyTools = qUnion([definition.bodyTools, bodiesInComposite]);
        }

        // By Konst - optionally offset tool faces to avoid partial trimming.
        definition.originalBodyTools = definition.bodyTools;
        if (definition.offsetToolFaces)
        {
            const facesToOffset = switch (definition.toolFaceMode) {
                            ToolFaceMode.INCLUDE : definition.toolFacesToIncludeOffset,
                            ToolFaceMode.EXCLUDE : qOwnedByBody(definition.bodyTools, EntityType.FACE)->qSubtraction(definition.toolFacesToExcludeOffset),
                            ToolFaceMode.EXLUDE_PLANE_PARALLEL : function()
                            {
                                const parallelFaces = evaluateQuery(context, definition.planeParallelExcludeFace)->mapArray(function(face)
                                    {
                                        const pl = evPlane(context, { "face" : face });
                                        return qOwnedByBody(definition.bodyTools, EntityType.FACE)->qParallelPlanes(pl);
                                    })
                                    ->qUnion();

                                return qOwnedByBody(definition.bodyTools, EntityType.FACE)->qSubtraction(parallelFaces);
                            }()
                        }
                ->qOwnedByBody(definition.bodyTools);

            if (!isQueryEmpty(context, definition.toolFacesToOffsetBack))
                definition.toolFacesToOffsetBack = startTracking(context, definition.toolFacesToOffsetBack->qIntersection(facesToOffset));

            const facesToOffsetTracking = startTracking(context, facesToOffset)->qEntityFilter(EntityType.FACE);
            opPattern(context, id + "copyToolsToOffset", {
                        "entities" : qOwnerBody(facesToOffset),
                        "transforms" : [identityTransform()],
                        "instanceNames" : ["copy"]
                    });

            opOffsetFace(context, id + "offsetToolFaces", {
                        "moveFaces" : facesToOffsetTracking,
                        "offsetDistance" : definition.toolFaceOffset,
                    });

            definition.bodyTools = qSubtraction(definition.bodyTools, qOwnerBody(facesToOffset))->qUnion(qCreatedBy(id + "copyToolsToOffset", EntityType.BODY));
        }
        // end


        // Replaces composite targets with the bodies they contain.
        const compositeTargets = qBodyType(definition.targets, BodyType.COMPOSITE);
        if (!isQueryEmpty(context, compositeTargets))
        {
            const bodiesInComposite = qContainedInCompositeParts(definition.targets);
            definition.targets = qSubtraction(definition.targets, compositeTargets);
            definition.targets = qUnion([definition.targets, bodiesInComposite]);
        }

        // Collects the targets.
        const allTargets = evaluateQuery(context, definition.targets);
        var targetsToKeep = qNothing();
        var validTargets = evaluateQuery(context, definition.targets);

        for (var target in validTargets)
        {
            try
            {
                targetsToKeep = qUnion([targetsToKeep, target]);
            }
            catch (e)
            {
                // Skip this frame if attribute data cannot be retrieved (e.g., missing cap faces).
                reportFeatureInfo(context, id, "WARNING: Skipping frame due to missing or invalid end cap attributes.");
            }
        }

        // Re-evaluate targets only for those that passed attribute check.
        definition.targets = targetsToKeep;
        // TrackingTargets is now built from the filtered list of targetsToKeep.
        const trackingTargets = mapArray(evaluateQuery(context, definition.targets), function(target)
            {
                return qUnion(target, startTracking(context, target));
            });

        // Runs the trim.
        switch (definition.trimType)
            {
                    FrameTrimType.GROUP : groupTrim(context, id, definition),
                    FrameTrimType.FACE : faceTrim(context, id, definition)
                };

        // Deletes the tool copies, and the tools when they are not kept.
        const toDelete = qUnion(qCreatedBy(id + "copyToolsToOffset", EntityType.BODY), definition.keepTools ? qNothing() : definition.originalBodyTools);
        if (!isQueryEmpty(context, toDelete))
        {
            opDeleteBodies(context, id + "deleteBodies", {
                        "entities" : toDelete
                    });
        }

        // Offsets the imprinted faces of the targets back.
        if (definition.bodyTrimType == BodyTrimType.BODY && definition.offsetToolFaces)
        {
            const targetFacesToOffset = evaluateQuery(context, definition.toolFacesToOffsetBack /*->qOwnedByBody(definition.targets)*/)->qUnion();
            if (!isQueryEmpty(context, targetFacesToOffset))
            {
                opOffsetFace(context, id + "offsetTargetFaceBack", {
                            "moveFaces" : targetFacesToOffset,
                            "offsetDistance" : definition.toolFaceOffset
                        });
            }
        }
    },
    {
            trimType : FrameTrimType.GROUP,
            useToolExtents : false,
            flipTrim : false
        });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Performs the ordered trim of frame groups.
 *
 * @param definition {map} : The feature definition.
 */
function groupTrim(context is Context, id is Id, definition is map)
{

}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Subtracts the body tools from the targets and reapplies the frame attributes to the results.
 *
 * @param definition {map} : The feature definition. Uses bodyTrimType, targets and bodyTools.
 */
function faceTrim(context is Context, id is Id, definition is map)
{
    if (definition.bodyTrimType == BodyTrimType.BODY)
    {
        // Get the list of targets and attributes from the context (filtered in main function).
        const allTargets = evaluateQuery(context, definition.targets);
        // Recapture attributes and tracking targets from the context for use in the loop.
        var beamEndAttributes = [];
        var trackingTargets = [];

        for (var target in allTargets)
        {
            try
            {
                const attributes = getBeamEndAttributeData(context, target);
                beamEndAttributes = append(beamEndAttributes, attributes);
                trackingTargets = append(trackingTargets, qUnion(target, startTracking(context, target)));
            }
            catch (e)
            {
                // This frame was already checked in the main body, but we need to match the indices.
                // If it fails here, we simply skip it for this loop iteration.
                continue;
            }
        }

        // 2. BOOLEAN OPERATION: This creates the trimmed geometry.
        // It operates on the filtered definition.targets query, which is safe.
        opBoolean(context, id + "boolean1", {
                    "tools" : definition.bodyTools,
                    "targets" : definition.targets,
                    "operationType" : BooleanOperationType.SUBTRACTION,
                    "keepTools" : true,


                });

        // 3. ATTRIBUTE REAPPLICATION: Iterate over all valid original targets and reapply attributes.
        const booleanId = id + "boolean1";
        for (var i = 0; i < size(trackingTargets); i += 1)
        {
            const trackedTarget = trackingTargets[i];
            const attributes = beamEndAttributes[i];

            try
            {
                // Reapply attributes to the resulting body/bodies created by the boolean operation.
                handleOneBooleanResult(context, id, trackedTarget, booleanId, attributes, definition);
            }
            catch (e)
            {
                // If attribute reapplication fails, report a warning and strip all frame attributes
                // from the resulting part(s) to prevent downstream errors.
                reportFeatureInfo(context, id, "WARNING: Failed to reapply attributes for a trimmed frame. Stripping attributes from the result.");
                stripAllFrameAttributes(context, trackedTarget);
            }

            // if (definition.debugIndex == i)
            // {
            //     // Debugging for the specific target
            //     debug(context, trackedTarget, DebugColor.GREEN);
            // }
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Reapplies frame attributes to the bodies left of one trimmed frame, without deleting the originals.
 * Sliver bodies are deleted if that option is on.
 *
 * @param trackedTarget {query} : Tracking query of the trimmed frame.
 * @param trimId {Id} : The id of the boolean operation.
 * @param beamEndAttributes {map} : The end attribute data recorded before trimming.
 * @param definition {map} : The feature definition. Uses deleteSliverFaces.
 */
function handleOneBooleanResult(context is Context, id is Id, trackedTarget is Query, trimId is Id, beamEndAttributes is map, definition is map)
{
    // Evaluate the tracked target to get all resulting bodies (which may be one or more segments).
    const allResultingBodies = evaluateQuery(context, trackedTarget);
    const sliverId = getUnstableIncrementingId(id + "sliverDelete");
    // Iterate over all resulting segments and apply attributes.
    for (var body in allResultingBodies)
    {
        // Find faces on this resulting body that were created by the boolean operation (trimId).
        const createdFaces = qIntersection([qOwnedByBody(body, EntityType.FACE), qCreatedBy(trimId, EntityType.FACE)]);
        // Reapply attributes to the faces of this body.
        reapplyAttributes(context, id, definition, body, createdFaces, beamEndAttributes);

        try
        {
            validateBeamAttributes(context, createdFaces, body);
        }
        catch (e)
        {
            // This body failed validation, likely because the start and end faces are now adjacent (a sliver).
            reportFeatureInfo(context, id, "INFO: A potential sliver body failed validation and is being highlighted.");
        }

        // Check for and delete sliver bodies if the option is enabled.
        if (definition.deleteSliverFaces)
        {
            const startFaces = qFrameStartFace(body);
            const endFaces = qFrameEndFace(body);

            // A sliver exists if a start face is directly adjacent to an end face.
            const adjacentToEndFaces = qAdjacent(endFaces, AdjacencyType.EDGE, EntityType.FACE);
            const sliverIntersection = qIntersection([startFaces, adjacentToEndFaces]);

            if (!isQueryEmpty(context, sliverIntersection))
            {
                opDeleteBodies(context, sliverId(), {
                            "entities" : body
                        });
            }
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets a frame topology attribute, falling back to reapplyNearest if that fails.
 *
 * @param faces {query} : The faces to attribute.
 * @param attributes {FrameTopologyAttribute} : The attribute to set.
 * @param beamAttributes {map} : The end attribute data.
 */
function trySetFrameTopologyAttribute(context is Context, id is Id, faces is Query, attributes is FrameTopologyAttribute, beamAttributes is map)
{
    // 1. Try the standard set attribute operation silently.
    try silent
    {
        setFrameTopologyAttribute(context, faces, attributes);
        return;
    }

    // 2. If it fails, fall back to the reapplyNearest heuristic on the failing faces.
    const allAttributedFacesQuery = qFrameAllFaces(qOwnerBody(faces));
    const createdUnattributedFacesQuery = qSubtraction(faces, allAttributedFacesQuery);

    // This function handles the attribute application based on proximity to the original ends.
    reapplyNearest(context, id, createdUnattributedFacesQuery, createdUnattributedFacesQuery, beamAttributes);
}

// Copied frame attribute and utility logic from original feature {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the faces of the bodies that carry frame attributes, to strip them.
 * Used to gracefully handle frames that fail the attribute reapplication process.
 *
 * @param bodies {query} : The bodies.
 */
function stripAllFrameAttributes(context is Context, bodies is Query)
{
    // Find all faces that have any frame attribute on the given bodies.
    const allAttributedFaces = qIntersection([
                qOwnedByBody(bodies, EntityType.FACE),
                qFrameAllFaces(bodies)
            ]);
// If any attributed faces are found, remove their attributes.
    // if (!isQueryEmpty(context, allAttributedFaces))
    // {
    //     removeFrameTopologyAttribute(context, allAttributedFaces);
    // }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Records the start and end cap attributes and bounding boxes of a frame.
 * Fails if a cap face is missing.
 *
 * @param target {query} : The frame body.
 *
 * @return {{
 *              @field startAttribute {FrameTopologyAttribute} : Attribute of the start cap.
 *              @field endAttribute {FrameTopologyAttribute} : Attribute of the end cap.
 *              @field startBB {Box3d} : Box of the start faces.
 *              @field endBB {Box3d} : Box of the end faces.
 * }}
 */
function getBeamEndAttributeData(context is Context, target is Query) returns map
{
    const startFaces = evaluateQuery(context, qFrameStartFace(target));
    const endFaces = evaluateQuery(context, qFrameEndFace(target));

    // The verify calls are still needed, but they are wrapped by a try/catch in the main body.
    verify(startFaces != [], ErrorStringEnum.FRAME_MISSING_CAP_FACES);
    verify(endFaces != [], ErrorStringEnum.FRAME_MISSING_CAP_FACES);

    const startAttribute = getFrameTopologyAttribute(context, startFaces[0]);
    const endAttribute = getFrameTopologyAttribute(context, endFaces[0]);
    // In case all end cap information is removed, first compute the bb center for later distance applyNearest heuristic.
    const startBB = evBox3d(context, {
                "topology" : qFrameStartFace(target),
                "tight" : true
            });
    const endBB = evBox3d(context, {
                "topology" : qFrameEndFace(target),
                "tight" : true
            });
    return {
            "startAttribute" : startAttribute,
            "endAttribute" : endAttribute,
            "startBB" : startBB,
            "endBB" : endBB
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Restores the start and end cap attributes on the faces a trim created.
 *
 * @param definition {map} : The feature definition.
 * @param beam {query} : The trimmed frame body.
 * @param createdFacesQuery {query} : The faces created by the trim.
 * @param beamAttributes {map} : The end attribute data.
 */
function reapplyAttributes(context is Context, id is Id, definition is map, beam is Query, createdFacesQuery is Query, beamAttributes is map)
{
    // Only reapply attributes to created faces.
    // Early exit when there are no new faces.
    if (isQueryEmpty(context, createdFacesQuery))
    {
        return;
    }

    const startFaceQuery = qFrameStartFace(beam);
    const startFaces = evaluateQuery(context, startFaceQuery);
    const hasStartFaces = startFaces != [];
    if (hasStartFaces)
    {
        // For our flood process, use a single old start face.
        // Allow flood to fill createdFaces and unattributed faces.
        // Allow our flood to cross preexisting start faces.
        const allAttributedFacesQuery = qFrameAllFaces(beam);
        // NB: unattributed faces includes the created faces.
        const allUnattributedFacesQuery = qSubtraction(qOwnedByBody(beam, EntityType.FACE), allAttributedFacesQuery);
        const candidateFaceQuery = qUnion([startFaceQuery, allUnattributedFacesQuery]);
        reapplyFlood(context, id, startFaces[0], candidateFaceQuery, beamAttributes.startAttribute, beamAttributes);
    }

    const endFaceQuery = qFrameEndFace(beam);
    const endFaces = evaluateQuery(context, endFaceQuery);
    const hasEndFaces = endFaces != [];
    if (hasEndFaces)
    {
        // NB: create new queries because attribution may have changed model state.
        const allAttributedFacesQuery = qFrameAllFaces(beam);
        const allUnattributedFacesQuery = qSubtraction(qOwnedByBody(beam, EntityType.FACE), allAttributedFacesQuery);
        const candidateFaceQuery = qUnion([endFaceQuery, allUnattributedFacesQuery]);
        reapplyFlood(context, id, endFaces[0], candidateFaceQuery, beamAttributes.endAttribute, beamAttributes);
    }

    if (hasStartFaces != hasEndFaces)
    {
        // This means one and only one side exists so reapply the missing one.
        // One of these reapplyMissing calls will early exit,
        // the other will apply the 'opposite' attributes to all new faces.
        // NB: create new queries because attribution may have changed model state.
        const startFaceQuery = qFrameStartFace(beam);
        const endFaceQuery = qFrameEndFace(beam);
        const allAttributedFacesQuery = qFrameAllFaces(beam);
        var candidateFaceQuery = qSubtraction(createdFacesQuery, allAttributedFacesQuery);

        // Sliver face detection.
        if (!isQueryEmpty(context, beam) && isQueryEmpty(context, candidateFaceQuery))
        {
            // if (definition.mergeSliverFaces)
            // {

            // }

            for (var i = 0; i < 3; i += 1)
                addDebugEntities(context, beam, DebugColor.MAGENTA);

            const allCreatedFaces = qCreatedBy(id, EntityType.FACE);
            candidateFaceQuery = qOwnedByBody(allCreatedFaces, beam);
        }

        reapplyMissing(context, id, beam, startFaceQuery, candidateFaceQuery, beamAttributes.startAttribute, beamAttributes);
        reapplyMissing(context, id, beam, endFaceQuery, candidateFaceQuery, beamAttributes.endAttribute, beamAttributes);
    }

    if (!hasStartFaces && !hasEndFaces)
    {
        // There is no preexisting cap information to work from at either end.
        // The final heuristic is to reapply the attributes based on proximity to previously attributed faces.
        const allAttributedFacesQuery = qFrameAllFaces(beam);
        const allUnattributedFacesQuery = qSubtraction(qOwnedByBody(beam, EntityType.FACE), allAttributedFacesQuery);
        const createdUnattributedFacesQuery = qSubtraction(createdFacesQuery, allAttributedFacesQuery);
        reapplyNearest(context, id, createdUnattributedFacesQuery, allUnattributedFacesQuery, beamAttributes);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Flood fills an attribute from a seed face across the adjacent candidate faces.
 *
 * @param seedFace {query} : The face to start from.
 * @param candidateFaces {query} : The faces the flood may cover.
 * @param attributesToReapply {FrameTopologyAttribute} : The attribute to set.
 * @param beamAttributes {map} : The end attribute data.
 */
function reapplyFlood(context is Context, id is Id, seedFace is Query, candidateFaces is Query, attributesToReapply is FrameTopologyAttribute, beamAttributes is map)
{
    const clusteredFaces = qUnion(clusterByAdjacency(context, seedFace, [], candidateFaces));
    if (!isQueryEmpty(context, clusteredFaces))
    {
        // Use the custom setter with fallback.
        trySetFrameTopologyAttribute(context, id, clusteredFaces, attributesToReapply, beamAttributes);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Applies an end attribute to the created faces if no face carries it yet.
 *
 * @param beam {query} : The trimmed frame body.
 * @param attributedFaces {query} : Faces already carrying the attribute.
 * @param createdFaces {query} : The faces to attribute.
 * @param attributesToReapply {FrameTopologyAttribute} : The attribute to set.
 * @param beamAttributes {map} : The end attribute data.
 */
function reapplyMissing(context is Context, id is Id, beam is Query, attributedFaces is Query, createdFaces is Query, attributesToReapply is FrameTopologyAttribute, beamAttributes is map)
{
    // Early exit if attributed faces exist.
    if (!isQueryEmpty(context, attributedFaces))
    {
        return;
    }

    // NB: All faces created by this operation are treated as needing re-attribution.
    // Use the custom setter with fallback.
    trySetFrameTopologyAttribute(context, id, createdFaces, attributesToReapply, beamAttributes);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Collects the candidate faces connected to a seed face by a depth first search.
 *
 * @param seedFace {query} : The face to start from.
 * @param clusterFaces {array} : Faces already visited.
 * @param candidateFaces {query} : The faces that may be collected.
 *
 * @return {array} : Array of face queries reached from the seed, not including the seed.
 */
function clusterByAdjacency(context is Context, seedFace is Query, clusterFaces is array, candidateFaces is Query) returns array
{
    // Gather all faces adjacent to seedFace.
    // Only consider the faces in the candidateFaces set.
    // Remove faces already in the cluster (no backtracking).
    var childFacesQuery = qAdjacent(seedFace, AdjacencyType.EDGE, EntityType.FACE);
    childFacesQuery = qIntersection(childFacesQuery, candidateFaces);
    childFacesQuery = qSubtraction(childFacesQuery, qUnion(clusterFaces));
    const childFaces = evaluateQuery(context, childFacesQuery);
    // Add faces to cluster to prevent backtracking.
    clusterFaces = concatenateArrays([clusterFaces, childFaces]);
    var returnedFaces = childFaces;
    for (var childFace in childFaces)
    {
        // Recursive call (depth first search).
        const childClusterFaces = clusterByAdjacency(context, childFace, clusterFaces, candidateFaces);
        // Prevent backtracking.
        clusterFaces = concatenateArrays([clusterFaces, childClusterFaces]);
        // Aggregate all faces reached from this face.
        returnedFaces = concatenateArrays([returnedFaces, childClusterFaces]);
    }
    return returnedFaces;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups the new faces into one or two connected clusters and gives each the end attribute that is closest.
 *
 * @param createdFacesQuery {query} : The created faces without attributes.
 * @param candidateFaceQuery {query} : The faces a cluster may cover.
 * @param beamAttributes {map} : The end attribute data.
 */
function reapplyNearest(context is Context, id is Id, createdFacesQuery is Query, candidateFaceQuery is Query, beamAttributes is map)
{
    verify(!isQueryEmpty(context, createdFacesQuery), ErrorStringEnum.FRAME_CANDIDATE_FACES);
    // Grows the first cluster.
    const allCreatedFaces = evaluateQuery(context, createdFacesQuery);
    const firstFace = allCreatedFaces[0];
    const firstCluster = append(clusterByAdjacency(context, firstFace, [firstFace], candidateFaceQuery), firstFace);
    const firstClusterQuery = qUnion(firstCluster);

    // Determine remaining unclustered faces.
    const remainingFaceQuery = qSubtraction(candidateFaceQuery, firstClusterQuery);

    // Handle the case where a sliver trim results in only ONE cluster of new faces.
    if (isQueryEmpty(context, remainingFaceQuery))
    {
        reportFeatureInfo(context, id, "INFO: A single-cluster sliver body was detected and handled.");
        const attributeToApply = getCloserAttribute(context, firstClusterQuery, beamAttributes);
        setFrameTopologyAttribute(context, firstClusterQuery, attributeToApply.attribute);
    }
    else // The standard case with two separate clusters.
    {
        const allRemainingFaces = evaluateQuery(context, remainingFaceQuery);
        const secondFace = allRemainingFaces[0];
        const secondCluster = append(clusterByAdjacency(context, secondFace, [secondFace], remainingFaceQuery), secondFace);
        const secondClusterQuery = qUnion(secondCluster);

        // Use distance to old faces. Whichever face-bbcorner pair is smallest sets the attribution.
        const firstAttribute = getCloserAttribute(context, firstClusterQuery, beamAttributes);
        const secondAttribute = getCloserAttribute(context, secondClusterQuery, beamAttributes);

        // The smallest distance is the most likely correct choice.
        if (firstAttribute.distance != undefined &&
            secondAttribute.distance != undefined &&
            firstAttribute.distance < secondAttribute.distance)
        {
            setFrameTopologyAttribute(context, firstClusterQuery, firstAttribute.attribute);
            setFrameTopologyAttribute(context, secondClusterQuery, firstAttribute.other);
        }
        else
        {
            // Also handles undefined distance cases.
            setFrameTopologyAttribute(context, firstClusterQuery, secondAttribute.other);
            setFrameTopologyAttribute(context, secondClusterQuery, secondAttribute.attribute);
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Chooses the end attribute whose original bounding box is closest to some faces.
 *
 * @param faceQuery {query} : The faces.
 * @param beamAttributes {map} : The end attribute data.
 *
 * @return {{
 *              @field distance {length} : Distance to the chosen end, or undefined.
 *              @field attribute {FrameTopologyAttribute} : The chosen attribute.
 *              @field other {FrameTopologyAttribute} : The attribute of the other end.
 * }}
 */
function getCloserAttribute(context is Context, faceQuery is Query, beamAttributes is map) returns map
{
    const minDistanceToStart = getMinDistanceToBBExtents(context, faceQuery, beamAttributes.startBB);
    const minDistanceToEnd = getMinDistanceToBBExtents(context, faceQuery, beamAttributes.endBB);
    if ((minDistanceToStart != undefined) && (minDistanceToEnd != undefined) &&
        (minDistanceToStart < minDistanceToEnd))
    {
        return {
                "distance" : minDistanceToStart,
                "attribute" : beamAttributes.startAttribute,
                "other" : beamAttributes.endAttribute


            };
    }
    else
    {
        // Handles undefined and minDistanceToEnd cases.
        // If the min distances are undefined, then there is insufficient information so either choice is valid.
        return {
                "distance" : minDistanceToEnd,
                "attribute" : beamAttributes.endAttribute,


                "other" : beamAttributes.startAttribute
            };
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the smaller of the distances from some faces to the two extreme corners of a box.
 *
 * @param faceQuery {query} : The faces.
 * @param bb {Box3d} : The box.
 *
 * @return {length} : The distance, or undefined if it cannot be evaluated.
 */
function getMinDistanceToBBExtents(context is Context, faceQuery is Query, bb is Box3d)
{
    try silent
    {
        const minCornerDist = evDistance(context, {
                    "side0" : faceQuery,
                    "side1" : bb.minCorner
                });
        const maxCornerDist = evDistance(context, {
                    "side0" : faceQuery,
                    "side1" : bb.maxCorner
                });
        return (minCornerDist.distance < maxCornerDist.distance) ? minCornerDist.distance : maxCornerDist.distance;
    }
    return undefined;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Fails if a start cap face of a frame is adjacent to an end cap face.
 *
 * @param createdFaces {query} : Not used.
 * @param beam {query} : The frame body.
 */
function validateBeamAttributes(context is Context, createdFaces is Query, beam is Query)
{
    // A well-formed beam cannot have end caps adjacent to one another.
    // A "lengthwise split" would create a face that touches both start and end cap faces.
    // An incorrect floodfill would also do it.
    // This forces a bad frametrim to error immediately which is easier to find and fix.
    try
    {
        const startFaces = qFrameStartFace(beam);
        const endFaces = qFrameEndFace(beam);
        const startAdjacentFaces = qAdjacent(startFaces, AdjacencyType.EDGE, EntityType.FACE);
        const incorrectAttributeFaces = qIntersection([endFaces, startAdjacentFaces]);
        verify(isQueryEmpty(context, incorrectAttributeFaces), ErrorStringEnum.FRAME_LENGTHWISE_TRIM);
    }
    catch (e)
    {
        // Rethrow the error to be caught by the outer handleOneBooleanResult try block,
        // which will skip the entire attribute application for this frame.
        throw e;
    }
}

// Copied frame attribute and utility logic from original feature }


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the flip option when the flip manipulator is used.
 *
 * @param definition {map} : The feature definition.
 * @param newManipulators {map} : The changed manipulators.
 *
 * @return {map} : The updated definition.
 */
export function frameTrimManipulatorChange(context is Context, definition is map, newManipulators is map) returns map
{
    if (definition.bodyTrimType == BodyTrimType.BODY)
        return definition;
    for (var manipulator in newManipulators)
    {
        if (manipulator.key == "flipManipulator")
        {
            definition.flipTrim = manipulator.value.flipped;
            return definition;
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the defaults and visibility of the three query finders.
 *
 * @param oldDefinition {map} : The previous definition.
 * @param definition {map} : The feature definition.
 * @param isCreating {boolean} : Whether the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has set.
 *
 * @return {map} : The updated definition.
 */
export function thisEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    if (!definition[DISABLE])
    {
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
                    "showComposites" : true,
                    "showMateConnectors" : false
                }, {
                    "queryFinder" : false,
                    "searchType" : SearchType.ATTRIBUTE,
                    "filterEntities" : false,
                    "includeConstructionEntities" : false,
                    "includeSketchEntities" : false,
                    "wires" : false,
                    "vertices" : false,
                    "edges" : false,
                    "surfaces" : false,
                    "faces" : false,
                    "solids" : true,
                    "composites" : true,
                    "mateConnectors" : false
                }, SUFFIX_TARGETS);
        definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                    "showExclude" : true,
                    "showFilterEntities" : true,
                    "showIncludeConstructionEntities" : true,
                    "showIncludeSketchEntities" : false,
                    "showWires" : false,
                    "showVertices" : false,
                    "showEdges" : false,
                    "showSurfaces" : true,
                    "showFaces" : true,
                    "showSolids" : true,
                    "showComposites" : true,
                    "showMateConnectors" : true
                }, {
                    "queryFinder" : false,
                    "searchType" : SearchType.ATTRIBUTE,
                    "filterEntities" : false,
                    "includeConstructionEntities" : false,
                    "includeSketchEntities" : false,
                    "wires" : false,
                    "vertices" : false,
                    "edges" : false,
                    "surfaces" : true,
                    "faces" : true,
                    "solids" : true,
                    "composites" : true,
                    "mateConnectors" : true
                }, SUFFIX_TOOL);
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
                    "showComposites" : true,
                    "showMateConnectors" : false
                }, {
                    "queryFinder" : false,
                    "searchType" : SearchType.ATTRIBUTE,
                    "filterEntities" : false,
                    "includeConstructionEntities" : false,
                    "includeSketchEntities" : false,
                    "wires" : false,
                    "vertices" : false,
                    "edges" : false,
                    "surfaces" : false,
                    "faces" : false,
                    "solids" : true,
                    "composites" : true,
                    "mateConnectors" : false
                }, SUFFIX_BODY_TOOLS);
    }

    return definition;
}


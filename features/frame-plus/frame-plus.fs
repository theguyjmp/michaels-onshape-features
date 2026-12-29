FeatureScript 2075;
/* Automatically generated version */
// This module is part of the FeatureScript Standard Library and is distributed under the MIT License.
// See the LICENSE tab for the license text.
// Copyright (c) 2013-Present Onshape Inc.

// Imports an icon.
icon::import(path : "83d85820322cedc1f4e5ffad", version : "6cea2c0ac5ec7a013cf4dfe3");

// Imports functions from the Onshape standard library.
import(path : "onshape/std/attributes.fs", version : "2075.0");
import(path : "onshape/std/booleanoperationtype.gen.fs", version : "2075.0");
import(path : "onshape/std/bridgingCurve.fs", version : "2075.0");
import(path : "onshape/std/containers.fs", version : "2075.0");
import(path : "onshape/std/coordSystem.fs", version : "2075.0");
import(path : "onshape/std/curveGeometry.fs", version : "2075.0");
import(path : "onshape/std/error.fs", version : "2075.0");
import(path : "onshape/std/evaluate.fs", version : "2075.0");
import(path : "onshape/std/feature.fs", version : "2075.0");
import(path : "onshape/std/frameAttributes.fs", version : "2075.0");
import(path : "onshape/std/instantiator.fs", version : "2075.0");
import(path : "onshape/std/manipulator.fs", version : "2075.0");
import(path : "onshape/std/path.fs", version : "2075.0");
import(path : "onshape/std/surfaceGeometry.fs", version : "2075.0");
import(path : "onshape/std/tabReferences.fs", version : "2075.0");
import(path : "onshape/std/tagProfile.fs", version : "2075.0");
import(path : "onshape/std/tool.fs", version : "2075.0");
import(path : "onshape/std/topologyUtils.fs", version : "2075.0");
import(path : "onshape/std/transform.fs", version : "2075.0");
import(path : "onshape/std/valueBounds.fs", version : "2075.0");
import(path : "onshape/std/vector.fs", version : "2075.0");

// Exports the frame utilities for features that import this one.
export import(path : "onshape/std/frameUtils.fs", version : "2075.0");

// Bounds of the hidden nine point profile index.
export const FRAME_NINE_POINT_COUNT =
{
            (unitless) : [0, 4, 100]
        }
    as IntegerBoundSpec;

// Index of the center point of the nine points.
export const FRAME_NINE_POINT_CENTER_INDEX = 4;

// In `extendFrames` we pad our frame extrusion length to help avoid non-manifold cases in boolean operations.
const EXTEND_FRAMES_PAD_LENGTH = .1 * millimeter;

// Creates frames from a profile and set of path selections.
annotation {
        "Feature Type Name" : "Frame+",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "frameManipulators",
        "Filter Selector" : "allparts",
        "Editing Logic Function" : "frameEditLogicFunction"
    }
export const framePlus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Profile and path parameters.
        annotation {
                    "Default Purpose" : "ONSHAPE_WELDMENT_PROFILE",
                    "Name" : "Sketch profile",
                    "Filter" : PartStudioItemType.SKETCH,
                    "MaxNumberOfPicks" : 1,
                    "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE
                }
        definition.profileSketch is PartStudioData;

        annotation {
                    "Name" : "Selections",
                    "Description" : "Faces, edges, and vertices that define sweep paths",
                    "Filter" : ((EntityType.FACE && ConstructionObject.NO) || EntityType.EDGE || (EntityType.VERTEX && AllowEdgePoint.NO) || (EntityType.BODY && BodyType.WIRE))
                }
        definition.selections is Query;

        // Orientation and segment parameters.
        annotation { "Name" : "Start orientation" }
        definition.startOrientationBool is boolean;

        annotation { "Group Name" : "Start orientation", "Driving Parameter" : "startOrientationBool", "Collapsed By Default" : false }
        {
            if (definition.startOrientationBool)
            {
                annotation { "Name" : "Start orientation mate", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.startOrientation is Query;
            }
        }

        annotation { "Name" : "Merge tangent segments", "Default" : true }
        definition.mergeTangentSegments is boolean;

        annotation { "Name" : "Angle" }
        isAngle(definition.angle, ANGLE_360_ZERO_DEFAULT_BOUNDS);

        annotation {
                    "Name" : "Mirror across Y axis",
                    "UIHint" : UIHint.OPPOSITE_DIRECTION
                }
        definition.mirrorProfile is boolean;

        // Corner parameters.
        annotation { "Name" : "Default corner type", "UIHint" : UIHint.SHOW_LABEL }
        definition.defaultCornerType is FrameCornerType;

        if (definition.defaultCornerType == FrameCornerType.BUTT || definition.defaultCornerType == FrameCornerType.COPED_BUTT)
        {
            annotation {
                        "Name" : "Flip corner",
                        "UIHint" : UIHint.OPPOSITE_DIRECTION
                    }
            definition.defaultButtFlip is boolean;
        }

        annotation {
                    "Name" : "Corner overrides",
                    "Item name" : "vertex",
                    "Driven query" : "vertex",
                    "Item label template" : "#vertex [#cornerType]"
                }
        definition.cornerOverrides is array;
        for (var corner in definition.cornerOverrides)
        {
            annotation {
                        "Name" : "Vertex",
                        "Filter" : EntityType.VERTEX && ConstructionObject.NO,
                        "MaxNumberOfPicks" : 1,
                        "UIHint" : UIHint.ALWAYS_HIDDEN
                    }
            corner.vertex is Query;

            annotation {
                        "Name" : "Corner type",
                        "UIHint" : UIHint.SHOW_LABEL
                    }
            corner.cornerType is FrameCornerType;

            if (corner.cornerType == FrameCornerType.BUTT || corner.cornerType == FrameCornerType.COPED_BUTT)
            {
                annotation {
                            "Name" : "Flip corner",
                            "UIHint" : UIHint.OPPOSITE_DIRECTION
                        }
                corner.cornerButtFlip is boolean;
            }
        }

        // Trim parameters.
        annotation {
                    "Name" : "Limit frame ends",
                    "Default" : false
                }
        definition.trim is boolean;

        if (definition.trim)
        {
            annotation {
                        "Group Name" : "Trimming",
                        "Collapsed By Default" : false,
                        "Driving Parameter" : "trim"
                    }
            {
                annotation {
                            "Name" : "Faces to trim to",
                            "Description" : "Planes and planar faces to use as trim tools",
                            "Filter" : (EntityType.FACE && GeometryType.PLANE)
                        }
                definition.trimPlanes is Query;

                annotation {
                            "Name" : "Parts to trim to",
                            "Description" : "Parts to use as trim tools",
                            "Filter" : EntityType.BODY && BodyType.SOLID
                        }
                definition.trimBodies is Query;
            }
        }
        annotation { "Name" : "Index", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isInteger(definition.index, FRAME_NINE_POINT_COUNT); // For the points manipulator.
    }
    {
        doFrame(context, id, definition);
    },
    {
            mirrorProfile : false,
            defaultCornerType : FrameCornerType.MITER,
            index : FRAME_NINE_POINT_CENTER_INDEX,
            angle : 0 * degree,
            cornerOverrides : [],
            trim : false,
            mergeTangentSegments : true
        });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Gives a newly added corner override the default corner settings.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 *
 * @return {map} : Returns the updated definition.
 */
export function frameEditLogicFunction(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean) returns map
{
    if (oldDefinition.cornerOverrides != undefined)
    {
        definition = handleNewCornerOverride(context, oldDefinition, definition);
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Writes the angle, profile point and corner flip manipulator values to the definition.
 *
 * @param definition {map} : Feature definition.
 * @param newManipulators {map} : Manipulators that were changed.
 *
 * @return {map} : Returns the updated definition.
 */
export function frameManipulators(context is Context, definition is map, newManipulators is map) returns map
{
    // Reads the angle and point manipulators. Each is skipped if it was not the one changed.
    try silent
    {
        var newAngle is ValueWithUnits = newManipulators["angleManipulator"].angle;
        definition.angle = newAngle;
    }
    try silent
    {
        definition.index = newManipulators["points"].index;
    }
    // Reads the flip manipulator of each corner override.
    for (var i = 0; i < size(definition.cornerOverrides); i += 1)
    {
        if (newManipulators["flip" ~ i] != undefined)
        {
            definition.cornerOverrides[i].cornerButtFlip = newManipulators["flip" ~ i].flipped;
        }
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the profile and topology attributes of a frame segment.
 *
 * @param frame {query} : Frame segment body.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param frameData {map} : Swept faces, swept edges, start face and end face of the segment.
 */
export function setFrameAttributes(context is Context, frame is Query, profileData is map, frameData is map)
{
    setFrameProfileAttribute(context, frame, profileData.profileAttribute);
    setFrameTopologyAttribute(context, frameData.sweptFaces, frameTopologyAttributeForSwept(FrameTopologyType.SWEPT_FACE));
    if (!isQueryEmpty(context, frameData.sweptEdges))
    {
        setFrameTopologyAttribute(context, frameData.sweptEdges, frameTopologyAttributeForSwept(FrameTopologyType.SWEPT_EDGE));
    }
    setFrameTopologyAttribute(context, frameData.startFace, frameTopologyAttributeForCapFace(true, false, false));
    setFrameTopologyAttribute(context, frameData.endFace, frameTopologyAttributeForCapFace(false, false, false));
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Marks the start and end faces of a frame as its terminus faces.
 *
 * @param startFace {query} : Face at the start of the frame.
 * @param endFace {query} : Face at the end of the frame.
 */
export function setFrameTerminusAttributes(context is Context, startFace is Query, endFace is Query)
{
    setFrameTopologyAttribute(context, startFace, frameTopologyAttributeForCapFace(true, true, false));
    setFrameTopologyAttribute(context, endFace, frameTopologyAttributeForCapFace(false, true, false));
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the corner type and flip of a newly added corner override to the defaults.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 *
 * @return {map} : Returns the updated definition.
 */
function handleNewCornerOverride(context is Context, oldDefinition is map, definition is map) returns map
{
    // On joint override creation, set the starting value to the global default.
    const newOverrideSize = size(definition.cornerOverrides);
    const oldOverrideSize = size(oldDefinition.cornerOverrides);
    if (newOverrideSize == oldOverrideSize + 1)
    {
        var newOverride = last(definition.cornerOverrides);
        newOverride.cornerType = definition.defaultCornerType;
        if (isButtCorner(newOverride.cornerType))
        {
            newOverride.cornerButtFlip = definition.defaultButtFlip;
        }
        definition.cornerOverrides[newOverrideSize - 1] = newOverride;
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the frames, trims them, groups tangent segments and deletes the helper bodies.
 *
 * @param definition {map} : Feature definition.
 */
function doFrame(context is Context, id is Id, definition is map)
{
    // Loads the profile and collects the bodies to delete later.
    var bodiesToDelete = new box([]);
    const profileData = getProfile(context, id, definition, bodiesToDelete);

    // Sweeps the frames, using the older method for older feature versions.
    const sweepData = (isAtVersionOrLater(context, FeatureScriptVersionNumber.V1742_STABLE_FRAME_SWEEP))
        ? sweepFrames(context, id, definition, profileData, bodiesToDelete)
        : sweepFrames_PRE_V1742(context, id, definition, profileData, bodiesToDelete);

    // Adds manipulators, trims, groups and cleans up.
    addManipulators(context, id, sweepData.manipulators);
    trimFrame(context, id, definition, sweepData.trimEnds, sweepData.sweepBodies, bodiesToDelete);
    createComposites(context, id, definition.mergeTangentSegments, sweepData.compositeGroups, profileData);
    cleanUpBodies(context, id, bodiesToDelete);
    // Applies the remaining pattern transform when the feature is patterned.
    const remainingTransform = getRemainderPatternTransform(context, { "references" : definition.selections });
    transformResultIfNecessary(context, id, remainingTransform);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups each set of tangent segments into a closed composite part.
 *
 * @param mergeSegments {boolean} : True if tangent segments are to be merged.
 * @param compositeGroups {array} : Maps of segment bodies and their terminus bodies.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 */
function createComposites(context is Context, id is Id, mergeSegments is boolean, compositeGroups is array, profileData is map)
{
    if (!mergeSegments)
    {
        return;
    }
    const createCompositeId = getIncrementingId(id + "compositePart");
    for (var group in compositeGroups)
    {
        // Skip groups of size 1.
        if (size(group.segments) < 2)
        {
            continue;
        }

        const compositeId = createCompositeId();
        opCreateCompositePart(context, compositeId, {
                    "bodies" : qUnion(group.segments),
                    "closed" : true
                });

        // Update composite frame segment terminus attributes.
        const startFaceQuery = qFrameStartFace(group.startTerminus);
        var startFaceAttributes = getFrameTopologyAttribute(context, startFaceQuery);
        startFaceAttributes.isCompositeTerminus = true;
        setFrameTopologyAttribute(context, startFaceQuery, startFaceAttributes);

        // Update end attributes.
        const endFaceQuery = qFrameEndFace(group.endTerminus);
        var endFaceAttributes = getFrameTopologyAttribute(context, endFaceQuery);
        endFaceAttributes.isCompositeTerminus = true;
        setFrameTopologyAttribute(context, endFaceQuery, endFaceAttributes);

        // Set composite body attribute.
        const closedCompositeBodyQuery = qCreatedBy(compositeId, EntityType.BODY)->qCompositePartTypeFilter(CompositePartType.CLOSED);
        setFrameProfileAttribute(context, closedCompositeBodyQuery, profileData.profileAttribute);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Builds the sweep paths and sweeps the frames so that they stay stable while paths are edited.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the trim ends, manipulators, sweep bodies and composite groups.
 */
function sweepFrames(context is Context, topLevelId is Id, definition is map, profileData is map, bodiesToDelete is box) returns map
{
    // Gets the corner overrides and sweep paths.
    verify(!isQueryEmpty(context, definition.selections), ErrorStringEnum.FRAME_SELECT_PATH, { "faultyParameters" : ["selections"] });
    const cornerOverrides = gatherCornerOverrides(context, definition.cornerOverrides);
    const selectionData = createPathsFromSelections(context, topLevelId, definition.selections, bodiesToDelete);

    const frameManipulators = createStableFrameManipulators(context, topLevelId, definition, selectionData.manipulatorEdge, profileData);
    // The points manipulator _must_ succeed because there is no mapping for the points manipulator back to any user-editable field in the UI.
    // Therefore the points manipulator *may* modify the index as required.
    definition.index = frameManipulators.points.index;
    // Immediately display the manipulators before the sweep operation is performed.
    // This guarantees the point and angle manipulator show even in the event of failure.
    // The user thus always has a way to undo the fail state.
    addManipulators(context, topLevelId, frameManipulators);
    // Sweeps each path.
    const sweepData = doStablePaths(context, topLevelId, definition, profileData, cornerOverrides, selectionData.paths, selectionData.stableEdges, bodiesToDelete);

    return {
            "trimEnds" : sweepData.trimEnds,
            "manipulators" : mergeMaps(sweepData.manipulators, frameManipulators),
            "sweepBodies" : sweepData.sweepBodies,
            "compositeGroups" : sweepData.compositeGroups
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the angle and point manipulators on the first selected edge.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param manipulatorEdge {query} : Edge that carries the manipulators.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 *
 * @return {map} : Returns the angle and points manipulators.
 */
function createStableFrameManipulators(context is Context, topLevelId is Id, definition is map, manipulatorEdge is Query, profileData is map) returns map
{
    // Desired behavior is to set the frames manipulator at the middle of the first user-selected swept segment.
    // Due to the heuristic for creating planes the manipulators can lose correct orientation with the frame.
    // Detect this case and use the mid-segment manipulator plane if possible.
    // Otherwise use the start of the manipulator edge which is always correct.
    const manipulatorStart = evaluatePathEdge(context, manipulatorEdge, false, 0);
    const manipulatorMid = evaluatePathEdge(context, manipulatorEdge, false, 0.5);
    const startXDir = getXDirFromHeuristic(manipulatorStart);
    const midXDir = getXDirFromHeuristic(manipulatorMid);
    return tolerantEquals(startXDir, midXDir)
        ? createFrameManipulators(context, topLevelId, definition, manipulatorMid, profileData)
        : createFrameManipulators(context, topLevelId, definition, manipulatorStart, profileData);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps every path and gathers the results.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param paths {array} : Paths to sweep.
 * @param stableEdges {array} : First selected edge of each path.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the trim ends, manipulators, sweep bodies and composite groups.
 */
function doStablePaths(context is Context, topLevelId is Id, definition is map, profileData is map, cornerOverrides is array,
    paths is array, stableEdges is array, bodiesToDelete is box) returns map
{
    const createPathId = getUnstableIncrementingId(topLevelId);

    var allManipulators = {};
    var allTrimEnds = [];
    var allSweepBodies = [];
    var allCompositeGroups = [];
    // Loops through the paths.
    for (var pathIndex = 0; pathIndex < size(paths); pathIndex += 1)
    {
        const path = paths[pathIndex];
        const stableEdge = stableEdges[pathIndex];
        const pathData = doStablePath(context, topLevelId, createPathId(), definition, profileData, cornerOverrides, path, stableEdge, bodiesToDelete);
        // Aggregate data.
        allTrimEnds = concatenateArrays([allTrimEnds, pathData.trimEnds]);
        allSweepBodies = concatenateArrays([allSweepBodies, pathData.sweepBodies]);
        allManipulators = mergeMaps(allManipulators, pathData.manipulators);
        allCompositeGroups = concatenateArrays([allCompositeGroups, pathData.compositeGroups]);
    }

    return {
            "trimEnds" : allTrimEnds,
            "manipulators" : allManipulators,
            "sweepBodies" : allSweepBodies,
            "compositeGroups" : allCompositeGroups
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps one path, starting from its stable edge.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param pathId {Id} : Id for the operations of this path.
 * @param definition {map} : Feature definition.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param path {Path} : Path to sweep.
 * @param stableEdge {map} : First selected edge of the path and its index.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the trim ends, manipulators, sweep bodies and composite groups.
 */
function doStablePath(context is Context, topLevelId is Id, pathId is Id, definition is map, profileData is map,
    cornerOverrides is array, path is Path, stableEdge is map, bodiesToDelete is box) returns map
{
    // A "stable path" is geometrically stable while the user edits the path.
    // If the user selects additional segments, the path can grow but it won't twist or change orientation.
    // This is needed to prevent BEL-179102 (downstream trim fails after editing upstream frames).
    // To achieve this, each frame is "stabilized" around the first selected edge.

    // Case 1: path is closed.
    // Rotate path till stable edge becomes 1st element of the path then sweep as normal.
    if (path.closed)
    {
        const currentIndex = stableEdge.pathIndex;
        verify(currentIndex >= 0, "Can't find manipulator index");
        path.edges = rotateArray(path.edges, -currentIndex);
        path.flipped = rotateArray(path.flipped, -currentIndex);
        return doOneStablePath(context, topLevelId, definition, pathId, profileData, cornerOverrides, path, bodiesToDelete);
    }

    // Case 2: stableEdge is first segment of path.
    // Sweep as normal.
    if (path.edges[0] == stableEdge.edge)
    {
        return doOneStablePath(context, topLevelId, definition, pathId, profileData, cornerOverrides, path, bodiesToDelete);
    }

    // Case 3: stableEdge is intermediate segment along an open path.
    return doSplitPath(context, topLevelId, pathId, definition, profileData, cornerOverrides, path, stableEdge, bodiesToDelete);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps a path from its first edge, sets its attributes and creates its corners.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param pathId {Id} : Id for the operations of this path.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param path {Path} : Path to sweep.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the trim ends, manipulators, sweep bodies and composite groups.
 */
function doOneStablePath(context is Context, topLevelId is Id, definition is map, pathId is Id, profileData is map, cornerOverrides is array, path is Path, bodiesToDelete is box) returns map
{
    const createSweepId = getDisambiguatedIncrementingId(context, pathId);
    const pathData = sweepOnePath(context, topLevelId, createSweepId, definition, profileData, cornerOverrides, path, bodiesToDelete);
    setAttributesOnPath(context, profileData, pathData.sweepData);
    const createCornerId = getIncrementingId(pathId + "corner");
    createCorners(context, topLevelId, createCornerId, pathData.sweepData, pathData.cornerData, bodiesToDelete);
    const compositeGroups = groupTangentSegments(context, pathData.sweepData, pathData.cornerData);

    return {
            "trimEnds" : [pathData.sweepData[0].startFace, last(pathData.sweepData).endFace],
            "manipulators" : pathData.manipulators,
            "sweepBodies" : getSweepBodies(pathData),
            "compositeGroups" : compositeGroups
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups the segments that meet at tangent corners.
 *
 * @param sweepData {array} : Sweep result of each segment in path order.
 * @param cornerData {array} : Data of each corner in path order.
 *
 * @return {array} : Returns maps of segment bodies and their terminus bodies.
 */
function groupTangentSegments(context, sweepData is array, cornerData is array) returns array
{
    const numCorners = size(cornerData);
    const numSegments = size(sweepData);
    const isClosed = (numCorners == numSegments);

    // Create lookup for checking if a beam is ungrouped.
    // The value does not matter. Only key existence is used.
    var ungroupedSegment = {};
    for (var index = 0; index < numSegments; index += 1)
    {
        ungroupedSegment[index] = true;
    }

    var allGroups = [];
    while (size(ungroupedSegment) > 0)
    {
        // This algorithm starts at an index and explores segments before (lower index) and after (higher index)
        // to find the extents of the composite segment group.
        // It also tracks the starting and ending indexes of the composite beam for later attribution.
        const startBeamIndex = getFirstKey(ungroupedSegment);
        var compositeSegments = [];
        var startTerminus;
        var endTerminus;

        // Search lower index to limit.
        var beamIndex = startBeamIndex;
        while (true)
        {
            ungroupedSegment[beamIndex] = undefined;
            compositeSegments = append(compositeSegments, beamIndex);

            var cornerIndex = beamIndex - 1;
            if (cornerIndex < 0)
            {
                // Handles wrap case for closed beams.
                if (isClosed)
                {
                    cornerIndex = numCorners - 1;
                }
                else
                {
                    break;
                }
            }

            if (cornerData[cornerIndex].cornerType == FrameCornerType.TANGENT && ungroupedSegment[cornerIndex] != undefined)
            {
                beamIndex = cornerIndex;
                continue;
            }
            else
            {
                break;
            }
        }
        startTerminus = beamIndex;

        // Search upper indexes.
        beamIndex = startBeamIndex;
        while (true)
        {
            var cornerIndex = beamIndex;
            // The closed path wraparound is handled in the lower index loop so if now encountered just exit.
            if (cornerIndex == numCorners)
            {
                break;
            }

            if (cornerData[cornerIndex].cornerType != FrameCornerType.TANGENT)
            {
                // Not a tangent corner - end of composite segment.
                break;
            }

            beamIndex = (beamIndex + 1) % numSegments;
            if (ungroupedSegment[beamIndex] != undefined)
            {
                // Add to current composite group.
                compositeSegments = append(compositeSegments, beamIndex);
                ungroupedSegment[beamIndex] = undefined;
                continue;
            }
            else
            {
                // Already a part of this composite segment (in event of closed path).
                break;
            }
        }
        endTerminus = beamIndex;

        // Stores the bodies of the group and its two ends.
        const compositeBodies = mapArray(compositeSegments, function(index)
            {
                return sweepData[index].body;
            });
        const currentGroup = {
                "segments" : compositeBodies,
                "startTerminus" : sweepData[startTerminus].body,
                "endTerminus" : sweepData[endTerminus].body
            };
        allGroups = append(allGroups, currentGroup);
    }
    return allGroups;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the first key of a map.
 *
 * @param keys {map} : Map to read.
 *
 * @return {number} : Returns the first key, or undefined if the map is empty.
 */
function getFirstKey(keys is map)
{
    for (var k, _ in keys)
    {
        return k;
    }
    return undefined;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps an open path forward and backward from a stable edge in the middle of it.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param pathId {Id} : Id for the operations of this path.
 * @param definition {map} : Feature definition.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param path {Path} : Path to sweep.
 * @param stableEdge {map} : First selected edge of the path and its index.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the trim ends, manipulators, sweep bodies and composite groups.
 */
function doSplitPath(context is Context, topLevelId is Id, pathId is Id, definition is map, profileData is map, cornerOverrides is array, path is Path, stableEdge is map, bodiesToDelete is box) returns map
{
    // 1. The path is split into a frontPath and a backPath, both starting at the stable edge start.
    // frontPath is subpath [stableEdge.pathIndex, last segment of path).
    // backPath is subpath [0, stableEdge.pathIndex).
    // 2. Sweep frontPath as normal.
    // 3. Sweep backPath in reverse from first face of frontPath.
    // 4. Fix up attribution so frame appears as if it was swept from start to finish segment.
    const splitPaths = splitPathAtEdge(path, stableEdge);
    const createSweepId = getDisambiguatedIncrementingId(context, pathId);

    const frontPathData = sweepOnePath(context, topLevelId, createSweepId, definition, profileData, cornerOverrides, splitPaths.frontPath, bodiesToDelete);

    // Sets the attributes of the forward segments.
    for (var sweepData in frontPathData.sweepData)
    {
        const frameData = getFrameData(context, sweepData.id, sweepData);
        setFrameAttributes(context, qCreatedBy(sweepData.id, EntityType.BODY), profileData, frameData);
    }

    // Backpath sweep is complicated.
    // The backpath is swept from some intermediate segment "backward" to its end.
    // This then requires some manual reorganization of the attribution to make the beam appear to be swept in one continuous sequence.
    const backPath = splitPaths.backPath;
    // The backPath needs a starting face and direction.
    const previousFace = frontPathData.sweepData[0].startFace;
    var previousEdgeEnd = evaluatePathEdge(context, stableEdge.edge, false, 0);
    previousEdgeEnd.direction = -previousEdgeEnd.direction;
    var backPathSweepData = sweepContinuingPath(context, definition, createSweepId, backPath.edges, backPath.flipped, previousEdgeEnd, previousFace, cornerOverrides, profileData, bodiesToDelete);
    // Because the backPath was swept backward, swap the attribution on the ends.
    for (var sweepData in backPathSweepData.sweepData)
    {
        var frameData = getFrameData(context, sweepData.id, sweepData);
        const temp = frameData.endFace;
        frameData.endFace = frameData.startFace;
        frameData.startFace = temp;
        setFrameAttributes(context, qCreatedBy(sweepData.id, EntityType.BODY), profileData, frameData);
    }

    // The last face of the last element of the backpath is the 'start' of the frame.
    setFrameTerminusAttributes(context, last(backPathSweepData.sweepData).endFace, last(frontPathData.sweepData).endFace);

    // The createCorners function requires the 'previous face', so insert it at the front of the array here.
    const tempBackSweepData = concatenateArrays([
                [{ "endFace" : frontPathData.sweepData[0].startFace }],
                backPathSweepData.sweepData]);
    const createCornerId = getIncrementingId(pathId + "corner");
    createCorners(context, topLevelId, createCornerId, frontPathData.sweepData, frontPathData.cornerData, bodiesToDelete);
    createCorners(context, topLevelId, createCornerId, tempBackSweepData, backPathSweepData.cornerData, bodiesToDelete);
    // To create composite groups, the cornerData and sweepPath data need to be ordered correctly.
    const totalPathSweepData = concatenateArrays([reverse(backPathSweepData.sweepData), frontPathData.sweepData]);
    const totalPathCornerData = concatenateArrays([reverse(backPathSweepData.cornerData), frontPathData.cornerData]);
    const compositeGroups = groupTangentSegments(context, totalPathSweepData, totalPathCornerData);

    // Versioned bugfix: Selecting wrong trim ends during frame trims.
    const trimEnds = isAtVersionOrLater(context, FeatureScriptVersionNumber.V1770_TRIM_END_FIX)
        ? [last(backPathSweepData.sweepData).endFace, last(frontPathData.sweepData).endFace]
        : [previousFace, last(frontPathData.sweepData).endFace];

    return {
            "trimEnds" : trimEnds,
            "manipulators" : mergeMaps(frontPathData.manipulators, backPathSweepData.manipulators),
            "sweepBodies" : concatenateArrays([getSweepBodies(frontPathData), backPathSweepData.sweepBodies]),
            "compositeGroups" : compositeGroups
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps every edge of a path in order and adds the closing corner of a closed path.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param createSweepId {function} : Returns the sweep id of an edge.
 * @param definition {map} : Feature definition.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param path {Path} : Path to sweep.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the sweep data, corner data and manipulators.
 */
function sweepOnePath(context is Context, topLevelId is Id, createSweepId is function, definition is map, profileData is map, cornerOverrides is array, path is Path, bodiesToDelete is box) returns map
{
    // Sweep start edge.
    var sweepData = [];
    const startEdgeSweepData = sweepStartingEdge(context, definition, createSweepId(path.edges[0]), path, profileData, bodiesToDelete);
    sweepData = append(sweepData, startEdgeSweepData);
    const previousEdgeEnd = evaluatePathEdge(context, path.edges[0], path.flipped[0], 1);
    const previousFace = startEdgeSweepData.endFace;

    // Sweep continuing edges.
    const continuingEdges = subArray(path.edges, 1, size(path.edges));
    const continuingFlips = subArray(path.flipped, 1, size(path.flipped));
    const continuingData = sweepContinuingPath(context, definition, createSweepId, continuingEdges, continuingFlips, previousEdgeEnd, previousFace, cornerOverrides, profileData, bodiesToDelete);
    sweepData = concatenateArrays([sweepData, continuingData.sweepData]);
    var manipulators = continuingData.manipulators;
    var cornerData = continuingData.cornerData;

    // Adds the corner between the last and first segments.
    if (path.closed)
    {
        const closedLoopCornerData = handleCornerForClosedLoop(context, definition, cornerOverrides, sweepData, path, size(path.edges) - 1);
        manipulators = updateManipulators(manipulators, closedLoopCornerData.manipulator);
        cornerData = updateCornerData(cornerData, closedLoopCornerData);
    }

    return {
            "sweepData" : sweepData,
            "cornerData" : cornerData,
            "manipulators" : manipulators
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps a chain of edges, each from the end face of the segment before it.
 *
 * @param definition {map} : Feature definition.
 * @param createSweepId {function} : Returns the sweep id of an edge.
 * @param edges {array} : Edges to sweep.
 * @param flips {array} : Direction flag of each edge.
 * @param previousEdgeEnd {Line} : Tangent line at the end of the previous edge.
 * @param previousFace {query} : End face of the previous segment.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the sweep data, corner data, manipulators and sweep bodies.
 */
function sweepContinuingPath(context is Context, definition is map, createSweepId is function, edges is array, flips is array,
    previousEdgeEnd is Line, previousFace is Query, cornerOverrides is array, profileData is map, bodiesToDelete is box) returns map
{
    verify(size(edges) == size(flips), "Bad path data");

    var sweepData = [];
    var cornerData = [];
    var manipulators = {};
    var sweepBodies = [];

    // Loops through the edges.
    for (var index = 0; index < size(edges); index += 1)
    {
        const edge = edges[index];
        const flipped = flips[index];
        const edgeStart = evaluatePathEdge(context, edge, flipped, 0);
        const currentEdgeData = sweepContinuingEdge(context, definition, createSweepId(edge), edge, edgeStart, previousEdgeEnd, previousFace, cornerOverrides, profileData, bodiesToDelete);
        previousEdgeEnd = evaluatePathEdge(context, edge, flipped, 1);
        previousFace = currentEdgeData.sweepData.endFace;
        // Gathers the results.
        sweepData = append(sweepData, currentEdgeData.sweepData);
        cornerData = append(cornerData, currentEdgeData.cornerData);
        manipulators = updateManipulators(manipulators, currentEdgeData.cornerData.manipulator);
        sweepBodies = append(sweepBodies, currentEdgeData.sweepData.body);
    }

    return {
            "sweepData" : sweepData,
            "cornerData" : cornerData,
            "manipulators" : manipulators,
            "sweepBodies" : sweepBodies
        };
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps the profile along the first edge of a path.
 *
 * @param definition {map} : Feature definition.
 * @param edgeId {Id} : Id for the operations of this edge.
 * @param edgePath {Path} : Path whose first edge is swept.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the sweep id, start face, end face and body.
 */
function sweepStartingEdge(context is Context, definition is map, edgeId is Id, edgePath is Path, profileData is map, bodiesToDelete is box) returns map
{
    const edge = edgePath.edges[0]; // By definition the starting edge has index 0.
    const edgeLine = evaluatePathEdge(context, edge, edgePath.flipped[0], 0);

    // Uses the plane at the edge start, or the start orientation mate connector.
    var planeAtEdgeStart = getPlaneAtLineStart(edgeLine);

    if (definition.startOrientationBool)
    {
        definition.startOrientation = makeRobustQuery(context, definition.startOrientation);

        const startCsys = evMateConnector(context, {
                    "mateConnector" : definition.startOrientation
                });

        planeAtEdgeStart = plane(startCsys);
    }

    // Places a copy of the profile at the start of the edge.
    const profilePlane = getProfilePlane(profileData, definition);
    const mirrorAndAngleTransform = getMirrorAndAngleTransform(definition.mirrorProfile, edgeLine, planeAtEdgeStart, definition.angle);
    const profileTransform = mirrorAndAngleTransform * transform(profilePlane, planeAtEdgeStart);

    const profileId = edgeId + "profile";
    opPattern(context, profileId, {
                "entities" : profileData.profileBody,
                "transforms" : [profileTransform],
                "instanceNames" : ["1"]
            });

    // Sweeps the profile copy.
    cleanUpAtEndOfFeature(bodiesToDelete, qCreatedBy(profileId, EntityType.BODY));
    const sweepId = edgeId + "sweep";
    const sweepData = sweepOneEdge(context, sweepId, qCreatedBy(profileId, EntityType.FACE), edge);
    return sweepData;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps one edge using a copy of the previous end face as the profile.
 *
 * @param definition {map} : Feature definition.
 * @param edgeId {Id} : Id for the operations of this edge.
 * @param edge {query} : Edge to sweep.
 * @param edgeStart {Line} : Tangent line at the start of the edge.
 * @param previousEdgeEnd {Line} : Tangent line at the end of the previous edge.
 * @param previousFace {query} : End face of the previous segment.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the sweep data and corner data.
 */
function sweepContinuingEdge(context, definition, edgeId, edge is Query, edgeStart is Line, previousEdgeEnd is Line, previousFace, cornerOverrides is array, profileData is map, bodiesToDelete is box)
{
    // Copies the previous end face and moves it to the start of this edge.
    opExtractSurface(context, edgeId + "extract", { "faces" : previousFace });
    const extractedBody = qCreatedBy(edgeId + "extract", EntityType.BODY);
    cleanUpAtEndOfFeature(bodiesToDelete, extractedBody);
    const sweepProfileTransform = transform(line(previousEdgeEnd.origin, previousEdgeEnd.direction), line(edgeStart.origin,
            edgeStart.direction));

    const profileId = edgeId + "profile";
    opTransform(context, profileId, {
                "bodies" : extractedBody,
                "transform" : sweepProfileTransform
            });
    cleanUpAtEndOfFeature(bodiesToDelete, qCreatedBy(profileId, EntityType.BODY));
    // Gets the corner data and sweeps the face.
    const faceToSweep = qOwnedByBody(extractedBody, EntityType.FACE);
    const cornerData = getCurrentCornerData(context, previousEdgeEnd, edgeStart, cornerOverrides, definition, faceToSweep, previousFace);
    const sweepId = edgeId + "sweep";
    const sweepData = sweepOneEdge(context, sweepId, faceToSweep, edge);
    return {
            "sweepData" : sweepData,
            "cornerData" : cornerData
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Splits an open path at an edge into a front path and a reversed back path.
 *
 * @param path {Path} : Open path to split.
 * @param stableEdge {map} : Edge to split at, with its path index.
 *
 * @return {map} : Returns the front path and back path.
 */
function splitPathAtEdge(path is Path, stableEdge is map) returns map
{
    // Split the path into two paths.
    // This creates two paths that both start at the start point of the path edge.
    // backPath: edges from the first up to the split index.
    // frontPath: edges from the split index to the last.
    // backPath is then reversed.
    const pathLength = size(path.edges);
    verify(pathLength > 0, "Can't split a zero length path");
    verify(!path.closed, "Can't split a closed path");
    const splitIndex = stableEdge.pathIndex;
    var backPath = {
            "edges" : subArray(path.edges, 0, splitIndex),
            "flipped" : subArray(path.flipped, 0, splitIndex),
            "closed" : false
        } as Path;
    backPath = reverse(backPath);

    const frontPath = {
                "edges" : subArray(path.edges, splitIndex, pathLength),
                "flipped" : subArray(path.flipped, splitIndex, pathLength),
                "closed" : false
            } as Path;

    return {
            "frontPath" : frontPath,
            "backPath" : backPath
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the angle manipulator and the profile points manipulator.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param manipulatorLine {Line} : Tangent line that places the manipulators.
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 *
 * @return {map} : Returns the angle and points manipulators.
 */
function createFrameManipulators(context is Context, topLevelId is Id, definition is map, manipulatorLine is Line, profileData is map) returns map
{
    var manipulatorPlane = getPlaneAtLineStart(manipulatorLine);

    // The manipulator plane "x" is the base of the manipulator widget so we do not want to "rotate" the manipulator plane.
    // We also want to keep the "y" axis in the same direction after the flip so that the "drag" behaves properly.
    // To achieve both requirements with a mirrored profile we reverse both the X and Z axis.
    if (definition.mirrorProfile)
    {
        manipulatorPlane = plane(manipulatorPlane.origin, -manipulatorPlane.normal, -manipulatorPlane.x);
    }

    // Creates the angle manipulator and the points manipulator.
    const angleManipulator = angularManipulator({
                "primaryParameterId" : "angle",
                "axisOrigin" : manipulatorPlane.origin,
                "axisDirection" : manipulatorPlane.normal,
                "angle" : definition.angle,
                "minValue" : 0 * degree,
                "maxValue" : 360 * degree,
                "rotationOrigin" : manipulatorPlane.origin + manipulatorPlane.x * profileData.pointsManipulatorData.halfExtents[0] * 2
            });

    const pointsManipulator = createPointsManipulator(context, topLevelId, definition.index, profileData, manipulatorPlane, definition.angle);

    return { "angleManipulator" : angleManipulator, "points" : pointsManipulator };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the profile plane with its origin moved to the selected profile point.
 *
 * @param profileData {map} : Profile body, plane, attribute and manipulator data.
 * @param definition {map} : Feature definition.
 *
 * @return {Plane} : Returns the profile plane.
 */
function getProfilePlane(profileData is map, definition is map) returns Plane
{
    const profilePlaneOrigin = profileData.pointsManipulatorData.center + profileData.pointsManipulatorData.offset[definition.index];
    const profilePlaneInWorld = plane(planeToWorld(profileData.profilePlane, vector(profilePlaneOrigin[0], profilePlaneOrigin[1])), profileData.profilePlane.normal, profileData.profilePlane.x);
    return profilePlaneInWorld;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the tangent line of a path edge in the direction of the path.
 *
 * @param edge {query} : Edge to evaluate.
 * @param isFlipped {boolean} : True if the path runs against the edge.
 * @param parameter {number} : Position along the path edge, from 0 to 1.
 *
 * @return {Line} : Returns the tangent line.
 */
function evaluatePathEdge(context is Context, edge is Query, isFlipped is boolean, parameter is number) returns Line
{
    parameter = isFlipped ? 1 - parameter : parameter;
    verify(parameter >= 0 && parameter <= 1, ErrorStringEnum.FRAME_BAD_PATH);

    var edgeLine;
    try
    {
        edgeLine = evEdgeTangentLine(context, {
                    "edge" : edge,
                    "parameter" : parameter
                });
        edgeLine.direction = isFlipped ? -edgeLine.direction : edgeLine.direction;
    }
    catch
    {
        throw regenError(ErrorStringEnum.FRAME_BAD_PATH, edge);
    }
    return edgeLine;
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the tangent line of the edge at an index of a path.
 *
 * @param path {Path} : Path to evaluate.
 * @param edgeIndex {number} : Index of the edge.
 * @param parameter {number} : Position along the edge, from 0 to 1.
 *
 * @return {Line} : Returns the tangent line.
 */
function evaluatePathEdgeFromIndex(context is Context, path is Path, edgeIndex is number, parameter is number) returns Line
{
    const edge = path.edges[edgeIndex];
    const isFlipped = path.flipped[edgeIndex];
    return evaluatePathEdge(context, edge, isFlipped, parameter);
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the transform that rotates and optionally mirrors the profile about the path.
 *
 * @param mirrorProfile {boolean} : True to mirror the profile.
 * @param edgeLine {Line} : Tangent line at the edge start.
 * @param planeAtEdgeStart {Plane} : Profile plane at the edge start.
 * @param angle {angle} : Rotation of the profile.
 *
 * @return {Transform} : Returns the transform.
 */
function getMirrorAndAngleTransform(mirrorProfile is boolean, edgeLine is Line, planeAtEdgeStart is Plane, angle is ValueWithUnits) returns Transform
{
    if (mirrorProfile)
    {
        // The desired behavior is to mirror the profile sketch across its Y-axis.
        // But to keep the "twist" direction correct, we also negate the angle.
        const mirrorPlane = plane(edgeLine.origin, planeAtEdgeStart.x);
        return rotationAround(edgeLine, -angle) * mirrorAcross(mirrorPlane);
    }
    else
    {
        return rotationAround(edgeLine, angle);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps a face along an edge.
 *
 * @param sweepId {Id} : Id of the sweep.
 * @param face {query} : Profile face.
 * @param edge {query} : Path edge.
 *
 * @return {map} : Returns the sweep id, start face, end face and body.
 */
function sweepOneEdge(context is Context, sweepId is Id, face is Query, edge is Query) returns map
{
    try silent
    {
        opSweep(context, sweepId, { "profiles" : face, "path" : edge });
    }
    catch
    {
        throw regenError(ErrorStringEnum.FRAME_SWEEP_FAILED, edge);
    }

    // Gets the cap faces of the sweep.
    const startFaceQuery = qCapEntity(sweepId, CapType.START, EntityType.FACE);
    const endFaceQuery = qCapEntity(sweepId, CapType.END, EntityType.FACE);
    verify(!isQueryEmpty(context, startFaceQuery) && !isQueryEmpty(context, endFaceQuery),
        ErrorStringEnum.FRAME_CANDIDATE_FACES, { "entities" : edge });

    const sweepData = {
            "id" : sweepId,
            "startFace" : startFaceQuery,
            "endFace" : endFaceQuery,
            "body" : qCreatedBy(sweepId, EntityType.BODY)
        };

    return sweepData;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the data of the closing corner when an edge is the last of a closed path.
 *
 * @param definition {map} : Feature definition.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param sweepData {array} : Sweep result of each segment.
 * @param edgePath {Path} : Swept path.
 * @param edgeIndex {number} : Index of the edge.
 *
 * @return {map} : Returns the corner data, or an empty map.
 */
function handleCornerForClosedLoop(context is Context, definition is map, cornerOverrides is array, sweepData is array,
    edgePath is Path, edgeIndex is number) returns map
{
    if (edgePath.closed && size(edgePath.edges) - 1 == edgeIndex)
    {
        return createAdditionalCornerForClosedLoop(context, definition, cornerOverrides, sweepData, edgePath, edgeIndex);
    }
    else
    {
        return {};
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the data of the corner between the last and first edges of a path.
 *
 * @param definition {map} : Feature definition.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param sweepData {array} : Sweep result of each segment.
 * @param edgePath {Path} : Swept path.
 * @param edgeIndex {number} : Index of the last edge.
 *
 * @return {map} : Returns the corner data.
 */
function createAdditionalCornerForClosedLoop(context is Context, definition is map, cornerOverrides is array,
    sweepData is array, edgePath is Path, edgeIndex is number) returns map
{
    const prevEdgeEnd = evaluatePathEdgeFromIndex(context, edgePath, edgeIndex, 1);
    const lineAtStart = evaluatePathEdgeFromIndex(context, edgePath, 0, 0);
    return getCurrentCornerData(context, prevEdgeEnd, lineAtStart, cornerOverrides, definition, sweepData[0].startFace, sweepData[edgeIndex].endFace);
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Merges new manipulators into a map of manipulators.
 *
 * @param manipulators {map} : Manipulators gathered so far.
 * @param currentManipulators {map} : Manipulators to add, which may be undefined.
 *
 * @return {map} : Returns the merged map.
 */
function updateManipulators(manipulators is map, currentManipulators) returns map
{
    if (currentManipulators != undefined)
    {
        return mergeMaps(manipulators, currentManipulators);
    }
    else
    {
        return manipulators;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Appends corner data to an array unless the data is empty.
 *
 * @param cornerData {array} : Corner data gathered so far.
 * @param currentCornerData {map} : Corner data to add.
 *
 * @return {array} : Returns the array.
 */
function updateCornerData(cornerData is array, currentCornerData is map) returns array
{
    if (currentCornerData != {})
    {
        return append(cornerData, currentCornerData);
    }
    else
    {
        return cornerData;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds bodies to the box of bodies that are deleted at the very end of the frame feature.
 *
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 * @param bodies {query} : Bodies to delete.
 */
function cleanUpAtEndOfFeature(bodiesToDelete is box, bodies is Query)
{
    bodiesToDelete[] = append(bodiesToDelete[], bodies);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Deletes the collected helper bodies at the end of the feature.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 */
function cleanUpBodies(context is Context, topLevelId is Id, bodiesToDelete is box)
{
    if (bodiesToDelete[] != [])
    {
        opDeleteBodies(context, topLevelId + "cleanup", { "entities" : qUnion(bodiesToDelete[]) });
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Trims the frames to the selected planes and bodies when trimming is on.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : Feature definition.
 * @param trimEnds {array} : Open end faces of the frames.
 * @param sweepBodies {array} : Swept frame bodies.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 */
function trimFrame(context is Context, topLevelId is Id, definition is map, trimEnds is array, sweepBodies is array,
    bodiesToDelete is box)
{
    if (definition.trim)
    {
        const trimData = preprocessForTrim(context, topLevelId, definition, trimEnds, sweepBodies);
        extendFrames(context, topLevelId, trimData.capFaceToToolBodies);
        trimFramesByPlanes(context, topLevelId, trimData.capFaceToTrimPlane);
        trimFramesByBodies(context, topLevelId, trimData.frameToTrimFrameData, bodiesToDelete);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the collisions between the frame ends and the trim tools and sorts them by frame and end.
 *
 * @param definition {map} : Feature definition.
 * @param trimEnds {array} : Open end faces of the frames.
 * @param sweepBodies {array} : Swept frame bodies.
 *
 * @return {map} : Returns the cap faces with their trim planes, the frames with their trim bodies and the cap faces to extend.
 */
function preprocessForTrim(context is Context, id is Id, definition is map, trimEnds is array, sweepBodies is array) returns map
{
    // Finds and groups the collisions.
    const collisions = getTrimCandidates(context, definition.trimPlanes, definition.trimBodies, trimEnds, sweepBodies);
    const collisionData = isAtVersionOrLater(context, FeatureScriptVersionNumber.V2057_FRAME_TRIM_GROUP_BY_TRANSIENT_QUERY)
        ? groupCollisionResults(context, collisions)
        : groupCollisionResults_PRE_2057(context, collisions);

    var capFaceToToolBodies = collisionData.capFaceToToolBodies;
    const framesToBodies = collisionData.framesToBodies;

    var capFaceToTrimPlane = {};
    var frameToTrimFrameData = {};
    // Sorts the tools of each frame by the end they trim.
    for (var entry in framesToBodies)
    {
        const target = entry.key;
        const tools = entry.value;
        // Gets the trimmable ends of frames. A cap face is trimmable if it is an open end of a frame (not at a corner).
        const capFaces = getTrimmableCapFaces(context, target, trimEnds);
        const toolsPerSide = groupToolsPerSide(context, capFaces, tools);

        // Process plane selections.
        for (var side in ["start", "end"])
        {
            if (isQueryEmpty(context, toolsPerSide[side]))
            {
                continue;
            }

            var trimPlanesQ = qIntersection([qOwnedByBody(toolsPerSide[side], EntityType.FACE), definition.trimPlanes]);
            var trimPlanes = evaluateQuery(context, trimPlanesQ);
            if (trimPlanes == [])
            {
                continue;
            }

            if (foundMultiplePlanes(context, trimPlanes))
            {
                setErrorEntities(context, id, { "entities" : qOwnerBody(target) });
                reportFeatureWarning(context, id, ErrorStringEnum.FRAME_MULTIPLE_TRIM_PLANES);
                capFaceToToolBodies[capFaces[side]] = undefined; // Skip extending.
            }
            else
            {
                const trackedCapFace = qUnion([capFaces[side], startTracking(context, capFaces[side])]);
                capFaceToTrimPlane[trackedCapFace] = trimPlanes[0];
            }
        }

        // The "target" body queries are dependent on cap faces which may get replaced as part of the plane trim.
        // Operations ahead of a boolean trim would not invalidate a transient bodyId (face extension uses opMoveFace, and trimToPlane uses opReplaceFace),
        // but the most robust solution is a robust query.
        const robustTarget = makeRobustQuery(context, target);
        frameToTrimFrameData[robustTarget] = {
                "startFrames" : qIntersection([toolsPerSide.start, definition.trimBodies]),
                "endFrames" : qIntersection([toolsPerSide.end, definition.trimBodies])
            };
    }

    return {
            "capFaceToTrimPlane" : capFaceToTrimPlane,
            "frameToTrimFrameData" : frameToTrimFrameData,
            "capFaceToToolBodies" : capFaceToToolBodies
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups collisions by cap face and by frame body.
 *
 * @param collisions {array} : Collisions between frames and tools.
 *
 * @return {map} : Returns the tools of each cap face and the tools of each frame.
 */
function groupCollisionResults(context is Context, collisions is array) returns map
{
    var capFaceToToolBodies = {};
    var framesToBodies = {};

    for (var collision in collisions)
    {
        // If cap faces are trimmed, we will extend their beam end to improve trimming.
        if (isFrameCapFace(context, collision.target))
        {
            capFaceToToolBodies = insertIntoMapOfArrays(capFaceToToolBodies, collision.target, collision.toolBody);
        }

        // Collect only collisions with overlapping volume and ignore adjacency or containment collisions.
        if (collision["type"] == ClashType.INTERFERE)
        {
            // Many of these collision records are between frame segment swept faces and tool bodies (and faces).
            // Downstream trim processing only requires a map between frame segment bodies and colliding tools.
            // Evaluating the query to get a transient query to the frame segment substantially reduces the number of
            // collision pairs to be subsequently sorted.
            const frameSegmentBodyQuery = qOwnerBody(collision.targetBody);
            const frameSegmentTransientQueries = evaluateQuery(context, frameSegmentBodyQuery);
            if (frameSegmentTransientQueries != [])
            {
                const frameSegmentTransientQuery = frameSegmentTransientQueries[0];
                framesToBodies = insertIntoMapOfArrays(framesToBodies, frameSegmentTransientQuery, collision.toolBody);
            }
        }
    }

    return
    {
            "capFaceToToolBodies" : capFaceToToolBodies,
            "framesToBodies" : framesToBodies
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Trims cap faces to their planes by replacing them.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param capFaceToTrimPlane {map} : Map of cap faces to planar trim faces.
 */
function trimFramesByPlanes(context is Context, topLevelId is Id, capFaceToTrimPlane is map)
{
    const trimId = getUnstableIncrementingId(topLevelId + "planeTrim");
    // Loops through the cap faces.
    for (var entry in capFaceToTrimPlane)
    {
        const trimPlane = evPlane(context, { "face" : entry.value });
        const capFacePlane = evPlane(context, { "face" : entry.key });

        // Using replace face instead of split keeps startFace/endFace attributes intact which are needed for cutlist.
        try silent
        {
            opReplaceFace(context, trimId(), {
                        "replaceFaces" : entry.key,
                        "templateFace" : entry.value,
                        "oppositeSense" : dot(trimPlane.normal, capFacePlane.normal) < -TOLERANCE.zeroLength
                    });
        }
        catch
        {
            throw regenError(ErrorStringEnum.FRAME_TRIM_FAILED, qOwnerBody(entry.key));
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Trims both ends of each frame with its trim bodies.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param frameToTrimData {map} : Map of frames to their start and end trim bodies.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 */
function trimFramesByBodies(context is Context, topLevelId is Id, frameToTrimData is map, bodiesToDelete is box)
{
    // A note on the trim and tracking logic.
    // A boolean subtraction operation may produce multiple bodies.
    // Parasolid arbitrarily calls one of these bodies the 'old body'. The 'new' bodies receive new ids.
    // If there are attributes on the 'old body' they are preserved, but lost on any 'new bodies',
    // so we can not use the original target as the body to preserve.
    // The strategy we employ is:
    // Get the attributes we will lose during the trim.
    // Track the beam end that is not being trimmed.
    // Perform the trim.
    // Find the body that owns the tracked preserved face.
    // Delete the other bodies.
    // Reapply the trimmed attributes to any newly created faces.
    // Our trims may change the beam detid so we have to pass back the 'new' target.
    const trimId = getUnstableIncrementingId(topLevelId + "trimFrame");
    for (var entry in frameToTrimData)
    {
        // BEL-172580: Ended trims fail for circular tools.
        const trimData = entry.value;
        var target = entry.key;
        // Trim the "start" of the beam.
        target = doOneEndTrim(context, topLevelId, trimId(), target, trimData.startFrames, true, bodiesToDelete);
        // Trim the "end" of the beam.
        doOneEndTrim(context, topLevelId, trimId(), target, trimData.endFrames, false, bodiesToDelete);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Trims one end of a frame, keeping the body that holds the other end.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param trimId {Id} : Id of the boolean operation.
 * @param target {query} : Frame segment body.
 * @param tools {query} : Bodies to subtract.
 * @param isStart {boolean} : True to trim the start, false to trim the end.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {query} : Returns the remaining frame body.
 */
function doOneEndTrim(context is Context, topLevelId is Id, trimId is Id, target is Query, tools is Query,
    isStart is boolean, bodiesToDelete is box) returns Query
{
    // NB: In typical operation, the target will resolve to at least one body so cutFaceQuery will resolve.
    // The `extendFrames` and `trimByPlanes` actions both precede `doOneEndTrim` and may affect cap faces
    // but they use attribute-preserving functions. The `target` frame segment here is a robustQuery to the body itself
    // and should be unaffected by intermediate modifications.

    if (isQueryEmpty(context, tools) || isQueryEmpty(context, target))
    {
        // Nothing to trim - return original body.
        return target;
    }

    // qUnion handles cases where the trimmed end is not entirely removed (coped joints, partial trim, etc.).
    const trackedTarget = qUnion(target, startTracking(context, target));

    // Picks the face that is cut and the face that is kept.
    var keptFaceQuery;
    var cutFaceQuery;
    if (isStart)
    {
        cutFaceQuery = qFrameStartFace(target);
        keptFaceQuery = qFrameEndFace(target);
    }
    else
    {
        cutFaceQuery = qFrameEndFace(target);
        keptFaceQuery = qFrameStartFace(target);
    }

    // Body will not survive trim operation so we evaluate the keptFaceQuery now.
    const attributesToReapply = getFrameTopologyAttribute(context, cutFaceQuery);
    const keptFace = evaluateQuery(context, keptFaceQuery);

    verify(keptFace != [], ErrorStringEnum.FRAME_TRIM_FAILED, { "entities" : target });
    // Trims, then keeps the body of the preserved face and marks the rest for deletion.
    doTrim(context, topLevelId, trimId, target, tools);
    const keptBody = qOwnerBody(keptFace[0]);
    const leftOverBodies = evaluateQuery(context, qSubtraction(trackedTarget, keptBody));
    cleanUpAtEndOfFeature(bodiesToDelete, qUnion(leftOverBodies));
    reapplyAttributes(context, keptBody, attributesToReapply);
    return keptBody;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Subtracts the tools from a frame and keeps the tools.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param trimId {Id} : Id of the boolean operation.
 * @param target {query} : Frame segment body.
 * @param tools {query} : Bodies to subtract.
 */
function doTrim(context is Context, topLevelId is Id, trimId is Id, target is Query, tools is Query)
{
    callSubfeatureAndProcessStatus(topLevelId, opBoolean, context, trimId, {
                "tools" : tools,
                "targets" : target,
                "keepTools" : true,
                "operationType" : BooleanOperationType.SUBTRACTION
            }, {
                "overrideStatus" : ErrorStringEnum.FRAME_TRIM_FAILED,
                "propagateErrorDisplay" : true,
                "additionalErrorEntities" : qUnion([tools, target])
            });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Gives the new faces of a trimmed frame the cap attribute if a start or end face was removed.
 *
 * @param bodyToPreserve {query} : Trimmed frame body.
 * @param attributesToReapply {FrameTopologyAttribute} : Attribute of the face that was cut.
 */
function reapplyAttributes(context is Context, bodyToPreserve is Query, attributesToReapply is FrameTopologyAttribute)
{
    // Only reapply attributes to newly created faces if the trim operation removed ALL the original start or end faces.
    const oldStartFaces = qFrameStartFace(bodyToPreserve);
    const oldEndFaces = qFrameEndFace(bodyToPreserve);
    if (isQueryEmpty(context, oldStartFaces) || isQueryEmpty(context, oldEndFaces))
    {
        const facesWithAttributes = qFrameAllFaces(bodyToPreserve);
        const allFaces = qOwnedByBody(bodyToPreserve, EntityType.FACE);
        const newFaces = qSubtraction(allFaces, facesWithAttributes);
        setFrameTopologyAttribute(context, newFaces, attributesToReapply);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the collisions of the frames with the trim planes and trim bodies.
 *
 * @param trimPlanes {query} : Planes and planar faces to trim to.
 * @param trimBodies {query} : Parts to trim to.
 * @param targets {query} : Frame bodies to check against.
 *
 * @return {array} : Returns an array of collisions.
 */
function computeCollisionsAgainstTools(context is Context, trimPlanes is Query, trimBodies is Query, targets is Query) returns array
{
    // Treat planes as infinite planes.
    const geometryPlanesQuery = qConstructionFilter(trimPlanes, ConstructionObject.YES);
    const geometryCollisions = getGeometryCollisions(context, geometryPlanesQuery, targets);

    // Treat faces as infinite planes first. If no collision is detected, trim to face's owner body.
    // This is useful for handling the extension case.
    const otherPlanesQuery = qSubtraction(trimPlanes, geometryPlanesQuery);
    const planarFaceCollisions = getPlanarFaceCollisions(context, otherPlanesQuery, targets);

    const topologyCollisions = getTopologyCollisions(context, trimBodies, targets);

    const collisions = concatenateArrays([topologyCollisions, planarFaceCollisions, geometryCollisions]);
    return collisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the collisions between tool bodies and frames.
 *
 * @param tools {query} : Tool bodies.
 * @param targets {query} : Frame bodies to check against.
 *
 * @return {array} : Returns collisions with type, target, target body and tool body.
 */
function getTopologyCollisions(context is Context, tools is Query, targets is Query) returns array
{
    var collisions = [];
    // Tools or targets might be empty.
    try silent
    {
        collisions = evCollision(context, {
                    "tools" : tools,
                    "targets" : targets
                });
    }

    // Keeps only the fields that are used later.
    const outputCollisions = mapArray(collisions, function(collision)
        {
            return {
                    "type" : collision["type"],
                    "target" : collision.target,
                    "targetBody" : collision.targetBody,
                    "toolBody" : collision.toolBody
                };
        });
    return outputCollisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the collisions of planar faces, treated as infinite planes, or of their bodies if the plane misses.
 *
 * @param faceToolQuery {query} : Planar faces.
 * @param targets {query} : Frame bodies to check against.
 *
 * @return {array} : Returns an array of collisions.
 */
function getPlanarFaceCollisions(context is Context, faceToolQuery is Query, targets is Query) returns array
{
    const faces = evaluateQuery(context, faceToolQuery);
    var faceGeometryCollisions = [];
    var faceOwnerBodies = [];
    // Collects the bodies of faces whose plane hits nothing.
    for (var face in faces)
    {
        const collision = getOneGeometryCollision(context, face, targets);
        if (collision == [])
        {
            faceOwnerBodies = append(faceOwnerBodies, qOwnerBody(face));
        }
        faceGeometryCollisions = concatenateArrays([faceGeometryCollisions, collision]);
    }

    const topologyCollisions = getTopologyCollisions(context, qUnion(faceOwnerBodies), targets);
    const planarFaceCollisions = concatenateArrays([faceGeometryCollisions, topologyCollisions]);
    return planarFaceCollisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the collisions of construction planes, treated as infinite planes.
 *
 * @param planeTools {query} : Construction planes.
 * @param targets {query} : Frame bodies to check against.
 *
 * @return {array} : Returns an array of collisions.
 */
function getGeometryCollisions(context is Context, planeTools is Query, targets is Query) returns array
{
    const planes = evaluateQuery(context, planeTools);
    var collisions = [];
    for (var planeQuery in planes)
    {
        const collision = getOneGeometryCollision(context, planeQuery, targets);
        collisions = concatenateArrays([collisions, collision]);
    }
    return collisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a collision for each frame face that one infinite plane intersects.
 *
 * @param planeQuery {query} : Planar face that defines the plane.
 * @param targets {query} : Frame bodies to check against.
 *
 * @return {array} : Returns an array of collisions.
 */
function getOneGeometryCollision(context is Context, planeQuery is Query, targets is Query) returns array
{
    const splitPlane = evPlane(context, { "face" : planeQuery });
    const intersectingFacesQuery = qOwnedByBody(targets, EntityType.FACE)->qIntersectsPlane(splitPlane);
    const intersectingFaces = evaluateQuery(context, intersectingFacesQuery);

    var collisions = [];
    for (var intersectingFace in intersectingFaces)
    {
        const collision = {
                "type" : ClashType.INTERFERE,
                "target" : intersectingFace,
                "targetBody" : qOwnerBody(intersectingFace),
                "toolBody" : qOwnerBody(planeQuery)
            };
        collisions = append(collisions, collision);
    }
    return collisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sorts entities by whether they are closer to the start face or the end face of a frame.
 *
 * @param capFaces {map} : Start and end cap faces.
 * @param toolBodiesQuery {query} : Entities to sort.
 *
 * @return {map} : Returns a start query and an end query.
 */
function groupEntitiesBySide(context is Context, capFaces is map, toolBodiesQuery is Query) returns map
{
    var startEntities = [];
    var endEntities = [];
    const entitiesToGroup = evaluateQuery(context, toolBodiesQuery);

    for (var ent in entitiesToGroup)
    {
        var distStart = evDistance(context, {
                "side0" : capFaces.start,
                "side1" : ent
            });
        var distEnd = evDistance(context, {
                "side0" : capFaces.end,
                "side1" : ent
            });

        if (distStart.distance < distEnd.distance)
        {
            startEntities = append(startEntities, ent);
        }
        else
        {
            endEntities = append(endEntities, ent);
        }
    }

    return { "start" : qUnion(startEntities), "end" : qUnion(endEntities) };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the start and end faces of a frame that are open ends.
 *
 * @param frame {query} : Frame segment body.
 * @param trimEnds {array} : Open end faces of the frames.
 *
 * @return {map} : Returns the start and end faces, each undefined if not open.
 */
function getTrimmableCapFaces(context is Context, frame is Query, trimEnds is array) returns map
{
    const startQ = qFrameStartFace(frame);
    const endQ = qFrameEndFace(frame);
    const start = evaluateQuery(context, qIntersection([startQ, qUnion(trimEnds)]));
    const end = evaluateQuery(context, qIntersection([endQ, qUnion(trimEnds)]));

    verify(size(start) <= 1 && size(end) <= 1, ErrorStringEnum.FRAME_MALFORMED_SEGMENT, { "entities" : frame });
    verify(size(start) > 0 || size(end) > 0, ErrorStringEnum.FRAME_TRIM_FAILED, { "entities" : frame });

    return { "start" : start == [] ? undefined : start[0],
            "end" : end == [] ? undefined : end[0] };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Extends frames for better booleans and trims by offsetting cap faces past their trim tools.
 *
 * @param capFaceToToolBodies {map} : Map of cap faces to their tool bodies.
 */
function extendFrames(context is Context, id is Id, capFaceToToolBodies is map)
{
    const offsetId = getUnstableIncrementingId(id + "extendFrame");
    for (var entry in capFaceToToolBodies)
    {
        var toolsQ = qUnion(entry.value);
        const faceBox = evBox3d(context, {
                    "topology" : toolsQ,
                    "cSys" : coordSystem(evPlane(context, { "face" : entry.key }))
                });

        const trackedFace = startTracking(context, entry.key);
        try silent
        {
            opOffsetFace(context, offsetId(), {
                        "moveFaces" : entry.key,
                        "offsetDistance" : faceBox.maxCorner[2] + EXTEND_FRAMES_PAD_LENGTH
                    });
        }
        catch
        {
            setErrorEntities(context, id, { "entities" : qOwnerBody(trackedFace) });
            throw regenError(ErrorStringEnum.FRAME_TRIM_FAILED);
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns whether the trim faces lie on more than one plane.
 *
 * @param toolPlanes {array} : Planar faces.
 *
 * @return {boolean} : Returns true if any face is not coplanar with the first.
 */
function foundMultiplePlanes(context is Context, toolPlanes is array) returns boolean
{
    const inputPlane = evPlane(context, { "face" : toolPlanes[0] });
    if (size(toolPlanes) > 1)
    {
        // It's okay if they're all coplanar, if not, skip processing this frame and give warning.
        for (var i = 1; i < size(toolPlanes); i += 1)
        {
            const otherPlane = evPlane(context, { "face" : toolPlanes[i] });
            if (!coplanarPlanes(inputPlane, otherPlane))
            {
                return true;
            }
        }
    }
    return false;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds the vertex position to each corner override.
 *
 * @param definitionOverrides {array} : Corner overrides from the definition.
 *
 * @return {array} : Returns the overrides with positions.
 */
function gatherCornerOverrides(context is Context, definitionOverrides is array) returns array
{
    var cornerOverrides = [];
    // Gather positions for vertex overrides.
    for (var i = 0; i < size(definitionOverrides); i += 1)
    {
        const corner = definitionOverrides[i];
        const position = evVertexPoint(context, { "vertex" : corner.vertex });
        cornerOverrides = append(cornerOverrides, mergeMaps(corner, { "position" : position }));
    }
    return cornerOverrides;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the data needed to create the corner between two segments.
 *
 * @param prevEdgeEnd {map} : Tangent line at the end of the previous edge.
 * @param edgeStart {map} : Tangent line at the start of the next edge.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 * @param definition {map} : Feature definition.
 * @param face {query} : Start face of the next segment.
 * @param prevFace {query} : End face of the previous segment.
 *
 * @return {map} : Returns the corner data.
 */
function getCurrentCornerData(context is Context, prevEdgeEnd is map, edgeStart is map, cornerOverrides is array,
    definition is map, face is Query, prevFace is Query) returns map
{
    // Uses the override at this vertex, or the default corner type.
    const position = prevEdgeEnd.origin;
    const cornerOverride = cornerOverrideFound(position, cornerOverrides);
    var cornerType = cornerOverride.found ? cornerOverride.cornerType : definition.defaultCornerType;
    const angle = angleBetween(prevEdgeEnd.direction, edgeStart.direction);

    // Parallel edges make a tangent corner.
    if (abs(sin(angle)) <= TOLERANCE.zeroLength)
    {
        cornerType = FrameCornerType.TANGENT;
    }

    // Gets the data for the corner type.
    if (isButtCorner(cornerType))
    {
        return getButtCornerData(context, definition, prevEdgeEnd, edgeStart, cornerOverride, face, prevFace, cornerType);
    }
    else if (cornerType == FrameCornerType.MITER)
    {
        return getMiterCornerData(prevEdgeEnd, edgeStart, position);
    }
    else if (cornerType == FrameCornerType.NONE || cornerType == FrameCornerType.TANGENT)
    {
        return { "cornerType" : cornerType };
    }
    else
    {
        throw regenError(ErrorStringEnum.FRAME_BAD_CORNER_TYPE);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns how far each segment is extended at a butt corner.
 *
 * @param faceBox {Box3d} : Box of the next segment face.
 * @param previousFaceBox {Box3d} : Box of the previous segment face.
 * @param isCoped {boolean} : True for a coped butt corner.
 * @param isFlipped {boolean} : True if the corner is flipped.
 *
 * @return {map} : Returns the distance and previous distance.
 */
function getButtPlaneOffsets(faceBox is Box3d, previousFaceBox is Box3d, isCoped is boolean, isFlipped is boolean) returns map
{
    var offset = {};
    if (isCoped)
    {
        // For coped, we extend both previous and next beams to their max extents and then trim later.
        offset.distance = faceBox.maxCorner[0];
        offset.prevDistance = previousFaceBox.maxCorner[0];
    }
    else if (isFlipped)
    {
        // By convention, a corner flip means "extend the next beam to the min extent of the previous face"
        // In a butt joint, the "previous" beam end face will butt up against the side of the "next" beam.
        offset.distance = faceBox.minCorner[0];
        offset.prevDistance = previousFaceBox.maxCorner[0];
    }
    else
    {
        // By convention, no corner flip means "extend the previous beam to the max extent of the next face"
        // In a butt joint, the "next" beam start face will butt up against the side of the "previous" beam.
        offset.distance = faceBox.maxCorner[0];
        offset.prevDistance = previousFaceBox.minCorner[0];
    }
    return offset;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the second plane with its normal turned to the same side as the first.
 *
 * @param plane1 {Plane} : Reference plane.
 * @param plane2 {Plane} : Plane to flip.
 *
 * @return {Plane} : Returns the second plane.
 */
function flipPlaneIfNeeded(plane1 is Plane, plane2 is Plane) returns Plane
{
    if (dot(plane1.normal, plane2.normal) < -TOLERANCE.zeroLength)
    {
        plane2.normal *= -1;
    }
    return plane2;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the butt, coped butt or miter corner between each pair of segments.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param createCornerId {function} : Returns a new corner id.
 * @param sweepData {array} : Sweep result of each segment.
 * @param cornerData {array} : Data of each corner.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 */
function createCorners(context is Context, topLevelId is Id, createCornerId is function, sweepData is array, cornerData is array, bodiesToDelete is box)
{
    for (var i = 0; i < size(cornerData); i += 1)
    {
        const corner = cornerData[i];
        const cornerId = createCornerId();
        const face = sweepData[(i + 1) % size(sweepData)].startFace;
        const facePlane = evPlane(context, { "face" : face });
        const prevFace = sweepData[i].endFace;
        const prevFacePlane = evPlane(context, { "face" : prevFace });

        if (corner.cornerType == FrameCornerType.BUTT)
        {
            createButtCorner(context, corner, cornerId, prevFace, prevFacePlane, face, facePlane, bodiesToDelete);
        }
        else if (corner.cornerType == FrameCornerType.COPED_BUTT)
        {
            createButtCorner(context, corner, cornerId, prevFace, prevFacePlane, face, facePlane, bodiesToDelete);
            copeButtCorner(context, topLevelId, cornerId, corner, prevFace, face, bodiesToDelete);
        }
        else if (corner.cornerType == FrameCornerType.MITER)
        {
            createMiterCorner(context, corner, cornerId, prevFace, prevFacePlane, face, facePlane, bodiesToDelete);
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the corner override at a position.
 *
 * @param position {Vector} : Corner position.
 * @param cornerOverrides {array} : Corner overrides with their vertex positions.
 *
 * @return {map} : Returns whether it was found, with its corner type, flip and index.
 */
function cornerOverrideFound(position is Vector, cornerOverrides is array) returns map
{
    for (var index = 0; index < size(cornerOverrides); index += 1)
    {
        var cornerOverride = cornerOverrides[index];
        if (tolerantEquals(cornerOverride.position, position))
        {
            return {
                    "found" : true,
                    "cornerType" : cornerOverride.cornerType,
                    "cornerButtFlip" : cornerOverride.cornerButtFlip,
                    "index" : index
                };
        }
    }
    return { "found" : false };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates edges between consecutive selected vertices.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param selections {query} : Selected path entities.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {query} : Returns the new edges.
 */
function createEdgesFromSelectedVertices(context is Context, topLevelId is Id, selections is Query, bodiesToDelete is box) returns Query
{
    const idSpline = topLevelId + "spline";
    const allVertexQueries = evaluateQuery(context, qEntityFilter(selections, EntityType.VERTEX));

    // Fits a line between each pair of vertices.
    for (var i = 0; i < size(allVertexQueries) - 1; i += 1)
    {
        const idOneSpline = idSpline + unstableIdComponent(i);
        const edgeVertexQueries = [allVertexQueries[i], allVertexQueries[i + 1]];
        // BEL-168513: tracking scheme with splines.
        setExternalDisambiguation(context, idOneSpline, qUnion(edgeVertexQueries));
        const edgeVertexes = mapArray(edgeVertexQueries, function(v)
            {
                return evVertexPoint(context, { "vertex" : v });
            });
        opFitSpline(context, idOneSpline, { "points" : edgeVertexes });
    }

    cleanUpAtEndOfFeature(bodiesToDelete, qCreatedBy(idSpline, EntityType.BODY));
    return qCreatedBy(idSpline, EntityType.EDGE);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Builds the sweep paths from the selected edges, faces, wire bodies and vertices.
 *
 * @param selections {query} : Selected path entities.
 * @param bodiesToDelete {box} : Collects the helper bodies to delete at the end of the feature.
 *
 * @return {map} : Returns the paths, the first selected edge of each and the manipulator edge.
 */
function createPathsFromSelections(context is Context, id is Id, selections is Query, bodiesToDelete is box) returns map
{
    const edgesFromVertexesQ = createEdgesFromSelectedVertices(context, id, selections, bodiesToDelete);
    const edgesFromFacesQ = qEntityFilter(qAdjacent(qEntityFilter(selections, EntityType.FACE), AdjacencyType.EDGE), EntityType.EDGE);

    const allEdgesQ = qUnion([
                // Edges.
                qEntityFilter(selections, EntityType.EDGE),
                // Faces.
                edgesFromFacesQ,
                // Wire bodies.
                qOwnedByBody(qBodyType(qEntityFilter(selections, EntityType.BODY), BodyType.WIRE), EntityType.EDGE),
                // Constructed edges from vertices.
                edgesFromVertexesQ
            ]);

    // Builds and checks the paths.
    const allEdges = evaluateQuery(context, allEdgesQ);
    const paths = constructPaths(context, allEdgesQ, {});
    verify(pathsAreValid(paths), ErrorStringEnum.FRAME_BAD_PATH);
    const pathData = enforceFirstSelectedEdgeUnflipped(paths, allEdges);

    return {
            "paths" : pathData.correctedPaths,
            "stableEdges" : pathData.firstSelectedEdges,
            "manipulatorEdge" : allEdges[0]
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Instantiates the selected profile sketch and extracts its outer region as a single planar surface.
 *
 * @param definition {map} : The feature definition.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 *
 * @return {{
 *              @field profileBody {query} : The extracted profile surface.
 *              @field profilePlane {Plane} : Plane of the profile face.
 *              @field pointsManipulatorData {map} : Alignment point offsets.
 *              @field profileAttribute {map} : Frame profile attribute used for cutlists.
 * }}
 */
function getProfile(context is Context, id is Id, definition is map, bodiesToDelete is box) returns map
{
    const profileId = id + "sketch";
    const instantiator = newInstantiator(profileId);

    // Selections from element libraries pass in qEverything(EntityType.BODY), which needs to be filtered.
    // Sketch selections outside element libraries should be unaffected.
    verify(definition.profileSketch.partQuery != undefined, ErrorStringEnum.FRAME_SELECT_PROFILE, {
                "faultyParameters" : ["profileSketch"] });
    definition.profileSketch.partQuery = definition.profileSketch.partQuery->qSketchFilter(SketchObject.YES);

    // Instantiates the profile sketch.
    try silent
    {
        addInstance(instantiator, definition.profileSketch, {});
    }
    catch
    {
        throw regenError(ErrorStringEnum.FRAME_SELECT_PROFILE, ["profileSketch"]);
    }
    instantiate(context, instantiator);
    cleanUpAtEndOfFeature(bodiesToDelete, qCreatedBy(profileId, EntityType.BODY));

    // Gets any custom alignment points and checks that the sketch has a region.
    const customPointsQuery = getCustomFrameAlignmentPoints(context, profileId);
    const customPoints = evaluateQuery(context, customPointsQuery);

    const facesCreated = evaluateQuery(context, qCreatedBy(profileId, EntityType.FACE));
    verify(facesCreated != [], ErrorStringEnum.FRAME_PROFILE_REGION);

    // Use the faces adjacent to the exterior loop.
    const allEdges = qAdjacent(qUnion(facesCreated), AdjacencyType.EDGE, EntityType.EDGE);
    const laminarEdges = allEdges->qEdgeTopologyFilter(EdgeTopology.ONE_SIDED);
    // Use both EDGE and VERTEX adjacency.  EDGE is necessary for pipe-like edges that have no vertices, and VERTEX is
    // necessary to avoid creating non-manifold sets of faces, such as when two rectangles are sketched over each other
    // to create a "+" shape (we need the center square of the + too, not just the outer 4 squares).
    const outerFaces = qUnion([
                qAdjacent(laminarEdges, AdjacencyType.EDGE, EntityType.FACE),
                qAdjacent(laminarEdges, AdjacencyType.VERTEX, EntityType.FACE)
            ]);


    // Extracts the outer faces as one surface.
    const surfaceId = id + "profileSurface";
    opExtractSurface(context, surfaceId, {
                "faces" : outerFaces,
                "redundancyType" : ExtractSurfaceRedundancyType.REMOVE_ALL_REDUNDANCY
            });
    const surfaces = evaluateQuery(context, qCreatedBy(surfaceId, EntityType.BODY));
    if (size(surfaces) != 1)
    {
        throw regenError("Could not determine single frame profile.", outerFaces);
    }
    const profileBody = surfaces[0];
    cleanUpAtEndOfFeature(bodiesToDelete, profileBody);

    // Checks that the profile is a single face.
    const profileFace = qOwnedByBody(profileBody, EntityType.FACE);
    if (size(evaluateQuery(context, profileFace)) != 1)
    {
        // If all faces were coplanar, redundancy removal would have removed all intermediate edges. Multiple faces
        // means not coplanar. We are already assured that the face is planar because we filter on sketch earlier in
        // the feature, and if the face somehow is not planar, it will fail the evPlane call a few lines ahead anyway.
        throw regenError("Frame profile is not planar", profileBody);
    }

    // Collects the data used to sweep the frame.
    var faceData = {};
    faceData.profileBody = profileBody;
    faceData.profilePlane = evPlane(context, { "face" : qOwnedByBody(profileBody, EntityType.FACE) });
    faceData.pointsManipulatorData = getPointsManipulatorData(context, faceData, customPoints);

    // For cutlists:
    // Must use original profile, not extracted.  opExtractSurface seems to clear the attribute here.
    faceData.profileAttribute = getFrameProfileAttributeOrDefault(context, outerFaces, definition.profileSketch.configuration);

    return faceData;
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the alignment point offsets of a profile.
 *
 * @param faceData {map} : Map with the profileBody and profilePlane.
 * @param customPoints {array} : Array of custom alignment vertex queries.
 *
 * @return {{
 *              @field center {Vector} : Center of the bounding box in the profile plane.
 *              @field halfExtents {Vector} : Half of the bounding box size.
 *              @field offset {array} : Nine standard offsets followed by the custom point offsets.
 * }}
 */
function getPointsManipulatorData(context, faceData is map, customPoints is array) returns map
{
    const bb = evBox3d(context, {
                "topology" : faceData.profileBody,
                "cSys" : coordSystem(faceData.profilePlane)
            });
    const center2d = 0.5 * (bb.maxCorner + bb.minCorner);
    const halfExtents = 0.5 * (bb.maxCorner - bb.minCorner);
    // Compute standard offsets with layout:
    // 8 7 6
    // 5 4 3
    // 2 1 0.
    var standardOffsets = makeArray(9);
    standardOffsets[8] = vector(-halfExtents[0], halfExtents[1], 0 * meter);
    standardOffsets[7] = vector(0 * meter, halfExtents[1], 0 * meter);
    standardOffsets[6] = vector(halfExtents[0], halfExtents[1], 0 * meter);
    standardOffsets[5] = vector(-halfExtents[0], 0 * meter, 0 * meter);
    standardOffsets[FRAME_NINE_POINT_CENTER_INDEX] = vector(0, 0, 0) * meter;
    standardOffsets[3] = -standardOffsets[5];
    standardOffsets[2] = -standardOffsets[6];
    standardOffsets[1] = -standardOffsets[7];
    standardOffsets[0] = -standardOffsets[8];

    // Converts the custom points into plane coordinates.
    const customOffsets = mapArray(customPoints, function(pointQuery)
        {
            const pointWCS = evVertexPoint(context, { "vertex" : pointQuery });
            return worldToPlane3D(faceData.profilePlane, pointWCS);
        });

    return {
            "center" : center2d,
            "halfExtents" : halfExtents,
            "offset" : concatenateArrays([standardOffsets, customOffsets])
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a plane with the Z axis along the line's direction.
 *
 * @param edgeLine {Line} : Line at the start of an edge.
 *
 * @return {Plane} : Returns a plane at the line origin.
 */
function getPlaneAtLineStart(edgeLine is Line)
{
    const xDir = getXDirFromHeuristic(edgeLine);
    return plane(edgeLine.origin, edgeLine.direction, cross(xDir, edgeLine.direction));
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a consistent X axis direction for a line using a heuristic.
 * Returns global Y when the line direction has a Z component, otherwise global Z.
 *
 * @param edgeLine {Line} : Line at the start of an edge.
 *
 * @return {Vector} : Returns the direction.
 */
function getXDirFromHeuristic(edgeLine is Line) returns Vector
{
    return (abs(edgeLine.direction[2]) > TOLERANCE.computational) ? Y_DIRECTION : Z_DIRECTION;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the points manipulator used to choose the profile alignment point.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param index {number} : Index of the current alignment point.
 * @param profileData {map} : Data of the frame profile.
 * @param manipulatorPlane {Plane} : Plane the points are placed on.
 * @param rotationAngle {angle} : Profile rotation angle.
 *
 * @return {Manipulator} : Returns the points manipulator.
 */
function createPointsManipulator(context is Context, topLevelId is Id, index is number, profileData is map, manipulatorPlane is Plane, rotationAngle is ValueWithUnits)
{
    // Offsets are defined from the center point (index 4).
    // For every point, computes the offset as if the current index is the center.
    // Example: if the current index is 2, the offset to index 7 is found by treating index 2 as zero.
    // For offset 7 when the current index is 2: (-offset2 + offset7).
    // To confirm, observe: offset 2 when the current index is 2 works out to -offset2 + offset2 == 0.

    const manipulatorPlaneX = manipulatorPlane.x;
    const manipulatorPlaneY = cross(manipulatorPlane.normal, manipulatorPlane.x);
    const rotation = rotationMatrix3d(manipulatorPlane.normal, rotationAngle);

    // If the user changes the profile or deletes a custom tagged alignment point, this silently resets to center.
    // Ideally this would warn the user, but because reference parameter changes are hard to reliably detect in editing logic,
    // failing silently is better than warning or failing in a way the user does not understand how to fix.
    if (index >= size(profileData.pointsManipulatorData.offset))
    {
        index = FRAME_NINE_POINT_CENTER_INDEX;
    }

    const points = mapArray(profileData.pointsManipulatorData.offset, function(offset)
        {
            const offsetFromCenter = -profileData.pointsManipulatorData.offset[index] + offset;
            var point = (offsetFromCenter[0] * manipulatorPlaneX) + (offsetFromCenter[1] * manipulatorPlaneY);
            point = manipulatorPlane.origin + rotation * point;
            return point;
        });
    return pointsManipulator({ "points" : points, "index" : index });
}

/**
 * Maps each value in an array to its index.
 *
 * @param container {array} : Array of values.
 *
 * @return {map} : Returns a map from value to index.
 */
function getValueToIndexMap(container is array) returns map
{
    var index = 0;
    var indexMap = {};
    for (var value in container)
    {
        indexMap[value] = index;
        index += 1;
    }
    return indexMap;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Checks each path for having no edges, or being a closed path of one edge.
 *
 * @param paths {array} : Array of paths.
 *
 * @return {boolean} : Returns false if an invalid path is found.
 */
function pathsAreValid(paths is array) returns boolean
{
    for (var path in paths)
    {
        const size = path.edges;
        if ((size == 0) || (size == 1 && path.closed))
        {
            return false;
        }
    }
    return true;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Flips paths so the first selected segment of each path is unflipped.
 * constructPaths creates contiguous paths and sets an arbitrary edge direction, so this convention
 * simplifies downstream logic.
 * NB: The first selected segment may or may not be the first segment of the path.
 *
 * @param paths {array} : Array of paths.
 * @param allEdges {array} : Array of edge queries in selection order.
 *
 * @return {{
 *              @field correctedPaths {array} : The corrected paths.
 *              @field firstSelectedEdges {array} : The first selected edge and its path index, for each path.
 * }}
 */
function enforceFirstSelectedEdgeUnflipped(paths is array, allEdges is array) returns map
{
    var correctedPaths = [];
    var firstSelectedEdges = [];
    const edgeSelectionToIndexMap = getValueToIndexMap(allEdges);
    for (var path in paths)
    {
        const correctedPathData = correctOnePath(path, edgeSelectionToIndexMap);
        correctedPaths = append(correctedPaths, correctedPathData.path);
        firstSelectedEdges = append(firstSelectedEdges, correctedPathData.firstSelectedEdge);
    }
    return {
            "correctedPaths" : correctedPaths,
            "firstSelectedEdges" : firstSelectedEdges
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Flips one path if its first selected edge is flipped.
 *
 * @param path {Path} : Path to correct.
 * @param edgeSelectionToIndexMap {map} : Map from edge query to selection index.
 *
 * @return {{
 *              @field path {Path} : The corrected path.
 *              @field firstSelectedEdge {map} : The edge and its pathIndex.
 * }}
 */
function correctOnePath(path is Path, edgeSelectionToIndexMap is map) returns map
{
    // Finds the edge that was selected first.
    var lowestSelectionIndex = inf;
    var edgeIndexInPath = undefined;
    const numEdges = size(path.edges);
    for (var edgeIndex = 0; edgeIndex < numEdges; edgeIndex += 1)
    {
        const edge = path.edges[edgeIndex];
        const selectionIndex = edgeSelectionToIndexMap[edge];
        if (selectionIndex < lowestSelectionIndex)
        {
            lowestSelectionIndex = selectionIndex;
            edgeIndexInPath = edgeIndex;
        }
    }
    // Reverses the path if that edge is flipped.
    if (path.flipped[edgeIndexInPath])
    {
        path = reverse(path);
        edgeIndexInPath = (numEdges - 1) - edgeIndexInPath;
    }
    return {
            "path" : path,
            "firstSelectedEdge" : {
                "edge" : path.edges[edgeIndexInPath],
                "pathIndex" : edgeIndexInPath
            }
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups trim tool bodies by the end of the beam they trim.
 *
 * @param capFaces {map} : Map with optional "start" and "end" cap faces.
 * @param tools {array} : Array of tool body queries.
 *
 * @return {map} : Returns a map with "start" and "end" tool queries.
 */
function groupToolsPerSide(context is Context, capFaces is map, tools is array) returns map
{
    const toolBodiesQuery = qUnion(tools);

    var toolsPerSide = {
        "start" : qNothing(),
        "end" : qNothing()
    };

    if (capFaces.start != undefined && capFaces.end != undefined) // Trimming from both ends, group tools per side.
    {
        toolsPerSide = groupEntitiesBySide(context, capFaces, toolBodiesQuery);
    }
    else if (capFaces.start == undefined)
    {
        toolsPerSide.end = toolBodiesQuery;
    }
    else if (capFaces.end == undefined)
    {
        toolsPerSide.start = toolBodiesQuery;
    }

    return toolsPerSide;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the collisions of the trim tools with the end beams and rejects trims of internal faces or beams.
 *
 * @param trimPlanes {query} : Planar trim tools.
 * @param trimBodies {query} : Body trim tools.
 * @param trimEnds {array} : Array of cap face queries that may be trimmed.
 * @param sweepBodies {array} : Array of swept beam queries.
 *
 * @return {array} : Returns the collisions with the end beams.
 */
function getTrimCandidates(context is Context, trimPlanes is Query, trimBodies is Query, trimEnds is array, sweepBodies is array) returns array
{
    // First get end piece collisions.
    const trimEndBodies = qOwnerBody(qUnion(trimEnds));
    const collisions = computeCollisionsAgainstTools(context, trimPlanes, trimBodies, trimEndBodies);

    // For frames of more than one segment, only the starting face of the starting beam and the end face of the end beam are eligible,
    // so this checks that the collisions do not clip any inner faces (any face that is not the start or end face).
    for (var collision in collisions)
    {
        verify(!isInternalCapFace(context, collision.target), ErrorStringEnum.FRAME_NO_INTERNAL_TRIM, {
                    "entities" : collision.target });
    }

    // For three or more segments, also checks that the trims are not trimming inner beams.
    // Checks inner collisions and errors if found.
    const innerBeams = qSubtraction(qUnion(sweepBodies), trimEndBodies);
    const innerBeamCollisions = computeCollisionsAgainstTools(context, trimPlanes, trimBodies, innerBeams);

    if (innerBeamCollisions != [])
    {
        const collidingInnerBeamQuery = mapArray(innerBeamCollisions, function(c)
            {
                return qOwnerBody(c.target);
            });
        throw regenError(ErrorStringEnum.FRAME_NO_INTERNAL_TRIM, qUnion(collidingInnerBeamQuery));
    }

    return collisions;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Trims one side of a coped butt corner with the other beam.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param cornerId {Id} : Id of the corner.
 * @param corner {map} : Corner data.
 * @param prevFace {query} : Cap face of the previous beam.
 * @param face {query} : Cap face of the next beam.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 */
function copeButtCorner(context is Context, topLevelId is Id, cornerId is Id, corner is map, prevFace is Query,
    face is Query, bodiesToDelete is box)
{
    const faceOnTarget = corner.cornerFlip ? prevFace : face;
    const targetBody = evaluateQuery(context, qOwnerBody(faceOnTarget))[0];
    const toolBody = qOwnerBody(corner.cornerFlip ? face : prevFace);
    const isStart = isStartFace(context, faceOnTarget);
    const newTarget = doOneEndTrim(context, topLevelId, cornerId, targetBody, toolBody, isStart, bodiesToDelete);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a miter corner by replacing both cap faces with the miter plane.
 *
 * @param corner {map} : Corner data.
 * @param cornerId {Id} : Id of the corner.
 * @param prevFace {query} : Cap face of the previous beam.
 * @param prevFacePlane {Plane} : Plane of the previous cap face.
 * @param face {query} : Cap face of the next beam.
 * @param facePlane {Plane} : Plane of the next cap face.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 */
function createMiterCorner(context is Context, corner is map, cornerId is Id, prevFace is Query, prevFacePlane is Plane,
    face is Query, facePlane is Plane, bodiesToDelete is box)
{
    const firstMiterPlane = flipPlaneIfNeeded(prevFacePlane, corner.miterPlane);
    const secondMiterPlane = flipPlaneIfNeeded(facePlane, firstMiterPlane);
    createOneCorner(context, cornerId, prevFace, firstMiterPlane, face, secondMiterPlane, bodiesToDelete);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a butt corner by replacing both cap faces with the butt planes.
 *
 * @param corner {map} : Corner data.
 * @param cornerId {Id} : Id of the corner.
 * @param prevFace {query} : Cap face of the previous beam.
 * @param prevFacePlane {Plane} : Plane of the previous cap face.
 * @param face {query} : Cap face of the next beam.
 * @param facePlane {Plane} : Plane of the next cap face.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 */
function createButtCorner(context is Context, corner is map, cornerId is Id, prevFace is Query, prevFacePlane is Plane,
    face is Query, facePlane is Plane, bodiesToDelete is box)
{
    const firstButtPlane = flipPlaneIfNeeded(prevFacePlane, corner.prevButtPlane);
    const secondButtPlane = flipPlaneIfNeeded(facePlane, corner.buttPlane);
    createOneCorner(context, cornerId, prevFace, firstButtPlane, face, secondButtPlane, bodiesToDelete);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a plane for each side of a corner and replaces the cap faces with them.
 *
 * @param cornerId {Id} : Id of the corner.
 * @param prevFace {query} : Cap face of the previous beam.
 * @param firstPlane {Plane} : New plane for the previous cap face.
 * @param face {query} : Cap face of the next beam.
 * @param secondPlane {Plane} : New plane for the next cap face.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 */
function createOneCorner(context is Context, cornerId is Id, prevFace is Query, firstPlane is Plane,
    face is Query, secondPlane is Plane, bodiesToDelete is box)
{
    const idPrevPlane = cornerId + "plane1";
    const idPlane = cornerId + "plane2";
    opPlane(context, idPrevPlane, { "plane" : firstPlane, "width" : 1 * meter, "height" : 1 * meter });
    opPlane(context, idPlane, { "plane" : secondPlane, "width" : 1 * meter, "height" : 1 * meter });
    // By using replaceFace we are preserving attributes.
    opReplaceFace(context, cornerId + "replaceFace1", {
                "replaceFaces" : prevFace,
                "templateFace" : qCreatedBy(idPrevPlane, EntityType.FACE)
            });
    opReplaceFace(context, cornerId + "replaceFace2", {
                "replaceFaces" : face,
                "templateFace" : qCreatedBy(idPlane, EntityType.FACE)
            });
    cleanUpAtEndOfFeature(bodiesToDelete, qUnion([qCreatedBy(idPlane), qCreatedBy(idPrevPlane)]));
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the data of a miter corner.
 *
 * @param prevEdgeEnd {map} : Line at the end of the previous edge.
 * @param edgeStart {map} : Line at the start of the next edge.
 * @param position {Vector} : Corner position, not used.
 *
 * @return {map} : Returns the corner type and miter plane.
 */
function getMiterCornerData(prevEdgeEnd is map, edgeStart is map, position is Vector) returns map
{
    const corner = {
            "cornerType" : FrameCornerType.MITER,
            "miterPlane" : plane(prevEdgeEnd.origin, .5 * (prevEdgeEnd.direction + edgeStart.direction))
        };
    return corner;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the butt planes and flip manipulator of a butt or coped butt corner.
 *
 * @param definition {map} : The feature definition.
 * @param prevEdgeEnd {map} : Line at the end of the previous edge.
 * @param edgeStart {map} : Line at the start of the next edge.
 * @param cornerOverride {map} : Override settings for this corner.
 * @param face {query} : Cap face of the next beam.
 * @param prevFace {query} : Cap face of the previous beam.
 * @param buttCornerType {FrameCornerType} : Butt or coped butt.
 *
 * @return {map} : Returns the corner type, flip state, butt planes and manipulator.
 */
function getButtCornerData(context is Context, definition is map, prevEdgeEnd is map, edgeStart is map,
    cornerOverride is map, face is Query, prevFace is Query, buttCornerType is FrameCornerType) returns map
{
    const position = prevEdgeEnd.origin;
    const normal = cross(prevEdgeEnd.direction, edgeStart.direction);
    const prevTargetNormal = cross(normal, edgeStart.direction);
    const targetNormal = cross(normal, prevEdgeEnd.direction);

    // Creates the cap planes of both beams.
    var facePlane = plane(edgeStart.origin, -edgeStart.direction);
    var prevFacePlane = plane(prevEdgeEnd.origin, prevEdgeEnd.direction);
    facePlane.x = normalize(cross(normal, facePlane.normal));
    prevFacePlane.x = normalize(cross(prevFacePlane.normal, normal));

    // Measures both cap faces.
    const faceBox = evBox3d(context, {
                "topology" : face,
                "tight" : true,
                "cSys" : coordSystem(facePlane)
            });

    const previousFaceBox = evBox3d(context, {
                "topology" : prevFace,
                "tight" : true,
                "cSys" : coordSystem(prevFacePlane)
            });

    // Offsets the butt planes.
    const cornerFlip = cornerOverride.found ? cornerOverride.cornerButtFlip : definition.defaultButtFlip;
    const isCoped = buttCornerType == FrameCornerType.COPED_BUTT;
    const offset = getButtPlaneOffsets(faceBox, previousFaceBox, isCoped, cornerFlip);
    const prevButtPlane = plane(facePlane.origin + offset.distance * facePlane.x, prevTargetNormal);
    const buttPlane = plane(prevFacePlane.origin + offset.prevDistance * prevFacePlane.x, targetNormal);

    // Adds a flip manipulator for an overridden corner.
    var manipulator = undefined;
    if (cornerOverride.found)
    {
        const flipManipulator = flipManipulator({
                    "base" : position,
                    "direction" : prevEdgeEnd.direction,
                    "otherDirection" : -edgeStart.direction,
                    "flipped" : cornerFlip
                });

        manipulator = { "flip" ~ cornerOverride.index : flipManipulator };
    }

    const corner = {
            "cornerType" : buttCornerType,
            "cornerFlip" : cornerFlip,
            "prevButtPlane" : prevButtPlane,
            "buttPlane" : buttPlane,
            "manipulator" : manipulator
        };
    return corner;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the swept edges, swept faces and cap faces of a sweep.
 *
 * @param sweepId {Id} : Id of the sweep.
 * @param sweepData {map} : Data of the sweep.
 *
 * @return {map} : Returns the frame data queries.
 */
function getFrameData(context is Context, sweepId is Id, sweepData is map) returns map
{
    const frameData = {
            "sweptEdges" : makeQuery(sweepId, "SWEPT_EDGE", EntityType.EDGE, {}),
            "sweptFaces" : makeQuery(sweepId, "SWEPT_FACE", EntityType.FACE, {}),
            "startFace" : sweepData.startFace,
            "endFace" : sweepData.endFace
        };
    return frameData;
}

/**
 * Returns whether a corner type is a butt or coped butt.
 *
 * @param cornerType {FrameCornerType} : Corner type.
 *
 * @return {boolean} : Returns true for butt corners.
 */
function isButtCorner(cornerType is FrameCornerType) returns boolean
{
    return (cornerType == FrameCornerType.BUTT || cornerType == FrameCornerType.COPED_BUTT);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the bodies of all sweeps on a path.
 *
 * @param pathData {map} : Map with a sweepData array.
 *
 * @return {array} : Returns the body queries.
 */
function getSweepBodies(pathData is map) returns array
{
    const bodies = mapArray(pathData.sweepData, function(sweepData)
        {
            return sweepData.body;
        });
    return bodies;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the frame attributes on each sweep and the terminus attributes on the path ends.
 *
 * @param profileData {map} : Data of the frame profile.
 * @param pathSweepData {array} : Sweep data of each segment in path order.
 */
function setAttributesOnPath(context is Context, profileData is map, pathSweepData is array)
{
    for (var sweepData in pathSweepData)
    {
        const frameData = getFrameData(context, sweepData.id, sweepData);
        setFrameAttributes(context, qCreatedBy(sweepData.id, EntityType.BODY), profileData, frameData);
    }
    setFrameTerminusAttributes(context, pathSweepData[0].startFace, last(pathSweepData).endFace);
}

// NB: Functions below are used in downversion frames operations only.

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sweeps the profile along the selected paths and creates the corners. Older versions of the sweep operation.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param definition {map} : The feature definition.
 * @param profileData {map} : Data of the frame profile.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 *
 * @return {map} : Returns trimEnds, manipulators, sweepBodies and compositeGroups.
 */
function sweepFrames_PRE_V1742(context is Context, topLevelId is Id, definition is map, profileData is map, bodiesToDelete is box) returns map
{
    verify(!isQueryEmpty(context, definition.selections), ErrorStringEnum.FRAME_SELECT_PATH, { "faultyParameters" : ["selections"] });

    var trimEnds = [];
    var sweepBodies = [];
    var manipulators = {};

    // Creates paths from the selections.
    const cornerOverrides = gatherCornerOverrides(context, definition.cornerOverrides);
    const pathData = createPathsFromSelections(context, topLevelId, definition.selections, bodiesToDelete);
    const paths = pathData.paths;

    // Sweeps each segment of each path.
    for (var pathIndex = 0; pathIndex < size(paths); pathIndex += 1)
    {
        const pathId = topLevelId + unstableIdComponent(pathIndex);
        const edgePath = paths[pathIndex];
        var pathSweepData = [];
        var pathCornerData = [];
        var pathFrameData = [];

        const numPathSegments = size(edgePath.edges);
        for (var edgeIndex = 0; edgeIndex < numPathSegments; edgeIndex += 1)
        {
            const edgeId = pathId + unstableIdComponent(edgeIndex);
            setExternalDisambiguation(context, edgeId, edgePath.edges[edgeIndex]);
            const profileId = edgeId + "profile";
            const edgeResult = (edgeIndex == 0) ?
                handleStartingEdge(context, definition, edgeId, edgePath, profileData) :
                handleContinuingEdge(context, definition, pathSweepData, edgeId, edgePath, edgeIndex, cornerOverrides, bodiesToDelete);

            manipulators = updateManipulators(manipulators, edgeResult.manipulators);
            pathCornerData = updateCornerData(pathCornerData, edgeResult.cornerData);
            const sweepId = edgeId + "sweep";
            const sweepData = sweepOneEdge(context, sweepId, edgeResult.faceToSweep, edgeResult.edge);
            sweepBodies = append(sweepBodies, sweepData.body);
            pathSweepData = append(pathSweepData, sweepData);
            // Make additional corner for closed loop.
            const closedLoopCornerData = handleCornerForClosedLoop(context, definition, cornerOverrides, pathSweepData, edgePath, edgeIndex);
            manipulators = updateManipulators(manipulators, closedLoopCornerData.manipulator);
            pathCornerData = updateCornerData(pathCornerData, closedLoopCornerData);
            cleanUpAtEndOfFeature(bodiesToDelete, qCreatedBy(profileId, EntityType.BODY));
            const frameData = getFrameData(context, sweepId, sweepData);

            const frameQ = qCreatedBy(sweepId, EntityType.BODY);
            setFrameAttributes(context, frameQ, profileData, frameData);
            pathFrameData = append(pathFrameData, frameData);
        }
        // Only allows trimming of the first segment's startFace and the last segment's endFace.
        // For paths of only one segment, these are both ends of that single beam.
        const lastPathSegment = last(pathFrameData);
        setFrameTerminusAttributes(context, pathFrameData[0].startFace, lastPathSegment.endFace);
        trimEnds = concatenateArrays([trimEnds, [pathFrameData[0].startFace, lastPathSegment.endFace]]);
        const createCornerId = getIncrementingId(pathId);
        createCorners(context, topLevelId, createCornerId, pathSweepData, pathCornerData, bodiesToDelete);
    }
    // Always attaches the frame manipulator to the first edge of the first path. This keeps the manipulator oriented
    // correctly to the frame orientation (even though this orientation may change based on edge selection).
    const manipulatorEdge = paths[0].edges[0];
    const manipulatorFlipped = paths[0].flipped[0];
    const manipulatorLine = evaluatePathEdge(context, manipulatorEdge, manipulatorFlipped, 0.5);
    const frameManipulators = createFrameManipulators(context, topLevelId, definition, manipulatorLine, profileData);

    manipulators = updateManipulators(frameManipulators, manipulators);
    return {
            "trimEnds" : trimEnds,
            "manipulators" : manipulators,
            "sweepBodies" : sweepBodies,
            "compositeGroups" : []
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Places the profile at the start of a path.
 *
 * @param definition {map} : The feature definition.
 * @param edgeId {Id} : Id of the edge.
 * @param edgePath {Path} : Path being swept.
 * @param profileData {map} : Data of the frame profile.
 *
 * @return {map} : Returns the edge, the face to sweep, and empty manipulators and corner data.
 */
function handleStartingEdge(context is Context, definition is map, edgeId is Id,
    edgePath is Path, profileData is map) returns map
{
    const profileId = edgeId + "profile";
    // By definition the starting edge has index 0.
    const edge = edgePath.edges[0];
    const edgeLine = evaluatePathEdge(context, edge, edgePath.flipped[0], 0);
    const planeAtEdgeStart = getPlaneAtLineStart(edgeLine);
    // Aligns the profile to the start of the edge and applies the mirror and angle.
    const profilePlane = getProfilePlane(profileData, definition);

    const mirrorAndAngleTransform = getMirrorAndAngleTransform(definition.mirrorProfile, edgeLine, planeAtEdgeStart, definition.angle);
    const profileTransform = mirrorAndAngleTransform * transform(profilePlane, planeAtEdgeStart);
    opPattern(context, profileId, {
                "entities" : profileData.profileBody,
                "transforms" : [profileTransform],
                "instanceNames" : ["1"]
            });

    return {
            "edge" : edge,
            "faceToSweep" : qCreatedBy(profileId, EntityType.FACE),
            "manipulators" : {},
            "cornerData" : {}
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Moves the previous end face to the start of the next edge and gets the corner data.
 *
 * @param definition {map} : The feature definition.
 * @param sweepData {array} : Sweep data of the previous segments.
 * @param edgeId {Id} : Id of the edge.
 * @param edgePath {Path} : Path being swept.
 * @param edgeIndex {number} : Index of the edge in the path.
 * @param cornerOverrides {array} : Corner override settings.
 * @param bodiesToDelete {box} : Box collecting bodies to delete when the feature ends.
 *
 * @return {map} : Returns the edge, the face to sweep, manipulators and corner data.
 */
function handleContinuingEdge(context is Context, definition is map, sweepData is array, edgeId is Id,
    edgePath is Path, edgeIndex is number, cornerOverrides is array, bodiesToDelete is box) returns map
{
    const profileId = edgeId + "profile";
    // We transform the end face of the previous sweep to the start of new edge
    // rather than transforming from original plane to start of new edge.
    // BEL-168513: Fixes geometric problems for spline paths but causes tracking problems.
    const edge = edgePath.edges[edgeIndex];
    const edgeLine = evaluatePathEdge(context, edge, edgePath.flipped[edgeIndex], 0);

    const endFace = sweepData[edgeIndex - 1].endFace;
    opExtractSurface(context, edgeId + "extract", { "faces" : endFace });
    const extractedBody = qCreatedBy(edgeId + "extract", EntityType.BODY);
    cleanUpAtEndOfFeature(bodiesToDelete, extractedBody);
    var prevEdgeEnd = evaluatePathEdgeFromIndex(context, edgePath, edgeIndex - 1, 1);
    const sweepProfileTransform = transform(line(prevEdgeEnd.origin, prevEdgeEnd.direction), line(edgeLine.origin, edgeLine.direction));
    opTransform(context, profileId, {
                "bodies" : extractedBody,
                "transform" : sweepProfileTransform
            });
    const faceToSweep = qOwnedByBody(extractedBody, EntityType.FACE);
    const cornerData = getCurrentCornerData(context, prevEdgeEnd, edgeLine, cornerOverrides, definition, faceToSweep,
        endFace);
    return ({
                "edge" : edge,
                "faceToSweep" : faceToSweep,
                "manipulators" : cornerData.manipulator,
                "cornerData" : cornerData
            });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Groups trim collisions by cap face and by frame body. Used by older feature versions.
 *
 * @param collisions {array} : Array of collision maps.
 *
 * @return {{
 *              @field capFaceToToolBodies {map} : Tool bodies for each collided cap face.
 *              @field framesToBodies {map} : Tool bodies for each interfering frame body.
 * }}
 */
function groupCollisionResults_PRE_2057(context is Context, collisions is array) returns map
{
    var capFaceToToolBodies = {};
    var framesToBodies = {};

    for (var collision in collisions)
    {
        // If cap faces are trimmed, their beam end will be extended to improve trimming.
        if (isFrameCapFace(context, collision.target))
        {
            capFaceToToolBodies = insertIntoMapOfArrays(capFaceToToolBodies, collision.target, collision.toolBody);
        }

        // Collect only collisions with overlapping volume and ignore adjacency or containment collisions.
        if (collision["type"] == ClashType.INTERFERE)
        {
            framesToBodies = insertIntoMapOfArrays(framesToBodies, collision.targetBody, collision.toolBody);
        }
    }

    return
    {
            "capFaceToToolBodies" : capFaceToToolBodies,
            "framesToBodies" : framesToBodies
        };
}

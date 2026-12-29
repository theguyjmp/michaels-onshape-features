FeatureScript 2105;
/* Automatically generated version */
// This module is part of the FeatureScript Standard Library and is distributed under the MIT License.
// See the LICENSE tab for the license text.
// Copyright (c) 2013-Present Onshape Inc.

// Imports standard library modules.
import(path : "onshape/std/box.fs", version : "2105.0");
import(path : "onshape/std/containers.fs", version : "2105.0");
import(path : "onshape/std/context.fs", version : "2105.0");
import(path : "onshape/std/coordSystem.fs", version : "2105.0");
import(path : "onshape/std/error.fs", version : "2105.0");
import(path : "onshape/std/evaluate.fs", version : "2105.0");
import(path : "onshape/std/frameUtils.fs", version : "2105.0");
import(path : "onshape/std/geomOperations.fs", version : "2105.0");
// import(path : "onshape/std/math.fs", version : "2105.0");
import(path : "12312312345abcabcabcdeff/86a9b34c22ba3251e92c1f5c/8c35c386abc54cc7af7f8a7c", version : "1581c425b964ccec3c6ca962");
import(path : "onshape/std/surfaceGeometry.fs", version : "2105.0");
import(path : "onshape/std/units.fs", version : "2105.0");
import(path : "onshape/std/vector.fs", version : "2105.0");

// Imports another Feature Studio of this document.
import(path : "12312312345abcabcabcdeff/332ed135b73048f1c7bc0a68/46edea06688f450f801961e1", version : "510f8726b8739d9c1bcf5506");

// Number of isoparametric curves created on a swept face that has no edges.
const NUM_ISOPARAM_CURVES = 7;

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length and end angles of a frame selected for the cut list.
 * Lengths and angles are rounded when definition.roundToPrecision is set.
 *
 * @param topLevelId {Id} : Id of the feature, used to report warnings.
 * @param createdCurveId {Id} : Id used to create temporary curves.
 * @param beam {query} : The frame body.
 * @param bodiesToDelete {box} : Box of a query, temporary bodies are appended to it.
 * @param definition {map} : The feature definition, read for roundToPrecision, lengthPrecision and anglePrecision.
 *
 * @return {{
 *              @field length {length} : Length of the frame, or undefined if it cannot be found.
 *              @field angle1 {angle} : Angle of the start cut, or undefined.
 *              @field angle2 {angle} : Angle of the end cut, or undefined.
 * }}
 */
export function getCutlistLengthAndAngles(context is Context, topLevelId is Id, createdCurveId is Id, beam is Query,
    bodiesToDelete is box, definition) returns map
{
    // Gets the swept edges, swept faces and cap faces of the frame.
    const sweptEdgeQuery = qFrameSweptEdge(beam);
    const sweptFaceQuery = qFrameSweptFace(beam);
    const startFaceQuery = qFrameStartFace(beam);
    const endFaceQuery = qFrameEndFace(beam);

    // Exits early for spline path bodies.
    // Versioned improvement: it is possible to create spline surfaces from a flat profile, so use edge information
    // if available. If unavailable, use faces.
    const splinePathQuery = isAtVersionOrLater(context, FeatureScriptVersionNumber.V1772_STRAIGHT_SEGMENT_IDENTIFICATION_FIX) && !isQueryEmpty(context, sweptEdgeQuery)
        ? qGeometry(sweptEdgeQuery, GeometryType.OTHER_CURVE)
        : qGeometry(sweptFaceQuery, GeometryType.OTHER_SURFACE);
    if (!isQueryEmpty(context, splinePathQuery))
    {
        var approximateLength = getApproximateLengthForSplines(context, topLevelId, createdCurveId, sweptEdgeQuery,
        sweptFaceQuery, startFaceQuery, endFaceQuery, bodiesToDelete);

        // Pascoe
        if (definition.roundToPrecision)
        {
            approximateLength = round(approximateLength, definition.lengthPrecision);
        }

        return buildBeamCutlistData(approximateLength, undefined, undefined);
    }

    // Can't get anywhere without end attribution.
    if (isQueryEmpty(context, startFaceQuery) || isQueryEmpty(context, endFaceQuery))
    {
        reportFeatureWarning(context, topLevelId, ErrorStringEnum.FRAME_MISSING_CAP_FACES);
        return buildBeamCutlistData(undefined, undefined, undefined);
    }

    // Measures with the swept edges when they exist, otherwise from the faces.
    var result = isQueryEmpty(context, sweptEdgeQuery) ?
    getLengthAndAnglesWithoutEdges(context, topLevelId, createdCurveId, beam, startFaceQuery, endFaceQuery,
        sweptFaceQuery, bodiesToDelete) :
    getLengthAndAnglesWithEdges(context, topLevelId, beam, startFaceQuery, endFaceQuery, sweptEdgeQuery);

    // Pascoe
    if (definition.roundToPrecision)
    {
        if (result.length != undefined)
            result.length = round(result.length, definition.lengthPrecision);
        if (result.angle1 != undefined)
            result.angle1 = round(result.angle1, definition.anglePrecision);
        if (result.angle2 != undefined)
            result.angle2 = round(result.angle2, definition.anglePrecision);
    }

    return result;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the cut list values of one frame as a map.
 *
 * @param length {length} : Length of the frame, or undefined.
 * @param startAngle {angle} : Angle of the start cut, or undefined.
 * @param endAngle {angle} : Angle of the end cut, or undefined.
 *
 * @return {{
 *              @field length {length} : Length of the frame.
 *              @field angle1 {angle} : Angle of the start cut.
 *              @field angle2 {angle} : Angle of the end cut.
 * }}
 */
function buildBeamCutlistData(length, startAngle, endAngle) returns map
{
    return {
            "length" : length,
            "angle1" : startAngle,
            "angle2" : endAngle
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the approximate length of a frame swept along a spline path.
 *
 * @param topLevelId {Id} : Id of the feature.
 * @param createdCurveId {Id} : Id used to create temporary curves.
 * @param sweptEdgeQuery {query} : Swept edges of the frame.
 * @param sweptFaceQuery {query} : Swept faces of the frame.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param bodiesToDelete {box} : Box of a query, temporary bodies are appended to it.
 *
 * @return {length} : Returns the length of the longest usable edge, or undefined.
 */
function getApproximateLengthForSplines(context is Context, topLevelId is Id, createdCurveId is Id, sweptEdgeQuery is Query,
    sweptFaceQuery is Query, startFaceQuery is Query, endFaceQuery is Query, bodiesToDelete is box)
{
    // First look for any real swept edges that touch a start and end face.
    const maxRealEdge = getMaxLengthEdge(context, sweptEdgeQuery);
    var startFaceAdjacentPair;
    var endFaceAdjacentPair;

    try silent
    {
        startFaceAdjacentPair = getFaceEdgeAdjacentPair(context, startFaceQuery, maxRealEdge.edge);
        endFaceAdjacentPair = getFaceEdgeAdjacentPair(context, endFaceQuery, maxRealEdge.edge);
    }

    if (maxRealEdge != undefined && startFaceAdjacentPair != undefined && endFaceAdjacentPair != undefined)
    {
        return maxRealEdge.length;
    }

    // If that fails, attempts to create edges.
    const constructedSweptEdgeQuery = createIsoParamCurves(context, createdCurveId + "curves", sweptFaceQuery,
        bodiesToDelete);
    const maxProxyEdge = getMaxLengthEdge(context, constructedSweptEdgeQuery);
    if (maxProxyEdge != undefined)
    {
        return maxProxyEdge.length;
    }
    return undefined;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the longest edge of a query. The result is undefined when there are no edges.
 *
 * @param edgeQuery {query} : The edges to measure, or undefined.
 *
 * @return {{
 *              @field edge {query} : The longest edge.
 *              @field length {length} : Its length.
 * }}
 */
function getMaxLengthEdge(context is Context, edgeQuery)
{
    if (edgeQuery == undefined)
    {
        return undefined;
    }
    const edges = evaluateQuery(context, edgeQuery);
    const edgeData = mapArray(edges, function(edge)
        {
            return {
                    "edge" : edge,
                    "length" : evLength(context, { "entities" : edge })
                };
        });
    const maxEdge = max(edgeData, function(a, b)
        {
            return (a.length < b.length);
        });
    return maxEdge;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the curve definition with the largest radius among the swept edges.
 *
 * @param sweptEdgeQuery {query} : Swept edges of the frame.
 *
 * @return {map} : Returns the curve definition, or undefined if no edge has a radius.
 */
function getMaxRadiusEdge(context is Context, sweptEdgeQuery is Query)
{
    var edgeDefinitions = [];
    const edges = evaluateQuery(context, sweptEdgeQuery);
    // Keeps the definitions of edges that have a radius.
    for (var edge in edges)
    {
        try silent
        {
            const def = evCurveDefinition(context, { "edge" : edge, "returnBSplinesAsOther" : true });
            if (def.radius != undefined)
            {
                edgeDefinitions = append(edgeDefinitions, def);
            }
        }
    }

    const maxEdge = max(edgeDefinitions, function(a, b)
        {
            return (a.radius < b.radius);
        });
    return maxEdge;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the axis direction of a straight cylindrical frame.
 *
 * @param sweptFaceQuery {query} : Swept faces of the frame.
 *
 * @return {Vector} : Returns the cylinder axis direction, or undefined if the frame is not a straight cylinder.
 */
function getStraightCylinderDirection(context is Context, sweptFaceQuery is Query)
{
    // All swept faces must be cylinders.
    const numSweptFaces = size(evaluateQuery(context, sweptFaceQuery));
    const cylinderFaces = evaluateQuery(context, qGeometry(sweptFaceQuery, GeometryType.CYLINDER));
    const numCylinderFaces = size(cylinderFaces);
    if (numCylinderFaces == 0 || numCylinderFaces != numSweptFaces)
    {
        return undefined;
    }
    // Handle tube and extrusions with multiple lumens.
    const firstCylinder = evSurfaceDefinition(context, { "face" : cylinderFaces[0] });
    const cylinderDirectionWCS = firstCylinder.coordSystem.zAxis;

    for (var faceIndex = 1; faceIndex < size(cylinderFaces) - 1; faceIndex += 1)
    {
        const otherCylinder = evSurfaceDefinition(context, { "face" : cylinderFaces[faceIndex] });

        if (!parallelVectors(cylinderDirectionWCS, otherCylinder.coordSystem.zAxis))
        {
            return undefined; // Not a straight cylinder.
        }
    }
    return cylinderDirectionWCS;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length and angles of a frame that has no swept edges.
 * There are two possible cases for finding no swept edges:
 * 1. the beam never had swept edges (pipe or tube). This case is acceptable.
 * 2. geometric operations have removed them. This case is an error.
 *
 * @param topLevelId {Id} : Id of the feature, used to report warnings.
 * @param createdCurveId {Id} : Id used to create temporary curves.
 * @param beam {query} : The frame body.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param sweptFaceQuery {query} : Swept faces of the frame.
 * @param bodiesToDelete {box} : Box of a query, temporary bodies are appended to it.
 *
 * @return {map} : Returns a map with length, angle1 and angle2.
 */
function getLengthAndAnglesWithoutEdges(context is Context, topLevelId is Id, createdCurveId is Id, beam is Query,
    startFaceQuery is Query, endFaceQuery is Query, sweptFaceQuery is Query, bodiesToDelete is box) returns map
{
    // Handle straight cylinder pipe or tube.
    const cylinderDirectionWCS = getStraightCylinderDirection(context, sweptFaceQuery);
    if (cylinderDirectionWCS != undefined)
    {
        return getDimensionsForStraightBeam(context, beam, startFaceQuery, endFaceQuery, cylinderDirectionWCS);
    }

    // Handle circular swept pipe or tube.
    const constructedSweptEdgeQuery = createIsoParamCurves(context, createdCurveId + "curves", sweptFaceQuery, bodiesToDelete);
    var result = {};
    if (constructedSweptEdgeQuery != undefined)
    {
        // Use the constructed edges as proxy.
        result = getCircularArcBeamDimensions(context, topLevelId, beam, startFaceQuery, endFaceQuery, constructedSweptEdgeQuery);
    }
    else
    {
        // Report failure case.
        reportFeatureWarning(context, topLevelId, ErrorStringEnum.FRAME_MISSING_SWEPT_EDGES);
        result = buildBeamCutlistData(undefined, undefined, undefined);
    }
    return result;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length and angles of a frame from its swept edges.
 *
 * @param topLevelId {Id} : Id of the feature, used to report warnings.
 * @param beam {query} : The frame body.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param sweptEdgeQuery {query} : Swept edges of the frame.
 *
 * @return {map} : Returns a map with length, angle1 and angle2.
 */
function getLengthAndAnglesWithEdges(context is Context, topLevelId is Id, beam is Query, startFaceQuery is Query,
    endFaceQuery is Query, sweptEdgeQuery is Query) returns map
{
    var result = {};
    // A straight edge means a straight frame, otherwise it is treated as an arc.
    const straightSweptEdgeQuery = qGeometry(sweptEdgeQuery, GeometryType.LINE);
    const straightSweptEdges = evaluateQuery(context, straightSweptEdgeQuery);
    if (straightSweptEdges != [])
    {
        const lineData = evEdgeTangentLine(context, {
                    "edge" : straightSweptEdges[0],
                    "parameter" : 0
                });
        result = getDimensionsForStraightBeam(context, beam, startFaceQuery, endFaceQuery, lineData.direction);
    }
    else
    {
        result = getCircularArcBeamDimensions(context, topLevelId, beam, startFaceQuery, endFaceQuery, sweptEdgeQuery);
    }
    return result;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length and cut angles of a straight frame.
 * Assumes the beam is straight, so uses the bounding box to determine the total length, and the cap faces to compute angles.
 *
 * @param beam {query} : The frame body.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param direction {Vector} : Direction of the frame.
 *
 * @return {map} : Returns a map with length, angle1 and angle2.
 */
function getDimensionsForStraightBeam(context is Context, beam is Query, startFaceQuery is Query,
    endFaceQuery is Query, direction is Vector) returns map
{
    // Measures the length along the frame direction.
    const bbox = evBox3d(context, { "topology" : beam, "cSys" : coordSystem(plane(WORLD_ORIGIN, direction)), "tight" : true });
    var length = (bbox.maxCorner[2] - bbox.minCorner[2]);
    const startFacePlane = getPlaneFromCapFace(context, startFaceQuery);
    const endFacePlane = getPlaneFromCapFace(context, endFaceQuery);

    // Takes the reference directions from a planar cap face.
    var referenceDirection = undefined;
    var secondaryReferenceDir = undefined;

    if (startFacePlane != undefined)
    {
        referenceDirection = startFacePlane.x;
        secondaryReferenceDir = yAxis(startFacePlane);
    }
    else if (endFacePlane != undefined)
    {
        referenceDirection = endFacePlane.x;
        secondaryReferenceDir = yAxis(endFacePlane);
    }

    // Measures the angle of each cut.
    var startAngle = (startFacePlane != undefined) ? getAngle(startFacePlane.normal, direction, referenceDirection) : undefined;
    var endAngle = (endFacePlane != undefined) ? getAngle(-endFacePlane.normal, direction, referenceDirection) : undefined;

    // Measures again against the second direction when the first gives zero.
    if (startAngle == 0 * degree)
    {
        startAngle = (startFacePlane != undefined) ? getAngle(startFacePlane.normal, direction, secondaryReferenceDir) : undefined;
    }

    if (endAngle == 0 * degree)
    {
        endAngle = (endFacePlane != undefined) ? getAngle(-endFacePlane.normal, direction, secondaryReferenceDir) : undefined;
    }

    return buildBeamCutlistData(length, startAngle, endAngle);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length and cut angles of a frame swept along a circular arc.
 * Our heuristic is to use the LARGEST RADIUS edge to compute our lengths, attribute information to determine
 * where the swept body lies in space, and the cap faces to compute angles.
 *
 * @param topLevelId {Id} : Id of the feature, used to report warnings.
 * @param beam {query} : The frame body.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param sweptEdgeQuery {query} : Swept edges or proxy curves.
 *
 * @return {map} : Returns a map with length, angle1 and angle2.
 */
function getCircularArcBeamDimensions(context is Context, topLevelId is Id, beam is Query, startFaceQuery is Query,
    endFaceQuery is Query, sweptEdgeQuery is Query) returns map
{
    // Gets the max radius edge, which is later given a transform-invariant coordinate system.
    var maxEdge = getMaxRadiusEdge(context, sweptEdgeQuery);
    if (maxEdge == undefined)
    {
        reportFeatureWarning(context, topLevelId, ErrorStringEnum.FRAME_MISSING_SWEPT_EDGES);
        return buildBeamCutlistData(undefined, undefined, undefined);
    }

    // Points the arc coordinate system toward the beam centroid.
    const beamCentroid = evApproximateCentroid(context, {
                "entities" : beam
            });
    const beamCentroidInArcPlane = project(plane(maxEdge.coordSystem), beamCentroid);
    const xAxis = beamCentroidInArcPlane - maxEdge.coordSystem.origin;
    const arcCoordinateSystem = coordSystem(maxEdge.coordSystem.origin, xAxis, maxEdge.coordSystem.zAxis);

    // Creates a bounding box around each cap face.
    const startBoundingBox = evBox3d(context, {
                "topology" : startFaceQuery,
                "tight" : true,
                "coordSystem" : arcCoordinateSystem
            });

    const endBoundingBox = evBox3d(context, {
                "topology" : endFaceQuery,
                "tight" : true,
                "coordSystem" : arcCoordinateSystem
            });
    maxEdge.coordSystem = arcCoordinateSystem;

    // Calculates the length and the end angles.
    const startCenterInPlane = project(plane(arcCoordinateSystem), box3dCenter(startBoundingBox));
    const endCenterInPlane = project(plane(arcCoordinateSystem), box3dCenter(endBoundingBox));
    var sweptLength = getCircularArcBeamLength(context, topLevelId, startFaceQuery,
    endFaceQuery, sweptEdgeQuery, startCenterInPlane, endCenterInPlane, maxEdge);
    var startAngle = getCircularArcBeamFaceAngleAtClosestBoundingBoxCorner(context, maxEdge, startCenterInPlane, startFaceQuery);
    var endAngle = getCircularArcBeamFaceAngleAtClosestBoundingBoxCorner(context, maxEdge, endCenterInPlane, endFaceQuery);

    return buildBeamCutlistData(sweptLength, startAngle, endAngle);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the cut angle of an arc frame at the corner of the cut face closest to the arc axis.
 *
 * @param maxEdge {map} : Curve definition of the largest radius edge.
 * @param faceCenterInPlaneWCS {Vector} : Center of the cap face, projected into the arc plane.
 * @param faceQuery {query} : The cap faces.
 *
 * @return {angle} : Returns the angle, or undefined if the cut is not a plane square to the arc plane.
 */
function getCircularArcBeamFaceAngleAtClosestBoundingBoxCorner(context is Context, maxEdge is map,
    faceCenterInPlaneWCS is Vector, faceQuery is Query)
{
    // WCS: world coordinate system.
    // arcCoordinateSystem: The arc sits in the x-y plane of this coordinate system, with origin at the arc center
    // point.
    // edgeAlignedCoordinateSystem: This coordinate system has its z-axis as the beam tangent, centered on the
    // face bounding box.
    const arcCoordinateSystem = maxEdge.coordSystem;
    // Only report angles for cut faces where the cut face normal is in the plane of the arc (i.e. clean cut along
    // arc axis).
    const facePlaneWCS = getPlaneFromCapFace(context, faceQuery);
    if (facePlaneWCS == undefined || !perpendicularVectors(facePlaneWCS.normal, arcCoordinateSystem.zAxis))
    {
        return undefined;
    }

    // This bounding box simplifies finding points in the cut face plane closest to arc central axis.
    const edgeAlignedCoordinateSystem = coordSystem(faceCenterInPlaneWCS, arcCoordinateSystem.zAxis, facePlaneWCS.normal);
    const boundingBoxECS = evBox3d(context, {
                "topology" : faceQuery,
                "tight" : true,
                "cSys" : edgeAlignedCoordinateSystem
            });
    // This finds the point of the cut face bounding box that is closest to the arc axis.
    // First, construct an edge aligned bounding box around the cut faces. The min and max lie in the cut plane.
    const candidatePointsECS = [
            boundingBoxECS.minCorner,
            boundingBoxECS.maxCorner
        ];
    // Convert the points to WCS and project the corner points in to the arc plane.
    // Find the shortest vector between arc center and point. This is the closer corner in the cut face plane.
    const toCornersInPlaneWCS = mapArray(candidatePointsECS, function(point)
        {
            return arcCoordinateSystem.origin - project(plane(arcCoordinateSystem), toWorld(edgeAlignedCoordinateSystem, point));
        });

    const toClosestCornerInPlaneWCS = norm(toCornersInPlaneWCS[0]) < norm(toCornersInPlaneWCS[1]) ?
        toCornersInPlaneWCS[0] :
        toCornersInPlaneWCS[1];
    // Use the cross product to get the beam tangent.
    const tangentAtClosestCornerWCS = cross(arcCoordinateSystem.zAxis, toClosestCornerInPlaneWCS);
    const angle = getAngle(facePlaneWCS.normal, tangentAtClosestCornerWCS, facePlaneWCS.x);
    return angle;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Attempts to create NUM_ISOPARAM_CURVES on each swept face of a body.
 * These can be used as swept edge proxies for subsequent calculations.
 *
 * @param createdCurveId {Id} : Id of the curve operation.
 * @param sweptFaceQuery {query} : Swept faces of the frame.
 * @param bodiesToDelete {box} : Box of a query, the curve bodies are appended to it.
 *
 * @return {query} : Returns the created curve edges, or undefined if a surface is too complex to create curves.
 */
function createIsoParamCurves(context is Context, createdCurveId is Id, sweptFaceQuery is Query, bodiesToDelete is box)
{
    // Names the curves.
    var curveNames = [];
    for (var i = 0; i < NUM_ISOPARAM_CURVES; i += 1)
    {
        curveNames = append(curveNames, "c" ~ i);
    }

    // Builds a curve definition for each face.
    var curveDefinitions = [];
    for (var face in evaluateQuery(context, sweptFaceQuery))
    {
        const periodicity = evFacePeriodicity(context, { "face" : face });
        const curveType = getCurveType(periodicity);
        if (curveType == undefined)
        {
            // Fail immediately if there is any unusable surface.
            return undefined;
        }
        const curveDef = curveOnFaceDefinition(face, curveType, curveNames, NUM_ISOPARAM_CURVES);
        curveDefinitions = append(curveDefinitions, curveDef);
    }
    // Creates the curves and marks them for deletion.
    opCreateCurvesOnFace(context, createdCurveId, { "curveDefinition" : curveDefinitions });
    const curveQuery = qCreatedBy(createdCurveId, EntityType.EDGE);
    bodiesToDelete[] = append(bodiesToDelete[], qOwnerBody(curveQuery));
    return curveQuery;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the isoparametric curve direction for the periodicity of a face.
 *
 * @param periodicity {array} : Two booleans, the periodicity of the face in each direction.
 *
 * @return {FaceCurveCreationType} : Returns the curve type, or undefined if the face is not periodic.
 */
function getCurveType(periodicity is array)
{
    if (periodicity[0])
    {
        return FaceCurveCreationType.DIR1_AUTO_SPACED_ISO;
    }
    else if (periodicity[1])
    {
        return FaceCurveCreationType.DIR2_AUTO_SPACED_ISO;
    }
    return undefined;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the angle between the beam direction and the face normal.
 * Reported value will be in [0,90] degrees even if plane and tangent normals are misaligned.
 * An uncut beam is 0 degrees. An angle "nearly" zero means the cap face is "nearly" perpendicular.
 *
 * @param capPlaneNormal {Vector} : Normal of the cap plane.
 * @param beamTangent {Vector} : Tangent of the beam.
 * @param referenceDirection {Vector} : Not used.
 *
 * @return {angle} : Returns the angle.
 */
function getAngle(capPlaneNormal is Vector, beamTangent is Vector, referenceDirection is Vector)
{
    // This corrects for (anti) direction or (anti) face normal.
    var angle = angleBetween(capPlaneNormal, beamTangent);
    if (angle > 90 * degree)
    {
        angle = 180 * degree - angle;
    }

    // Returns exactly zero if near zero.
    if (angle < TOLERANCE.zeroAngle * degree)
    {
        angle = 0 * degree;
    }
    return angle;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the sweep angle, the angle subtended by the beam.
 * From the startWCS point, the frame segment is in the startBeamDirectionWCS direction.
 *
 * @param startWCS {Vector} : Start point of the sweep.
 * @param endWCS {Vector} : End point of the sweep.
 * @param startBeamDirectionWCS {Vector} : Beam direction at the start point.
 * @param maxEdge {map} : Curve definition of the largest radius edge.
 *
 * @return {angle} : Returns the swept angle.
 */
function getSweptAngle(context is Context, startWCS is Vector, endWCS is Vector, startBeamDirectionWCS is Vector, maxEdge is map) returns ValueWithUnits
{
    // If the cross products are codirectional the angle is the minor arc angle.
    const startInPlaneWCS = project(plane(maxEdge.coordSystem), startWCS);
    const endInPlaneWCS = project(plane(maxEdge.coordSystem), endWCS);
    const arcCenterWCS = maxEdge.coordSystem.origin;
    // Convert points in space to direction vectors.
    const toStartInPlaneWCS = startInPlaneWCS - arcCenterWCS;
    const toEndInPlaneWCS = endInPlaneWCS - arcCenterWCS;
    // There are three cases: 0 degree sweep, 360 degree sweep, and 180 degree sweep.
    // The first two are impossible so we early-exit here.
    if (parallelVectors(toStartInPlaneWCS, toEndInPlaneWCS))
    {
        return 180 * degree;
    }
    const startCrossEnd = cross(toStartInPlaneWCS, toEndInPlaneWCS);
    const startCrossBeamDir = cross(toStartInPlaneWCS, startBeamDirectionWCS);
    // Dot is a stable directional indication IFF:
    // 1. cross products are non-zero (startCrossBeamDir is always non-zero).
    // 2. cross products are collinear (either parallel or antiparallel).
    const minorSweptAngle = angleBetween(toStartInPlaneWCS, toEndInPlaneWCS);
    // Assumption 1 was already handled by the 180 degree early exit case.
    // Check assumption 2 and error if beams are malformed.
    if (isAtVersionOrLater(context, FeatureScriptVersionNumber.V1758_SWEPT_ANGLE_FIX))
    {
        verify(parallelVectors(startCrossEnd, startCrossBeamDir), "Non-collinear cross products");
    }
    // Use dot product to determine if sweptAngle is major or minor.
    const isAligned = dot(startCrossEnd, startCrossBeamDir) > 0;
    const sweptAngle = isAligned ? minorSweptAngle : (2 * PI * radian) - minorSweptAngle;
    return sweptAngle;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the length of an arc frame.
 * Uses bounding boxes at the ends to find the "max extent bounding box point", then uses that to compute the
 * largest possible sweep.
 *
 * @param topLevelId {Id} : Id of the feature, used to report warnings.
 * @param startFaceQuery {query} : Start cap faces.
 * @param endFaceQuery {query} : End cap faces.
 * @param sweptEdgeQuery {query} : Swept edges or proxy curves.
 * @param startInPlaneWCS {Vector} : Center of the start cap, projected into the arc plane.
 * @param endInPlaneWCS {Vector} : Center of the end cap, projected into the arc plane.
 * @param maxEdge {map} : Curve definition of the largest radius edge.
 *
 * @return {length} : Returns the arc length, or undefined on failure.
 */
function getCircularArcBeamLength(context is Context, topLevelId is Id, startFaceQuery is Query, endFaceQuery is Query,
    sweptEdgeQuery is Query, startInPlaneWCS is Vector, endInPlaneWCS is Vector, maxEdge is map)
{
    // Finds the beam direction at each end.
    var startBeamDirectionWCS;
    var endBeamDirectionWCS;
    try silent
    {
        startBeamDirectionWCS = getBeamDirectionAtFace(context, startFaceQuery, sweptEdgeQuery);
        endBeamDirectionWCS = getBeamDirectionAtFace(context, endFaceQuery, sweptEdgeQuery);
    }
    catch
    {
        reportFeatureWarning(context, topLevelId, ErrorStringEnum.FRAME_CUTLIST_NO_END_FACE_EDGE_GEOMETRY_PAIR);
        return undefined;
    }
    // Finds the farthest point of each end.
    const maxStartPointWCS = getApproximateFarthestPointAlongArc(context, startInPlaneWCS, startFaceQuery, startBeamDirectionWCS,
        maxEdge);
    const maxEndPointWCS = getApproximateFarthestPointAlongArc(context, endInPlaneWCS, endFaceQuery, endBeamDirectionWCS,
        maxEdge);

    // Calculates the swept angle and the length of the arc.
    var sweptAngle;
    try silent
    {
        sweptAngle = getSweptAngle(context, maxStartPointWCS, maxEndPointWCS, startBeamDirectionWCS, maxEdge);
    }
    catch
    {
        reportFeatureWarning(context, topLevelId, ErrorStringEnum.FRAME_CUTLIST_NO_END_FACE_EDGE_GEOMETRY_PAIR);
        return undefined;
    }
    const sweptLength = maxEdge.radius * sweptAngle.value;
    return sweptLength;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a point at or beyond the farthest extent of the frame at one end.
 *
 * @param faceCenterInPlaneWCS {Vector} : Center of the cap face, projected into the arc plane.
 * @param faceQuery {query} : The cap faces.
 * @param beamDirWCS {Vector} : Beam direction at this end.
 * @param maxEdge {map} : Curve definition of the largest radius edge.
 *
 * @return {Vector} : Returns a point in world coordinates.
 */
function getApproximateFarthestPointAlongArc(context is Context, faceCenterInPlaneWCS is Vector, faceQuery is Query,
    beamDirWCS is Vector, maxEdge is map)
{
    const xAxis = faceCenterInPlaneWCS - maxEdge.coordSystem.origin;
    const zAxis = maxEdge.coordSystem.zAxis;
    // This coordinate system is "ECS".
    const edgeAlignedCoordinateSystem = coordSystem(faceCenterInPlaneWCS, xAxis, zAxis);
    const edgeAlignedBB = evBox3d(context, {
                "topology" : faceQuery,
                "tight" : true,
                "cSys" : edgeAlignedCoordinateSystem
            });

    // There are ways to iteratively converge to an exact solution, but users only need a strict overestimate.
    // A simple strict overestimate comes from the bounding box around the end faces.
    // The "near" corners are the corners closer to the center.
    // Of the near corners, use the one that is opposite the beam direction.
    const minPoint = edgeAlignedBB.minCorner;
    const maxPoint = edgeAlignedBB.maxCorner;
    const nearCornersECS = [vector(minPoint[0], minPoint[1], minPoint[2]), vector(minPoint[0], maxPoint[1], minPoint[2])];
    const beamDirECS = fromWorld(edgeAlignedCoordinateSystem).linear * beamDirWCS;
    const nearPointECS = dot(nearCornersECS[0], beamDirECS) < dot(nearCornersECS[1], beamDirECS) ?
        nearCornersECS[0] : nearCornersECS[1];
    const nearPointWCS = toWorld(edgeAlignedCoordinateSystem, nearPointECS);
    return nearPointWCS;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds the first face and edge that touch.
 * Real swept edges would have adjacency information but created curves do not, so proximity is used instead of
 * topology. Throws a regeneration error if no pair is found.
 *
 * @param faceQuery {query} : Cap faces.
 * @param sweptEdgeQuery {query} : Swept edges or proxy curves.
 *
 * @return {{
 *              @field face {query} : The face.
 *              @field edge {query} : The edge.
 *              @field parameter {number} : Parameter of the edge end that touches the face.
 * }}
 */
function getFaceEdgeAdjacentPair(context is Context, faceQuery is Query, sweptEdgeQuery is Query) returns map
{
    const edges = evaluateQuery(context, sweptEdgeQuery);
    const faces = evaluateQuery(context, faceQuery);

    for (var edge in edges)
    {
        for (var face in faces)
        {
            const distanceResult = try silent(evDistance(context, {
                            "side0" : edge,
                            "side1" : face
                        }));

            if (distanceResult == undefined)
            {
                continue;
            }

            if (tolerantEquals(0 * meter, distanceResult.distance))
            {
                const parameter = distanceResult.sides[0].parameter;
                // Verify at a line endpoint.
                verify(tolerantEquals(parameter, 0) || tolerantEquals(parameter, 1), "Didn't find edge end point");
                return { "face" : face, "edge" : edge, "parameter" : parameter };
            }
        }
    }
    throw regenError("No face-edge adjacent pair at cap face");
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Uses a face and edge adjacent pair (in terms of distance, not topology) to find the direction towards the
 * beam body.
 *
 * @param faceQuery {query} : Cap faces.
 * @param sweptEdgeQuery {query} : Swept edges or proxy curves.
 *
 * @return {Vector} : Returns the direction.
 */
function getBeamDirectionAtFace(context is Context, faceQuery is Query, sweptEdgeQuery is Query) returns Vector
{
    const adjacentPair = getFaceEdgeAdjacentPair(context, faceQuery, sweptEdgeQuery);
    const edgeTangentLine = evEdgeTangentLine(context, {
                "edge" : adjacentPair.edge,
                "parameter" : adjacentPair.parameter
            });
    const sweepDirection = tolerantEquals(adjacentPair.parameter, 0) ?
        edgeTangentLine.direction :
        -1 * edgeTangentLine.direction;
    return sweepDirection;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the plane of a set of cap faces.
 *
 * @param capFaceQuery {query} : Cap faces.
 *
 * @return {Plane} : Returns the plane, or undefined if the faces are not all planar and coplanar.
 */
function getPlaneFromCapFace(context is Context, capFaceQuery is Query)
{
    const capFaces = evaluateQuery(context, capFaceQuery);
    const capPlane = try silent(evPlane(context, { "face" : capFaces[0] }));

    // If there are multiple faces they must all be coplanar.
    for (var i = 1; i < size(capFaces); i += 1)
    {
        const otherPlane = try silent(evPlane(context, { "face" : capFaces[i] }));
        if (capPlane == undefined || otherPlane == undefined || !coplanarPlanes(capPlane, otherPlane))
        {
            return undefined;
        }
    }
    return capPlane;
}

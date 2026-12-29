
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1675;
import(path : "onshape/std/geometry.fs", version : "1675.0");

// Enums {
/**
 * Enum for sub feature type.
 *
 * @value EXTRUDE : Extrude.
 * @value REVOLVE : Revolve.
 */
export enum FeatureType
{
    annotation { "Name" : "Extrude" }
    EXTRUDE,
    annotation { "Name" : "Revolve" }
    REVOLVE
}

/**
 * Enum for sub feature boolean.
 *
 * @value NEW : New.
 * @value ADD : Add.
 * @value SUBTRACT : Subtract.
 */
export enum FeatureBool
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT
}

// Enums }

/**
 * Returns a plane aligned with a specified axis of another plane.
 * Specified axis is string, can be: "x" or "y".
 *
 * @param originalPlane {Plane} : Original plane that is to be re-aligned.
 * @param referencePlane {Plane} : Reference plane that original will be aligned with.
 * @param alignmentAxis {string} : "x" or "y" will determine which axis the new plane is aligned with.
 *
 * @return {Plane} : Returns a plane that is aligned with the selected axis of the reference plane.
 */
export function alignedPlane(originalPlane, referencePlane, alignmentAxis)
{
    // Creates a variable for later use.
    var newOrigin;

    // Compares selected axis string and gives a new value to newOrigin.
    // If aligned with y, the x distance will be measured.
    if (alignmentAxis == "y")
    {
        const referenceOriginX = worldToPlane3D(originalPlane, referencePlane.origin)[0];
        newOrigin = planeToWorld3D(originalPlane) * vector(referenceOriginX, 0 * inch, 0 * inch);
    }

    // If aligned with x, the y distance will be measured.
    else if (alignmentAxis == "x")
    {
        const referenceOriginY = worldToPlane3D(originalPlane, referencePlane.origin)[1];
        newOrigin = planeToWorld3D(originalPlane) * vector(0 * inch, referenceOriginY, 0 * inch);
    }

    // Creates a new plane based on the new origin.
    const newPlane = plane(newOrigin, originalPlane.normal, originalPlane.x);

    // Returns the new plane.
    return newPlane;
}

/**
 * Creates a plane at each bounding corner: topLeft, topRight, bottomLeft, and bottomRight.
 *
 * @param qFaces {query} : A query of faces or a single face.
 *
 * @return {{
 *              @field topLeft {Plane} : Plane at the top left of the boundary.
 *              @field topRight {Plane} : Plane at the top right of the boundary.
 *              @field bottomLeft {Plane} : Plane at the bottom left of the boundary.
 *              @field bottomRight {Plane} : Plane at the bottom right of the boundary.
 * }}
 */
export function boundingPlanes(context is Context, qFaces)
{
    // Creates an empty map to be updated.
    var toReturn = {};

    // Creates an eval plane.
    const evalPlane = evPlane(context, {
                "face" : evaluateQuery(context, qFaces)[0]
            });

    // Creates a bounding box.
    const bbox = evBox3d(context, {
                "topology" : qFaces,
                "tight" : true
            });

    // Stores the vertices of the box corners in the toReturn map.
    toReturn.topRight = bbox.maxCorner;
    toReturn.bottomLeft = bbox.minCorner;
    toReturn.topLeft = vector(toReturn.bottomLeft[0], toReturn.topRight[1], toReturn.topRight[2]);
    toReturn.bottomRight = vector(toReturn.topRight[0], toReturn.bottomLeft[1], toReturn.bottomLeft[2]);

    // Loops through each key in the toReturn map creating a plane for key in the map.
    for (var key, value in toReturn)
    {
        const newPlane = plane(toReturn[key], evalPlane.normal, evalPlane.x);
        toReturn = mergeMaps(toReturn, { toString(key) : newPlane });
    }

    // Returns the toReturn map.
    return toReturn;
}

/**
 * Calculates the center plane from a query of faces.
 *
 * @param qFaces {query} : A query of faces or a single face.
 *
 * @return {Plane} : Returns a plane parallel and centered with the input faces.
 */
export function centerFacesPlane(context is Context, qFaces)
{
    // Creates a bounding box.
    const centerBox = evBox3d(context, {
                "topology" : qFaces,
                "tight" : true
            });

    // Finds the center of the box.
    const center = box3dCenter(centerBox);

    // Creates the initial plane for reference.
    const initialPlane = evPlane(context, {
                "face" : evaluateQuery(context, qFaces)[0]
            });

    // Gets the centroid with respect to the initial plane.
    const planarCentroid = worldToPlane(initialPlane, center);

    // Creates a center plane.
    // Placed in the center of qAll so that view distances can be compared.
    const centroidPlane = plane(planeToWorld(initialPlane, planarCentroid), initialPlane.normal, initialPlane.x);

    // Returns the centroid plane.
    return centroidPlane;
}

/**
 * Creates dashed surfaces to appear like "lines".
 *
 * @param opId : A unique id for operations to use.
 * @param sketchPlane {Plane} : A plane for the surfaces to lie.
 * @param startPoint {Vector} : Vector for the start point of the line.
 * @param endPoint {Vector} : Vector for the end point of the line.
 * @param lineThickness {length} : A value with units for the line thickness.
 * @param spacing {length} : The length used to work out how many dashes fit along the line.
 * @param debugColor {DebugColor} : Select the color of line.
 * @param keepSurfacesBool {boolean} : Keep the lines as surfaces.
 * @param hideDashedLines {boolean} : Do not show the dashed lines.
 *
 * @return {{
 *              @field surfaces {query} : Surfaces representing dashed lines.
 *              @field toDelete {query} : A query of items to delete.
 * }}
 */
export function dashedLine(context is Context, id is Id, opId, sketchPlane, startPoint, endPoint, lineThickness, spacing, debugColor is DebugColor, keepSurfacesBool, hideDashedLines)
{
    // This function has been created with a longer process with the
    // intention of adding curved edge inputs in the future for use with other features.

    // Creates an empty map to be updated.
    var toReturn = {};
    toReturn.toDelete = qNothing();

    // Creates a spline between the given start and end point.
    const fitId = id + opId + "fitDash";
    opFitSpline(context, fitId, {
                "points" : [startPoint, endPoint]
            });

    const spline = qCreatedBy(fitId, EntityType.EDGE);
    const splineDir = extractDirection(context, spline);
    toReturn.toDelete = qUnion([toReturn.toDelete, spline]);

    const dirPlane = plane(startPoint, sketchPlane.normal, splineDir);

    // Extrudes the spline in both directions tangent to sketchPlane.
    // To be replaced with ruled surface in the future for curved dashed lines.
    const extrudeId = id + opId + "extrudeDash";
    opExtrude(context, extrudeId, {
                "entities" : spline,
                "direction" : yAxis(dirPlane),
                "endBound" : BoundingType.BLIND,
                "endDepth" : lineThickness / 2,
                "startBound" : BoundingType.BLIND,
                "startDepth" : lineThickness / 2
            });

    const surface = qCreatedBy(extrudeId, EntityType.FACE);
    toReturn.toDelete = qUnion([toReturn.toDelete, surface]);

    // Evaluates the total length of the spline.
    const totalLength = evLength(context, {
                "entities" : spline
            });

    // Calculates the quantity based on the total length of the spline and the given spacing.
    var qty = round(totalLength / spacing);

    // Adjusts the quantity so that dashed lines start and end uniformly each time.
    if (qty % 2 != 0)
    {
        qty = qty + 1;
    }

    const point1 = evEdgeCurvature(context, {
                "edge" : spline,
                "parameter" : 0
            });

    // Creates a plane for split face operation.
    const planeId = id + opId + "planeDash";
    opPlane(context, planeId, {
                "plane" : plane(point1.frame)
            });

    const splitPlane = qCreatedBy(planeId, EntityType.BODY);
    toReturn.toDelete = qUnion([toReturn.toDelete, splitPlane]);

    // Patterns with curved pattern with the intention of adding spline functionality in the future.
    const patternId = id + opId + "patternDash";
    curvePattern(context, patternId, {
                "patternType" : PatternType.PART,
                "entities" : splitPlane,
                "edges" : spline,
                "instanceCount" : qty
            });

    const patternedParts = qCreatedBy(patternId, EntityType.FACE);
    toReturn.toDelete = qUnion([toReturn.toDelete, patternedParts]);

    // Splits the face of the surface.
    const splitFaceId = id + opId + "splitDash";
    opSplitFace(context, splitFaceId, {
                "faceTargets" : surface,
                "planeTools" : patternedParts
            });
    const splitFaces = qAdjacent(surface, AdjacencyType.EDGE, EntityType.FACE);
    const evalSplitFaces = evaluateQuery(context, splitFaces);

    // Re-orders faces.
    var orderedFaces = qNothing();

    for (var i = 0; i < size(evalSplitFaces); i += 1)
    {
        const newQuery = qSubtraction(splitFaces, orderedFaces);
        const nextFace = qClosestTo(newQuery, point1.frame.origin);
        orderedFaces = qUnion([orderedFaces, nextFace]);
    }

    const evalOrderedFaces = evaluateQuery(context, orderedFaces);
    var everyOtherFace = qNothing();

    // Finds every other face to create the dashed line appearance.
    for (var i = 0; i < size(evalOrderedFaces); i += 1)
    {
        if (i % 2 != 0)
        {
            everyOtherFace = qUnion([everyOtherFace, evalOrderedFaces[i]]);
        }
    }

    // Debugs every other face to show dashed lines in the given color.
    if (!hideDashedLines)
    {
        debug(context, everyOtherFace, debugColor);
    }

    // Offsets dashed faces if keepSurfacesBool is true.
    if (keepSurfacesBool)
    {
        const surfaceId = id + opId + "offsetSurfaceDash";
        offsetSurface(context, surfaceId, {
                    "surfacesAndFaces" : everyOtherFace,
                    "offset" : 0 * inch
                });

        const dashedParts = qCreatedBy(surfaceId, EntityType.BODY);

        toReturn.surfaces = dashedParts;
    }

    return toReturn;
}

/**
 * Groups tangent connected faces and places them in a map.
 *
 * @param qFaces {query} : A query of faces.
 *
 * @return {map} : Returns a map containing a sub map for each group of faces.
 */
export function groupFaces(context is Context, qFaces)
{
    // Creates pre-loop variables for use within the loop.
    var all = qFaces;
    var evalAll = evaluateQuery(context, all);
    var groups = {};
    var count = 0;

    // Loops through all items in the evalAll array.
    // As loop continues, tangent connected faces are grouped together then removed from the "all" query.
    // In turn, reducing the items to loop through until there are no more queries within "all".
    for (var item in evalAll)
    {
        count += 1;

        if (!isQueryEmpty(context, all))
        {
            const groupedFaces = qTangentConnectedFaces(evalAll[0]);
            groups = mergeMaps(groups, { "group" ~ count : groupedFaces });
            all = qSubtraction(all, groupedFaces);
            evalAll = evaluateQuery(context, all);
        }
    }

    // Returns groups map.
    return groups;
}

/**
 * Calculates the max boundary comparing x and y using evBox3d.
 *
 * @param topology {query} : The entity or entities to find the max bounding dimension.
 *
 * @return {length} : Returns the largest value with units in absolute form.
 */
export function maxBoundary(context is Context, topology)
{
    // Creates a bounding box.
    const frontBox = evBox3d(context, {
                "topology" : topology,
                "tight" : false
            });

    // Extracts the x and y dimensions from the box.
    // Reference Tim: https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92
    // Thanks Tim!
    const x = frontBox.maxCorner[0] - frontBox.minCorner[0];
    const y = frontBox.maxCorner[1] - frontBox.minCorner[1];

    // Compares the x and y values. Returns the largest value.
    var depth = x > y ? x : y;

    // Returns the abs of depth.
    return abs(depth);
}

/**
 * Returns a map of queries sorted into 3rd angle views: front, right, and top.
 *
 * @param groups {map} : A map of queries.
 * @param qAll {query} : A query of all relevant views for calculating front, right, or top orientation.
 *
 * @return {map} : Returns a map of queries sorted into the following keys: front, right, top.
 */
export function sortGroups3rdAngle(context is Context, groups, qAll)
{
    // Creates an evaluation plane.
    const evalPlane = centerFacesPlane(context, qAll);

    // Ensures that the coord system is far enough to the bottom left of all of the selected entities.
    const maxBoundary = maxBoundary(context, qAll);

    // Vertices to measure to in order to determine the orientation of the current group within the following loop.
    var measureVerteces = {};
    measureVerteces.front = plane(planeToWorld(evalPlane, vector(-maxBoundary, -maxBoundary)), evalPlane.normal, evalPlane.x).origin;
    measureVerteces.right = plane(planeToWorld(evalPlane, vector(maxBoundary, 0 * inch)), evalPlane.normal, evalPlane.x).origin;
    measureVerteces.top = plane(planeToWorld(evalPlane, vector(0 * inch, maxBoundary)), evalPlane.normal, evalPlane.x).origin;

    // Creates a pre-loop variable containing an empty map.
    var sortedGroups = {};

    // For each group, find which measure vertex this group is closest to. Then, rename that group according to that vertex.
    for (var key, value in groups)
    {
        const centroid = evApproximateCentroid(context, {
                    "entities" : groups[key]
                });

        var closestVertexDistance = 1e200 * meter; // A really large number.
        var closestVertex;

        for (var key, vertex in measureVerteces)
        {
            const distance = evDistance(context, {
                            "side0" : centroid,
                            "side1" : vertex
                        }).distance;

            if (distance < closestVertexDistance)
            {
                closestVertexDistance = distance;
                closestVertex = key;
            }
        }

        // Adds sorted group to the sorted groups map.
        sortedGroups = mergeMaps(sortedGroups, { toString(closestVertex) : value });
    }

    // Returns the sorted groups.
    return sortedGroups;
}

/**
 * Creates a surface and transforms it to a new location.
 *
 * @param opId : A unique id for operations to use.
 * @param view {query} : A query of faces or a single face.
 * @param fromPlane {Plane} : Plane to transform from.
 * @param toPlane {Plane} : Plane to transform to.
 * @param transformBool {boolean} : Transform this surface.
 *
 * @return {query} : Returns a surface.
 */
export function surfaceAndTransform(context is Context, id is Id, opId, view, fromPlane, toPlane, transformBool)
{
    // Offsets surface, transforms, and extrudes if view exists.
    if (!isQueryEmpty(context, view))
    {
        // Offsets surface.
        const surfaceId = id + opId + "offsetSurface";
        offsetSurface(context, surfaceId, {
                    "surfacesAndFaces" : view,
                    "offset" : 0 * inch
                });

        var surface = qCreatedBy(surfaceId, EntityType.BODY);

        // Sets color to red.
        const colorConvert = 1 / 256;

        setProperty(context, {
                    "entities" : surface,
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(226 * colorConvert, 48 * colorConvert, 11 * colorConvert)
                });

        // Transforms view if necessary.
        if (transformBool)
        {
            const transformId = id + opId + "transformSurface";
            opTransform(context, transformId, {
                        "bodies" : surface,
                        "transform" : transform(fromPlane, toPlane)
                    });
        }

        surface = qCreatedBy(surfaceId, EntityType.FACE);

        // Returns surface.
        return surface;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Reports input errors.
 *
 * @param viewMap {map} : A map containing relevant info for each view.
 *
 * @return {boolean} : Returns true if there are input errors.
 */
export function errorReport(context is Context, id is Id, viewMap)
{
    var hasErrors = false;

    // Reports error if front view is empty.
    if (isQueryEmpty(context, viewMap.front.face))
    {
        reportFeatureWarning(context, id, "Select a face for the front view.");
        hasErrors = true;
    }
    else if (isQueryEmpty(context, viewMap.top.face) && isQueryEmpty(context, viewMap.side.face))
    {
        reportFeatureWarning(context, id, "Select a face for at least one other view.");
        hasErrors = true;
    }

    return hasErrors;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Loops the dashedLine function multiple times.
 *
 * @param viewMap {map} : A map containing relevant info for each view.
 * @param hideDashedLines {boolean} : Do not show the dashed lines.
 *
 * @return {query} : Items to delete.
 */
export function loopDashedLines(context is Context, id is Id, viewMap, hideDashedLines)
{
    // Calculates line thickness and spacing.
    const maxDim = maxBoundary(context, viewMap.front.face);
    const lineThickness = maxDim * 0.05;
    const lineSpacing = maxDim * 0.1;

    // A pre-statement array to be filled with the following info and looped.
    // dashedConnections: [first connection, second connection, alignment direction, debug color]
    var dashedConnections = [];

    // Gets the bounding planes for the front face.
    const bPlaneFront = boundingPlanes(context, viewMap.front.face);

    if (!isQueryEmpty(context, viewMap.side.face))
    {
        // Gets the bounding planes for the right face.
        const bPlaneRight = boundingPlanes(context, viewMap.side.face);

        dashedConnections = append(dashedConnections, [bPlaneFront.topRight, bPlaneRight.topLeft, "x", DebugColor.RED]);
        dashedConnections = append(dashedConnections, [bPlaneFront.bottomRight, bPlaneRight.bottomLeft, "x", DebugColor.RED]);
    }

    if (!isQueryEmpty(context, viewMap.top.face))
    {
        // Gets the bounding planes for the top face.
        const bPlaneTop = boundingPlanes(context, viewMap.top.face);

        dashedConnections = append(dashedConnections, [bPlaneFront.topRight, bPlaneTop.bottomRight, "y", DebugColor.GREEN]);
        dashedConnections = append(dashedConnections, [bPlaneFront.topLeft, bPlaneTop.bottomLeft, "y", DebugColor.GREEN]);
    }

    // Creates pre-loop variables.
    var dashTrash = qNothing();
    var count = 0;

    // Loops through each set of points in the dashed connections array.
    // For each connection, a dashed line will be created.
    for (var connection in dashedConnections)
    {
        count += 1;
        const startPoint = connection[1].origin;
        const endPoint = alignedPlane(connection[0], connection[1], connection[2]).origin;

        const dash = dashedLine(context, id + id, count, bPlaneFront.topRight, startPoint, endPoint, lineThickness, lineSpacing, connection[3], false, hideDashedLines);

        dashTrash = qUnion([dashTrash, dash.toDelete]);
    }

    // Returns the items to delete.
    return dashTrash;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Loops through each value in the viewMap creating parts to intersect.
 *
 * @param viewMap {map} : A map containing relevant info for each view.
 * @param refOriginsBool {boolean} : Override reference origins.
 * @param refSurfacesBool {boolean} : Keep reference surfaces after they are transformed.
 * @param hideRefOriginBool {boolean} : Do not create reference mate connectors.
 * @param hideOriginsNoFront {boolean} : Still create the front view mate connector when reference origins are hidden.
 *
 * @return {{
 *              @field partsToIntersect {query} : A query of parts to intersect.
 *              @field toDelete {query} : A query of items to delete.
 * }}
 */
export function partsToIntersect(context is Context, id is Id, viewMap, refOriginsBool, refSurfacesBool, hideRefOriginBool, hideOriginsNoFront)
{
    // Calculates the extrude depth for intersections.
    const extrudeDepth = maxBoundary(context, qUnion([viewMap.front.face, viewMap.side.face, viewMap.top.face]));

    // Creates pre-loop variables.
    var toReturn = viewMap;
    toReturn.partsToIntersect = qNothing();
    toReturn.toDelete = qNothing();

    // Loops 3 times for the viewMap: front, side, and top.
    // Each loop offsets a surface, transforms the surface, then extrudes the surface.
    for (var key, value in viewMap)
    {
        // Only proceed if query is not empty.
        if (!isQueryEmpty(context, value.face))
        {
            var transformBool = true;

            // Only proceeds if reference origins is false, or if true and no reference has been selected.
            if (!refOriginsBool || refOriginsBool && isQueryEmpty(context, viewMap[key].origin))
            {
                toReturn[key].fromPlane = centerFacesPlane(context, value.face);

                if (key == "side")
                {
                    toReturn[key].fromPlane = alignedPlane(toReturn[key].fromPlane, toReturn.front.fromPlane, "x");
                }
                else if (key == "top")
                {
                    toReturn[key].fromPlane = alignedPlane(toReturn[key].fromPlane, toReturn.front.fromPlane, "y");
                }

                // Creates mate connectors if hideRefOrigins is not true.
                if (!hideRefOriginBool || (hideOriginsNoFront && key == "front"))
                {
                    const mateId = id + viewMap[key].id + "originMate";
                    opMateConnector(context, mateId, {
                                "coordSystem" : planeToCSys(toReturn[key].fromPlane),
                                "owner" : qNothing()
                            });
                }
            }
            else
            {
                // If reference is true and query is not empty, use selected mate connector.
                toReturn[key].fromPlane = evMateConnector(context, { "mateConnector" : viewMap[key].origin })->plane();
            }

            // If current loop is front, calculate front fromPlane as well as toPlanes for all views.
            if (key == "front")
            {
                // Front plane placed here for easier access.
                const frontPlane = toReturn.front.fromPlane;

                toReturn.front.toPlane = frontPlane; // Needed for extrude direction.
                toReturn.side.toPlane = plane(frontPlane.origin, frontPlane.x, -frontPlane.normal);
                toReturn.top.toPlane = plane(frontPlane.origin, yAxis(frontPlane), frontPlane.x);

                // Front view does not need to be transformed.
                transformBool = false;
            }

            // Offsets surface and transforms to toPlane.
            const surface = surfaceAndTransform(context, id, viewMap[key].id, viewMap[key].face, toReturn[key].fromPlane, toReturn[key].toPlane, transformBool);

            // Keeps reference surfaces if necessary.
            if (!refSurfacesBool)
            {
                toReturn.toDelete = qUnion([toReturn.toDelete, surface]);
            }

            // Extrudes surface.
            const extrudeId = id + viewMap[key].id + "extrudeView";
            opExtrude(context, extrudeId, {
                        "entities" : surface,
                        "direction" : toReturn[key].toPlane.normal,
                        "endBound" : BoundingType.BLIND,
                        "endDepth" : extrudeDepth,
                        "startBound" : BoundingType.BLIND,
                        "startDepth" : extrudeDepth
                    });

            const extrudedPart = qCreatedBy(extrudeId, EntityType.BODY);
            toReturn.partsToIntersect = qUnion([toReturn.partsToIntersect, extrudedPart]);
        }
    }

    // Returns toReturn.
    return toReturn;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * A sub feature function that returns the original part with the extruded item.
 *
 * @param viewMap {map} : A map containing relevant info for each view.
 * @param subFeaturesArray {array} : An array from the array parameter definition.features.
 * @param intersectedPart {query} : The part to boolean this extruded part with.
 *
 * @return {{
 *              @field toDelete {query} : A query of items to delete.
 * }}
 */
export function subFeature(context is Context, id is Id, viewMap, subFeaturesArray, intersectedPart)
{
    // Creates pre-loop variables.
    var toReturn = {};
    toReturn.subFeatureParts = qNothing();
    toReturn.toDelete = qNothing();
    toReturn.toNew = qNothing();
    var toAdd = qNothing();
    var toSubtract = qNothing();

    // Loops the operation process for each item in the array.
    for (var i = 0; i < size(subFeaturesArray); i += 1)
    {
        // Reports errors if queries are empty.
        var subFeaturePrefix;
        if (subFeaturesArray[i].featureType == FeatureType.EXTRUDE)
        {
            subFeaturePrefix = "Extrude " ~ toString(i + 1) ~ " failed: ";
        }
        else if (subFeaturesArray[i].featureType == FeatureType.REVOLVE)
        {
            subFeaturePrefix = "Revolute " ~ toString(i + 1) ~ " failed: ";
        }

        if (isQueryEmpty(context, subFeaturesArray[i].face))
        {
            reportFeatureWarning(context, id, subFeaturePrefix ~ "Select faces to extrude or revolute.");
        }
        else if (subFeaturesArray[i].featureType == FeatureType.EXTRUDE && isQueryEmpty(context, subFeaturesArray[i].endDepth))
        {
            reportFeatureWarning(context, id, subFeaturePrefix ~ "Select end depth vertex.");
        }
        else if (subFeaturesArray[i].featureType == FeatureType.EXTRUDE && isQueryEmpty(context, subFeaturesArray[i].startDepth))
        {
            reportFeatureWarning(context, id, subFeaturePrefix ~ "Select start depth vertex.");
        }
        else if (subFeaturesArray[i].featureType == FeatureType.REVOLVE && isQueryEmpty(context, subFeaturesArray[i].revoluteAxis))
        {
            reportFeatureWarning(context, id, subFeaturePrefix ~ "Select revolute axis.");
        }

        try
        {
            // Determine fromPlane for this sub feature.
            const centerVertetx = centerFacesPlane(context, subFeaturesArray[i].face).origin;
            const closestGroup = qClosestTo(qUnion([viewMap.front.face, viewMap.side.face, viewMap.top.face]), centerVertetx);
            const sideIntersect = qIntersection([viewMap.side.face, closestGroup]);
            const topIntersect = qIntersection([viewMap.top.face, closestGroup]);

            // Start assuming the selected face is in the front view.
            var fromPlane = qNothing();
            var toPlane = viewMap.front.toPlane;
            var measurePlane;
            var extrudeDirection = viewMap.front.toPlane.normal;
            var transformBool = false;
            var revoluteAxis;

            // If selected face is from the side view or top view
            if (evaluateQuery(context, sideIntersect)->size() != 0)
            {
                transformBool = true;
                fromPlane = viewMap.side.fromPlane;
                toPlane = viewMap.side.toPlane;
                measurePlane = plane(toPlane.origin, toPlane.normal, toPlane.x);
            }
            else if (evaluateQuery(context, topIntersect)->size() != 0)
            {
                transformBool = true;
                fromPlane = viewMap.top.fromPlane;
                toPlane = viewMap.top.toPlane;
                measurePlane = plane(toPlane.origin, toPlane.normal, toPlane.x);
            }
            else // Face must belong to front view.
            {
                if (subFeaturesArray[i].featureType == FeatureType.EXTRUDE)
                {
                    const sortedVertex = sortGroups3rdAngle(context, { "group1" : subFeaturesArray[i].endDepth }, qUnion([viewMap.front.face, viewMap.side.face, viewMap.top.face]));
                    var key = keys(sortedVertex)[0];
                    var sign = 1;

                    // Adjust key to viewMap definition. Sorted key is "right" for future use where more views are acceptable: right, left, bottom, etc...
                    if (key == "right")
                    {
                        key = "side";
                        measurePlane = plane(viewMap[key].fromPlane.origin, -viewMap[key].fromPlane.x, yAxis(viewMap[key].fromPlane));
                    }
                    else if (key == "top")
                    {
                        measurePlane = plane(viewMap[key].fromPlane.origin, -yAxis(viewMap[key].fromPlane), viewMap[key].fromPlane.x);
                    }
                    else
                    {
                        reportFeatureWarning(context, id, subFeaturePrefix ~ "Could not detect view orientation.");
                    }
                }
                else
                {
                    fromPlane = viewMap.front.fromPlane;
                }
            }

            var part;
            const surface = surfaceAndTransform(context, id, toString(i) ~ "surface", subFeaturesArray[i].face, fromPlane, toPlane, transformBool);

            if (subFeaturesArray[i].featureType == FeatureType.EXTRUDE)
            {
                const depths = [subFeaturesArray[i].endDepth, subFeaturesArray[i].startDepth];
                var arrangeDepths = [];

                for (var k = 0; k < 2; k += 1)
                {
                    const vertex = evVertexPoint(context, {
                                "vertex" : depths[k]
                            });

                    // Takes the z value of the vertex based on the toPlane
                    // This captures the positive and negative value as well.
                    const depth = worldToPlane3D(measurePlane, vertex)[2];

                    arrangeDepths = append(arrangeDepths, depth);

                    // Re-order depth entities so that it acts the way the user expects the first time.
                    if (k == 1 && depth < arrangeDepths[0])
                    {
                        arrangeDepths = [depth, arrangeDepths[0]];
                    }
                }

                // Extrudes the surface the measured depths.
                const extrudeId = id + i * 100 + "extrudeFeature";
                opExtrude(context, extrudeId, {
                            "entities" : surface,
                            "direction" : toPlane.normal,
                            "endBound" : BoundingType.BLIND,
                            "endDepth" : arrangeDepths[1],
                            "startBound" : BoundingType.BLIND,
                            "startDepth" : -arrangeDepths[0]
                        });

                part = qCreatedBy(extrudeId, EntityType.BODY);
            }
            else if (subFeaturesArray[i].featureType == FeatureType.REVOLVE)
            {
                var depth = 0 * inch;

                if (subFeaturesArray[i].axisReference)
                {
                    const depthEntity = subFeaturesArray[i].axisDepthReference;

                    var vertex = evVertexPoint(context, {
                            "vertex" : depthEntity
                        });


                    // Takes the z value of the vertex based on the toPlane
                    // This captures the positive and negative value as well.
                    depth = worldToPlane3D(measurePlane, vertex)[2];
                }

                revoluteAxis = try(evAxis(context, { "axis" : subFeaturesArray[i].revoluteAxis }));
                // if (revoluteAxis == undefined)
                //     throw regenError("Error con el eje seleccionado", [subFeaturesArray[i].revoluteAxis]);

                const revolveId = id + i * 100 + "revolveFeature";
                if (subFeaturesArray[i].revoluteOppositeDirection)
                {
                    revoluteAxis.direction *= -1;
                }

                if (subFeaturesArray[i].revoluteFull)
                {
                    opRevolve(context, revolveId, {
                                "entities" : subFeaturesArray[i].face,
                                "axis" : revoluteAxis,
                                "angleForward" : 2 * PI
                            });
                }
                else
                {
                    opRevolve(context, revolveId, {
                                "entities" : subFeaturesArray[i].face,
                                "axis" : revoluteAxis,
                                "angleForward" : subFeaturesArray[i].revoluteAngle
                            });
                }

                part = qCreatedBy(revolveId, EntityType.BODY);
                const transformId = id + "transformRevolve";

                opTransform(context, transformId, {
                            "bodies" : part,
                            "transform" : transform(plane(planeToWorld3D(fromPlane) * vector(0 * inch, 0 * inch, -depth), fromPlane.normal, fromPlane.x), toPlane)
                        });
            }

            // Determines if the part is going to be added or subtracted.
            if (subFeaturesArray[i].featureBool == FeatureBool.ADD)
            {
                toAdd = qUnion([toAdd, part]);
            }
            else if (subFeaturesArray[i].featureBool == FeatureBool.SUBTRACT)
            {
                toSubtract = qUnion([toSubtract, part]);
            }
            else if (subFeaturesArray[i].featureBool == FeatureBool.NEW)
            {
                toReturn.toNew = qUnion([toReturn.toNew, part]);
            }

            toReturn.toDelete = qUnion([toReturn.toDelete, surface]);

        }
    }


    var booleanDef = {};

    // Adds parts to the main part.
    if (!isQueryEmpty(context, toAdd))
    {
        const boolId = id + "boolSubFeatureAdd";
        opBoolean(context, boolId, {
                    "tools" : qUnion([intersectedPart, toAdd]),
                    "operationType" : BooleanOperationType.UNION
                });
    }

    // Subtracts parts from the main part.
    if (!isQueryEmpty(context, toSubtract))
    {
        const boolId = id + "boolSubFeatureSubtract";
        opBoolean(context, boolId, {
                    "tools" : toSubtract,
                    "targets" : intersectedPart,
                    "operationType" : BooleanOperationType.SUBTRACTION
                });
    }

    // Returns a map containing the items to delete.
    return toReturn;
}

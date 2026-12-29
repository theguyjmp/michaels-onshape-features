FeatureScript 2625; /* Automatically generated version */
import(path : "onshape/std/coordSystem.fs", version : "2625.0");
import(path : "onshape/std/debug.fs", version : "2625.0");
import(path : "onshape/std/evaluate.fs", version : "2625.0");
import(path : "onshape/std/feature.fs", version : "2625.0");
import(path : "onshape/std/manipulator.fs", version : "2625.0");
import(path : "onshape/std/matrix.fs", version : "2625.0");
import(path : "onshape/std/path.fs", version : "2625.0");
import(path : "onshape/std/query.fs", version : "2625.0");
import(path : "onshape/std/table.fs", version : "2625.0");
import(path : "onshape/std/tabReferences.fs", version : "2625.0");
import(path : "onshape/std/topologyUtils.fs", version : "2625.0");
import(path : "onshape/std/transform.fs", version : "2625.0");
import(path : "onshape/std/units.fs", version : "2625.0");
import(path : "onshape/std/valueBounds.fs", version : "2625.0");
import(path : "onshape/std/vector.fs", version : "2625.0");

// Pascoe (Start)
// Imports an icon.
icon::import(path : "39f7c090df9a8c8df0a7a220", version : "9b2d7da46480a851feb7ed85");
import(path : "12312312345abcabcabcdeff/71192197e889b70f9e521a9c/84088a0d613e48ca96093b07", version : "7c6acd3ba700605ab16a459d");
export import(path : "onshape/std/icon.gen.fs", version : "2625.0");
import(path : "eb712303e88373103a085b5c/a9a6cd8113b979b1b10d9df1/5b9dfee9d3b70a36176bd8c5", version : "cc3a645a5c46a957865bc419");
// Pascoe (End)

export import(path : "onshape/std/importForeign.fs", version : "2625.0");

// Enums {

/**
 * Curve types.
 *
 * @value INTERPOLATED_SPLINE : Spline that passes through every point.
 * @value POLYLINE : Straight segments with optional bend radii.
 */
export enum RoutingCurveType
{
    annotation { "Name" : "Interpolated spline" }
    INTERPOLATED_SPLINE,
    annotation { "Name" : "Polyline" }
    POLYLINE
}

/**
 * Input types.
 *
 * @value VERTEX : Points picked from vertices or mate connectors.
 * @value CURVE : Points sampled along edges or wire bodies.
 * @value CSV : Points read from a CSV file.
 */
export enum InputType
{
    annotation { "Name" : "Vertex" }
    VERTEX,
    annotation { "Name" : "Curve" }
    CURVE,
    annotation { "Name" : "CSV file" }
    CSV
}

/**
 * Curve edit modes.
 *
 * @value POINTS : Edit the points of the curve.
 * @value SEGMENTS : Edit the segments between points.
 */
export enum CurveStep
{
    annotation { "Name" : "Points" }
    POINTS,
    annotation { "Name" : "Segments" }
    SEGMENTS
}

/**
 * Interpolated spline derivative alignments.
 *
 * @value X : Manipulator X axis.
 * @value Y : Manipulator Y axis.
 * @value Z : Manipulator Z axis.
 * @value DIRECTION : Direction taken from a selected entity.
 */
export enum DerivativeAlignment
{
    annotation { "Name" : "Manipulator X axis" }
    X,
    annotation { "Name" : "Manipulator Y axis" }
    Y,
    annotation { "Name" : "Manipulator Z axis" }
    Z,
    annotation { "Name" : "Direction" }
    DIRECTION
}

/**
 * Point reference types.
 *
 * @value ORIGIN : Offset from the origin of the curve reference.
 * @value VERTEX : Offset from a vertex or mate connector.
 * @value CURVE : Offset from a parameter on an edge.
 * @value RELATIVE : Offset from the previous point.
 */
export enum ReferenceType
{
    annotation { "Name" : "Origin" }
    ORIGIN,
    annotation { "Name" : "Vertex" }
    VERTEX,
    annotation { "Name" : "Curve" }
    CURVE,
    annotation { "Name" : "Relative" }
    RELATIVE
}

/**
 * Segment edit modes.
 *
 * @value ADD : Adds points along the picked segment.
 * @value ORTHOGONAL : Replaces the picked segment with an orthogonal path.
 */
export enum SegmentEditType
{
    annotation { "Name" : "Add points" }
    ADD,
    annotation { "Name" : "Orthogonal path" }
    ORTHOGONAL
}

/**
 * Coordinate system options for the orthogonal path segment edit mode.
 *
 * @value WORLD : World coordinate system.
 * @value CURVE : Coordinate system of the curve reference.
 * @value OTHER : Coordinate system of a selected vertex or mate connector.
 */
export enum OrthoCoordSystem
{
    annotation { "Name" : "World" }
    WORLD,
    annotation { "Name" : "Curve" }
    CURVE,
    annotation { "Name" : "Other" }
    OTHER
}

// Pascoe (Start)

/**
 * Two-state toggle used by the sort buttons of each point offset.
 * Required for the sort button. PLUS_Y in the "Returned" parameter shows the up to entity selection.
 *
 * @value PLUS_X : Toggle off (first button state).
 * @value PLUS_Y : Toggle on (second button state).
 */
export enum Sort
{
    annotation { "Name" : "One" }
    PLUS_X,
    annotation { "Name" : "Two" }
    PLUS_Y,
    // annotation { "Name" : "Three" }
    // MINUS_X,
    // annotation { "Name" : "Four" }
    // MINUS_Y
}

// Pascoe (End)

// Enums }

// Bounds {

// Integer bound for the selected point index.
export const POINT_INDEX_BOUNDS =
{
            (unitless) : [0, 0, 10000]
        } as IntegerBoundSpec;

// Integer bound for the segment index in segment edit mode.
export const SEGMENT_INDEX_BOUNDS =
{
            (unitless) : [-1, -1, 10000]
        } as IntegerBoundSpec;

// Integer bound for the CSV column index.
export const COLUMN_BOUNDS =
{
            (unitless) : [0, 0, 1e5]
        } as IntegerBoundSpec;

// Integer bound for curve sampling.
export const CURVE_SAMPLE_BOUNDS =
{
            (unitless) : [2, 5, 50]
        } as IntegerBoundSpec;

// Bounds }

// Consts {

// Default values for a newly added point in the points array.
const emptyPoint = {
        "index" : 0,
        "referenceType" : ReferenceType.ORIGIN,
        "vertex" : qNothing(),
        "curve" : qNothing(),
        "curveParameter" : 0,
        "alignCSys" : false,
        "flipCSys" : false,
        "dx" : 0 * inch,
        "dy" : 0 * inch,
        "dz" : 0 * inch,

        // Pascoe (Start)
        "sortXReturned" : Sort.PLUS_X,
        "dxEntity" : qNothing(),
        "sortX" : Sort.PLUS_X,

        "sortYReturned" : Sort.PLUS_X,
        "dyEntity" : qNothing(),
        "sortY" : Sort.PLUS_X,

        "sortZReturned" : Sort.PLUS_X,
        "dzEntity" : qNothing(),
        "sortZ" : Sort.PLUS_X,
        // Pascoe (End)

        "rotationMatrix" : identityMatrix(3),
        "overrideBendRadius" : false,
        "pointBendRadius" : 0 * inch,
        "hasDerivative" : false,
        "derivativeAlignment" : DerivativeAlignment.X,
        "magnitude" : 1,
        "oppositeDirection" : false,
        "derivativeDirection" : qNothing(),
        "arrayAdded" : false
    };

// Ids of the manipulators.
const POINT_MANIPULATOR = "pointManipulator";
const TRIAD_MANIPULATOR = "triadManipulator";
const SEGMENT_MANIPULATOR = "segmentManipulator";
// These are the parameter ids in the points map that can accept variables.
const PARAMETERS_TO_COPY = ["dx", "dy", "dz", "pointBendRadius", "magnitude"];

// Consts }

// Predicates {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the parameters shown in the points step.
 *
 * @param definition {map} : Feature definition.
 */
predicate pointsStepPredicate(definition is map)
{
    // Input parameters.
    inputsPredicate(definition);

    // Curve shape and reference parameters.
    annotation { "Name" : "Closed" }
    definition.isPeriodic is boolean;

    annotation { "Name" : "Curve reference", "Filter" : EntityType.VERTEX || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1,
                "Description" : "Point or mate connector used as reference for the curve. Defaults to origin." }
    definition.curveBaseCSys is Query;

    // Point list parameters.
    annotation { "Name" : "Selected Point", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
    isInteger(definition.pointIndex, POINT_INDEX_BOUNDS);

    pointsPredicate(definition);

    // Manipulator parameters.
    annotation { "Name" : "Reset triad" }
    isButton(definition.resetTriad);

    annotation { "Name" : "Add point on axis drag", "UIHint" : [UIHint.UNCONFIGURABLE, UIHint.REMEMBER_PREVIOUS_VALUE] }
    definition.addPointOnAxisDrag is boolean;

    // Pascoe (Start)
    annotation { "Name" : "Add mate connectors", "Description" : "Create mate connectors in addition to the curve.", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
    definition.addMateConnectors is boolean;
    // Pascoe (End)

    // Display and output options.
    annotation { "Name" : "Show reference coordinate system", "Description" : "Show coordinate system of the reference used by the current vertex.", "Default" : true }
    definition.showCSys is boolean;

    annotation { "Name" : "Keep points", "Description" : "Create points in addition to the curve." }
    definition.keepPoints is boolean;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the input group used to fill the points array from vertices, curves or a CSV file.
 *
 * @param definition {map} : Feature definition.
 */
predicate inputsPredicate(definition is map)
{
    annotation { "Group Name" : "Inputs", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Input type", "UIHint" : UIHint.UNCONFIGURABLE }
        definition.inputType is InputType;

        // Vertex input parameters.
        if (definition.inputType == InputType.VERTEX)
        {
            annotation { "Name" : "Vertices", "Filter" : EntityType.VERTEX || BodyType.MATE_CONNECTOR, "UIHint" : UIHint.UNCONFIGURABLE }
            definition.inputVertices is Query;

            // Pascoe (Start)
            annotation { "Name" : "Orthogonal path solver", "Description" : "Solves paths from point to point orthogonally.", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            definition.orthogonalPathSolver is boolean;

            annotation { "Name" : "Ortho solver counter", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
            isInteger(definition.orthoSolverCounter, POINT_INDEX_BOUNDS);
            // Pascoe (End)
        }
        else
        {
            // Curve input parameters.
            if (definition.inputType == InputType.CURVE)
            {
                annotation { "Name" : "Edges", "Filter" : EntityType.EDGE || (EntityType.BODY && BodyType.WIRE && SketchObject.NO), "UIHint" : UIHint.UNCONFIGURABLE }
                definition.inputCurve is Query;

                annotation { "Name" : "Number of samples", "UIHint" : UIHint.UNCONFIGURABLE }
                isInteger(definition.samples, CURVE_SAMPLE_BOUNDS);
            }
            // CSV input parameters.
            else
            {
                annotation { "Name" : "Table", "UIHint" : UIHint.UNCONFIGURABLE }
                definition.inputData is TableData;

                annotation { "Name" : "Data start column (0,1,2,.)", "UIHint" : UIHint.UNCONFIGURABLE }
                isInteger(definition.startColumn, COLUMN_BOUNDS);

                annotation { "Name" : "Unit", "Default" : LengthUnitNames.Meter, "UIHint" : UIHint.UNCONFIGURABLE }
                definition.csvUnit is LengthUnitNames;
            }

            // Parameters shared by the curve and CSV inputs.
            annotation { "Name" : "Overwrite points", "Default" : true, "UIHint" : UIHint.UNCONFIGURABLE }
            definition.overwritePoints is boolean;

            annotation { "Name" : "Process" }
            isButton(definition.processInputs);
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the array of points and the parameters of each point.
 *
 * @param definition {map} : Feature definition.
 */
predicate pointsPredicate(definition is map)
{
    annotation { "Name" : "Points", "Item name" : "point", "Item label template" : "Point #index", "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
    definition.points is array;
    for (var point in definition.points)
    {
        // Reference parameters.
        annotation { "Name" : "Point index", "UIHint" : [UIHint.ALWAYS_HIDDEN] }
        isInteger(point.index, POINT_INDEX_BOUNDS);

        annotation { "Name" : "Reference", "UIHint" : UIHint.SHOW_LABEL }
        point.referenceType is ReferenceType;

        if (point.referenceType == ReferenceType.VERTEX)
        {
            annotation { "Name" : "Vertex", "Filter" : EntityType.VERTEX || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            point.vertex is Query;
        }
        else if (point.referenceType == ReferenceType.CURVE)
        {
            annotation { "Name" : "Edges", "Filter" : EntityType.EDGE || (EntityType.BODY && BodyType.WIRE) }
            point.curve is Query;
            annotation { "Name" : "Parameter" }
            isReal(point.curveParameter, EDGE_PARAMETER_BOUNDS);

            annotation { "Name" : "Align coordinate system", "Default" : false }
            point.alignCSys is boolean;
            if (point.alignCSys)
            {
                annotation { "Name" : "Flip coordinate system", "Default" : false, "UIHint" : UIHint.OPPOSITE_DIRECTION }
                point.flipCSys is boolean;
            }
        }

        // Pascoe (Start)

        // X offset parameters.
        annotation { "Name" : "Sort X Returned", "UIHint" : UIHint.ALWAYS_HIDDEN, "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : Sort.PLUS_X }
        point.sortXReturned is Sort;

        annotation { "Name" : "X offset" }
        isLength(point.dx, ZERO_DEFAULT_LENGTH_BOUNDS);

        if (point.sortXReturned == Sort.PLUS_Y)
        {
            annotation { "Name" : "Up to entity (X)", "Filter" : EntityType.VERTEX || EntityType.EDGE || EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.FOCUS_ON_VISIBLE }
            point.dxEntity is Query;
        }

        annotation { "Name" : "Sort X", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
        point.sortX is Sort;

        // Y offset parameters.
        annotation { "Name" : "Sort Y Returned", "UIHint" : UIHint.ALWAYS_HIDDEN, "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : Sort.PLUS_X }
        point.sortYReturned is Sort;

        annotation { "Name" : "Y offset" }
        isLength(point.dy, ZERO_DEFAULT_LENGTH_BOUNDS);

        if (point.sortYReturned == Sort.PLUS_Y)
        {
            annotation { "Name" : "Up to entity (Y)", "Filter" : EntityType.VERTEX || EntityType.EDGE || EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.FOCUS_ON_VISIBLE }
            point.dyEntity is Query;
        }

        annotation { "Name" : "Sort Y", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
        point.sortY is Sort;

        // Z offset parameters.
        annotation { "Name" : "Sort Z Returned", "UIHint" : UIHint.ALWAYS_HIDDEN, "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : Sort.PLUS_X }
        point.sortZReturned is Sort;

        annotation { "Name" : "Z offset" }
        isLength(point.dz, ZERO_DEFAULT_LENGTH_BOUNDS);

        if (point.sortZReturned == Sort.PLUS_Y)
        {
            annotation { "Name" : "Up to entity (Z)", "Filter" : EntityType.VERTEX || EntityType.EDGE || EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.FOCUS_ON_VISIBLE }
            point.dzEntity is Query;
        }

        annotation { "Name" : "Sort Z", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
        point.sortZ is Sort;
        // Pascoe (End)

        // Basis for triad manipulator.
        annotation { "Name" : "Rotation matrix", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isAnything(point.rotationMatrix);

        // Polyline bend parameters or spline derivative parameters.
        if (definition.curveType == RoutingCurveType.POLYLINE)
        {
            annotation { "Name" : "Override bend radius" }
            point.overrideBendRadius is boolean;
            if (point.overrideBendRadius)
            {
                annotation { "Name" : "Bend radius" }
                isLength(point.pointBendRadius, NONNEGATIVE_ZERO_DEFAULT_LENGTH_BOUNDS);
            }
        }
        else
        {
            annotation { "Name" : "Derivative" }
            point.hasDerivative is boolean;
            if (point.hasDerivative)
            {
                annotation { "Name" : "Derivative alignment" }
                point.derivativeAlignment is DerivativeAlignment;

                if (point.derivativeAlignment == DerivativeAlignment.DIRECTION)
                {
                    annotation { "Name" : "Derivative direction", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                    point.derivativeDirection is Query;
                }

                annotation { "Name" : "Magnitude" }
                isReal(point.magnitude, CLAMP_MAGNITUDE_REAL_BOUNDS);

                annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                point.oppositeDirection is boolean;
            }
        }

        // Marks points that were added through the array.
        annotation { "Name" : "Added by the array", "Default" : true, "UIHint" : UIHint.ALWAYS_HIDDEN }
        point.arrayAdded is boolean;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the parameters shown in the segments step.
 *
 * @param definition {map} : Feature definition.
 */
predicate segmentsStepPredicate(definition is map)
{
    // Segment selection parameters.
    annotation { "Name" : "Segment index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.segmentIndex, SEGMENT_INDEX_BOUNDS);

    annotation { "Name" : "Segment edit type", "UIHint" : UIHint.UNCONFIGURABLE }
    definition.segmentEditType is SegmentEditType;

    // Parameters of the chosen edit type.
    if (definition.segmentEditType == SegmentEditType.ADD)
    {
        annotation { "Name" : "Number of points to add", "UIHint" : UIHint.UNCONFIGURABLE }
        isInteger(definition.numPointsToAdd, { (unitless) : [0, 1, 10000] } as IntegerBoundSpec);
    }
    else if (definition.segmentEditType == SegmentEditType.ORTHOGONAL)
    {
        orthoPathPredicate(definition);
    }
    // References that are stored hidden.
    annotation { "Name" : "Hidden references", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.ALWAYS_USE_DEPENDENCIES],
                "Filter" : EntityType.EDGE || (EntityType.BODY && BodyType.WIRE) || EntityType.VERTEX || BodyType.MATE_CONNECTOR }
    definition.hiddenReferences is Query;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the parameters of the orthogonal path segment edit.
 *
 * @param definition {map} : Feature definition.
 */
predicate orthoPathPredicate(definition is map)
{
    // Coordinate system parameters.
    annotation { "Name" : "Coordinate system", "UIHint" : [UIHint.SHOW_LABEL, UIHint.UNCONFIGURABLE] }
    definition.orthoCsys is OrthoCoordSystem;

    if (definition.orthoCsys == OrthoCoordSystem.OTHER)
    {
        annotation { "Name" : "Orthogonal path coordinate system", "Filter" : EntityType.VERTEX || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.UNCONFIGURABLE }
        definition.orthoCsysMate is Query;
    }

    // We have at most 6 options (x,y,z), (x,z,y), (y,x,z), (y,z,x), (z,x,y), (z,y,x).
    // We do have to do a manual bounds check in case the selected points are aligned on one axis, which reduces the options to 2.
    annotation { "Name" : "Solution index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.solutionIndex, { (unitless) : [0, 0, 5] } as IntegerBoundSpec);

    // Solution browsing parameters.
    annotation { "Name" : "Previous", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.orthoPrevious);

    annotation { "Name" : "Next", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.orthoNext);

    annotation { "Name" : "Confirm" }
    isButton(definition.confirmOrthoPath);
}

// Predicates }

// Feature {

// Creates a routing curve feature.
annotation { "Feature Type Name" : "Routing curve+",
        "Icon" : icon::BLOB_DATA,
        "Feature Name Template" : "Routing curve (#curveLength)",
        "Manipulator Change Function" : "routingCurveManipulator",
        "Editing Logic Function" : "routingCurveEditLogic" }
export const routingCurve = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Preselection", "UIHint" : UIHint.ALWAYS_HIDDEN, "Filter" : EntityType.EDGE || (EntityType.BODY && BodyType.WIRE && SketchObject.NO) || EntityType.VERTEX || BodyType.MATE_CONNECTOR }
        definition.preselectedEntities is Query;

        annotation { "Name" : "Curve type", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.curveType is RoutingCurveType;

        if (definition.curveType == RoutingCurveType.POLYLINE)
        {
            annotation { "Name" : "Bend radius", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            isLength(definition.bendRadius, NONNEGATIVE_ZERO_DEFAULT_LENGTH_BOUNDS);
        }

        annotation { "Name" : "Step", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.UNCONFIGURABLE] }
        definition.step is CurveStep;

        if (definition.step == CurveStep.POINTS)
        {
            pointsStepPredicate(definition);
        }
        else
        {
            segmentsStepPredicate(definition);
        }
        annotation { "Name" : "Curve length", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.curveLength, NONNEGATIVE_ZERO_DEFAULT_LENGTH_BOUNDS);
    }
    {
        // Validates the inputs.
        checkInputs(context, definition);

        // Makes sure the point indices are unique and consecutive.
        const numPoints = size(definition.points);
        const currentIndicesOrder = mapArray(definition.points, point
            =>point.index);
        const newIndicesOrder = shiftIndices(deduplicateIndices(currentIndicesOrder));
        if (currentIndicesOrder != newIndicesOrder)
        {
            // If there was an addition/deletion as a result of a merge, edit logic has not yet run so we need to fix it manually until it runs.
            for (var i = 0; i < numPoints; i += 1)
            {
                definition.points[i].index = newIndicesOrder[i];
                // This is for the array item label.
                setFeatureComputedParameter(context, id, {
                            "name" : "points[" ~ toString(i) ~ "].index",
                            "value" : newIndicesOrder[i]
                        });
            }
        }

        // Hide all the points in the array but the currently selected one.
        var ids = [];
        for (var i = 0; i < numPoints; i += 1)
        {
            if (definition.points[i].index != definition.pointIndex)
            {
                ids = append(ids, "points[" ~ toString(i) ~ "]");
            }
        }
        setFeatureHiddenParameters(context, id, ids);

        // Order the points and compute their positions.
        const processedData = processRawPoints(context, definition);
        var positions = extractPositions(processedData.orderedPoints);

        // Show manipulators and polylines if necessary.
        addManipulatorsAsNeeded(context, id, definition, processedData, positions);

        if (definition.step == CurveStep.SEGMENTS)
        {
            showControlPolyline(context, positions, definition.segmentIndex);

            if (definition.segmentEditType == SegmentEditType.ORTHOGONAL)
            {
                showCurrentOrthoSolution(context, id, positions, definition, processedData.baseCSys);
            }
        }
        else if (definition.showCSys)
        {
            showCSys(context, processedData.orderedPoints[definition.pointIndex].cSys);
        }

        // Remove coincident points to actually make the curve.
        const cleanPoints = cleanupPoints(processedData.orderedPoints);

        if (size(cleanPoints) < 2 && !definition.isPeriodic)
        {
            throw regenError(ErrorStringEnum.ROUTING_CURVE_AT_LEAST_TWO_DISTINCT_POINTS, ["points"]);
        }
        if (size(cleanPoints) < 3 && definition.isPeriodic)
        {
            throw regenError(ErrorStringEnum.ROUTING_CURVE_AT_LEAST_THREE_DISTINCT_POINTS, ["points"]);
        }

        // Computes the final positions, derivatives and radii.
        positions = extractPositions(cleanPoints);
        var bendRadii = extractBendRadii(cleanPoints, definition.bendRadius);
        var derivatives = extractDerivatives(context, cleanPoints);

        // Repeats the first point at the end to close a periodic curve.
        if (definition.isPeriodic && !tolerantEquals(positions[0], positions[size(positions) - 1]))
        {
            positions = append(positions, positions[0]);
            if (definition.curveType == RoutingCurveType.POLYLINE)
            {
                const numPoints = size(processedData.orderedPoints);
                bendRadii = append(bendRadii, processedData.orderedPoints[numPoints - 1].overrideBendRadius ? processedData.orderedPoints[numPoints - 1].pointBendRadius : definition.bendRadius);
                bendRadii = append(bendRadii, processedData.orderedPoints[0].overrideBendRadius ? processedData.orderedPoints[0].pointBendRadius : definition.bendRadius);
            }
        }
        // Makes the points and the curve.
        // Make the points and curve.
        if (definition.keepPoints)
        {
            createPoints(context, id, positions);
        }

        // Scales the derivatives by the size of the point set before fitting the spline.
        if (definition.curveType == RoutingCurveType.INTERPOLATED_SPLINE)
        {
            if (derivatives != {})
            {
                const boundingBox = box3d(positions);
                const totalSpan = box3dDiagonalLength(boundingBox);
                for (var index, derivative in derivatives)
                {
                    derivatives[index] = derivative * totalSpan;
                }
                showInterpolatedSplineDerivatives(context, positions, derivatives);
            }
            makeInterpolatedSpline(context, id, positions, derivatives);
        }
        else if (definition.curveType == RoutingCurveType.POLYLINE)
        {
            makePolyline(context, id, positions, bendRadii);
        }

        // Pascoe (Start)
        // Adds mate connectors if requested.
        if (definition.addMateConnectors)
        {
            createMateConnectors(context, id, definition, positions);
        }
        // Pascoe (End)

        // Stores the curve length for the feature name.
        setCurveLength(context, id);
    }, { "hiddenReferences" : qNothing() });

// Feature }

// Input processing {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Throws a regeneration error if the edge input, the CSV data or the points array is invalid.
 *
 * @param definition {map} : Feature definition.
 */
function checkInputs(context is Context, definition is map)
{
    // The selected edges must form a path.
    if (definition.inputType == InputType.CURVE && !isQueryEmpty(context, definition.inputCurve))
    {
        const edgesQuery = qUnion([definition.inputCurve->qEntityFilter(EntityType.BODY)->qOwnedByBody(EntityType.EDGE), definition.inputCurve->qEntityFilter(EntityType.EDGE)]);
        try silent
        {
            constructPath(context, edgesQuery);
        }
        catch (error)
        {
            throw regenError(error, ["inputCurve"]);
        }
    }
    // Every CSV row must hold valid coordinates.
    if (definition.inputType == InputType.CSV && definition.inputData != {} && definition.inputData.csvData != undefined)
    {
        const importedData = definition.inputData.csvData;
        for (var row in importedData)
        {
            checkCSVRow(row, definition.startColumn);
        }
    }
    if (definition.points == [])
    {
        throw regenError(ErrorStringEnum.ROUTING_CURVE_AT_LEAST_TWO_DISTINCT_POINTS, ["points"]);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Throws a regeneration error if a CSV row lacks three numbers starting at the start column.
 *
 * @param row {array} : One row of CSV data.
 * @param startColumn {number} : Index of the first coordinate column.
 */
function checkCSVRow(row is array, startColumn is number)
{
    if (size(row) < startColumn + 3)
    {
        throw regenError(ErrorStringEnum.ROUTING_CURVE_CSV_NOT_ENOUGH_COLUMNS, ["inputData", "startColumn"]);
    }

    if (!(row[startColumn] is number) ||
        !(row[startColumn + 1] is number) ||
        !(row[startColumn + 2] is number))
    {
        throw regenError(ErrorStringEnum.ROUTING_CURVE_CSV_INVALID_DATA, ["inputData", "startColumn"]);
    }
}

// Pascoe (Start)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds relative points for the selected vertices and works out the next step of an orthogonal path to the first one.
 * Only the first (Z+) step is filled in, using placeholder distances.
 *
 * It usually takes up to 4 directions to get from one mate connector to another mate connector with an
 * orthogonal path, depending on the target position and direction.
 * Point 1 direction: Z+
 * Point 2 direction: X/Y
 * Point 3 direction: X/Y
 * Point 4 direction: X/Y
 * Point 5 direction: X/Y.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function processOrthogonalPath(context is Context, definition is map) returns map
{
    println("Processing ortho path.");
    definition.orthoSolverCounter += 1;

    // Finds the selected vertices, keeping one of each set of coincident points.
    const vertices = evaluateQuery(context, definition.inputVertices);
    const points = mapArray(vertices, vertex
        =>evVertexPoint(context, { 'vertex' : vertex }));
    const clusters = clusterPoints(points, TOLERANCE.zeroLength * meter);
    var filteredIndices = mapArray(clusters, cluster
    =>cluster[0]);
    filteredIndices = sort(filteredIndices, function(a, b)
        {
            return a - b;
        });
    const filteredVertices = mapArray(filteredIndices, index
        =>vertices[index]);
    const numVertices = size(filteredVertices);
    // Appends one relative point for each remaining vertex.
    var newPoints = makeArray(numVertices, emptyPoint);
    for (var i = 0; i < numVertices; i += 1)
    {
        newPoints[i].referenceType = ReferenceType.RELATIVE;
    }
    definition = addNewPoints(context, definition, newPoints, false);

    /*Determine how many turns it is going to take based on the position and direction of the target mate connector relative to the start mate connector position and direction.

       variables:

       localFinishVector (Vector 3) - The position of the finish mate connector origin relative to the start mate connector.
       startDirection (Vector 3)    - Direction the starting entity is facing.
       finishDirection (Vector 3)   - Direction the finish entity is facing.
       minRoutingDistance (Length)  - Distance to be kept for allowing room for turns.

       Step 1:
       Offset a vector the minRoutingDistance in the Z+ of the start position.

       Step 2:
       Determine which quadrant the final position is in based on where the localFinishVector is.

       There are 5 layers and each layer has 5 rows and 5 columns.
       So there are 125 quadrants that can be represented by a 3d matrix.
       [ ,  ,  ,  , ]
       [ ,  ,  ,  , ]
       [ ,  ,  ,  , ]

       We will reserve the outer border quadrants for routing, and categorize the final position within one of the 3x3x3 inner quadrants.
       Assume the start origin is always the center of the matrix and pointing forward. So in the following top view diagram, the start direction would be from the center quadrant pointing up.

       The active quadrant can be stored like this and entries will range from -2 to 0 to +2 so that we can easily sort the quadrant data.
       activeQuadrant = {layer : 1, row : 1, column : 1};

       Here is the top 2d view of the quadrants, this is identical in shape to the other 5 layers,
       similar to a rubix cube in 3d. The middle quadrants are shown more narrow because they are more
       like planes which will lie directly orthogonal and in line with the first vector from step 1

       If X marks the quadrant where the finish vector is located, and it is in the top layer, then the active quadrant would be this activeQuadrant = {layer : 2, row : 0, column : -1};
       __ _ _ _ _ __ _ _ _ _ _
       |_|_ _ _ _|__|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |_|_<-X_ _|██|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |_|_ _ _ _|__|_ _ _ _|_|

       Step 3:
       Determine which quadrant the finishDirection is facing.
       If the above diagram is the example, the x is pointing towards [0,4,5]

       finalQuadrant = {layer : 2, row : 0, column : -2};
       __ _ _ _ _ __ _ _ _ _ _
       |_|_ _ _ _|__|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |█|_<-X_ _|__|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |_|_ _ _ _|__|_ _ _ _|_|

       Step 4:
       Determine the start quadrant. Because the final position row is not in row 1+, we will need to use first quadrant for preparing for a turn

       firstQuadrant = {layer : 0, row : 1, column : 0};
       __ _ _ _ _ __ _ _ _ _ _
       |_|_ _ _ _|__|_ _ _ _|_|
       | |       |██|       | |
       | |       |██|       | |
       |_|_ _ _ _|██|_ _ _ _|_|
       | |_<-X_ _|__|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |_|_ _ _ _|__|_ _ _ _|_|

       Step 5:
       Add point in Z+ with a length of minRoutingDistance.

       Step 6:
       Now we know the start quadrant, and the finish quadrant, check to see if our columns and rows match, if not, we will need another column or row.
       We know the final quadrant is in an outer column, -2. This means we need to find the direction to that column.
       The direction is negative. So we would need to travel one column in the negative direction. 0 - 1 = -1. Column -1

       For order sake, we will route wires to the boundary first, then change direction. This will give the route a natural look, preventing it from wrapping around the start area.
       column = final column.
       secondQuadrant = {layer : 0, row : 1, column : -2};
       __ _ _ _ _ __ _ _ _ _ _
       |_|_ _ _ _|__|_ _ _ _|_|
       |█|       |  |       | |
       |█|       |  |       | |
       |█|_ _ _ _|__|_ _ _ _|_|
       | |_<-X_ _|__|_ _ _ _|_|
       | |       |  |       | |
       | |       |  |       | |
       |_|_ _ _ _|__|_ _ _ _|_|
       |_|_ _ _ _|__|_ _ _ _|_|

       Step 7:
       Add a point with X upToEntity and dx equal to minRoutingDistance.

       Step 8:
       Add a point with the Y upToEntity.

       Step 9:
       Add a point with the Z upToEntity

       Step 10:
       Add a point with the X upToEntity


       ____________________________________________________________________
       1 turn example:
       If the finish direction is 90 to the start and far enough away that there is room for the turn, go all the way to the finish, then turn. No offsets required because the finish entity is far enough away so there is room for a turn.

     * Z+ to finish entity
     * X or Y to finish entity

     *(start)->_ _ _ _ _
     *                  |
     *                  |
     *                  |
     *                  V
     *               (finish)

       ____________________________________________________________________
       2 turn example:
       If the finish direction is parallel with the start direction, stop early so that there is room to make a few turns.

     * Z+ offset for first turn
     * XY to finish entity
     * XY to finish entity.

     *                   - - - - - - -> (finish)
     *                  |
     *                  |
     *                  |
     *(start)->_ _ _ _ _|

       ____________________________________________________________________
       3 turn example:
       If the finish direction is 90 from start and facing away from start, make one turn, then go until enough room for a 2 turn finish.
     *                   _ _ _ _ _ _ _ _ _
     *                  |                 |
     *                  |                 V
     *                  |              (finish)
     *                  |
     *(start)->_ _ _ _ _|

       ____________________________________________________________________
       4 turn example:
       If the finish is behind start as well as facing the opposite direction, make 4 turns with appropriate offsets to each.
     *    _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
     *   |                                   |
     *    - - - -> (finish)                  |
     *                                       |
     *                     (start)->_ _ _ _ _|

       ____________________________________________________________________
     */

    if (definition.orthoSolverCounter == 1) // Z+
    {
        // Builds the start and target coordinate systems.
        const processedData = processRawPoints(context, definition);
        const startCSys = processedData.orderedPoints[definition.pointIndex - 1].cSys;
        const targetEntity = vertices[0];
        const isTargetMateConnector = !isQueryEmpty(context, qBodyType(targetEntity, BodyType.MATE_CONNECTOR));
        var endCSys = evVertexPoint(context, {
                "vertex" : targetEntity
            });

        if (isTargetMateConnector)
        {
            endCSys = evMateConnector(context, {
                        "mateConnector" : targetEntity
                    });
        }
        else
        {
            endCSys = coordSystem(endCSys, startCSys.xAxis, startCSys.zAxis);
        }

        // Measures and prints the angle between the start and target Z axes.
        const axisAngle = angleBetween(startCSys.zAxis, endCSys.zAxis, startCSys.xAxis) * degree / radian;
        debug(context, axisAngle, DebugColor.RED);
        println(axisAngle);

        // Placeholder values for the position of the target relative to the start.
        const entityInFront = true;
        const entityXDistance = 10 * inch;
        const entityYDistance = 10 * inch;
        const minRoutingDistance = definition.bendRadius == 0 * inch ? 1 * inch : definition.bendRadius;

        if (entityInFront)
        {
            definition.points[size(definition.points) - 1].sortZReturned = Sort.PLUS_Y;
            definition.points[size(definition.points) - 1].sortZ = Sort.PLUS_Y;
            definition.points[size(definition.points) - 1].dzEntity = targetEntity;

            if (entityXDistance > minRoutingDistance && entityYDistance > minRoutingDistance) // Entity is in front, but offset enough so that we can take path directly to entity then make next turn towards entity.
            {
                definition.points[size(definition.points) - 1].dz = 0 * inch;
            }
            else // Entity is not offset enough for a turn, we need to stop early to leave room for a turn.
            {
                definition.points[size(definition.points) - 1].dz = minRoutingDistance;
            }
        }
        else // Entity is opposite direction of current route direction, travel min routing distance so we can make a turn.
        {
            definition.points[size(definition.points) - 1].dz = minRoutingDistance;
        }
    }
    else if (definition.orthoSolverCounter == 2) // X or Y.
    {

    }
    else if (definition.orthoSolverCounter == 3) // X, Y, or Z.
    {

    }
    // Clears the selection and resets the solver after the last step.
    else
    {
        definition.inputVertices = qNothing();
        definition.orthoSolverCounter = 0;
    }

    return definition;
}

// Pascoe (End)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds a vertex referenced point for each distinct selected vertex and clears the selection.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function processNewVertices(context is Context, definition is map) returns map
{
    // Keeps one vertex of each set of coincident vertices, in selection order.
    const vertices = evaluateQuery(context, definition.inputVertices);
    const points = mapArray(vertices, vertex
        =>evVertexPoint(context, { 'vertex' : vertex }));
    const clusters = clusterPoints(points, TOLERANCE.zeroLength * meter);
    var filteredIndices = mapArray(clusters, cluster
    =>cluster[0]);
    filteredIndices = sort(filteredIndices, function(a, b)
        {
            return a - b;
        });
    const filteredVertices = mapArray(filteredIndices, index
        =>vertices[index]);
    const numVertices = size(filteredVertices);
    // Creates the new points and adds them to the definition.
    var newPoints = makeArray(numVertices, emptyPoint);
    for (var i = 0; i < numVertices; i += 1)
    {
        newPoints[i].referenceType = ReferenceType.VERTEX;
        newPoints[i].vertex = filteredVertices[i];
    }
    definition = addNewPoints(context, definition, newPoints, false);

    definition.inputVertices = qNothing();

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds points from the curve or CSV input, depending on the input type.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function processNonVertexInputs(context is Context, definition is map) returns map
{
    if (definition.inputType == InputType.CURVE)
    {
        return processEdgeInput(context, definition);
    }
    else if (definition.inputType == InputType.CSV)
    {
        return processCSVData(context, definition, definition.overwritePoints);
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Samples the selected edges into curve referenced points and clears the selection.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function processEdgeInput(context is Context, definition is map) returns map
{
    if (isQueryEmpty(context, definition.inputCurve))
    {
        return definition;
    }

    const numPoints = definition.samples;

    try
    {
        // If the path is closed, we need to add one less point and to make the curve closed.
        // We do this in a try block because this happens in edit logic, so if it fails, it won't populate the array otherwise.
        // By allowing the point array to be populated, we ensure the feature itself will fail with the correct error when evaluating these points.
        const edgesQuery = qUnion([definition.inputCurve->qEntityFilter(EntityType.BODY)->qOwnedByBody(EntityType.EDGE), definition.inputCurve->qEntityFilter(EntityType.EDGE)]);
        const path = constructPath(context, edgesQuery);
        definition.isPeriodic = path.closed;
    }

    // Creates evenly spaced curve parameters and adds the points.
    const step = 1 / (definition.samples - (definition.isPeriodic ? 0 : 1));

    var newPoints = makeArray(numPoints, emptyPoint);
    for (var i = 0; i < numPoints; i += 1)
    {
        newPoints[i].referenceType = ReferenceType.CURVE;
        newPoints[i].curve = definition.inputCurve;
        newPoints[i].curveParameter = i * step;
    }
    definition = addNewPoints(context, definition, newPoints, definition.overwritePoints);
    definition.inputCurve = qNothing();
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds the points of the CSV file to the definition.
 *
 * @param definition {map} : Feature definition.
 * @param overwritePoints {boolean} : Replaces the existing points if true.
 *
 * @return {map} : Returns the updated definition.
 */
function processCSVData(context is Context, definition is map, overwritePoints is boolean) returns map
{
    if (definition.inputData == {} || definition.inputData.csvData == undefined)
    {
        return definition;
    }
    const newPoints = getInputCSVPoints(definition);
    if (newPoints != [])
    {
        definition = addNewPoints(context, definition, newPoints, overwritePoints);
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a point map for each unique row of the CSV data.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {array} : Returns an array of point maps with the offsets set.
 */
function getInputCSVPoints(definition is map) returns array
{
    const importedData = definition.inputData.csvData;
    const unit = getUnit(definition.csvUnit);
    var points = [];
    var processedRows = {};
    for (var row in importedData)
    {
        checkCSVRow(row, definition.startColumn);
        const croppedRow = [row[definition.startColumn], row[definition.startColumn + 1], row[definition.startColumn + 2]];
        // We're only checking for fully duplicated rows, we're not tolerance checking the actual points.
        if (processedRows[croppedRow] != undefined)
        {
            continue;
        }
        processedRows[croppedRow] = true;
        // Creates a point offset by the row coordinates.
        var point = emptyPoint;
        point.dx = croppedRow[0] * unit;
        point.dy = croppedRow[1] * unit;
        point.dz = croppedRow[2] * unit;

        points = append(points, point);
    }
    return points;
}

// Input processing }

// Point processing {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds points to the definition after the selected point.
 *
 * @param definition {map} : Feature definition.
 * @param points {array} : Point maps to add.
 * @param overwrite {boolean} : Replaces the existing points if true.
 *
 * @return {map} : Returns the updated definition.
 */
function addNewPoints(context is Context, definition is map, points is array, overwrite is boolean) returns map
{
    return addNewPoints(context, definition, points, overwrite, definition.pointIndex);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds points to the definition after a given point index, or replaces all points.
 *
 * @param definition {map} : Feature definition.
 * @param points {array} : Point maps to add.
 * @param overwrite {boolean} : Replaces the existing points if true.
 * @param index {number} : Point index after which the new points are ordered.
 *
 * @return {map} : Returns the updated definition.
 */
function addNewPoints(context is Context, definition is map, points is array, overwrite is boolean, index is number) returns map
{
    const numPoints = size(points);
    // A single untouched default point counts as an empty array.
    const onlyEmptyPoint = size(definition.points) == 1 &&
        isQueryEmpty(context, definition.points[0].vertex) &&
        definition.points[0].dx == 0 * meter &&
        definition.points[0].dy == 0 * meter &&
        definition.points[0].dz == 0 * meter;
    if (overwrite || size(definition.points) == 0 || onlyEmptyPoint)
    {
        // Replaces the points and selects the last one.
        for (var i = 0; i < numPoints; i += 1)
        {
            points[i].index = i;
        }
        definition.points = points;
        definition.pointIndex = numPoints - 1;
    }
    else
    {
        // If we don't overwrite and there are existing points,
        // we shift the indices that are after the given index.
        for (var i = 0; i < size(definition.points); i += 1)
        {
            if (definition.points[i].index > index)
            {
                definition.points[i].index += numPoints;
            }
        }
        // Numbers the new points and appends them.
        for (var i = 0; i < numPoints; i += 1)
        {
            points[i].index = i + index + 1;
        }
        definition.points = concatenateArrays([definition.points, points]);
        if (definition.pointIndex >= index)
        {
            definition.pointIndex += numPoints;
        }
    }
    return definition;
}

// Point processing }

// CSys {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the coordinate system of a vertex or mate connector, based on the world coordinate system.
 *
 * @param vertex {query} : Vertex or mate connector, may be empty.
 *
 * @return {CoordSystem} : Returns the coordinate system of the selection.
 */
function processCSys(context is Context, vertex is Query) returns CoordSystem
{
    return processCSys(context, vertex, WORLD_COORD_SYSTEM);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the coordinate system of a mate connector, or the base system moved to a vertex.
 * The base is returned unchanged if the query is empty.
 *
 * @param vertex {query} : Vertex or mate connector, may be empty.
 * @param base {CoordSystem} : Coordinate system used for axes and as a fallback.
 *
 * @return {CoordSystem} : Returns the resulting coordinate system.
 */
function processCSys(context is Context, vertex is Query, base is CoordSystem) returns CoordSystem
{
    if (!isQueryEmpty(context, qBodyType(vertex, BodyType.MATE_CONNECTOR)))
    {
        base = evMateConnector(context, {
                    "mateConnector" : vertex
                });
    }
    else if (!isQueryEmpty(context, vertex))
    {
        base.origin = evVertexPoint(context, {
                    "vertex" : vertex
                });
    }
    return base;
}

// CSys }

// Manipulators {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds the manipulators of the current curve edit step.
 *
 * @param definition {map} : Feature definition.
 * @param processedData {map} : Processed points, read from its orderedPoints field.
 * @param points {array} : Array of point positions.
 */
function addManipulatorsAsNeeded(context is Context, id is Id, definition is map, processedData is map, points is array)
{
    if (definition.step == CurveStep.POINTS)
    {
        addPointsAndTriadManipulators(context, id, definition, processedData, points);
    }
    else
    {
        addSegmentsManipulator(context, id, points);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds the point manipulator and the triad manipulator of the selected point.
 *
 * @param definition {map} : Feature definition.
 * @param processedData {map} : Processed points, read from its orderedPoints field.
 * @param points {array} : Array of point positions.
 */
function addPointsAndTriadManipulators(context is Context, id is Id, definition is map, processedData is map, points is array)
{
    if (definition.points == [])
    {
        return;
    }
    addPointsManipulator(context, id, points, definition.pointIndex);
    addTriadManipulator(context, id, processedData.orderedPoints[definition.pointIndex]);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds a point manipulator for every point except the selected one.
 *
 * @param points {array} : Array of point positions.
 * @param index {number} : Index of the selected point.
 */
function addPointsManipulator(context is Context, id is Id, points is array, index is number)
{
    if (size(points) < 2)
    {
        return;
    }
    // We remove the position of the currently selected point because the point manipulator would interfere with the triad manipulator.
    const pointsWithoutIndex = removeElementAt(points, index);
    const pointManip = pointsManipulator({
                "points" : pointsWithoutIndex,
                "index" : -1
            });
    addManipulators(context, id, { (POINT_MANIPULATOR) : pointManip });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds a triad manipulator at the selected point.
 *
 * @param point {map} : Processed point with its coordinate system, offsets and rotation matrix.
 */
function addTriadManipulator(context is Context, id is Id, point is map)
{
    // Creates the triad transform from the stored rotation and offsets.
    const triadTransform = transform(matrix(point.rotationMatrix),
        vector(point.dx, point.dy, point.dz));

    const triadManip = fullTriadManipulator({
                "base" : point.cSys,
                "transform" : triadTransform,
                "displayEditView" : true
            });
    addManipulators(context, id, { (TRIAD_MANIPULATOR) : triadManip });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds a point manipulator at the middle of each segment.
 *
 * @param points {array} : Array of point positions.
 */
function addSegmentsManipulator(context is Context, id is Id, points is array)
{
    var positions = [];
    for (var i = 0; i < size(points) - 1; i += 1)
    {
        positions = append(positions, points[i] + (points[i + 1] - points[i]) / 2);
    }
    const pointManip = pointsManipulator({
                "points" : positions,
                "index" : -1
            });
    addManipulators(context, id, { (SEGMENT_MANIPULATOR) : pointManip });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Manipulator change function for the routing curve feature.
 *
 * @param definition {map} : Feature definition.
 * @param newManipulators {map} : Changed manipulators by manipulator id.
 *
 * @return {map} : Returns the updated definition.
 */
export function routingCurveManipulator(context is Context, definition is map, newManipulators is map) returns map
{
    // Handles whichever manipulator changed.
    if (newManipulators[POINT_MANIPULATOR] is map)
    {
        definition = pointsManipulatorHandler(definition, newManipulators[POINT_MANIPULATOR].index);
    }
    if (newManipulators[TRIAD_MANIPULATOR] is map)
    {
        definition = triadManipulatorHandler(context, definition, newManipulators[TRIAD_MANIPULATOR].transform, newManipulators[TRIAD_MANIPULATOR].dragType);
    }
    if (newManipulators[SEGMENT_MANIPULATOR] is map)
    {
        definition = segmentManipulatorHandler(context, newManipulators[SEGMENT_MANIPULATOR].index, definition);
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Selects the point picked with the point manipulator.
 *
 * @param definition {map} : Feature definition.
 * @param newIndex {number} : Index picked in the manipulator.
 *
 * @return {map} : Returns the updated definition.
 */
function pointsManipulatorHandler(definition is map, newIndex is number) returns map
{
    const oldIndex = definition.pointIndex;
    definition.pointIndex = newIndex;
    // This is needed to account for the point at oldIndex not being present in the array we gave the manipulator.
    if (definition.pointIndex >= oldIndex)
    {
        definition.pointIndex = definition.pointIndex + 1;
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns whether a manipulator drag is along the X, Y or Z axis.
 *
 * @param dragType {ManipulatorDragTypeEnum} : Type of drag.
 *
 * @return {boolean} : Returns true for a linear drag.
 */
function isLinearDrag(dragType is ManipulatorDragTypeEnum)
{
    return dragType == ManipulatorDragTypeEnum.LINEAR_X || dragType == ManipulatorDragTypeEnum.LINEAR_Y || dragType == ManipulatorDragTypeEnum.LINEAR_Z;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Applies a triad manipulator change to the selected point, or adds a new point on an axis drag.
 *
 * @param definition {map} : Feature definition.
 * @param triadTransform {Transform} : New transform of the triad.
 * @param dragType {ManipulatorDragTypeEnum} : Part of the triad that was dragged.
 *
 * @return {map} : Returns the updated definition.
 */
function triadManipulatorHandler(context is Context, definition is map, triadTransform is Transform, dragType is ManipulatorDragTypeEnum) returns map
{
    // Stores the new rotation and offsets on a copy of the selected point.
    const arrayParameterIndex = getArrayIndexOfPointWithIndex(definition.points, definition.pointIndex);
    var newPoint = definition.points[arrayParameterIndex];
    const transposedLinear = transpose(triadTransform.linear);
    newPoint.rotationMatrix = transposedLinear;

    newPoint.dx = triadTransform.translation[0];
    newPoint.dy = triadTransform.translation[1];
    newPoint.dz = triadTransform.translation[2];

    // Inserts the copy as a new point after the selected one.
    if (definition.addPointOnAxisDrag && isLinearDrag(dragType) && shouldAddPointOnAxisDrag(context, definition, newPoint))
    {
        newPoint.index = definition.pointIndex + 1;
        for (var i = 0; i < size(definition.points); i += 1)
        {
            if (definition.points[i].index > definition.pointIndex)
            {
                definition.points[i].index += 1;
            }
        }
        // A relative point keeps only the difference from the point it follows.
        if (newPoint.referenceType == ReferenceType.RELATIVE)
        {
            newPoint.dx -= definition.points[arrayParameterIndex].dx;
            newPoint.dy -= definition.points[arrayParameterIndex].dy;
            newPoint.dz -= definition.points[arrayParameterIndex].dz;
        }
        definition.pointIndex = definition.pointIndex + 1;
        definition.points = append(definition.points, newPoint);

        // Pascoe (Start)
        var thisPoint = definition.points[definition.pointIndex];
        const lastPoint = definition.points[definition.pointIndex - 1];

        // Reset the up to entity selections.
        thisPoint.sortX = Sort.PLUS_X;
        thisPoint.sortY = Sort.PLUS_X;
        thisPoint.sortZ = Sort.PLUS_X;

        thisPoint.sortXReturned = Sort.PLUS_X;
        thisPoint.sortYReturned = Sort.PLUS_X;
        thisPoint.sortZReturned = Sort.PLUS_X;

        thisPoint.dxEntity = qNothing();
        thisPoint.dyEntity = qNothing();
        thisPoint.dzEntity = qNothing();

        // Activate the up to entity in the drag direction.
        if (thisPoint.dx != lastPoint.dx && thisPoint.dx != 0 * inch)
        {
            thisPoint.sortX = Sort.PLUS_Y;
            thisPoint.sortXReturned = Sort.PLUS_Y;
        }
        if (thisPoint.dy != lastPoint.dy && thisPoint.dy != 0 * inch)
        {
            thisPoint.sortY = Sort.PLUS_Y;
            thisPoint.sortYReturned = Sort.PLUS_Y;
        }
        if (thisPoint.dz != lastPoint.dz && thisPoint.dz != 0 * inch)
        {
            thisPoint.sortZ = Sort.PLUS_Y;
            thisPoint.sortZReturned = Sort.PLUS_Y;
        }

        definition.points[definition.pointIndex] = thisPoint;
        // Pascoe (End)
    }
    // Otherwise updates the selected point.
    else
    {
        definition.points[arrayParameterIndex] = newPoint;
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns true if an axis drag should add a new point.
 * We only want to add a point if the previous, current and new points are not aligned,
 * to avoid adding points every time we receive a manipulator update.
 *
 * @param definition {map} : Feature definition.
 * @param newPoint {map} : Point with the dragged offsets.
 *
 * @return {boolean} : Returns whether a new point should be added.
 */
function shouldAddPointOnAxisDrag(context is Context, definition is map, newPoint is map) returns boolean
{
    const processedData = processRawPoints(context, definition);

    // Compares the new location with the current one.
    const currentPointLocation = processedData.orderedPoints[definition.pointIndex].position;
    const newPointOffset = vector(newPoint.dx, newPoint.dy, newPoint.dz);
    const newPointLocation = toWorld(processedData.orderedPoints[definition.pointIndex].cSys, newPointOffset);
    if (tolerantEquals(newPointLocation, currentPointLocation))
    {
        return false;
    }
    // There is no previous point to check against.
    if (definition.pointIndex == 0)
    {
        return true;
    }
    const previousPointLocation = processedData.orderedPoints[definition.pointIndex - 1].position;
    return !parallelVectors(previousPointLocation - currentPointLocation, currentPointLocation - newPointLocation);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles a click on a segment manipulator.
 *
 * @param index {number} : Index of the picked segment.
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function segmentManipulatorHandler(context is Context, index is number, definition is map) returns map
{
    const previousSegmentIndex = definition.segmentIndex;
    definition.segmentIndex = index;

    if (definition.segmentEditType == SegmentEditType.ADD)
    {
        definition = addPointsToSegment(context, index, definition);
    }
    else if (definition.segmentEditType == SegmentEditType.ORTHOGONAL)
    {
        // Picking the same segment again deselects it.
        if (previousSegmentIndex == definition.segmentIndex)
        {
            definition.segmentIndex = -1;
        }
        else
        {
            definition.solutionIndex = 0;
        }
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Recalculates the offsets of a relative segment end point so it stays at its position.
 *
 * @param definition {map} : Feature definition.
 * @param processedData {map} : Processed points.
 * @param position {Vector} : World position the end point must keep.
 * @param newOrigin {Vector} : World position of the point it will now follow.
 *
 * @return {map} : Returns the updated definition.
 */
function changeRelativeEndPointOffset(definition is map, processedData is map, position is Vector, newOrigin is Vector) returns map
{
    if (processedData.orderedPoints[definition.segmentIndex + 1].referenceType != ReferenceType.RELATIVE)
    {
        return definition;
    }
    var newCSys = processedData.orderedPoints[definition.segmentIndex + 1].cSys;
    newCSys.origin = newOrigin;
    const oldPointInNewCSys = fromWorld(newCSys, position);

    const nextPointIndex = getArrayIndexOfPointWithIndex(definition.points, definition.segmentIndex + 1);
    definition.points[nextPointIndex].dx = oldPointInNewCSys[0];
    definition.points[nextPointIndex].dy = oldPointInNewCSys[1];
    definition.points[nextPointIndex].dz = oldPointInNewCSys[2];
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds evenly spaced points along a segment and deselects the segment.
 *
 * @param index {number} : Index of the picked segment.
 * @param definition {map} : Feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function addPointsToSegment(context is Context, index is number, definition is map) returns map
{
    // Finds the segment ends and the step between new points.
    var processedData = processRawPoints(context, definition);
    const points = extractPositions(processedData.orderedPoints);
    const start = points[definition.segmentIndex];
    const end = points[definition.segmentIndex + 1];
    var startPoint = processedData.orderedPoints[definition.segmentIndex];
    const step = (fromWorld(startPoint.cSys, end) - fromWorld(startPoint.cSys, start)) / (definition.numPointsToAdd + 1);
    var newPoints = makeArray(definition.numPointsToAdd, startPoint);
    const isStartPointRelative = startPoint.referenceType == ReferenceType.RELATIVE;
    for (var i = 0; i < definition.numPointsToAdd; i += 1)
    {
        // If the start point is relative, all new points are relative, so they just need their offset to be step, not (i + 1) * step.
        if (isStartPointRelative)
        {
            newPoints[i].dx = step[0];
            newPoints[i].dy = step[1];
            newPoints[i].dz = step[2];
        }
        else
        {
            const currentPoint = (i + 1) * step;
            newPoints[i].dx += currentPoint[0];
            newPoints[i].dy += currentPoint[1];
            newPoints[i].dz += currentPoint[2];
        }
    }

    // Fixes a relative end point, then inserts the new points.
    definition = changeRelativeEndPointOffset(definition, processedData, end, start + definition.numPointsToAdd * (end - start) / (definition.numPointsToAdd + 1));

    definition = addNewPoints(context, definition, newPoints, false, definition.segmentIndex);

    definition.segmentIndex = -1;

    return definition;
}

// Manipulators }

// Ortho path {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the number of orthogonal path solutions for the selected segment.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {number} : Returns 6, 2, 1 or 0, or 0 if no segment is selected.
 */
function getOrthoSolutionNumber(context is Context, definition is map) returns number
{
    if (definition.segmentIndex < 0)
    {
        return 0;
    }
    const processedData = processRawPoints(context, definition);
    const cSys = getOrthoCSys(context, definition, processedData.baseCSys);
    const positions = extractPositions(processedData.orderedPoints);
    const point1 = fromWorld(cSys, positions[definition.segmentIndex]);
    const point2 = fromWorld(cSys, positions[definition.segmentIndex + 1]);
    // Counts the axes on which the two end points are aligned.
    var numEquals = 0;
    for (var i = 0; i < 3; i += 1)
    {
        if (tolerantEquals(point1[i], point2[i]))
        {
            numEquals += 1;
        }
    }
    return switch (numEquals)
        {
                0 : 6, // If the points are not aligned on any axis, there are 3! = 6 solutions
                1 : 2, // If the points are aligned on one axis, there are 2! = 2 solutions
                2 : 1,
                3 : 0
            };
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Shows the orthogonal path coordinate system and previews the current solution.
 *
 * @param pointLocations {array} : Array of point positions.
 * @param definition {map} : Feature definition.
 * @param baseCSys {CoordSystem} : Coordinate system of the curve reference.
 */
function showCurrentOrthoSolution(context is Context, id is Id, pointLocations is array, definition is map, baseCSys is CoordSystem)
{
    const cSys = getOrthoCSys(context, definition, baseCSys);
    showCSys(context, cSys);
    if (definition.segmentIndex < 0)
    {
        return;
    }
    const point1 = pointLocations[definition.segmentIndex];
    const point2 = pointLocations[definition.segmentIndex + 1];
    const solution = getCurrentOrthoSolution(context, id, fromWorld(cSys, point1), fromWorld(cSys, point2), definition.solutionIndex);

    const solutionSize = size(solution);

    if (solutionSize == 0)
    {
        return;
    }

    // Draws the solution in world coordinates.
    const solutionPoints = concatenateArrays([[point1], mapArray(solution, function(point)
                {
                    return toWorld(cSys, point);
                }), [point2]]);
    showPolyline(context, solutionPoints, DebugColor.GREEN);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the intermediate points of one orthogonal path between two points.
 *
 * @param p1 {Vector} : Start point in the path coordinate system.
 * @param p2 {Vector} : End point in the path coordinate system.
 * @param solution {number} : Index of the solution.
 *
 * @return {array} : Returns one or two points, or an empty array if the index is out of range.
 */
function getCurrentOrthoSolution(context is Context, id is Id, p1 is Vector, p2 is Vector, solution is number) returns array
{
    // Finds the axes with no travel.
    const p1ToP2 = p2 - p1;
    var zeros = [tolerantEqualsZero(p1ToP2[0]), tolerantEqualsZero(p1ToP2[1]), tolerantEqualsZero(p1ToP2[2])];

    if ((zeros[0] && zeros[1]) || (zeros[0] && zeros[2]) || (zeros[1] && zeros[2]))
    {
        // The points are already aligned on two axes in the given csys.
        throw regenError(ErrorStringEnum.ROUTING_CURVE_ORTHO_PATH_ALREADY_AXIS_ALIGNED, ["orthoCsys", "solutionIndex"]);
        return [];
    }

    // Splits the travel into one move per axis.
    const deltas = [
            vector(p1ToP2[0], 0 * meter, 0 * meter),
            vector(0 * meter, p1ToP2[1], 0 * meter),
            vector(0 * meter, 0 * meter, p1ToP2[2])
        ];

    // Two moves are needed if one axis is aligned, otherwise three.
    if (indexOf(zeros, true) != -1)
    {
        if (solution > 1)
        {
            // If the points are aligned on 1 axis, there are only 2 solutions.
            // We shouldn't be able to get here but return nothing just in case.
            return [];
        }
        const deltaIndex = getSecondSolutionDeltaIndex(zeros, solution);
        return [p1 + deltas[deltaIndex]];
    }
    else
    {
        const firstDeltaIndex = floor(solution / 2);
        const firstPoint = p1 + deltas[firstDeltaIndex];
        zeros[firstDeltaIndex] = true;
        const secondDeltaIndex = getSecondSolutionDeltaIndex(zeros, solution % 2);
        return [firstPoint, firstPoint + deltas[secondDeltaIndex]];
    }
}

// This assumes solutionIndex is 0 or 1 and that zeros has one true and two false.

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the axis index to move along for the second leg of an orthogonal path solution.
 *
 * @param zeros {array} : Three booleans, true for each axis that is already used.
 * @param solutionIndex {number} : 0 or 1, picks which of the unused axes to return.
 *
 * @return {number} : Returns the index of the chosen unused axis, or -1 if there is none.
 */
function getSecondSolutionDeltaIndex(zeros is array, solutionIndex is number) returns number
{
    var j = 0;
    // Counts through the unused axes until the requested one is reached.
    for (var i = 0; i < 3; i += 1)
    {
        if (zeros[i])
        {
            continue;
        }
        if (j == solutionIndex)
        {
            return i;
        }
        j += 1;
    }
    // Should never happen.
    return -1;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the coordinate system that the orthogonal path solver works in.
 *
 * @param definition {map} : The feature definition, read for the orthogonal coordinate system options.
 * @param baseCSys {CoordSystem} : The base coordinate system of the curve.
 *
 * @return {CoordSystem} : Returns the world, curve or selected mate connector coordinate system.
 */
function getOrthoCSys(context is Context, definition is map, baseCSys is CoordSystem) returns CoordSystem
{
    return switch (definition.orthoCsys)
        {
                OrthoCoordSystem.WORLD : WORLD_COORD_SYSTEM,
                OrthoCoordSystem.CURVE : baseCSys,
                OrthoCoordSystem.OTHER : processCSys(context, definition.orthoCsysMate)
            };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Inserts the points of the chosen orthogonal path solution into the selected segment.
 *
 * @param definition {map} : The feature definition with the points, segment index and solution index.
 *
 * @return {map} : Returns the updated definition. It is unchanged when there is no segment or solution.
 */
function addOrthoPathPoints(context is Context, id is Id, definition is map) returns map
{
    // Stops if there is no segment to work on.
    if (size(definition.points) < 2 || definition.segmentIndex < 0)
    {
        return definition;
    }

    // Solves the path between the two ends of the segment.
    var processedData = processRawPoints(context, definition);
    const cSys = getOrthoCSys(context, definition, processedData.baseCSys);
    const startPoint = processedData.orderedPoints[definition.segmentIndex];
    const point1 = startPoint.position;
    const point2 = processedData.orderedPoints[definition.segmentIndex + 1].position;
    var solution = getCurrentOrthoSolution(context, id, fromWorld(cSys, point1), fromWorld(cSys, point2), definition.solutionIndex);

    const solutionSize = size(solution);
    if (solutionSize == 0)
    {
        return definition;
    }
    // Converts the solution points back to world coordinates.
    solution = mapArray(solution, function(solutionPoint)
        {
            return toWorld(cSys, solutionPoint);
        });
    // Copies the start point of the segment once for each new point.
    const isStartPointRelative = startPoint.referenceType == ReferenceType.RELATIVE;
    var newPoints = makeArray(solutionSize, startPoint);
    var solutionCSys = startPoint.cSys;
    if (isStartPointRelative)
    {
        solutionCSys.origin = point1;
    }
    // Stores each new position as an offset in its coordinate system.
    for (var i = 0; i < solutionSize; i += 1)
    {
        if (isStartPointRelative && i > 0)
        {
            solutionCSys.origin = solution[i - 1];
        }
        const solutionPointInCSys = fromWorld(solutionCSys, solution[i]);
        newPoints[i].dx = solutionPointInCSys[0];
        newPoints[i].dy = solutionPointInCSys[1];
        newPoints[i].dz = solutionPointInCSys[2];
    }

    // Keeps the end point of the segment in place, then adds the new points.
    definition = changeRelativeEndPointOffset(definition, processedData, point2, solution[solutionSize - 1]);

    definition = addNewPoints(context, definition, newPoints, false, definition.segmentIndex);

    // Resets the segment selection.
    definition.solutionIndex = 0;
    definition.segmentIndex = -1;

    return definition;
}

// Ortho path }

// Data gathering {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Takes the raw unprocessed definition and returns its points ordered by point index, along with the base coordinate system.
 * Each ordered point has the following additional fields:
 * - cSys: the coordinate system used to process the point's offset.
 * - position: the position of the point in the world coordinate system.
 * Throws a regeneration error when a selected curve cannot be turned into a path.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {{
 *              @field baseCSys {CoordSystem} : The base coordinate system of the curve.
 *              @field orderedPoints {array} : The points, ordered by point index.
 * }}
 */
function processRawPoints(context is Context, definition is map) returns map
{
    // Places each point at its point index.
    const numPoints = size(definition.points);
    var orderedPoints = makeArray(numPoints);
    for (var point in definition.points)
    {
        orderedPoints[point.index] = point;
    }
    const baseCSys = processCSys(context, definition.curveBaseCSys);
    // Paths already built are kept so that each curve is only processed once.
    var queriesToComputedPaths = {};
    var invalidPathsParameters = [];
    const invalidPathPrefix = "points[";
    const invalidPathSuffix = "].curve";
    // Finds the coordinate system and position of each point in order.
    for (var i = 0; i < numPoints; i += 1)
    {
        var point = orderedPoints[i];
        point.cSys = baseCSys;
        // Relative points start from the previous point.
        if (point.referenceType == ReferenceType.RELATIVE && i > 0)
        {
            point.cSys = orderedPoints[i - 1].cSys;
            point.cSys.origin = orderedPoints[i - 1].position;
        }
        else if (point.referenceType == ReferenceType.CURVE)
        {
            const edgesQuery = qUnion([point.curve->qEntityFilter(EntityType.BODY)->qOwnedByBody(EntityType.EDGE), point.curve->qEntityFilter(EntityType.EDGE)]);
            if (isQueryEmpty(context, edgesQuery))
            {
                throw regenError(ErrorStringEnum.ROUTING_CURVE_SELECT_CURVE, [invalidPathPrefix ~ toString(i) ~ invalidPathSuffix]);
            }
            var path = queriesToComputedPaths[edgesQuery];
            if (path == undefined)
            {
                try silent
                {
                    path = constructPath(context, edgesQuery);
                }
                catch
                {
                    invalidPathsParameters = append(invalidPathsParameters, invalidPathPrefix ~ toString(i) ~ invalidPathSuffix);
                    point.position = WORLD_ORIGIN; // In case there's a relative point afterwards.
                    orderedPoints[i] = point;
                    continue;
                }
                queriesToComputedPaths[edgesQuery] = path;
            }
            // Finds the location on the curve.
            const tangentResult = evPathTangentLines(context, path, [point.curveParameter]);
            // Aligns the coordinate system to the curve, or only moves its origin.
            if (point.alignCSys)
            {
                const edgeQuery = path.edges[tangentResult.edgeIndices[0]];
                const edgeParameter = evDistance(context, {
                                "side0" : edgeQuery,
                                "side1" : tangentResult.tangentLines[0].origin
                            }).sides[0].parameter;
                point.cSys = evEdgeCurvature(context, {
                                "edge" : edgeQuery,
                                "parameter" : edgeParameter
                            }).frame;
                if (path.flipped[tangentResult.edgeIndices[0]] != point.flipCSys) // Only flip if only one is true.
                {
                    point.cSys.zAxis *= -1;
                }
            }
            else
            {
                point.cSys.origin = tangentResult.tangentLines[0].origin;
            }
        }
        else if (point.referenceType == ReferenceType.VERTEX)
        {
            // Uses the selected vertex or mate connector.
            point.cSys = processCSys(context, point.vertex, baseCSys);
        }

        // Pascoe (Start)
        const cSysPlane = plane(point.cSys);
        var newOrigin = worldToPlane3D(cSysPlane, point.cSys.origin);

        if (point.sortX == Sort.PLUS_Y) // Up to Entity.
        {
            var upToVector = extractUpToVector(context, point, point.dxEntity);

            if (upToVector != undefined)
            {
                // Bold debug color for extra visibility.
                addDebugPoint(context, upToVector, DebugColor.RED);
                addDebugPoint(context, upToVector, DebugColor.RED);
                addDebugPoint(context, upToVector, DebugColor.RED);

                // Plane coords.
                const local = worldToPlane3D(cSysPlane, upToVector);
                newOrigin[0] = local[0];
            }
        }
        if (point.sortY == Sort.PLUS_Y) // Up to Entity.
        {
            var upToVector = extractUpToVector(context, point, point.dyEntity);

            if (upToVector != undefined)
            {
                // Bold debug color for extra visibility.
                addDebugPoint(context, upToVector, DebugColor.GREEN);
                addDebugPoint(context, upToVector, DebugColor.GREEN);
                addDebugPoint(context, upToVector, DebugColor.GREEN);

                // Plane coords.
                const local = worldToPlane3D(cSysPlane, upToVector);
                newOrigin[1] = local[1];
            }
        }
        if (point.sortZ == Sort.PLUS_Y) // Up to Entity.
        {
            var upToVector = extractUpToVector(context, point, point.dzEntity);

            if (upToVector != undefined)
            {
                // Bold debug color for extra visibility.
                addDebugPoint(context, upToVector, DebugColor.CYAN);
                addDebugPoint(context, upToVector, DebugColor.CYAN);
                addDebugPoint(context, upToVector, DebugColor.CYAN);

                // Plane coords.
                const local = worldToPlane3D(cSysPlane, upToVector);
                newOrigin[2] = local[2];
            }
        }

        // Convert local measurements back to world coords.
        newOrigin = planeToWorld3D(cSysPlane) * newOrigin;

        // Relocates the coordinate system up to the reference entity.
        // This allows all previous code to work as intended with manipulators.
        point.cSys = coordSystem(newOrigin, point.cSys.xAxis, point.cSys.zAxis);
        // Pascoe (End)

        point.position = toWorld(point.cSys, vector(point.dx, point.dy, point.dz));

        orderedPoints[i] = point;
    }
    // Reports every curve that failed at once.
    if (invalidPathsParameters != [])
    {
        throw regenError(ErrorStringEnum.ROUTING_CURVE_INVALID_PATH, invalidPathsParameters);
    }
    return { "baseCSys" : baseCSys, "orderedPoints" : orderedPoints };
}

// Pascoe (Start)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the world position that an "up to entity" offset refers to.
 *
 * @param point {map} : A processed point, read for the origin of its coordinate system.
 * @param upToEntity {query} : A vertex, edge, face or mate connector to measure up to.
 *
 * @return {Vector} : Returns a position with length units, or undefined when nothing usable is selected.
 */
function extractUpToVector(context is Context, point is map, upToEntity is Query)
{
    var upToVector;

    if (isQueryEmpty(context, upToEntity))
        return upToVector;

    // Uses the vertex itself, the closest point of an edge or face, or the mate connector origin.
    if (!isQueryEmpty(context, qEntityFilter(upToEntity, EntityType.VERTEX)))
    {
        upToVector = evVertexPoint(context, {
                    "vertex" : upToEntity
                });
    }
    else if (!isQueryEmpty(context, qEntityFilter(upToEntity, EntityType.EDGE)) || !isQueryEmpty(context, qEntityFilter(upToEntity, EntityType.FACE)))
    {
        upToVector = evDistance(context, {
                        "side0" : point.cSys.origin,
                        "side1" : upToEntity
                    }).sides[1].point;
    }
    else if (!isQueryEmpty(context, qBodyType(upToEntity, BodyType.MATE_CONNECTOR)))
    {
        upToVector = evMateConnector(context, {
                        "mateConnector" : upToEntity
                    }).origin;
    }

    return upToVector;
}

// Pascoe (End)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the world position of every point.
 *
 * @param points {array} : Processed points.
 *
 * @return {array} : Returns an array of position vectors.
 */
function extractPositions(points is array) returns array
{
    return mapArray(points, function(point)
        {
            return point.position;
        });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the bend radius for each bend of a polyline.
 * A closed curve also gets a radius for the shared end point.
 *
 * @param points {array} : Processed points.
 * @param globalRadius {length} : The bend radius used by points without an override.
 *
 * @return {array} : Returns an array of lengths.
 */
function extractBendRadii(points is array, globalRadius is ValueWithUnits) returns array
{
    // Takes the radius of every point except the two ends.
    var radii = mapArray(subArray(points, 1, size(points) - 1), function(point)
    {
        return point.overrideBendRadius ? point.pointBendRadius : globalRadius;
    });
    // Adds the end point radius when the curve is closed.
    const lastPointIndex = size(points) - 1;
    if (tolerantEquals(points[0].position, points[lastPointIndex].position))
    {
        radii = append(radii, points[lastPointIndex].overrideBendRadius ? points[lastPointIndex].pointBendRadius : globalRadius);
    }
    return radii;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the derivative vectors of the points that have one.
 *
 * @param points {array} : Processed points.
 *
 * @return {map} : Returns a map from point index to derivative vector. Zero derivatives are left out.
 */
function extractDerivatives(context is Context, points is array) returns map
{
    var derivatives = {};
    for (var i = 0; i < size(points); i += 1)
    {
        const point = points[i];
        if (!point.hasDerivative)
        {
            continue;
        }
        // Gets the direction from the manipulator axis or the selected entity.
        const transformLinear = toWorld(point.cSys).linear;
        const axis = switch (point.derivativeAlignment)
            {
                    DerivativeAlignment.X : transformLinear * vector(transpose(matrix(point.rotationMatrix))[0]),
                    DerivativeAlignment.Y : transformLinear * vector(transpose(matrix(point.rotationMatrix))[1]),
                    DerivativeAlignment.Z : transformLinear * vector(transpose(matrix(point.rotationMatrix))[2]),
                    DerivativeAlignment.DIRECTION : extractDerivativeDirection(context, point.derivativeDirection)
                };
        // Scales and flips the direction.
        const derivative = axis * point.magnitude * (point.oppositeDirection ? -1 : 1);
        if (!tolerantEqualsZero(derivative))
        {
            derivatives[i] = derivative;
        }
    }
    return derivatives;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the direction of the entity selected for a derivative.
 *
 * @param direction {query} : The entity that gives the direction.
 *
 * @return {Vector} : Returns the direction, or a zero length vector when there is none.
 */
function extractDerivativeDirection(context is Context, direction is Query) returns Vector
{
    if (isQueryEmpty(context, direction))
    {
        return vector(0, 0, 0) * meter;
    }
    const derivativeDirection = extractDirection(context, direction);
    if (derivativeDirection == undefined)
    {
        return vector(0, 0, 0) * meter;
    }
    return derivativeDirection;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Removes points that sit on top of the point before them.
 *
 * @param points {array} : Processed points.
 *
 * @return {array} : Returns the points without consecutive duplicates.
 */
function cleanupPoints(points is array) returns array
{
    // Marks the duplicates.
    var removedPoints = {};
    const numPoints = size(points);
    for (var i = 1; i < numPoints; i += 1)
    {
        if (!tolerantEquals(points[i - 1].position, points[i].position))
        {
            continue;
        }
        removedPoints[i] = true;
    }
    if (removedPoints == {})
    {
        return points;
    }
    // Copies the remaining points to a new array.
    var cleanIndex = 0;
    var cleanPoints = makeArray(numPoints - size(removedPoints));
    for (var i = 0; i < numPoints; i += 1)
    {
        if (removedPoints[i] != undefined)
        {
            continue;
        }
        cleanPoints[cleanIndex] = points[i];
        cleanIndex += 1;
    }
    return cleanPoints;
}

// Data gathering }

// Edit logic {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the definition of Routing Curve+ when the user edits it.
 * Handles preselections, the dialog buttons, the switch between the points and segments steps, and point edits.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The definition after the change.
 * @param isCreating {boolean} : True when the feature is being created.
 * @param specifiedParameters {map} : The parameters the user has set.
 * @param hiddenQueries {query} : The hidden entities.
 * @param clickedButton {string} : The name of the clicked button, if any.
 *
 * @return {map} : Returns the updated definition.
 */
export function routingCurveEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map, hiddenQueries is Query, clickedButton is string) returns map
{
    // Processes preselected entities when the dialog opens.
    if (oldDefinition == {})
    {
        return processPreselections(context, definition);
    }

    // Resets the manipulator rotation of the current point.
    if (clickedButton == "resetTriad")
    {
        return resetTriad(definition, getArrayIndexOfPointWithIndex(definition.points, definition.pointIndex));
    }

    // Adds the chosen orthogonal path.
    if (clickedButton == "confirmOrthoPath")
    {
        return addOrthoPathPoints(context, id, definition);
    }
    // Cycles through the orthogonal path solutions.
    if (clickedButton == "orthoPrevious" || clickedButton == "orthoNext")
    {
        const numSolutions = getOrthoSolutionNumber(context, definition);
        if (numSolutions > 1)
        {
            const offset = clickedButton == "orthoPrevious" ? -1 : 1;
            definition.solutionIndex = (definition.solutionIndex + offset) % numSolutions;
        }
        return definition;
    }

    // Detects a switch between the points and segments steps.
    const segmentToPoint = oldDefinition.step == CurveStep.SEGMENTS && definition.step == CurveStep.POINTS;
    const pointToSegment = oldDefinition.step == CurveStep.POINTS && definition.step == CurveStep.SEGMENTS;
    // Hides the references while segments are edited.
    if (pointToSegment)
    {
        var references = [definition.curveBaseCSys];
        for (var point in definition.points)
        {
            if (point.referenceType == ReferenceType.VERTEX)
            {
                references = append(references, point.vertex);
            }
            else if (point.referenceType == ReferenceType.CURVE)
            {
                references = append(references, point.curve);
                if (definition.curveType == RoutingCurveType.INTERPOLATED_SPLINE && point.hasDerivative && point.derivativeAlignment == DerivativeAlignment.DIRECTION)
                {
                    references = append(references, point.derivativeDirection);
                }
            }
        }
        definition.hiddenReferences = qUnion(references);
    }
    if (segmentToPoint)
    {
        definition.hiddenReferences = qNothing();
    }
    if (segmentToPoint || (oldDefinition.segmentEditType == SegmentEditType.ORTHOGONAL && definition.segmentEditType != SegmentEditType.ORTHOGONAL))
    {
        // If the user was in the segment step and was doing an Ortho segment edit, and changed to an ADD segment edit or to the points step,
        // then we reset the segment index.
        definition.segmentIndex = -1;
        return definition;
    }

    // Handles edits made in the points step.
    return pointStepEditLogic(context, id, oldDefinition, definition, clickedButton);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Fills the definition from the entities selected before the feature was opened.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
function processPreselections(context is Context, definition is map) returns map
{
    // Sorts the preselections by type.
    const vertices = definition.preselectedEntities->qEntityFilter(EntityType.VERTEX);
    const wires = definition.preselectedEntities->qEntityFilter(EntityType.BODY)->qBodyType(BodyType.WIRE);
    const edges = definition.preselectedEntities->qEntityFilter(EntityType.EDGE);
    // Vertices become points. Otherwise wires and edges become the input curve.
    if (!isQueryEmpty(context, vertices))
    {
        definition.inputVertices = vertices;
        return processNewVertices(context, definition);
    }
    else if (!isQueryEmpty(context, wires) || !isQueryEmpty(context, edges))
    {
        definition.inputCurve = qUnion([wires, edges]);
        definition.inputType = InputType.CURVE;
    }
    // Starts with a single empty point.
    definition.points = [emptyPoint];
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Removes the manipulator rotation from a point.
 *
 * @param definition {map} : The feature definition.
 * @param index {number} : The array position of the point.
 *
 * @return {map} : Returns the updated definition.
 */
function resetTriad(definition is map, index is number) returns map
{
    definition.points[index].rotationMatrix = identityMatrix(3);
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Closes the gaps in a set of point indices while keeping their order.
 * We assume that indices contains only unique values (see deduplicateIndices).
 *
 * @param indices {array} : Point indices.
 *
 * @return {array} : Returns the indices renumbered without gaps.
 */
function shiftIndices(indices is array) returns array
{
    const numIndices = size(indices);
    const sortedIndices = sort(indices, function(a, b)
        {
            return a - b;
        });
    // Finds the unused numbers.
    var missingIndices = [];
    var expectedIndex = 0;
    for (var index in sortedIndices)
    {
        while (index > expectedIndex)
        {
            missingIndices = append(missingIndices, expectedIndex);
            expectedIndex += 1;
        }
        expectedIndex += 1;
    }
    // Lowers each index by the number of gaps below it.
    const numMissingIndicies = size(missingIndices);
    for (var i = 0; i < numIndices; i += 1)
    {
        var diff = 0;
        while (diff < numMissingIndicies && missingIndices[diff] < indices[i])
        {
            diff += 1;
        }
        indices[i] -= diff;
    }
    return indices;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Makes every point index unique.
 * The first time an index is found it has priority, and later instances of the same index are changed.
 *
 * @param indices {array} : Point indices.
 *
 * @return {array} : Returns the indices without duplicates.
 */
function deduplicateIndices(indices is array) returns array
{
    var seenIndices = {};
    const numIndices = size(indices);
    for (var i = 0; i < numIndices; i += 1)
    {
        const index = indices[i];
        if (seenIndices[index] == undefined)
        {
            seenIndices[index] = true;
            continue;
        }
        for (var j = 0; j < numIndices; j += 1)
        {
            // Before i, there is a single instance of indices[i], we don't want to change it.
            // If there are more instances of indices[i] after i, we do want to change them.
            if (indices[j] > index || (indices[j] == index && j >= i))
            {
                indices[j] += 1;
            }
        }
        seenIndices[indices[i]] = true;
    }
    return indices;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the points after array items were added, removed or reordered.
 * Added points are copies of the current point.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The definition after the change.
 *
 * @return {map} : Returns the updated definition.
 */
function processAddedOrRemovedPoints(oldDefinition is map, definition is map) returns map
{
    // In case the current point has been deleted, we use the previous current point.
    const index = getArrayIndexOfPointWithIndex(oldDefinition.points, oldDefinition.pointIndex);
    const currentPoint = oldDefinition.points[index];
    // If there are points added by the array button, we need to process them: we copy the currently selected point to the new points.
    const newNumPoints = size(definition.points);
    const indexString = toString(index);
    var numAddedPoints = 0;
    for (var i = 0; i < newNumPoints; i += 1)
    {
        if (!definition.points[i].arrayAdded)
        {
            continue;
        }
        numAddedPoints += 1;
        // currentPoint comes from the previous state, so its arrayAdded is already false.
        definition.points[i] = currentPoint;
        // This allows us to copy the variables into the new point.
        for (var paramToCopy in PARAMETERS_TO_COPY)
        {
            definition.points[i][paramToCopy] = copyParameter("points[" ~ indexString ~ "]." ~ paramToCopy);
        }
        if (currentPoint.referenceType == ReferenceType.RELATIVE)
        {
            definition.points[i].dx = 0 * meter;
            definition.points[i].dy = 0 * meter;
            definition.points[i].dz = 0 * meter;
        }
    }
    definition.pointIndex += numAddedPoints;
    // Renumbers the points.
    const currentIndicesOrder = mapArray(definition.points, point
        =>point.index);
    const newIndicesOrder = shiftIndices(deduplicateIndices(currentIndicesOrder));
    if (currentIndicesOrder != newIndicesOrder)
    {
        // There was some deletion or addition or both, we reorder the points and return.
        for (var i = 0; i < newNumPoints; i += 1)
        {
            definition.points[i].index = newIndicesOrder[i];
        }
    }
    // Keeps the current point inside the array.
    if (definition.pointIndex >= newNumPoints)
    {
        definition.pointIndex = newNumPoints - 1;
    }
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the definition after an edit in the points step.
 * Handles array changes, new inputs, and changes to the reference of the current point.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The definition after the change.
 * @param clickedButton {string} : The name of the clicked button, if any.
 *
 * @return {map} : Returns the updated definition.
 */
function pointStepEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, clickedButton is string) returns map
{
    // Only acts while the user stays in the points step.
    if (definition.step != CurveStep.POINTS || oldDefinition.step != CurveStep.POINTS)
    {
        return definition;
    }
    // First we check if the points array has changed in size or order.
    if (definition.points == [])
    {
        definition.pointIndex = 0;
        definition.points = [emptyPoint];
        return definition;
    }
    const currentIndicesOrder = mapArray(definition.points, point
        =>point.index);
    const newIndicesOrder = shiftIndices(deduplicateIndices(currentIndicesOrder));
    if (mapArray(oldDefinition.points, point
            =>point.index) != currentIndicesOrder || currentIndicesOrder != newIndicesOrder)
    {
        return processAddedOrRemovedPoints(oldDefinition, definition);
    }
    const index = getArrayIndexOfPointWithIndex(definition.points, definition.pointIndex);
    // If we're still here, the points order hasn't changed so something else has.
    // There's a new input vertex: process it and clear the input field.
    if (!isQueryEmpty(context, definition.inputVertices))
    {
        // Pascoe (Start)
        if (definition.orthogonalPathSolver)
        {
            return processOrthogonalPath(context, definition);
        }
        else
        {
            println("Processing standard vertex. Index " ~ index);
            return processNewVertices(context, definition);
        }
        // Pascoe (End)
    }
    // The processInputs button was clicked: process the edge/csv input and clear the input field.
    if (clickedButton == "processInputs")
    {
        return processNonVertexInputs(context, definition);
    }
    // The current point's reference type has changed: change the offset so that the point doesn't move.
    if (definition.points[index].referenceType != oldDefinition.points[index].referenceType)
    {
        if (definition.points[index].referenceType == ReferenceType.RELATIVE && definition.pointIndex == 0)
        {
            return definition;
        }
        return matchNewPointToOldPointInNewCSys(context, oldDefinition, definition, index);
    }
    // The point's vertex has changed: if there is a vertex, reset the offset, otherwise change the offset so the point doesn't move.
    if (definition.points[index].referenceType == ReferenceType.VERTEX && (!areQueriesEquivalent(context, definition.points[index].vertex, oldDefinition.points[index].vertex)))
    {
        if (!isQueryEmpty(context, definition.points[index].vertex))
        {
            definition.points[index].dx = 0 * meter;
            definition.points[index].dy = 0 * meter;
            definition.points[index].dz = 0 * meter;
        }
        else
        {
            definition = matchNewPointToOldPointInNewCSys(context, oldDefinition, definition, index);
        }
        return definition;
    }

    // Pascoe (Start)
    // Stores the offset mode of each axis when it changes.
    if (oldDefinition.points[index].sortX != definition.points[index].sortX)
    {
        definition.points[index].sortXReturned = definition.points[index].sortX;

        // Using up to entity, reset offset.
        if (definition.points[index].sortX == Sort.PLUS_Y)
        {
            definition.points[index].dx = 0 * inch;
        }
    }
    if (oldDefinition.points[index].sortY != definition.points[index].sortY)
    {
        definition.points[index].sortYReturned = definition.points[index].sortY;

        if (definition.points[index].sortY == Sort.PLUS_Y)
        {
            definition.points[index].dy = 0 * inch;
        }
    }
    if (oldDefinition.points[index].sortZ != definition.points[index].sortZ)
    {
        definition.points[index].sortZReturned = definition.points[index].sortZ;

        if (definition.points[index].sortZ == Sort.PLUS_Y)
        {
            definition.points[index].dz = 0 * inch;
        }
    }

    // Resets the offset when a new up to entity is selected.
    if (definition.points[index].dxEntity != oldDefinition.points[index].dxEntity && !isQueryEmpty(context, definition.points[index].dxEntity))
    {
        definition.points[index].dx = 0 * inch;
    }
    if (definition.points[index].dyEntity != oldDefinition.points[index].dyEntity && !isQueryEmpty(context, definition.points[index].dyEntity))
    {
        definition.points[index].dy = 0 * inch;
    }
    if (definition.points[index].dzEntity != oldDefinition.points[index].dzEntity && !isQueryEmpty(context, definition.points[index].dzEntity))
    {
        definition.points[index].dz = 0 * inch;
    }
    // Pascoe (End)

    // If the current point has a curve reference type and its alignment has changed, we need to match the new offset to the old point.
    if (definition.points[index].alignCSys != oldDefinition.points[index].alignCSys || definition.points[index].flipCSys != oldDefinition.points[index].flipCSys)
    {
        return matchNewPointToOldPointInNewCSys(context, oldDefinition, definition, index);
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Rewrites the offset of the edited point so that it stays where it was after its reference changes.
 * The offset is set to zero if either definition cannot be processed.
 *
 * @param oldDefinition {map} : The definition before the change.
 * @param definition {map} : The definition after the change.
 * @param arrayParameterIndex {number} : The array position of the edited point.
 *
 * @return {map} : Returns the updated definition.
 */
function matchNewPointToOldPointInNewCSys(context is Context, oldDefinition is map, definition is map, arrayParameterIndex is number) returns map
{
    var oldProcessedData;
    var newProcessedData;
    try silent
    {
        oldProcessedData = processRawPoints(context, oldDefinition);
        newProcessedData = processRawPoints(context, definition);
    }
    catch
    {
        definition.points[arrayParameterIndex].dx = 0 * meter;
        definition.points[arrayParameterIndex].dy = 0 * meter;
        definition.points[arrayParameterIndex].dz = 0 * meter;
        return definition;
    }
    // The goal is to keep the position we had in oldDefinition.
    const oldPointInNewCSys = fromWorld(newProcessedData.orderedPoints[definition.pointIndex].cSys, oldProcessedData.orderedPoints[definition.pointIndex].position);
    definition.points[arrayParameterIndex].dx = oldPointInNewCSys[0];
    definition.points[arrayParameterIndex].dy = oldPointInNewCSys[1];
    definition.points[arrayParameterIndex].dz = oldPointInNewCSys[2];
    return definition;
}

// Edit logic }

// Geometry creation {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a point body at every position.
 *
 * @param points {array} : Position vectors.
 */
function createPoints(context is Context, id is Id, points is array)
{
    for (var i = 0; i < size(points); i += 1)
    {
        opPoint(context, id + "point" + i, { "point" : points[i] });
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a polyline with bends through the points.
 *
 * @param points {array} : Position vectors.
 * @param bendRadii {array} : Lengths, one per bend.
 */
function makePolyline(context is Context, id is Id, points is array, bendRadii is array)
{
    @opPolyline(context, id + "polyline", { "points" : points, "bendRadii" : bendRadii, "showError" : true });
}

// Pascoe (Start)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates mate connectors along the routing curve, owned by its wire body.
 * Each segment gets a connector A near its start. It also gets a connector B before the next bend, or a connector C at the last point.
 *
 * @param definition {map} : The feature definition, read for the bend radius.
 * @param positions {array} : Position vectors of the curve points.
 */
function createMateConnectors(context is Context, id is Id, definition is map, positions is array)
{
    for (var i = 0; i < size(positions); i += 1)
    {
        if (i > 0)
        {
            try
            {
                const wireQuery = qCreatedBy(id, EntityType.BODY)->qBodyType(BodyType.WIRE);
                const lastOrigin = positions[i - 1];
                const thisOrigin = positions[i];
                const zDir = normalize(thisOrigin - lastOrigin);

                // Mate Connector A.
                const originA = i > 1 ? lastOrigin + definition.bendRadius * zDir : lastOrigin;
                opMateConnector(context, id + "mateConnector" + i + "A", {
                            "coordSystem" : coordSystem(plane(originA, zDir)),
                            "owner" : wireQuery
                        });

                // Mate Connector B.
                if (i < (size(positions) - 1))
                {
                    const nextOrigin = positions[i + 1];
                    const roughXDir = normalize(nextOrigin - thisOrigin);
                    const xDir = makePerpendicularVector(roughXDir, zDir); // This is now exactly perpendicular to zDir.
                    const cSys = coordSystem(thisOrigin - definition.bendRadius * zDir, xDir, zDir);

                    opMateConnector(context, id + "mateConnector" + i + "B", {
                                "coordSystem" : cSys,
                                "owner" : wireQuery
                            });
                }
                else // Last point.
                {
                    // Mate Connector C.
                    opMateConnector(context, id + "mateConnector" + i + "C", {
                                "coordSystem" : coordSystem(plane(thisOrigin, zDir)),
                                "owner" : wireQuery
                            });
                }
            }
        }
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a unit vector perpendicular to a reference direction and as close as possible to a preferred direction.
 *
 * @param preferredDirection {Vector} : The direction to stay close to.
 * @param referenceDirection {Vector} : A unit vector that the result is perpendicular to.
 *
 * @return {Vector} : Returns the normalized vector.
 */
function makePerpendicularVector(preferredDirection is Vector, referenceDirection is Vector) returns Vector
{
    // Removes the component of preferredDirection along referenceDirection.
    // This gives a vector perpendicular to referenceDirection but close to preferredDirection.
    return normalize(preferredDirection - referenceDirection * dot(preferredDirection, referenceDirection));
}

// Pascoe (End)

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a spline fitted through the points.
 *
 * @param points {array} : Position vectors.
 * @param derivatives {map} : Map from point index to derivative vector.
 */
function makeInterpolatedSpline(context is Context, id is Id, points is array, derivatives is map)
{
    var splineDefinition = {
        "points" : points
    };
    // Moves the end derivatives into their own fields.
    if (derivatives != {})
    {

        if (derivatives[0] != undefined)
        {
            splineDefinition.startDerivative = derivatives[0];
            derivatives[0] = undefined;
        }
        const lastPointIndex = size(points) - 1;
        if (derivatives[lastPointIndex] != undefined)
        {
            splineDefinition.endDerivative = derivatives[lastPointIndex];
            derivatives[lastPointIndex] = undefined;
        }
        splineDefinition.derivatives = derivatives;
    }

    opFitSpline(context, id + "fitSpline", splineDefinition);
}

// Geometry creation }

// Display utilities {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Draws the axes of a coordinate system as debug arrows: x red, y green and z blue.
 *
 * @param cSys {CoordSystem} : The coordinate system to show.
 */
function showCSys(context is Context, cSys is CoordSystem)
{
    const ARROW_LENGTH = 0.05 * meter;
    const ARROW_RADIUS = 0.05 * ARROW_LENGTH;
    addDebugArrow(context, cSys.origin, cSys.origin + cSys.xAxis * ARROW_LENGTH, ARROW_RADIUS, DebugColor.RED);
    addDebugArrow(context, cSys.origin, cSys.origin + yAxis(cSys) * ARROW_LENGTH, ARROW_RADIUS * (2 / 3), DebugColor.GREEN);
    addDebugArrow(context, cSys.origin, cSys.origin + cSys.zAxis * ARROW_LENGTH, ARROW_RADIUS * 0.5, DebugColor.BLUE);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Draws the control polyline, with the selected segment highlighted.
 *
 * @param points {array} : Position vectors.
 * @param highlightSegment {number} : Index of the segment to highlight, or a negative number for none.
 */
function showControlPolyline(context is Context, points is array, highlightSegment is number)
{
    if (highlightSegment < 0)
    {
        showPolyline(context, points, DebugColor.MAGENTA);
    }
    else
    {
        showPolyline(context, subArray(points, 0, highlightSegment + 1), DebugColor.MAGENTA);
        addDebugLine(context, points[highlightSegment], points[highlightSegment + 1], DebugColor.CYAN);
        showPolyline(context, subArray(points, highlightSegment + 1), DebugColor.MAGENTA);
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Draws debug lines and points through a list of positions, skipping repeated positions.
 *
 * @param points {array} : Position vectors.
 * @param color {DebugColor} : The debug color.
 */
function showPolyline(context is Context, points is array, color is DebugColor)
{
    for (var i = 0; i < size(points) - 1; i += 1)
    {
        if (tolerantEquals(points[i], points[i + 1]))
        {
            continue;
        }
        addDebugLine(context, points[i], points[i + 1], color);
        addDebugPoint(context, points[i], color);
    }
    addDebugPoint(context, points[size(points) - 1], color);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Draws the spline derivatives as debug arrows.
 *
 * @param points {array} : Position vectors.
 * @param derivatives {map} : Map from point index to derivative vector.
 */
function showInterpolatedSplineDerivatives(context is Context, points is array, derivatives is map)
{
    for (var index, derivative in derivatives)
    {
        // We divide by 3 to get the same magnitude as 3d fit spline manipulators.
        addDebugArrow(context, points[index], points[index] + derivative / 3, .25 * centimeter, DebugColor.MAGENTA);
    }
}

// Display utilities }

// Other utilities {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the array position of the point with a given point index.
 *
 * @param points {array} : The points.
 * @param index {number} : The point index to find.
 *
 * @return {number} : Returns the array position, or -1 if no point has that index.
 */
function getArrayIndexOfPointWithIndex(points is array, index is number) returns number
{
    for (var i = 0; i < size(points); i += 1)
    {
        if (index == points[i].index)
        {
            return i;
        }
    }
    return -1;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the length unit for a unit selection.
 *
 * @param unit {LengthUnitNames} : The selected unit.
 *
 * @return {ValueWithUnits} : Returns one of that unit.
 */
function getUnit(unit is LengthUnitNames) returns ValueWithUnits
{
    return switch (unit)
        {
                LengthUnitNames.Centimeter : centimeter,
                LengthUnitNames.Foot : foot,
                LengthUnitNames.Inch : inch,
                LengthUnitNames.Millimeter : millimeter,
                LengthUnitNames.Meter : meter,
                LengthUnitNames.Yard : yard
            };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Stores the length of the routing curve in the curveLength computed parameter.
 * Does nothing unless the feature created exactly one wire body.
 */
function setCurveLength(context is Context, id is Id)
{
    const wireQuery = qCreatedBy(id, EntityType.BODY)->qBodyType(BodyType.WIRE);
    if (size(evaluateQuery(context, wireQuery)) != 1)
    {
        return;
    }
    const wireLength = evLength(context, {
                "entities" : wireQuery
            });
    setFeatureComputedParameter(context, id, {
                "name" : "curveLength",
                "value" : wireLength
            });
}

// Other utilities }

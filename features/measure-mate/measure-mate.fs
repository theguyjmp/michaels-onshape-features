
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2075;
import(path : "onshape/std/common.fs", version : "2892.0");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
icon::import(path : "da45549353d87dc4ec3c3d5e", version : "d9e1b34aab30b4f4d59af050");

const radToDeg = radian / degree;

export enum MeasureType
{
    annotation { "Name" : "Distance" }
    DISTANCE,
    annotation { "Name" : "Angle" }
    ANGLE,
}

export enum MeasureAxis
{
    annotation { "Name" : "X-axis" }
    XAXIS,
    annotation { "Name" : "Y-axis" }
    YAXIS,
    annotation { "Name" : "Z-axis" }
    ZAXIS,
    annotation { "Name" : "XY plane" }
    XYPLANE,
    annotation { "Name" : "XZ plane" }
    XZPLANE,
    annotation { "Name" : "YZ plane" }
    YZPLANE,
}

export enum PlaneProjection
{
    annotation { "Name" : "None" }
    None,
    annotation { "Name" : "XY plane" }
    XYPLANE,
    annotation { "Name" : "XZ plane" }
    XZPLANE,
    annotation { "Name" : "YZ plane" }
    YZPLANE,
}

export enum AutoFlipOptions
{
    annotation { "Name" : "Always use smallest" }
    SMALLEST,
    annotation { "Name" : "Always use largest" }
    LARGEST,
}

export enum DistanceType
{
    annotation { "Name" : "Minimum" }
    MIN,
    annotation { "Name" : "Maximum" }
    MAX,
}

export enum MeasureStartLocation
{
    annotation { "Name" : "From mate origin" }
    ORIGIN,
    annotation { "Name" : "Extend to infinity" }
    INFINITY,
}

annotation {
        "Feature Type Name" : "Measure mate",
        "Icon" : icon::BLOB_DATA,
        "Feature Name Template" : "###name = #measure_mate",
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a local coord system sign aware measured variable. <br> <br>",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "editLogic",
    }
export const measureMate = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Get work space units work around. Reference kevin_o_toole_1
        // https://forum.onshape.com/discussion/comment/43969#Comment_43969

        annotation { "Name" : "Invisible length", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.invisibleLength, { (inch) : [-10000, /* min (inclusive) */
                            1.0, /* default */
                            10000 /* max (inclusive) */],
                        (meter) : 1,
                        (centimeter) : 1,
                        (millimeter) : 1,
                        (foot) : 1,
                        (yard) : 1 } as LengthBoundSpec);

        annotation { "Name" : "Measure type", "UIHint" : UIHint.HORIZONTAL_ENUM } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
        definition.measureType is MeasureType;

        annotation { "Name" : "Name", "Default" : "measure_mate", "UIHint" : [UIHint.UNCONFIGURABLE, UIHint.VARIABLE_NAME] }
        definition.name is string;

        annotation { "Name" : "Measure origin", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.INITIAL_FOCUS }
        definition.mateConnector is Query;

        annotation { "Name" : "Entities", "Filter" : EntityType.EDGE || EntityType.FACE || EntityType.VERTEX || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
        definition.entities is Query;

        if (definition.measureType == MeasureType.ANGLE)
        {
            annotation { "Name" : "Allow helper point", "UIHint" : UIHint.ALWAYS_HIDDEN }
            definition.allowHelperPoint is boolean;

            if (definition.allowHelperPoint)
            {
                annotation { "Name" : "Helper point", "Filter" : EntityType.VERTEX, "MaxNumberOfPicks" : 1 }
                definition.helperPoint is Query;
            }
        }
        else if (definition.measureType == MeasureType.DISTANCE)
        {
            annotation { "Group Name" : "Measurements", "Collapsed By Default" : false }
            {
                annotation { "Name" : "Min", "UIHint" : [UIHint.READ_ONLY, UIHint.UNCONFIGURABLE], "Default" : "\"----\""  }
                isLength(definition.min, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Max", "UIHint" : [UIHint.READ_ONLY, UIHint.UNCONFIGURABLE], "Default" : "\"----\""   }
                isLength(definition.max, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "X", "UIHint" : [UIHint.READ_ONLY, UIHint.UNCONFIGURABLE], "Default" : "\"----\"" }
                isAnything(definition.dx);

                annotation { "Name" : "Keep x", "UIHint" : UIHint.OPPOSITE_DIRECTION_CIRCULAR }
                definition.keepX is boolean;

                annotation { "Name" : "Y", "UIHint" : [UIHint.READ_ONLY, UIHint.UNCONFIGURABLE] }
                isLength(definition.dy, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Z", "UIHint" : [UIHint.READ_ONLY, UIHint.UNCONFIGURABLE] }
                isLength(definition.dz, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }
        }

        annotation { "Group Name" : "Measure from", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Measure from", "UIHint" : UIHint.SHOW_LABEL }
            definition.measureFromAxis is MeasureAxis;

            if (definition.measureType == MeasureType.ANGLE)
            {
                if (definition.measureFromAxis != MeasureAxis.XYPLANE && definition.measureFromAxis != MeasureAxis.XZPLANE && definition.measureFromAxis != MeasureAxis.YZPLANE)
                {
                    annotation { "Name" : "Project to mate", "UIHint" : UIHint.SHOW_LABEL }
                    definition.planeProjection is PlaneProjection;
                }
            }
            else if (definition.measureType == MeasureType.DISTANCE)
            {
                annotation { "Name" : "Start", "UIHint" : UIHint.SHOW_LABEL }
                definition.measureStart is MeasureStartLocation;

                if (definition.measureStart != MeasureStartLocation.INFINITY)
                {
                    annotation { "Name" : "Distance type", "UIHint" : UIHint.HORIZONTAL_ENUM }
                    definition.distanceType is DistanceType;
                }
            }
        }

        if (definition.measureType == MeasureType.ANGLE)
        {
            annotation { "Group Name" : "Flip", "Collapsed By Default" : true }
            {
                annotation { "Name" : "Flip angle" }
                definition.flipAngle is boolean;

                annotation { "Name" : "Auto flip", "Default" : false }
                definition.autoFlip is boolean;

                if (definition.autoFlip)
                {
                    annotation { "Name" : "Auto flip method" }
                    definition.autoFlipMethod is AutoFlipOptions;
                }
            }

            annotation { "Group Name" : "Clocking", "Collapsed By Default" : true }
            {
                annotation { "Name" : "Reverse clocking" }
                definition.reverseClocking is boolean;

                annotation { "Name" : "Auto switch clocking", "Default" : true }
                definition.autoSwitchClocking is boolean;

                if (definition.autoSwitchClocking)
                {
                    annotation { "Name" : "Auto switch after" }
                    isAngle(definition.autoSwitchAngle, { (degree) : [0, 180, 360] } as AngleBoundSpec);
                }
            }
        }

        annotation { "Name" : "Round to precision", "Default" : true }
        definition.roundToPrecision is boolean;

        annotation { "Group Name" : "Round", "Driving Parameter" : "roundToPrecision", "Collapsed By Default" : false }
        {
            if (definition.roundToPrecision)
            {
                annotation { "Name" : "Round to precision" }
                isInteger(definition.precision, { (unitless) : [0, 6, 10000] } as IntegerBoundSpec);
            }
        }
        
        cadsharpUrlPredicate(definition);
    }
    {
        // Check if name fits variable type.
        if (!match(definition.name, '[a-zA-Z_][a-zA-Z_0-9]*').hasMatch)
            throw regenError(ErrorStringEnum.VARIABLE_NAME_INVALID);

        // General size.
        const bbox = evBox3d(context, {
                    "topology" : qEverything(),
                    "tight" : true
                });

        const generalSize = evDistance(context, {
                        "side0" : bbox.maxCorner,
                        "side1" : bbox.minCorner
                    }).distance;
                    
        const targetIsFace = !isQueryEmpty(context, qEntityFilter(definition.entities, EntityType.FACE));
        const targetIsMate = !isQueryEmpty(context, qBodyType(definition.entities, BodyType.MATE_CONNECTOR));
        const targetIsVertex = !isQueryEmpty(context, qEntityFilter(definition.entities, EntityType.VERTEX));

        var vectorToMeasure;
        var vectorToMeasureOrigin;
        
        // If entity is an edge
        if (!isQueryEmpty(context, qEntityFilter(definition.entities, EntityType.EDGE)))
        {
            var line = evLine(context, {
                    "edge" : definition.entities
                });

            vectorToMeasure = line.direction;

            if (!isQueryEmpty(context, definition.helperPoint))
            {
                const lines = evEdgeTangentLines(context, {
                            "edge" : definition.entities,
                            "parameters" : [0, 1]
                        });

                const p1 = lines[0].origin;
                const p2 = lines[1].origin;

                const helperVertex = evVertexPoint(context, {
                            "vertex" : definition.helperPoint
                        });

                const p1Distance = evDistance(context, {
                                "side0" : helperVertex,
                                "side1" : p1
                            }).distance;

                const p2Distance = evDistance(context, {
                                "side0" : helperVertex,
                                "side1" : p2
                            }).distance;

                vectorToMeasure = p1Distance > p2Distance ? p2 - p1 : p1 - p2;

                vectorToMeasureOrigin = evEdgeTangentLine(context, {
                                "edge" : definition.entities,
                                "parameter" : .5
                            }).origin;
            }
        }
        else if (targetIsFace)
        {
            const tanPlane = evFaceTangentPlane(context, {
                        "face" : definition.entities,
                        "parameter" : vector(0.5, 0.5)
                    });

            vectorToMeasure = tanPlane.normal;
            vectorToMeasureOrigin = tanPlane.origin;
        }
        else if (targetIsMate)
        {
            const mateCsys = evMateConnector(context, {
                    "mateConnector" : definition.entities
            });
            
            vectorToMeasure = mateCsys.zAxis;
            vectorToMeasureOrigin = mateCsys.origin;
        }

        // Prep
        const measureCsys = evMateConnector(context, {
                    "mateConnector" : definition.mateConnector
                });

        var variableValue;
        var measureDistanceStart;
        var measureDistance;
        var measuredAngle;
        var measureAxisVector;
        var debugPoint2;
        var debugPoint3;
        var dColor;
        var debugPlane;
        var arcPlane;

        // Measure from.
        if (definition.measureFromAxis == MeasureAxis.XAXIS)
        {
            measureAxisVector = measureCsys.xAxis;
            debugPoint2 = toWorld(measureCsys, vector(generalSize, 0 * inch, 0 * inch));
            debugPoint3 = toWorld(measureCsys, vector(-generalSize, 0 * inch, 0 * inch));
            dColor = DebugColor.RED;
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : line(measureCsys.origin, measureAxisVector);
        }
        else if (definition.measureFromAxis == MeasureAxis.YAXIS)
        {
            measureAxisVector = yAxis(measureCsys);
            debugPoint2 = toWorld(measureCsys, vector(0 * inch, generalSize, 0 * inch));
            debugPoint3 = toWorld(measureCsys, vector(0 * inch, -generalSize, 0 * inch));
            dColor = DebugColor.GREEN;
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : line(measureCsys.origin, measureAxisVector);
        }
        else if (definition.measureFromAxis == MeasureAxis.ZAXIS)
        {
            measureAxisVector = measureCsys.zAxis;
            debugPoint2 = toWorld(measureCsys, vector(0 * inch, 0 * inch, generalSize));
            debugPoint3 = toWorld(measureCsys, vector(0 * inch, 0 * inch, -generalSize));
            dColor = DebugColor.BLUE;
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : line(measureCsys.origin, measureAxisVector);
        }
        else if (definition.measureFromAxis == MeasureAxis.XYPLANE)
        {
            measureAxisVector = measureCsys.zAxis;
            debugPlane = plane(measureCsys);
            debugPoint2 = planeToWorld3D(debugPlane) * vector(0 * inch, 0 * inch, 1 * inch);
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : debugPlane;
        }
        else if (definition.measureFromAxis == MeasureAxis.XZPLANE)
        {
            measureAxisVector = yAxis(measureCsys);
            debugPlane = plane(measureCsys.origin, yAxis(measureCsys), measureCsys.xAxis);
            debugPoint2 = planeToWorld3D(debugPlane) * vector(0 * inch, 0 * inch, 1 * inch);
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : debugPlane;
        }
        else if (definition.measureFromAxis == MeasureAxis.YZPLANE)
        {
            measureAxisVector = measureCsys.xAxis;
            debugPlane = plane(measureCsys.origin, measureCsys.xAxis, yAxis(measureCsys));
            debugPoint2 = planeToWorld3D(debugPlane) * vector(0 * inch, 0 * inch, 1 * inch);
            measureDistanceStart = definition.measureStart == MeasureStartLocation.ORIGIN ? measureCsys.origin : debugPlane;
        }

        // Handle measure types.
        if (definition.measureType == MeasureType.ANGLE)
        {
            arcPlane = debugPlane;

            // Project to plane.
            if (definition.planeProjection == PlaneProjection.None)
            {
                measuredAngle = angleBetween(vectorToMeasure, measureAxisVector);
                arcPlane = ThreePointPlane(vectorToMeasureOrigin, measureCsys.origin, debugPoint2);

                // Adjust if measuring from two axis at a time.
                if (definition.measureFromAxis == MeasureAxis.XYPLANE || definition.measureFromAxis == MeasureAxis.XZPLANE || definition.measureFromAxis == MeasureAxis.YZPLANE)
                {
                    measuredAngle = measuredAngle - 90 * degree;
                }
            }
            else if (definition.planeProjection == PlaneProjection.XYPLANE)
            {
                measuredAngle = angleBetween(vectorToMeasure, measureAxisVector, measureCsys.zAxis);
                debugPlane = plane(measureCsys);
                arcPlane = debugPlane;
            }
            else if (definition.planeProjection == PlaneProjection.XZPLANE)
            {
                measuredAngle = angleBetween(vectorToMeasure, measureAxisVector, measureCsys.yAxis);
                debugPlane = plane(measureCsys.origin, yAxis(measureCsys), measureCsys.xAxis);
                arcPlane = debugPlane;
            }
            else if (definition.planeProjection == PlaneProjection.YZPLANE)
            {
                measuredAngle = angleBetween(vectorToMeasure, measureAxisVector, measureCsys.xAxis);
                debugPlane = plane(measureCsys.origin, measureCsys.xAxis, yAxis(measureCsys));
                arcPlane = debugPlane;
            }

            // Adjust again if measurerd entity is a face or mate connector.
            if (targetIsFace || targetIsMate)
            {
                measuredAngle = 90 * degree - measuredAngle;
            }

            // Flip angle.
            var isFlipped = false;

            if (definition.autoFlip)
            {
                var a1 = measuredAngle;
                var a2 = (180 * degree) - measuredAngle;

                if (definition.autoFlipMethod == AutoFlipOptions.SMALLEST)
                {
                    measuredAngle = a1 < a2 ? a1 : a2;
                }
                else
                {
                    measuredAngle = a1 > a2 ? a1 : a2;
                }

                isFlipped = measuredAngle != a1 ? true : false;
            }

            if (definition.flipAngle)
            {
                measuredAngle = (180 * degree) - measuredAngle;
                isFlipped = !isFlipped;
            }

            // Clocking
            if (definition.autoSwitchClocking && measuredAngle > definition.autoSwitchAngle)
            {
                measuredAngle = measuredAngle - (360 * degree);
            }

            if (definition.reverseClocking)
            {
                if (measuredAngle > 0)
                {
                    measuredAngle = measuredAngle - (360 * degree);
                }
                else
                {
                    measuredAngle = (360 * degree) + measuredAngle;
                }
            }

            // Debug arc
            // const lineDirection = isFlipped ? -arcPlane.normal : arcPlane.normal;
            // const startPointArc = planeToWorld(arcPlane, vector(generalSize / 2, 0 * inch));
            // const lineForRotation = line(measureCsys.origin, lineDirection);
            // const endPointArc = rotationAround(lineForRotation, measuredAngle) * startPointArc;
            // const midPointArc = rotationAround(lineForRotation, measuredAngle / 2) * startPointArc;

            // var sketch2 = newSketchOnPlane(context, id + "sketch2", {
            //         "sketchPlane" : arcPlane
            //     });

            // skArc(sketch2, "arc1", {
            //             "start" : worldToPlane(arcPlane, startPointArc),
            //             "mid" : worldToPlane(arcPlane, midPointArc),
            //             "end" : worldToPlane(arcPlane, endPointArc),
            //         });

            // skSolve(sketch2);

            // const sketchEntities = qCreatedBy(id + "sketch2", EntityType.EDGE);

            // debug(context, sketchEntities, DebugColor.GREEN);
            // // debug(context, arcEndPoint, DebugColor.RED);


            // Debug color.
            for (var i = 0; i < 5; i += 1)
            {
                addDebugEntities(context, definition.entities, DebugColor.RED);

                if (definition.measureFromAxis != MeasureAxis.XYPLANE && definition.measureFromAxis != MeasureAxis.XZPLANE && definition.measureFromAxis != MeasureAxis.YZPLANE)
                {
                    addDebugLine(context, measureCsys.origin, debugPoint2, dColor);
                }
            }

            if (definition.roundToPrecision)
            {
                // Notification
                reportFeatureInfo(context, id, roundToPrecision(measuredAngle.value * radToDeg, definition.precision) ~ " degree");

                // Variable
                measuredAngle = roundToPrecision((measuredAngle.value * radToDeg), definition.precision);
                measuredAngle = measuredAngle * degree;
            }
            else
            {
                // Notification
                reportFeatureInfo(context, id, (measuredAngle.value * radToDeg) ~ " degrees");
            }

            variableValue = measuredAngle;
        }
        else if (definition.measureType == MeasureType.DISTANCE)
        {
            var maximum;

            if (definition.measureStart != MeasureStartLocation.INFINITY)
            {
                maximum = definition.distanceType == DistanceType.MAX;
            }
            else
            {
                maximum = false;
            }
            const distance = evDistance(context, {
                        "side0" : measureDistanceStart,
                        "side1" : definition.entities,
                        "extendSide0" : definition.measureStart == MeasureStartLocation.INFINITY,
                        "maximum" : maximum,
                    });

            var debugPoint0 = distance.sides[0].point;
            var debugPoint1 = distance.sides[1].point;

            // Debug color.
            for (var i = 0; i < 5; i += 1)
            {
                addDebugEntities(context, definition.entities, DebugColor.RED);
                addDebugLine(context, debugPoint0, debugPoint1, DebugColor.BLACK);
                addDebugPoint(context, debugPoint0, DebugColor.BLACK);
                addDebugPoint(context, debugPoint1, DebugColor.BLACK);

                if (definition.measureFromAxis != MeasureAxis.XYPLANE && definition.measureFromAxis != MeasureAxis.XZPLANE && definition.measureFromAxis != MeasureAxis.YZPLANE)
                {
                    if (definition.measureStart == MeasureStartLocation.ORIGIN)
                    {
                        addDebugLine(context, measureCsys.origin, debugPoint2, dColor);
                    }
                    else if (definition.measureStart == MeasureStartLocation.INFINITY)
                    {
                        addDebugLine(context, debugPoint3, debugPoint2, dColor);
                    }
                }
            }
            
            const sign = isQueryEmpty(context, (qInFrontOfPlane(definition.entities, plane(measureCsys)))) ? -1 : 1;
            
            // Variable
            variableValue = sign * HandleRoundingWithUnits(context, id, definition, definition.invisibleLength, distance.distance, definition.precision, true);
        }

        // Debug color.
        var debugEntities;

        if (definition.measureFromAxis == MeasureAxis.XYPLANE || definition.measureFromAxis == MeasureAxis.XZPLANE || definition.measureFromAxis == MeasureAxis.YZPLANE)
        {
            var sketch1 = newSketchOnPlane(context, id + "sketch1", {
                    "sketchPlane" : debugPlane
                });

            var x = generalSize / 2;
            var y = generalSize / 2;

            if (definition.measureFromAxis == MeasureAxis.XZPLANE)
            {
                y = -y;
            }

            skRectangle(sketch1, "rectangle1", {
                        "firstCorner" : vector(0, 0) * inch,
                        "secondCorner" : vector(x, y)
                    });

            skSolve(sketch1);

            debugEntities = qCreatedBy(id + "sketch1", EntityType.EDGE);

            addDebugEntities(context, debugEntities, DebugColor.CYAN);
            addDebugEntities(context, debugEntities, DebugColor.CYAN);
            addDebugEntities(context, debugEntities, DebugColor.CYAN);

            opDeleteBodies(context, id + "deleteBodies1", {
                        "entities" : qCreatedBy(id + "sketch1", EntityType.BODY)
                    });
        }

        // Variable
        setVariable(context, definition.name, variableValue);

        // Name the feature with the variable name.
        setFeatureComputedParameter(context, id, { "name" : "measure_mate", "value" : variableValue });
    });

function ThreePointPlane(pointA, pointB, pointC)
{
    const vectorAB = vector(pointB[0] - pointA[0], pointB[1] - pointA[1], pointB[2] - pointA[2]);
    const vectorAC = vector(pointC[0] - pointA[0], pointC[1] - pointA[1], pointC[2] - pointA[2]);
    const normal = cross(vectorAB, vectorAC);
    const xDir = pointC - pointB;
    const toReturn = plane(pointB, normal, xDir);

    return toReturn;
}


export function HandleRoundingWithUnits(context, id, definitiotn, hiddenUnitLength, lengthToRound, precision, reportInfo is boolean)
{
    const units = hiddenUnitLength;

    const unitMultiplyer = switch (units) {
                (inch) : inch,
                (meter) : meter,
                (centimeter) : centimeter,
                (millimeter) : millimeter,
                (foot) : foot,
                (yard) : yard,
            };

    const unitLabelString = switch (units) {
                (inch) : "inch",
                (meter) : "meter",
                (centimeter) : "centimeter",
                (millimeter) : "millimeter",
                (foot) : "foot",
                (yard) : "yard",
            };

    const unitlessValue = lengthToRound / unitMultiplyer;
    const roundedUnitlessValue = roundToPrecision(unitlessValue, precision);
    const roundedValueWithUnits = roundedUnitlessValue * unitMultiplyer;

    var toReturn = roundedValueWithUnits;

    if (reportInfo)
    {
        if (definitiotn.roundToPrecision)
        {
            reportFeatureInfo(context, id, roundedUnitlessValue ~ " " ~ unitLabelString);
        }
        else
        {
            toReturn = lengthToRound;
            reportFeatureInfo(context, id, unitlessValue ~ " " ~ unitLabelString);
        }
    }

    return toReturn;
}


export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    
    if (oldDefinition.measureFromAxis != definition.measureFromAxis)
    {
        definition.planeProjection = PlaneProjection.None;
    }

    if (definition.measureFromAxis == MeasureAxis.XYPLANE || definition.measureFromAxis == MeasureAxis.XZPLANE || definition.measureFromAxis == MeasureAxis.YZPLANE)
    {
        definition.planeProjection = PlaneProjection.None;
    }

    if (oldDefinition.entities != definition.entities)
    {
        if (!isQueryEmpty(context, qEntityFilter(definition.entities, EntityType.EDGE)))
        {
            definition.allowHelperPoint = true;
        }
        else
        {
            definition.allowHelperPoint = false;
            definition.helperPoint = qNothing();
        }
    }

    if (oldDefinition.measureType != definition.measureType)
    {
        if (definition.measureType == MeasureType.DISTANCE)
        {
            // definition.name = "measured_distance";
            definition.measureFromAxis = MeasureAxis.XYPLANE;
        }
        else if (definition.measureType == MeasureType.ANGLE)
        {
            // definition.name = "measured_angle";
            definition.measureFromAxis = MeasureAxis.XAXIS;
        }
    }

    return definition;
}





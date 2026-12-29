
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1364;
import(path : "onshape/std/geometry.fs", version : "1364.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

icon::import(path : "64634530bfe7fcc9d95e307f", version : "6c97d5082d4d1d85a65e823e");

// Drop down menu example.
// export enum InputMethod {annotation { "Name" : "Use Layer Widths" } layerWidths, annotation { "Name" : "Use Start & Finish Diameter" } startfinishDiameter}

annotation {
        "Feature Type Name" : "Spiral",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "SpiralManipulatorChange",
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a spiral.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }

export const Spiral = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Drop down menu example.
        // annotation { "Name" : "Input Method" } definition.inputMethod is InputMethod;

        // Required to create a horizontal tab menu.
        annotation { "Name" : "3D / 2D", "UIHint" : "HORIZONTAL_ENUM" }
        definition.dimensions is Dimensions;
        annotation { "Name" : "Spiral Body", "UIHint" : "HORIZONTAL_ENUM" }
        definition.spiralBody is SpiralBody;
        annotation { "Name" : "Spiral Type" }
        definition.spiralType is SpiralType;

        if (definition.dimensions != Dimensions.DIMENSION2D)
        {
            annotation { "Name" : "Input Method" }
            definition.inputMethod is InputMethod;
        }

        annotation { "Name" : "Origin", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
        definition.spiralOrigin is Query;
        annotation { "Name" : "Height" }
        isLength(definition.height, LENGTH_BOUNDS);
        annotation { "Name" : "Revolutions" }
        isReal(definition.revolutions, { (unitless) : [0, 3, 1e5] } as RealBoundSpec);

        if (definition.inputMethod == InputMethod.LAYER_WIDTHS)
        {
            annotation { "Name" : "Layer Width" }
            isLength(definition.layerWidth, { (inch) : [0, .125, 1e5] } as LengthBoundSpec);
        }

        if (definition.inputMethod == InputMethod.START_FINISH_DIAMETER)
        {
            annotation { "Name" : "Inner Diameter" }
            isLength(definition.innerDiameter, { (inch) : [0, .25, 1e5] } as LengthBoundSpec);
            annotation { "Name" : "Outer Diameter" }
            isLength(definition.outerDiameter, { (inch) : [0, 1, 1e5] } as LengthBoundSpec);
        }

        if (definition.spiralType == SpiralType.CONSTANT)
        {
            annotation { "Name" : "Gap Between Layers" }
            isLength(definition.gapBetweenLayers, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
        }

        if (definition.inputMethod == InputMethod.LAYER_WIDTHS)
        {
            annotation { "Name" : "Offset Center" }
            isLength(definition.offsetCenter, { (inch) : [0, 0, 1e5] } as LengthBoundSpec);
        }

        annotation { "Name" : "Override Layer Height" }
        definition.overrideLayerHeight is boolean;

        if (definition.overrideLayerHeight == true)
        {
            annotation { "Name" : "Layer Height" }
            isLength(definition.layerHeight, { (inch) : [0, .125, 1e5] } as LengthBoundSpec);
        }

        if (definition.dimensions == Dimensions.DIMENSION3D && definition.spiralBody == SpiralBody.SOLID)
        {
            annotation { "Name" : "Cap Top", "Default" : true }
            definition.cappedTop is boolean;
            annotation { "Name" : "Flatten Bottom", "Default" : true }
            definition.flattenBottom is boolean;
        }

        if (definition.spiralType == SpiralType.LOGARITHMIC)
        {
            annotation { "Name" : "Spiral Magnitude" }
            isReal(definition.spiralMagnitude, { (unitless) : [0, 7, 1e5] } as RealBoundSpec);
        }

        annotation { "Name" : "Reverse Direction" }
        definition.reverseDirection is boolean;

        cadsharpUrlPredicate(definition);
    }

    {

        //__________________________________________________________________________________________________________
        //
        //                                          Variables & Manipulator
        //__________________________________________________________________________________________________________

        var spiralOrigin = evMateConnector(context, { "mateConnector" : definition.spiralOrigin });
        var evalPlane = plane(spiralOrigin);

        if (definition.dimensions != Dimensions.DIMENSION2D && definition.spiralBody != SpiralBody.SURFACE || definition.dimensions != Dimensions.DIMENSION2D && definition.spiralBody != SpiralBody.CURVE)
        {

            // Required for manipulator.
            var extrudeManipulator is Manipulator = linearManipulator({
                    "base" : evalPlane.origin,
                    "direction" : evalPlane.normal,
                    "offset" : definition.height,
                    "primaryParameterId" : "height"
                });

            addManipulators(context, id, {
                        "myManipulator" : extrudeManipulator
                    });
        }

        var overlapWidth = .0001;
        var overlapHeight = .0001;
        var overlapCap = .0001;

        var gapBetweenLayersInches = definition.gapBetweenLayers / inch + overlapWidth;
        var innerCircleOffset = definition.gapBetweenLayers / inch;
        var offcetCenter = definition.offsetCenter / inch;
        var innerDiameterInches = definition.innerDiameter / inch;
        var outerDiameterInches = definition.outerDiameter / inch;
        var layerWidthInches = definition.layerWidth / inch;
        var layerHeightInches = definition.layerHeight / inch;
        var heightInches = definition.height / inch;

        var autoLayerWidth = ((outerDiameterInches - innerDiameterInches) / 2) / definition.revolutions + gapBetweenLayersInches;
        var autoOuterDiameter = layerWidthInches * 2 + ((layerWidthInches + gapBetweenLayersInches) * definition.revolutions * 2);
        var autoInnerDiameter = layerWidthInches * 2 + innerCircleOffset + offcetCenter;
        var autoLayerHeight = heightInches / (definition.revolutions + 1);
        var layerHeight = definition.overrideLayerHeight ? layerHeightInches : autoLayerHeight;
        var transformHeight = layerHeight / 2 + overlapHeight;
        var pointHeight = heightInches - layerHeight;

        if (definition.spiralBody == SpiralBody.SURFACE || definition.spiralBody == SpiralBody.CURVE)
        {
            layerHeight = heightInches / definition.revolutions;
            pointHeight = heightInches;
        }

        var point1x;
        var point2x;
        var transformCurve;
        if (definition.inputMethod == InputMethod.START_FINISH_DIAMETER)
        {
            point1x = (innerDiameterInches + innerCircleOffset + offcetCenter) / 2;
            point2x = outerDiameterInches / 2;
            transformCurve = autoLayerWidth;
        }

        if (definition.inputMethod == InputMethod.LAYER_WIDTHS)
        {
            point1x = autoInnerDiameter / 2;
            point2x = autoOuterDiameter / 2;
            transformCurve = layerWidthInches + gapBetweenLayersInches;
        }

        var startDerivative;

        if (definition.spiralType == SpiralType.CONSTANT)
        {
            startDerivative = undefined;
        }

        if (definition.spiralType == SpiralType.LOGARITHMIC)
        {
            startDerivative = -toWorld(spiralOrigin, vector(0, 0, pointHeight) * inch) / 3 * definition.spiralMagnitude; // fitSpline fs divides total height by 3.
        }

        //__________________________________________________________________________________________________________
        //
        //                                              Fit Splines
        //__________________________________________________________________________________________________________

        opFitSpline(context, id + "fitSpline1", {
                    "points" : [
                        toWorld(spiralOrigin, vector(point1x + gapBetweenLayersInches, 0, pointHeight) * inch),
                        toWorld(spiralOrigin, vector(point2x + gapBetweenLayersInches, 0, 0) * inch)
                    ],
                    "startDerivative" : startDerivative
                });

        opFitSpline(context, id + "fitSpline2", {
                    "points" : [
                        toWorld(spiralOrigin, vector(point1x - transformCurve + gapBetweenLayersInches * 2, 0, pointHeight) * inch),
                        toWorld(spiralOrigin, vector(point2x - transformCurve + gapBetweenLayersInches * 2, 0, 0) * inch)
                    ],
                    "startDerivative" : startDerivative

                });

        opFitSpline(context, id + "fitSpline3", {
                    "points" : [
                        toWorld(spiralOrigin, vector(0, 0, 0) * inch),
                        toWorld(spiralOrigin, vector(point2x + gapBetweenLayersInches, 0, 0) * inch)
                    ]
                });

        opFitSpline(context, id + "fitSplineTransformHeight", {
                    "points" : [
                        toWorld(spiralOrigin, vector(0, 0, 0) * inch),
                        toWorld(spiralOrigin, vector(0, 0, -(transformHeight)) * inch)
                    ]
                });

        opFitSpline(context, id + "fitSplineLayerHeight", {
                    "points" : [
                        toWorld(spiralOrigin, vector(0, 0, 0) * inch),
                        toWorld(spiralOrigin, vector(0, 0, -(layerHeight)) * inch)
                    ]
                });

        var fitSpline1 = qCreatedBy(id + "fitSpline1", EntityType.EDGE);
        var fitSpline2 = qCreatedBy(id + "fitSpline2", EntityType.EDGE);
        var fitSpline3 = qCreatedBy(id + "fitSpline3", EntityType.EDGE);
        var fitSplineTransformHeight = qCreatedBy(id + "fitSplineTransformHeight", EntityType.EDGE);
        var fitSplineLayerHeight = qCreatedBy(id + "fitSplineLayerHeight", EntityType.EDGE);

        var entities = qUnion([fitSpline1, fitSpline2]);
        var rotationLine = line(spiralOrigin.origin, spiralOrigin.zAxis);

        //__________________________________________________________________________________________________________
        //
        //                                              Surfaces
        //__________________________________________________________________________________________________________

        opRevolve(context, id + "revolve1", {
                    "entities" : qUnion([fitSpline1, fitSpline2]),
                    "axis" : line(spiralOrigin.origin, spiralOrigin.zAxis),
                    "angleForward" : 360 * degree
                });

        var revolvedFaces = evaluateQuery(context, qCreatedBy(id + "revolve1", EntityType.FACE));

        opHelix(context, id + "helix1", {
                    "direction" : spiralOrigin.zAxis,
                    "axisStart" : toWorld(spiralOrigin, vector(0, 0, 0) * inch),
                    "startPoint" : toWorld(spiralOrigin, vector(point2x + gapBetweenLayersInches, 0, 0) * inch),
                    "interval" : [0, definition.revolutions],
                    "clockwise" : definition.reverseDirection ? false : true,
                    "helicalPitch" : pointHeight / definition.revolutions * inch,
                    "spiralPitch" : 0 * inch
                });

        opSweep(context, id + "sweep1", {
                    "profiles" : fitSpline3,
                    "path" : qCreatedBy(id + "helix1", EntityType.EDGE)
                });

        opSplitPart(context, id + "splitPart1", {
                    "targets" : qCreatedBy(id + "sweep1", EntityType.BODY),
                    "tool" : revolvedFaces[1]
                });

        opSplitPart(context, id + "splitPart2", {
                    "targets" : qCreatedBy(id + "sweep1", EntityType.BODY),
                    "tool" : revolvedFaces[0]
                });

        var surfaces = evaluateQuery(context, qCreatedBy(id + "sweep1", EntityType.BODY));

        transform(context, id + "transformCopy1", {
                    "entities" : surfaces[1],
                    "transformType" : TransformType.TRANSLATION_ENTITY,
                    "transformLine" : fitSplineTransformHeight,
                    "makeCopy" : true,
                    "oppositeDirectionEntity" : false
                });

        //__________________________________________________________________________________________________________
        //
        //                                             3D Spiral Surface
        //__________________________________________________________________________________________________________

        if (definition.spiralBody == SpiralBody.SURFACE && definition.dimensions == Dimensions.DIMENSION3D)
        {
            const spiralFace = evaluateQuery(context, qCreatedBy(id + "sweep1", EntityType.FACE));

            opExtractSurface(context, id, { "faces" : spiralFace[1], "offset" : 0 * inch,
                        "useFacesAroundToTrimOffset" : false });
        }

        //__________________________________________________________________________________________________________
        //
        //                                              3D Spiral Curve
        //__________________________________________________________________________________________________________

        if (definition.spiralBody == SpiralBody.CURVE && definition.dimensions == Dimensions.DIMENSION3D)
        {

            var spiralEdge = evaluateQuery(context, qCreatedBy(id + "splitPart2", EntityType.EDGE));

            opSplineThroughEdges(context, id + "splineThroughEdges1", {
                        "edges" : spiralEdge[0]
                    });
        }

        //______________________________________________________________________________________________________________________________


        if (definition.spiralBody == SpiralBody.SOLID || definition.dimensions == Dimensions.DIMENSION2D)
        {

            //__________________________________________________________________________________________________________
            //
            //                                              Solid Body
            //__________________________________________________________________________________________________________


            opLoft(context, id + "loft1", {
                        "profileSubqueries" : [surfaces[1], qCreatedBy(id + "transformCopy1", EntityType.BODY)]
                    });
            var partsToTransform = qCreatedBy(id + "loft1", EntityType.BODY);
            var faceToMove = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.FACE));

            if (definition.inputMethod == InputMethod.LAYER_WIDTHS)
            {

                opMoveFace(context, id + "moveFace1", {
                            "moveFaces" : faceToMove[5],
                            "transform" : transform(spiralOrigin.zAxis * (-transformHeight * inch)) // Thank you Jake_Rosenfeld !
                        });
            }

            if (definition.inputMethod == InputMethod.START_FINISH_DIAMETER && definition.spiralType == SpiralType.CONSTANT)
            {
                moveFace(context, id + "innerFaceOverlapAddition",
                    {
                            "outputType" : MoveFaceOutputType.MOVE,
                            "moveFaces" : faceToMove[0],
                            "moveFaceType" : MoveFaceType.OFFSET,
                            "limitType" : MoveFaceBoundingType.BLIND,
                            "offsetDistance" : overlapWidth * 2 * inch,
                        // "oppositeDirection" : definition.flip,
                        // "hasOffset" : false,
                        // "offset" : definition.thickness,
                        // "oppositeOffsetDirection" : definition.flip,
                        // "reFillet" : false });
                        });

                opMoveFace(context, id + "moveFace1", {
                            "moveFaces" : faceToMove[5],
                            "transform" : transform(spiralOrigin.zAxis * (-transformHeight * inch)) // Thank you Jake_Rosenfeld !
                        });

                var faceToMove2 = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.FACE));

                moveFace(context, id + "innerFaceOverlapSubtraction",
                    {
                            "outputType" : MoveFaceOutputType.MOVE,
                            "moveFaces" : faceToMove2[5],
                            "moveFaceType" : MoveFaceType.OFFSET,
                            "limitType" : MoveFaceBoundingType.BLIND,
                            "offsetDistance" : overlapWidth * 2 * inch,
                            "oppositeDirection" : true
                        });
            }

            //__________________________________________________________________________________________________________
            //
            //                                              Sketch Circles
            //__________________________________________________________________________________________________________


            var edges = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.EDGE));

            var tangentDirection = evEdgeTangentLine(context, {
                        "edge" : edges[5],
                        "parameter" : 1,
                    }).direction;

            var sketchEntities = newSketchOnPlane(context, id + "sketch1", {
                    "sketchPlane" : evalPlane
                });

            //*******************FIX: CIRCLE NEEDS TO BE TANGENT WITH THE END OF THE HELIX, NOT PLACED DIRECTLY IN THE CENTER.**********************
            skCircle(sketchEntities, "circle1", {
                        "center" : worldToPlane(evalPlane, spiralOrigin.origin),
                        "radius" : (point1x + innerCircleOffset) * inch
                    });

            skCircle(sketchEntities, "circle2", {
                        "center" : worldToPlane(evalPlane, spiralOrigin.origin),
                        "radius" : (point2x + gapBetweenLayersInches) * inch
                    });

            skSolve(sketchEntities);
            var sketchedCircles = evaluateQuery(context, qCreatedBy(id + "sketch1", EntityType.FACE));
            var innerCircle = sketchedCircles[0];
            var outerCircle = sketchedCircles[1];

            //__________________________________________________________________________________________________________
            //
            //                                              Flatten Bottom
            //__________________________________________________________________________________________________________

            try
            {
                if (definition.flattenBottom == true)
                {
                    var flattenBottomFace = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.FACE));

                    opMoveFace(context, id + "moveFace2", {
                                "moveFaces" : flattenBottomFace[definition.inputMethod == InputMethod.LAYER_WIDTHS && definition.spiralType == SpiralType.CONSTANT ? 5 : 4],
                                "transform" : transform(spiralOrigin.zAxis * (-heightInches * 1.5 * inch))
                            });

                    extrude(context, id + "extrudeRemoveBottom", {
                                "entities" : qUnion(innerCircle, outerCircle),
                                "endBound" : BoundingType.BLIND,
                                "depth" : -heightInches * 2 * inch,
                            });

                    transform(context, id + "transformRemoveBottom", {
                                "entities" : qCreatedBy(id + "extrudeRemoveBottom", EntityType.BODY),
                                "transformType" : TransformType.TRANSLATION_ENTITY,
                                "transformLine" : fitSplineLayerHeight,
                                "makeCopy" : false,
                                "oppositeDirectionEntity" : false
                            });

                    opBoolean(context, id + "booleanRemoveBottom", {
                                "tools" : qCreatedBy(id + "extrudeRemoveBottom", EntityType.BODY),
                                "operationType" : BooleanOperationType.SUBTRACTION,
                                "targets" : qCreatedBy(id + "loft1", EntityType.BODY)
                            });
                }

                if (definition.cappedTop == false && definition.flattenBottom == true)
                {
                    var moveInnerFace = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.FACE));

                    moveFace(context, id + "moveFaceInnerFace",
                        {
                                "outputType" : MoveFaceOutputType.MOVE,
                                "moveFaces" : moveInnerFace[1],
                                "moveFaceType" : MoveFaceType.OFFSET,
                                "limitType" : MoveFaceBoundingType.BLIND,
                                "offsetDistance" : overlapWidth * 2 * inch,
                            });
                }
            }

            catch (error)
            {
                definition.flattenBottom = false;
            }

            //__________________________________________________________________________________________________________
            //
            //                                                   2D Solid
            //__________________________________________________________________________________________________________

            const spiralFace2D = evaluateQuery(context, qCreatedBy(id + "booleanRemoveBottom", EntityType.FACE));

            if (definition.spiralBody == SpiralBody.SOLID && definition.dimensions == Dimensions.DIMENSION2D)
            {
                extrude(context, id + "extrude2DSpiral", {
                            "entities" : spiralFace2D[0],
                            "endBound" : BoundingType.BLIND,
                            "depth" : -heightInches * inch,
                        });

                partsToTransform = qCreatedBy(id + "extrude2DSpiral", EntityType.BODY);
            }

            //__________________________________________________________________________________________________________
            //
            //                                                  2D Surface
            //__________________________________________________________________________________________________________

            if (definition.spiralBody == SpiralBody.SURFACE && definition.dimensions == Dimensions.DIMENSION2D)
            {

                opExtractSurface(context, id + "extractSurface1", { "faces" : spiralFace2D[0], "offset" : 0 * inch,
                            "useFacesAroundToTrimOffset" : false });

                partsToTransform = qCreatedBy(id + "extractSurface1", EntityType.BODY);
            }

            //__________________________________________________________________________________________________________
            //
            //                                                   2D Curve
            //__________________________________________________________________________________________________________

            if (definition.spiralBody == SpiralBody.CURVE && definition.dimensions == Dimensions.DIMENSION2D)
            {
                var spiralEdge = evaluateQuery(context, qLoopEdges(spiralFace2D[0]));

                opSplineThroughEdges(context, id + "splineThroughEdges2", {
                            "edges" : spiralEdge[3]
                        });

                partsToTransform = qCreatedBy(id + "splineThroughEdges2", EntityType.BODY);
            }

            //__________________________________________________________________________________________________________
            //
            //                                                  Capped Top
            //__________________________________________________________________________________________________________

            if (definition.cappedTop == true)
            {
                opExtrude(context, id + "extrudeInnerCircle", {
                            "entities" : innerCircle,
                            "direction" : spiralOrigin.zAxis,
                            "endBound" : BoundingType.BLIND,
                            "endDepth" : pointHeight * inch,
                            "startBound" : BoundingType.BLIND,
                            "startDepth" : layerHeight * inch

                        });

                opBoolean(context, id + "booleanCappedTopAndSpiral", {
                            "tools" : qUnion([qCreatedBy(id + "loft1", EntityType.BODY), qCreatedBy(id + "extrudeInnerCircle", EntityType.BODY)]),
                            "operationType" : BooleanOperationType.UNION
                        });
            }

            if (definition.cappedTop == true && definition.flattenBottom == false)
            {
                opExtrude(context, id + "extrudeRemoveInnerCircle", {
                            "entities" : innerCircle,
                            "direction" : spiralOrigin.zAxis,
                            "endBound" : BoundingType.BLIND,
                            "endDepth" : (pointHeight - layerHeight - overlapCap) * inch,
                            "startBound" : BoundingType.BLIND,
                            "startDepth" : layerHeight * inch
                        });

                opBoolean(context, id + "booleanRemoveInnerCircle", {
                            "tools" : qCreatedBy(id + "extrudeRemoveInnerCircle", EntityType.BODY),
                            "operationType" : BooleanOperationType.SUBTRACTION,
                            "targets" : qCreatedBy(id + "loft1", EntityType.BODY)
                        });
            }

            try
            {

                if (definition.cappedTop == true && definition.flattenBottom == true)
                {
                    var moveInnerFace2 = evaluateQuery(context, qCreatedBy(id + "loft1", EntityType.FACE));

                    moveFace(context, id + "moveFaceInnerFace",
                        {
                                "outputType" : MoveFaceOutputType.MOVE,
                                "moveFaces" : moveInnerFace2[3],
                                "moveFaceType" : MoveFaceType.OFFSET,
                                "limitType" : MoveFaceBoundingType.BLIND,
                                "offsetDistance" : overlapWidth * 2 * inch,
                            });
                }
            }

            catch (error)
            {

            }


            //__________________________________________________________________________________________________________
            //
            //                                              Finishing Department
            //__________________________________________________________________________________________________________

            transform(context, id + "transformFinalSpiral", {
                        "entities" : partsToTransform,
                        "transformType" : TransformType.TRANSLATION_ENTITY,
                        "transformLine" : fitSplineLayerHeight,
                        "makeCopy" : false,
                        "oppositeDirectionEntity" : true
                    });

        }


        var itemsToDelete = qUnion([
                fitSpline1,
                fitSpline2,
                fitSpline3,
                fitSplineTransformHeight,
                fitSplineLayerHeight,
                qCreatedBy(id + "sketch1"),
                qCreatedBy(id + "revolve1"),
                qCreatedBy(id + "sweep1"),
                qCreatedBy(id + "transformCopy1"),
                qCreatedBy(id + "helix1")
            ]);

        if (definition.dimensions == Dimensions.DIMENSION2D)
        {
            itemsToDelete = qUnion([itemsToDelete, qCreatedBy(id + "loft1", EntityType.BODY)]);
        }

        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : itemsToDelete,
                });

    });

// Required for manipulator.
export function SpiralManipulatorChange(context is Context, definition is map, newManipulators is map) returns map
{
    var newDepth is ValueWithUnits = newManipulators["myManipulator"].offset;
    definition.height = abs(newDepth);
    // definition.invert = newDepth > 0;
    return definition;
}

// Required to create a horizontal tab menu.
export enum Dimensions
{
    annotation { "Name" : "3D" }
    DIMENSION3D,
    annotation { "Name" : "2D" }
    DIMENSION2D
}

export enum SpiralBody
{
    annotation { "Name" : "Solid" }
    SOLID,
    annotation { "Name" : "Surface" }
    SURFACE,
    annotation { "Name" : "Curve" }
    CURVE
}

export enum SpiralType
{
    annotation { "Name" : "Constant" }
    CONSTANT,
    annotation { "Name" : "Logarithmic BETA" }
    LOGARITHMIC
}

export enum InputMethod
{
    annotation { "Name" : "By Layer Width" }
    LAYER_WIDTHS,
    annotation { "Name" : "By Diameter" }
    START_FINISH_DIAMETER
}


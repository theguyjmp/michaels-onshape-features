
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2075;
import(path : "onshape/std/common.fs", version : "2075.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

icon::import(path : "69de3f47dbb700af24ef45d1", version : "f1f29741a59b71314344f6eb");

export enum OptimizingType
{
    annotation { "Name" : "Volume" }
    VOLUME,
    annotation { "Name" : "Surface area" }
    SURFACE_AREA,
}

export enum ModifierType
{
    annotation { "Name" : "Scale" }
    SCALE,
    // annotation { "Name" : "Move face" }
    // MOVE_FACE,
    annotation { "Name" : "Variable pattern" }
    VARIRABLE,
}

export enum Units
{
    annotation { "Name" : "mm" }
    MM,
    annotation { "Name" : "cm" }
    CM,
    annotation { "Name" : "m" }
    M,
    annotation { "Name" : "in" }
    IN,
    annotation { "Name" : "ft" }
    FT,
    annotation { "Name" : "yd" }
    YD,
}

export enum OptimizerTolerance
{
    annotation { "Name" : "1000000" }
    MILLION,
    annotation { "Name" : "100000" }
    HUNDRED_THOUSAND,
    annotation { "Name" : "10000" }
    TEN_THOUSAND,
    annotation { "Name" : "1000" }
    ONE_THOUSAND,
    annotation { "Name" : "100" }
    ONE_HUNDRED,
    annotation { "Name" : "10" }
    TEN,
    annotation { "Name" : "1" }
    ONE,
    annotation { "Name" : ".1" }
    ONE_TENTH,
    annotation { "Name" : ".01" }
    ONE_HUNDREDTH,
    annotation { "Name" : ".001" }
    ONE_THOUSANDTH,
    annotation { "Name" : ".0001" }
    ONE_TEN_THOUSANDTH,
    annotation { "Name" : ".00001" }
    ONE_HUNDRED_THOUSANDTH,
    annotation { "Name" : ".000001" }
    ONE_MILLIONTH,
}

const VolumeUnitConstants =
{
        Units.MM : cubicMillimeter,
        Units.CM : cubicCentimeter,
        Units.M : cubicMeter,
        Units.IN : cubicInch,
        Units.FT : cubicFoot,
        Units.YD : cubicYard,
    };

const AreaUnitConstants =
{
        Units.MM : squareMillimeter,
        Units.CM : squareCentimeter,
        Units.M : squareMeter,
        Units.IN : squareInch,
        Units.FT : squareFoot,
        Units.YD : squareYard,
    };

const ToleranceConstants = {
        OptimizerTolerance.MILLION : 1000000,
        OptimizerTolerance.HUNDRED_THOUSAND : 100000,
        OptimizerTolerance.TEN_THOUSAND : 10000,
        OptimizerTolerance.ONE_THOUSAND : 1000,
        OptimizerTolerance.ONE_HUNDRED : 100,
        OptimizerTolerance.TEN : 10,
        OptimizerTolerance.ONE : 1,
        OptimizerTolerance.ONE_TENTH : 0.1,
        OptimizerTolerance.ONE_HUNDREDTH : 0.01,
        OptimizerTolerance.ONE_THOUSANDTH : 0.001,
        OptimizerTolerance.ONE_TEN_THOUSANDTH : 0.0001,
        OptimizerTolerance.ONE_HUNDRED_THOUSANDTH : 0.00001,
        OptimizerTolerance.ONE_MILLIONTH : 0.000001,
    };

annotation { 
    "Feature Type Name" : "Volume optimizer", 
    "Icon" : icon::BLOB_DATA,
    "Feature Type Description" : "<br> <b>Summary</b> <br> Optimizes the volume or surface area of a part to the target value. <br>",
    "Description Image" : cadsharpLogo::BLOB_DATA,
    "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const volumeOptimizer = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Optimizing", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.optimizingType is OptimizingType;

        annotation { "Name" : "Target value" }
        isReal(definition.targetValue, { (unitless) : [-10000000, 0, 10000000] } as RealBoundSpec);

        annotation { "Name" : "Target units", "UIHint" : UIHint.SHOW_LABEL }
        definition.units is Units;

        annotation { "Name" : "Modifier type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.modifierType is ModifierType;

        if (definition.modifierType == ModifierType.SCALE)
        {
            if (definition.optimizingType == OptimizingType.VOLUME)
            {
                annotation { "Name" : "Bodies to optimize", "Filter" : EntityType.BODY && (BodyType.SOLID || BodyType.COMPOSITE) }
                definition.bodiesToScale is Query;
            }
            else if (definition.optimizingType == OptimizingType.SURFACE_AREA)
            {
                annotation { "Name" : "Faces to optimize", "Filter" : EntityType.FACE && (BodyType.SOLID || BodyType.SHEET) }
                definition.facesToScale is Query;
            }

            annotation { "Name" : "Scale origin", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            definition.scaleOrigin is Query;
        }
        else if (definition.modifierType == ModifierType.VARIRABLE)
        {
            annotation { "Name" : "Variable name" }
            definition.variableName is string;

            annotation { "Name" : "Features to modify" }
            definition.featuresToModify is FeatureList;

            if (definition.optimizingType == OptimizingType.VOLUME)
            {
                annotation { "Name" : "Bodies to measure", "Filter" : EntityType.BODY && (BodyType.SOLID || BodyType.COMPOSITE) }
                definition.bodiesToCheck is Query;
            }
            else if (definition.optimizingType == OptimizingType.SURFACE_AREA)
            {
                annotation { "Name" : "Faces to measure", "Filter" : EntityType.FACE && (BodyType.SOLID || BodyType.SHEET) }
                definition.facesToMeasure is Query;
            }

            annotation { "Name" : "Optimizer tolerance", "UIHint" : UIHint.SHOW_LABEL, "Default" : OptimizerTolerance.ONE_TEN_THOUSANDTH }
            definition.optimizerTolerance is OptimizerTolerance;

            annotation { "Name" : "Max solver iterations" }
            isInteger(definition.solverIterations, { (unitless) : [5, 100, 10000] } as IntegerBoundSpec);

            annotation { "Name" : "Keep original part" }
            definition.keepOriginalPart is boolean;
        }
        
        cadsharpUrlPredicate(definition);
    }
    {
        var finalValue = 0;
        const targetUnits = definition.optimizingType == OptimizingType.VOLUME ? VolumeUnitConstants[definition.units] : AreaUnitConstants[definition.units];
        const targetValue = definition.targetValue * targetUnits;

        var originalValue;

        if (definition.optimizingType == OptimizingType.VOLUME)
        {
            originalValue = evVolume(context, {
                        "entities" : definition.bodiesToScale,
                        "accuracy" : VolumeAccuracy.HIGH
                    });
        }
        else if (definition.optimizingType == OptimizingType.SURFACE_AREA)
        {
            originalValue = evArea(context, {
                        "entities" : definition.facesToScale
                    });
        }

        const originalDifference = targetValue - originalValue;

        if (definition.modifierType == ModifierType.SCALE)
        {
            const scaleOrigin = evMateConnector(context, {
                        "mateConnector" : definition.scaleOrigin
                    });

            var bodiesToScale;

            if (definition.optimizingType == OptimizingType.VOLUME)
            {
                bodiesToScale = definition.bodiesToScale;
            }
            else if (definition.optimizingType == OptimizingType.SURFACE_AREA)
            {
                bodiesToScale = qOwnerBody(definition.facesToScale);
            }

            const exponent = definition.optimizingType == OptimizingType.VOLUME ? (1 / 3) : (1 / 2);
            const scaleFactor = (targetValue / originalValue) ^ exponent;
            const thisTransform = scaleNonuniformly(scaleFactor, scaleFactor, scaleFactor, scaleOrigin);

            opTransform(context, id + "transformScale", {
                        "bodies" : bodiesToScale,
                        "transform" : thisTransform
                    });
        }
        else if (definition.modifierType == ModifierType.VARIRABLE)
        {
            const originalVariable = getVariable(context, definition.variableName);

            var optimizedVariable = originalVariable;
            var percentMultiplyer = .25;
            var lastTargetDifference = originalDifference;
            var keepLooping = true;
            var count;
            var toDelete = qNothing();
            var surfaceFaceQuery = definition.facesToMeasure;

            for (var i = 0; i < definition.solverIterations; i += 1)
            {
                count = i + 1;

                const remainingTransform = getRemainderPatternTransform(context, {
                            "references" : qCreatedBy(definition.featuresToModify)
                        });

                applyPattern(context, id + i + "FeaturePattern", {
                            "patternType" : PatternType.FEATURE,
                            "transforms" : [identityTransform()],
                            "instanceNames" : ["Copy"],
                            "instanceFunction" : definition.featuresToModify,
                            "fullFeaturePattern" : true
                        }, remainingTransform);

                const copyParts = qCreatedBy(id + i + "FeaturePattern", EntityType.BODY);
                toDelete = qUnion([toDelete, copyParts]);

                var entitiesToCheck;
                var currentValue;

                if (definition.optimizingType == OptimizingType.VOLUME)
                {
                    entitiesToCheck = copyParts;

                    currentValue = evVolume(context, {
                                "entities" : entitiesToCheck,
                                "accuracy" : VolumeAccuracy.HIGH
                            });
                }
                else if (definition.optimizingType == OptimizingType.SURFACE_AREA)
                {
                    // entitiesToCheck = qAdjacent(copyParts, AdjacencyType.VERTEX, EntityType.FACE);
                    const thisCopyFaces = qCreatedBy(id + i + "FeaturePattern", EntityType.FACE);

                    const evalFaces = evaluateQuery(context, surfaceFaceQuery);
                    var matchedFaces = qNothing();

                    for (var k = 0; k < size(evalFaces); k += 1)
                    {
                        const faceOrigin = evFaceTangentPlane(context, {
                                        "face" : evalFaces[k],
                                        "parameter" : vector(0.5, 0.5)
                                    }).origin;

                        const closestMatch = qClosestTo(thisCopyFaces, faceOrigin);
                        matchedFaces = qUnion([matchedFaces, closestMatch]);
                    }

                    entitiesToCheck = matchedFaces;
                    surfaceFaceQuery = matchedFaces;

                    currentValue = evArea(context, {
                                "entities" : entitiesToCheck
                            });
                }

                const targetDifference = targetValue - currentValue;
                const currentFromOriginal = currentValue - originalValue;

                if (abs(targetDifference) > abs(lastTargetDifference))
                {
                    percentMultiplyer *= -0.5; // Decrease the percentage multiplier.
                }

                optimizedVariable = optimizedVariable * (1 + percentMultiplyer);
                setVariable(context, definition.variableName, optimizedVariable);

                lastTargetDifference = targetDifference;

                if (abs(targetDifference) <= ToleranceConstants[definition.optimizerTolerance] * targetUnits)
                {
                    break;
                }
            }

            reportFeatureInfo(context, id, count ~ " iterations to solve.");

            // With the target variable calculated, perform the pattern once so that downstream features aren't broken when the values change pattern quantities.
            const remainingTransform = getRemainderPatternTransform(context, {
                        "references" : qCreatedBy(definition.featuresToModify)
                    });

            applyPattern(context, id + "FeaturePatternFinal", {
                        "patternType" : PatternType.FEATURE,
                        "transforms" : [identityTransform()],
                        "instanceNames" : ["CopyFinal"],
                        "instanceFunction" : definition.featuresToModify,
                        "fullFeaturePattern" : true
                    }, remainingTransform);

            const finalCopy = qCreatedBy(id + "FeaturePatternFinal", EntityType.BODY);

            setProperty(context, {
                        "entities" : finalCopy,
                        "propertyType" : PropertyType.APPEARANCE,
                        "value" : color(1, 1, 1)
                    });


            if (definition.optimizingType == OptimizingType.SURFACE_AREA)
            {
                debug(context, surfaceFaceQuery, DebugColor.GREEN);

                if (!definition.keepOriginalPart)
                {
                    toDelete = qUnion([toDelete, qOwnerBody(definition.facesToMeasure)]);
                }
            }
            else
            {
                if (!definition.keepOriginalPart)
                {
                    toDelete = qUnion([toDelete, definition.bodiesToCheck]);
                }
            }

            opDeleteBodies(context, id + "deleteBodies1", {
                        "entities" : toDelete
                    });

        }
    });

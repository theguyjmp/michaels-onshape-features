FeatureScript 1549;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1549.0");

// If you would like to get the current documents units for rounding, place this in the precondition of your feature:

// annotation { "Name" : "Invisible length units", "UIHint" : UIHint.ALWAYS_HIDDEN }
//             isLength(definition.invisibleLengthUnits, {
//                             (inch) : [-10000, 1.0, 10000],
//                             (meter) : 1,
//                             (centimeter) : 1,
//                             (millimeter) : 1,
//                             (foot) : 1,
//                             (yard) : 1 } as LengthBoundSpec);


// Reference: measure value by Konstantin Shiriazdanov, Thanks Konstantin!
// https://cad.onshape.com/documents/77baa8153589a7fc5f289829/v/33ba34fba75bf5f4ba08ed63/e/181cb871f3008e6b885df46a

// Reference: measure multiple by Jason G, Thanks Jason!
// https://cad.onshape.com/documents/ae5a7898d688af24f3831820/v/944bb5d5b4dcf1591689be91/e/d41b87348a35784df8a45f08

/**
 * Measures the length of one entity, or the distance between two.
 * Returns zero if the measurement fails.
 *
 * @param currentLoopCount {number} : Loop index of the caller, used to keep operation ids unique.
 * @param faceEdgeOrPointToMeasureBetween {query} : One edge to measure, or two entities to measure between.
 * @param debugColorBoolean {boolean} : Highlights the measurement in green.
 *
 * @return {length} : Returns the measured length or distance.
 */
export function measuringFunctionPascoe(id is Id, context is Context,
    currentLoopCount,
    faceEdgeOrPointToMeasureBetween,
    debugColorBoolean)
// roundingBoolean,
// invisibleLengthUnits,
// roundingPrecision)
{

    var toDelete = [];
    var measure;
    var distance;
    var entities = faceEdgeOrPointToMeasureBetween;

    try silent
    {
        var colorEntity;
        const entitiesThisLoop = entities;

        // Single edge.
        if (size(evaluateQuery(context, entities)) == 1)
        {
            measure = evLength(context, {
                        "entities" : entities
                    });
            distance = measure;
            colorEntity = entities;
        }
        else
        {
            var entity0 = evaluateQuery(context, entitiesThisLoop)[0];

            // Finds the type of the first entity.
            const entity0EdgeLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.EDGE))) == 1;
            const entity0PointLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.VERTEX))) == 1;
            const entity0FaceLogic = size(evaluateQuery(context, qEntityFilter(entity0, EntityType.FACE))) == 1;
            const entity0VectorLogic = isLengthVector(entity0);
            var entity0Origin;

            // Finds the type of the second entity.
            var entity1 = evaluateQuery(context, entitiesThisLoop)[1];
            const entity1EdgeLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.EDGE))) == 1;
            const entity1PointLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.VERTEX))) == 1;
            const entity1FaceLogic = size(evaluateQuery(context, qEntityFilter(entity1, EntityType.FACE))) == 1;
            const entity1VectorLogic = isLengthVector(entity1);
            var entity1Origin;

            // Vector to vertex.
            // Turns position vectors into points.
            if (entity0VectorLogic)
            {
                opPoint(context, id + currentLoopCount + "point0", {
                            "point" : entity0
                        });

                entity0 = qCreatedBy(id + currentLoopCount + "point0", EntityType.VERTEX);
            }
            if (entity1VectorLogic)
            {
                opPoint(context, id + currentLoopCount + "point1", {
                            "point" : entity1
                        });

                entity1 = qCreatedBy(id + currentLoopCount + "point1", EntityType.VERTEX);
            }

            // Parallel to face distance.
            if (entity0FaceLogic == true)
            {
                const plane0 = evFaceTangentPlane(context, {
                            "face" : entity0,
                            "parameter" : vector(0.5, 0.5)
                        });
                entity0 = plane0;
            }
            if (entity1FaceLogic == true)
            {
                const plane1 = evFaceTangentPlane(context, {
                            "face" : entity1,
                            "parameter" : vector(0.5, 0.5)
                        });
                entity1 = plane1;
            }

            // Measures the distance between the two entities.
            measure = evDistance(context, {
                        "side0" : entity0,
                        "side1" : entity1
                    });

            // Creates a temporary line along the measured distance.
            if (debugColorBoolean)
            {
                opFitSpline(context, id + currentLoopCount + "fitSpline", {
                            "points" : [measure.sides[0].point, measure.sides[1].point]
                        });
                const spline = qCreatedBy(id + currentLoopCount + "fitSpline", EntityType.BODY);
                colorEntity = spline;
                toDelete = append(toDelete, spline);
            }
            distance = measure.distance;
        }

        // Highlights the result.
        if (debugColorBoolean)
        {
            debug(context, colorEntity, DebugColor.GREEN);
            // Show a visual of results.
        }

    }
    catch (error)
    {
        distance = 0 * inch;
    }

    // if (roundingBoolean)
    // {
    // //get document units
    // const resultUnit = switch (invisibleLengthUnits) {
    //         (inch) : inch,
    //         (meter) : meter,
    //         (centimeter) : centimeter,
    //         (millimeter) : millimeter,
    //         (foot) : foot,
    //         (yard) : yard,
    //     };

    // const unitlessResult = distance / resultUnit;

    //     distance = round(unitlessResult, roundingPrecision) * resultUnit;
    // }

    // Deletes the temporary lines.
    for (var i = 0; i < size(toDelete); i += 1)
    {
        opDeleteBodies(context, id + currentLoopCount + "deleteBodies1" + i, {
                    "entities" : toDelete[i]
                });
    }

    return distance;
}

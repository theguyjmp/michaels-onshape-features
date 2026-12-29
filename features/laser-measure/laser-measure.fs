
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2075;
import(path : "onshape/std/common.fs", version : "2075.0");
import(path : "12312312345abcabcabcdeff/afa81c655d65bb0d854a644e/439a28b770db621045a9d16c", version : "d3f62e2ba3e230829a5529f6");

icon::import(path : "572cba8269da3b3933716a7a", version : "eb8d3a5b04715d0b48216102");
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");
import(path : "c7c08274a0d273b9a5f5b47d/44d8b2e8b7276dd13435be44/f5c0f1a094e248af44b52910", version : "e0f8b228a335c29a22ea4719");
import(path : "c7c08274a0d273b9a5f5b47d/8eeb4949ec5944ee00907648/af743c73c677355164494e79", version : "f3aab8693a8ab71a3602a2a0");
export import(path : "c7c08274a0d273b9a5f5b47d/8a40b26f418abfe28b0aafbc/0abb9be049d15f1839c40841", version : "0cced8da0f22793d4960153b");

export enum Options
{
    annotation { "Name" : "Main" }
    MAIN,
    annotation { "Name" : "Advanced" }
    ADVANCED,
}

export enum LaserColor
{
    annotation { "Name" : "Red" }
    RED,
    annotation { "Name" : "Green" }
    GREEN,
    annotation { "Name" : "Blue" }
    Blue,
    annotation { "Name" : "Pink" }
    PINK,
}

// How to access Onshape default icons.
export enum OrthogonalChecking
{
    annotation { "Name" : "None" }
    NONE,
    annotation { "Name" : "X (+/-)", "Icon" : Icon.ALONG_X }
    X_PLUS_MINUS,
    annotation { "Name" : "X (+)", "Icon" : Icon.ALONG_X }
    X_PLUS,
    annotation { "Name" : "X (-)", "Icon" : Icon.ALONG_X }
    X_MINUS,
    annotation { "Name" : "Y (+/-)", "Icon" : Icon.ALONG_Y }
    Y_PLUS_MINUS,
    annotation { "Name" : "Y (+)", "Icon" : Icon.ALONG_Y }
    Y_PLUS,
    annotation { "Name" : "Y (-)", "Icon" : Icon.ALONG_Y }
    Y_MINUS,
}

export enum Direction
{
    annotation { "Name" : "Forward" }
    FORWARD,
    annotation { "Name" : "Backward" }
    BACKWARD,
    annotation { "Name" : "Both" }
    BOTH,
}

const LaserColorConst = {
        LaserColor.RED : DebugColor.RED,
        LaserColor.GREEN : DebugColor.GREEN,
        LaserColor.Blue : DebugColor.CYAN,
        LaserColor.PINK : DebugColor.MAGENTA,
    };

const SplineColorConst = {
        LaserColor.RED : color(1, 0, 0, 0.9),
        LaserColor.GREEN : color(0, 1, 0, 0.9),
        LaserColor.Blue : color(0, 0.9, 1, 0.9),
        LaserColor.PINK : color(1, 0, 1, 0.9),
    };

export const suffixOrigin = "Origin";
export const suffixEntity = "Entity";

const LARGE_NUMBER = 1000000;
const FAR_AWAY = LARGE_NUMBER * inch;


annotation {
        "Feature Type Name" : "Laser measure",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<b> Description </b> <br> Measures to any entity. <br>",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "myEditLogic",
        "Feature Name Template" : "###name = #laser_measure",
    }
export const laserMeasure = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Options", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.option is Options;

        if (definition.option == Options.MAIN)
        {

            annotation { "Name" : "Name", "Default" : "laser_measure", "UIHint" : [UIHint.UNCONFIGURABLE, UIHint.VARIABLE_NAME] }
            definition.name is string;

            annotation { "Name" : "Measure origin", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.INITIAL_FOCUS }
            definition.origin is Query;

            QFinderPredicate(definition, suffixOrigin, "Origin");

            annotation { "Name" : "Target", "Filter" : EntityType.FACE || EntityType.VERTEX || EntityType.EDGE || EntityType.BODY || BodyType.MATE_CONNECTOR }
            definition.entity is Query;

            QFinderPredicate(definition, suffixEntity, "Target");

            annotation { "Name" : "Keep laser line" }
            definition.keepLaserLine is boolean;

            annotation { "Name" : "Extend linear entities" }
            definition.extendLinearEntities is boolean;

            annotation { "Name" : "Laser color", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
            definition.color is LaserColor;
        }

        else if (definition.option == Options.ADVANCED)
        {
            annotation { "Name" : "Direction", "UIHint" : UIHint.SHOW_LABEL }
            definition.direction is Direction;

            annotation { "Name" : "Ortho check", "UIHint" : UIHint.SHOW_LABEL }
            definition.orthoCheck is OrthogonalChecking;

            if (definition.direction == Direction.BOTH)
            {
                annotation { "Name" : "Allow negative values" }
                definition.allowNegativeValues is boolean;
            }

            annotation { "Name" : "Override distance", "UIHint" : UIHint.DISPLAY_SHORT }
            definition.override is boolean;

            annotation { "Name" : "Override distance", "UIHint" : UIHint.DISPLAY_SHORT }
            isLength(definition.overrideDistance, { (inch) : [-10000, 1.0, 10000] } as LengthBoundSpec);

            annotation { "Name" : "Add mate connectors" }
            definition.addMate is boolean;

            annotation { "Group Name" : "Mate options", "Driving Parameter" : "addMate", "Collapsed By Default" : false }
            {
                if (definition.addMate)
                {
                    annotation { "Name" : "Align with laser" }
                    definition.alignWithLaser is boolean;

                    annotation { "Name" : "Add starting mate" }
                    definition.addStartingMate is boolean;

                    annotation { "Name" : "Tri-directional mates" }
                    definition.triDirectionalMates is boolean;
                }
            }

            annotation { "Name" : "Surface normal plane" }
            definition.addPlane is boolean;

            annotation { "Name" : "Delete hit target" }
            definition.deleteHitTarget is boolean;

            annotation { "Name" : "Color hit target" }
            definition.colorHitTarget is boolean;

            annotation { "Group Name" : "Color hit", "Driving Parameter" : "colorHitTarget", "Collapsed By Default" : false }
            {
                if (definition.colorHitTarget)
                {
                    annotation { "Name" : "targetColor", "Default" : "E2300B" }
                    definition.targetColor is string;
                }
            }

            annotation { "Name" : "Set target attribute" }
            definition.setTargetAttribute is boolean;

            annotation { "Group Name" : "Target attribute", "Driving Parameter" : "setTargetAttribute", "Collapsed By Default" : false }
            {
                if (definition.setTargetAttribute)
                {
                    annotation { "Name" : "Attribute name", "Default" : "myQuery" }
                    definition.attributeName is string;

                    annotation { "Name" : "Value", "Default" : "myQuery" }
                    isAnything(definition.attributeValue);

                }
            }

        }

        cadsharpUrlPredicate(definition);
    }
    {
        var toDelete = qNothing();
        definition.entity = qUnion([definition.entity, QFinderFunction(context, definition, suffixEntity)]);

        const qDefOrigin = QFinderFunction(context, definition, suffixOrigin);
        if (!isQueryEmpty(context, qDefOrigin))
            definition.origin = qDefOrigin;

        const remainingTransform = getRemainderPatternTransform(context, {
                    "references" : qUnion([definition.origin, definition.entity])
                });

        // transformResultIfNecessary(context, id, remainingTransform);

        // Check if name fits variable type.
        if (!match(definition.name, '[a-zA-Z_][a-zA-Z_0-9]*').hasMatch)
            throw regenError(ErrorStringEnum.VARIABLE_NAME_INVALID);

        var measurePoint1;
        var measurePoint2 = undefined;
        var surfacePlane = undefined;
        var hitEntity = undefined;

        var origin = evMateConnector(context, {
                "mateConnector" : definition.origin
            });

        measurePoint1 = origin.origin;
        var distance;

        // Override distance.
        if (definition.override)
        {
            measurePoint2 = toWorld(origin, vector(0 * inch, 0 * inch, definition.overrideDistance));
            distance = definition.overrideDistance;
        }
        else
        {
            const laserData = LaserMeasureFunction(context, id, origin, definition.entity, definition.extendLinearEntities, definition.orthoCheck, definition.direction);
            measurePoint2 = laserData.measurePoint2;
            surfacePlane = laserData.surfacePlane;
            hitEntity = laserData.hitEntity;
            distance = laserData.distance;

        }

        for (var i = 0; i < 4; i += 1)
        {
            if (distance == 0 * inch)
                break;

            addDebugLine(context, measurePoint1, measurePoint2, LaserColorConst[definition.color]);
            addDebugPoint(context, measurePoint2, LaserColorConst[definition.color]);
        }



        var mateOwner = qNothing();

        if (definition.keepLaserLine && distance != 0 * inch)
        {
            opFitSpline(context, id + "fitSpline2", {
                        "points" : [
                            measurePoint1,
                            measurePoint2
                        ]
                    });

            const finalLaserLine = qCreatedBy(id + "fitSpline2", EntityType.BODY);
            mateOwner = finalLaserLine;

            setProperty(context, {
                        "entities" : finalLaserLine,
                        "propertyType" : PropertyType.NAME,
                        "value" : "Laser line " ~ "[ " ~ definition.name ~ " ]"
                    });

            setProperty(context, {
                        "entities" : finalLaserLine,
                        "propertyType" : PropertyType.APPEARANCE,
                        "value" : SplineColorConst[definition.color]
                    });
        }

        if (definition.addMate)
        {
            var mateNormal = origin.zAxis;

            if (definition.alignWithLaser)
            {
                mateNormal = normalize(measurePoint2 - origin.origin);

                // Force xDir to be perpendicular to mateNormal.
                var xDir = normalize(cross(mateNormal,
                    cross(origin.xAxis, mateNormal)));

                origin = coordSystem(origin.origin, xDir, mateNormal);
            }

            opMateConnector(context, id + "mateConnector1", {
                        "coordSystem" : coordSystem(measurePoint2, origin.xAxis, mateNormal),
                        "owner" : mateOwner
                    });

            if (definition.triDirectionalMates)
            {
                opMateConnector(context, id + "mateConnector2", {
                            "coordSystem" : coordSystem(measurePoint2, yAxis(origin), origin.xAxis),
                            "owner" : mateOwner
                        });

                opMateConnector(context, id + "mateConnector3", {
                            "coordSystem" : coordSystem(measurePoint2, origin.xAxis, -yAxis(origin)),
                            "owner" : mateOwner
                        });
            }

            if (definition.addStartingMate)
            {
                opMateConnector(context, id + "mateConnector4", {
                            "coordSystem" : coordSystem(origin.origin, origin.xAxis, mateNormal),
                            "owner" : mateOwner
                        });

                if (definition.triDirectionalMates)
                {
                    opMateConnector(context, id + "mateConnector5", {
                                "coordSystem" : coordSystem(origin.origin, yAxis(origin), origin.xAxis),
                                "owner" : mateOwner
                            });

                    opMateConnector(context, id + "mateConnector6", {
                                "coordSystem" : coordSystem(origin.origin, origin.xAxis, -yAxis(origin)),
                                "owner" : mateOwner
                            });
                }
            }
        }

        if (definition.addPlane && surfacePlane != undefined)
        {
            opPlane(context, id + "plane1", {
                        "plane" : surfacePlane // plane(coordSystem(measurePoint2, origin.xAxis, origin.zAxis))
                    });
        }

        if (hitEntity != undefined)
        {

            // Color target.
            if (definition.colorHitTarget)
            {
                // const hitBody = qOwnerBody(hitEntity);
                const colorMap = hexToRGB(definition.targetColor);


                setProperty(context, {
                            "entities" : hitEntity,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(colorMap.red, colorMap.green, colorMap.blue)

                        });
            }

            if (definition.deleteHitTarget)
            {
                try silent
                {
                    opDeleteBodies(context, id + "deleteBodiesTarget", {
                                "entities" : qOwnerBody(hitEntity)
                            });
                }
            }

            if (definition.setTargetAttribute)
            {
                setVariable(context, definition.attributeName, definition.attributeValue);

                setAttribute(context, {
                            "entities" : qOwnerBody(hitEntity),
                            "name" : definition.attributeName,
                            "attribute" : definition.attributeValue
                        });
            }
        }

        // Variable
        setVariable(context, definition.name, distance);

        // Name the feature with the variable name.
        setFeatureComputedParameter(context, id, { "name" : "laser_measure", "value" : distance });
        transformResultIfNecessary(context, id, remainingTransform);

        if (!isQueryEmpty(context, toDelete))
        {
            opDeleteBodies(context, id + "deleteBodies1", {
                        "entities" : toDelete
                    });
        }
    });

export function LaserMeasureFunction(context is Context, id is Id, origin is CoordSystem, entitiesToCheck is Query, extendLinearEntities is boolean, orthoCheck is OrthogonalChecking, direction is Direction)
{
  var toReturn = {};
  toReturn.measurePoint1 = origin.origin;
  toReturn.measurePoint2;
  toReturn.surfacePlane;
  toReturn.hitEntity;
  toReturn.distance = FAR_AWAY;

  var i = 0;
  var cSysArray = [origin];
  const reverseCsys = coordSystem(origin.origin, origin.xAxis, -origin.zAxis);

  if (direction == Direction.BACKWARD)
    cSysArray = [reverseCsys];
  else if (direction == Direction.BOTH)
    cSysArray = append(cSysArray, reverseCsys);

  for (var cSys in cSysArray)
  {
    const laserData = LaserMeasureInternal(context, id + i, cSys, entitiesToCheck, extendLinearEntities, orthoCheck, Direction.FORWARD);

    if (direction != Direction.BOTH)
    {
      toReturn = laserData;
    }
    else if (toReturn.distance == 0 * inch || toReturn.distance == FAR_AWAY)
    {
      toReturn = laserData;
            
            // Allow negative value ONLY if we are actually using the backward hit.
      if (i == 1 && toReturn.distance != FAR_AWAY)
      {
        toReturn.distance *= -1;
      }
    }

    i += 1;
  }

  return toReturn;
}

function LaserMeasureInternal(context is Context, id is Id, origin is CoordSystem, entitiesToCheck is Query, extendLinearEntities is boolean, orthoCheck is OrthogonalChecking, direction is Direction)
{
    var toReturn = {};
    toReturn.measurePoint1 = origin.origin;
    toReturn.measurePoint2;
    toReturn.surfacePlane;
    toReturn.hitEntity;
    toReturn.distance;

    var toDelete = qNothing();

    try silent
    {
        const rayCast = evRaycast(context, {
                    "entities" : entitiesToCheck,
                    "ray" : line(origin.origin, origin.zAxis),
                    "closest" : true
                });

        toReturn.measurePoint2 = rayCast[0].intersection;
        toReturn.hitEntity = rayCast[0].entity;

        try silent
        {
            toReturn.surfacePlane = evFaceTangentPlane(context, {
                        "face" : rayCast[0].entity,
                        "parameter" : rayCast[0].parameter
                    });
        }
    }
    catch
    {
        reportFeatureInfo(context, id, "Raycast hit nothing. Finding closest point along raycast.");

        opFitSpline(context, id + "fitSpline1", {
                    "points" : [
                        toWorld(origin, vector(0, 0, 0) * inch),
                        toWorld(origin, vector(0, 0, LARGE_NUMBER) * inch)
                    ]
                });

        const laserLine = qCreatedBy(id + "fitSpline1", EntityType.EDGE);
        toDelete = qUnion([toDelete, laserLine]);

        const evEntities = evaluateQuery(context, entitiesToCheck);
        const qtyEntities = size(evEntities);

        var closestDistance = FAR_AWAY;

        for (var i = 0; i < qtyEntities; i += 1)
        {
            const distanceMap = measureDistance(context, {
                        "entities" : qUnion([laserLine, evEntities[i]]),
                        "extendEntities" : extendLinearEntities
                    });

            if (distanceMap.distance < closestDistance)
            {
                closestDistance = distanceMap.distance;
                toReturn.measurePoint2 = distanceMap.firstPoint;
                toReturn.hitEntity = evEntities[i];
            }
        }

        if (orthoCheck != OrthogonalChecking.NONE)
        {
            try silent
            {
                const orthoPlane = plane(toReturn.measurePoint2, origin.zAxis, origin.xAxis);
                const orthoCsys = coordSystem(orthoPlane);
                var checkPoint;

                if (orthoCheck == OrthogonalChecking.X_PLUS_MINUS)
                    checkPoint = vector(LARGE_NUMBER, 0);
                else if (orthoCheck == OrthogonalChecking.X_PLUS)
                    checkPoint = vector(LARGE_NUMBER, 0);
                else if (orthoCheck == OrthogonalChecking.X_MINUS)
                    checkPoint = vector(-LARGE_NUMBER, 0);
                else if (orthoCheck == OrthogonalChecking.Y_PLUS_MINUS)
                    checkPoint = vector(0, LARGE_NUMBER);
                else if (orthoCheck == OrthogonalChecking.Y_PLUS)
                    checkPoint = vector(0, LARGE_NUMBER);
                else if (orthoCheck == OrthogonalChecking.Y_MINUS)
                    checkPoint = vector(0, -LARGE_NUMBER);


                opFitSpline(context, id + "fitSplineOrtho", {
                            "points" : [
                                toWorld(orthoCsys, vector(0, 0, 0) * inch),
                                planeToWorld(orthoPlane, checkPoint * inch)
                            ]
                        });

                const laserLine2 = qCreatedBy(id + "fitSplineOrtho", EntityType.EDGE);
                addDebugEntities(context, laserLine2, DebugColor.YELLOW);
                toDelete = qUnion([toDelete, laserLine2]);

                var closestDistance = FAR_AWAY;

                for (var i = 0; i < qtyEntities; i += 1)
                {
                    const distanceMap = measureDistance(context, {
                                "entities" : qUnion([laserLine2, evEntities[i]]),
                                "extendEntities" : extendLinearEntities
                            });

                    if (distanceMap.distance < closestDistance)
                    {
                        closestDistance = distanceMap.distance;
                        toReturn.measurePoint2 = distanceMap.firstPoint;
                        toReturn.hitEntity = evEntities[i];
                    }
                }

                // Check second direction if applicable.
                if (orthoCheck == OrthogonalChecking.X_PLUS_MINUS || orthoCheck == OrthogonalChecking.Y_PLUS_MINUS)
                {
                    opFitSpline(context, id + "fitSplineOrtho2", {
                                "points" : [
                                    toWorld(orthoCsys, vector(0, 0, 0) * inch),
                                    planeToWorld(orthoPlane, -checkPoint * inch)
                                ]
                            });

                    const laserLine3 = qCreatedBy(id + "fitSplineOrtho2", EntityType.EDGE);
                    addDebugEntities(context, laserLine3, DebugColor.YELLOW);
                    toDelete = qUnion([toDelete, laserLine3]);

                    for (var i = 0; i < qtyEntities; i += 1)
                    {
                        const distanceMap = measureDistance(context, {
                                    "entities" : qUnion([laserLine3, evEntities[i]]),
                                    "extendEntities" : extendLinearEntities
                                });

                        if (distanceMap.distance < closestDistance)
                        {
                            closestDistance = distanceMap.distance;
                            toReturn.measurePoint2 = distanceMap.firstPoint;
                            toReturn.hitEntity = evEntities[i];
                        }
                    }
                }
            }
        }
    }

    try
    {
        toReturn.distance = evDistance(context, {
                        "side0" : toReturn.measurePoint1,
                        "side1" : toReturn.measurePoint2
                    }).distance;
    }

    if (!isQueryEmpty(context, toDelete))
    {
        opDeleteBodies(context, id + "deleteBodiesLaserMeasureFunction", {
                    "entities" : toDelete
                });
    }

    return toReturn;
}




export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : false,
                "showFaces" : false,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : true
            }, suffixOrigin);

    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : true,
                "showIncludeSketchEntities" : true,
                "showWires" : true,
                "showVertices" : true,
                "showEdges" : true,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : true
            }, {
                "queryFinder" : true,
                "searchType" : SearchType.EVERYTHING,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : true,
                "vertices" : true,
                "edges" : false,
                "surfaces" : true,
                "faces" : false,
                "solids" : true,
                "composites" : true,
                "mateConnectors" : false
            }, suffixEntity);

    return definition;
}

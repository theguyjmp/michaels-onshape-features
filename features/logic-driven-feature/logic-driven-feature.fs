
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1837;
// Imports the standard and geometry libraries.
export import(path : "onshape/std/common.fs", version : "2878.0");
export GEO::import(path : "onshape/std/geometry.fs", version : "1837.0");
// Imports an icon and a description image.
icon::import(path : "292c29c52b63c6c72bd8e886", version : "3279a28662f683437184561d");
descImage::import(path : "f121e53b14129197a5d712e1", version : "c4f122849557bf1e18fcdf84");
// Imports functions for this feature studio.
export import(path : "c7c08274a0d273b9a5f5b47d/c628767de5ffb422ae5366a5/0abb9be049d15f1839c40841", version : "990eba529c204438588cd6b8");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports the icons of the sub feature types.
ICON_EXTRUDE::import(path : "2c83b75b331d541175b157a4", version : "71e45e2e3ccb2108196ecd9b");
ICON_REVOLVE::import(path : "160b0a664125eac198cc2e24", version : "75a3d54430276d1513e69363");
ICON_SWEEP::import(path : "bfe597e5b25483c5a6e2251a", version : "4b6dc47add54c449dac96d6f");
ICON_MIRROR::import(path : "28e9c51aeeab68db089d43cd", version : "60a5e1925e4c5044c9a7d793");
ICON_TRANSFORM::import(path : "b55d16730a13d2d2b52079fa", version : "4b4baf1c3e00b0bab51757ee");
ICON_BOOLEAN::import(path : "23b0dfdb4f10bbb3ae8100b5", version : "8b93b563ff6441f8431682e0");
ICON_FILLET::import(path : "1cbc8ecd1fdf6441aa8d3c22", version : "88a47c4ba85706461e49959c");
ICON_DELETE_PART::import(path : "27df531eef1bf63fa6955a21", version : "ffce560ca13b1354341b7c8c");
ICON_DELETE_FACE::import(path : "d6e926add55b258198346ca1", version : "cb36c137c6e07976a956c5bf");
ICON_MOVE_FACE::import(path : "5601283b1a47e601759ad525", version : "cff3892a88941ff1a84c88e9");
ICON_MATE_CONNECTOR::import(path : "b79aa74d8343cc44643ace31", version : "681b48e0d20f9230d6b62811");
ICON_DERIVE::import(path : "20a3d22034f5764d0e2d9088", version : "b6394f5d65636c26120c8b57");

ICON_SUBTRACAT::import(path : "5e97077ec1f3b58d97779892", version : "a68fc99e4a7d3fef31d30399");


/**
 * Enum for what decides whether the feature runs.
 *
 * @value EXPRESSION : A typed logic statement.
 * @value SELECT_FEATURES : The results of selected features.
 */
export enum DriveType
{
    annotation { "Name" : "Expression driven" }
    EXPRESSION,
    annotation { "Name" : "Feature driven" }
    SELECT_FEATURES
}

/**
 * Enum for how the results of the selected features are combined.
 *
 * @value IF_ALL_ARE_TRUE : Runs if all features create geometry.
 * @value IF_ONE_IS_TRUE : Runs if at least one feature creates geometry.
 * @value IF_ALL_ARE_FALSE : Runs if no feature creates geometry.
 * @value IF_ONE_IS_FALSE : Runs if at least one feature creates no geometry.
 */
export enum SelectionLogic
{
    annotation { "Name" : "If all are true" }
    IF_ALL_ARE_TRUE,
    annotation { "Name" : "If one is true" }
    IF_ONE_IS_TRUE,
    annotation { "Name" : "If all are false" }
    IF_ALL_ARE_FALSE,
    annotation { "Name" : "If one is false" }
    IF_ONE_IS_FALSE
}

/**
 * Enum for sub feature type.
 *
 * @value EXTRUDE : Extrude.
 * @value REVOLVE : Revolve.
 * @value SWEEP : Sweep.
 * @value MIRROR : Mirror.
 * @value TRANSFORM : Transform.
 * @value BOOLEAN : Boolean.
 * @value FILLET : Fillet.
 * @value DELETE_PART : Delete part.
 * @value DELETE_FACE : Delete face.
 * @value MOVE_FACE : Move face.
 * @value MATE_CONNECTOR : Mate connector.
 * @value DERIVE : Derive.
 */
export enum FeatureType
{
    annotation { "Name" : "Extrude", "Icon" : ICON_EXTRUDE::BLOB_DATA }
    EXTRUDE,
    annotation { "Name" : "Revolve", "Icon" : ICON_REVOLVE::BLOB_DATA }
    REVOLVE,
    annotation { "Name" : "Sweep", "Icon" : ICON_SWEEP::BLOB_DATA }
    SWEEP,
    annotation { "Name" : "Mirror", "Icon" : ICON_MIRROR::BLOB_DATA }
    MIRROR,
    annotation { "Name" : "Transform", "Icon" : ICON_TRANSFORM::BLOB_DATA }
    TRANSFORM,
    annotation { "Name" : "Boolean", "Icon" : ICON_BOOLEAN::BLOB_DATA }
    BOOLEAN,
    annotation { "Name" : "Fillet", "Icon" : ICON_FILLET::BLOB_DATA }
    FILLET,
    annotation { "Name" : "Delete part", "Icon" : ICON_DELETE_PART::BLOB_DATA }
    DELETE_PART,
    annotation { "Name" : "Delete face", "Icon" : ICON_DELETE_FACE::BLOB_DATA }
    DELETE_FACE,
    annotation { "Name" : "Move face", "Icon" : ICON_MOVE_FACE::BLOB_DATA }
    MOVE_FACE,
    annotation { "Name" : "Mate connector", "Icon" : ICON_MATE_CONNECTOR::BLOB_DATA }
    MATE_CONNECTOR,
    annotation { "Name" : "Derive", "Icon" : ICON_DERIVE::BLOB_DATA }
    DERIVE,
}

// Default feature name for each sub feature type.
const FEATURE_NAMES_MAP = {
        FeatureType.EXTRUDE : "Extrude",
        FeatureType.REVOLVE : "Revolve",
        FeatureType.SWEEP : "Sweep",
        FeatureType.MIRROR : "Mirror",
        FeatureType.TRANSFORM : "Transform",
        FeatureType.BOOLEAN : "Boolean",
        FeatureType.FILLET : "Fillet",
        FeatureType.DELETE_PART : "Delete part",
        FeatureType.DELETE_FACE : "Delete face",
        FeatureType.MOVE_FACE : "Move face",
        FeatureType.MATE_CONNECTOR : "Mate connector",
        FeatureType.DERIVE : "Derive",
    };

/**
 * Enum for the boolean operation applied to the result.
 *
 * @value NEW : Keeps the result as new bodies.
 * @value ADD : Unions the result with the targets.
 * @value SUBTRACT : Subtracts the result from the targets.
 * @value Intersect : Intersects the result with the targets.
 */
export enum BoolType
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtracat", "Icon" : ICON_SUBTRACAT::BLOB_DATA }
    SUBTRACT,
    annotation { "Name" : "Intersect" }
    Intersect
}

// export enum MoveFaceType
// {
//     annotation { "Name" : "Offset" }
//     OFFSET,
//     annotation { "Name" : "Rotate" }
//     ROTATE,
// }


// Suffixes that keep the query finder parameters of each selection separate.
export const suffixExtrude = "Extrude";
export const suffixRevolve = "Revolve";
export const suffixSweepProfile = "SweepProfile";
export const suffixSweepPath = "SweepPath";
export const suffixMirror = "Mirror";
export const suffixTransformA = "transformA";
export const suffixTransformB = "transformB";
export const suffixTransformC = "transformC";
export const suffixBooleanA = "BooleanA";
export const suffixBooleanB = "BooleanB";
export const suffixFillet = "Fillet";
export const suffixDeletePart = "DeletePart";
export const suffixDeleteFace = "DeleteFace";
export const suffixMoveFace = "MoveFace";
export const suffixMCLocations = "MCLocations";
export const suffixMCOwnerBody = "MCOwnerBody";
export const suffixMCPrimaryAxis = "MCOwnerPrimaryAxis";
export const suffixMCSecondaryAxis = "MCOwnerSecondaryAxis";
export const suffixDerive = "Derive";

annotation {
        "Feature Type Name" : "Logic driven feature",
        "Feature Name Template" : "Logic driven: #name", // = #d",
        "Editing Logic Function" : "editLogic",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : descImage::BLOB_DATA,
        "Feature Type Description" : "<b>Summary</b> <br>Create features that can be controlled by logical statements, other features, or multiple configurations. <br><br><b>Tip</b><br> This can be useful for avoiding cumbersome configurations.<br>" }
export const logicDrivenFeature = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Sub feature type parameters.
        annotation { "Name" : "Select feature" }
        definition.featureType is FeatureType;

        if (definition.featureType != FeatureType.DELETE_PART && definition.featureType != FeatureType.DELETE_FACE)
            annotation { "Name" : "Operation type", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.boolType is BoolType;

        if (definition.featureType == FeatureType.EXTRUDE)
        {
            // Extrude parameters.
            annotation { "Name" : "Face to extrude", "Filter" : EntityType.FACE }
            definition.extrudeFaces is Query;

            QFinderPredicate(definition, suffixExtrude, "Faces");

            annotation { "Name" : "Extrude depth" }
            isLength(definition.extrudeDepth, LENGTH_BOUNDS);
        }
        else if (definition.featureType == FeatureType.REVOLVE)
        {
            // Revolve parameters.
            annotation { "Name" : "Faces to revolve", "Filter" : EntityType.FACE }
            definition.revolveEntitites is Query;

            QFinderPredicate(definition, suffixRevolve, "Faces");

            annotation { "Name" : "Revolve axis", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            definition.revolveAxis is Query;

            annotation { "Name" : "Angle" }
            isAngle(definition.revolveAngle, { (degree) : [-360, 360, 360] } as AngleBoundSpec);

            annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION_CIRCULAR }
            definition.revolveOppositeDir is boolean;
        }
        else if (definition.featureType == FeatureType.SWEEP)
        {
            // Sweep parameters.
            annotation { "Name" : "Profile to sweep", "Filter" : EntityType.FACE || EntityType.EDGE }
            definition.sweepProfile is Query;

            QFinderPredicate(definition, suffixSweepProfile, "Profile");

            annotation { "Name" : "Path", "Filter" : EntityType.EDGE }
            definition.sweepPath is Query;

            QFinderPredicate(definition, suffixSweepPath, "Path");

            annotation { "Name" : "Lock faces", "Filter" : EntityType.FACE }
            definition.sweepLockFaces is Query;

            annotation { "Name" : "Keep profile orientation" }
            definition.sweepKeepProfileOrientation is boolean;
        }
        else if (definition.featureType == FeatureType.MIRROR)
        {
            // Mirror parameters.
            annotation { "Name" : "Mirror entities", "Filter" : EntityType.BODY }
            definition.mirrorEntities is Query;

            QFinderPredicate(definition, suffixMirror, "Entities");

            annotation { "Name" : "Mirror plane", "Filter" : QueryFilterCompound.ALLOWS_PLANE, "MaxNumberOfPicks" : 1 }
            definition.mirrorPlane is Query;

            annotation { "Name" : "Delete original" }
            definition.mirrorDeleteOriginal is boolean;
        }
        else if (definition.featureType == FeatureType.TRANSFORM)
        {
            // Transform parameters.
            annotation { "Name" : "Entities", "Filter" : EntityType.BODY }
            definition.transformEntities is Query;

            QFinderPredicate(definition, suffixTransformA, "Entities");

            annotation { "Name" : "Transform from", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            definition.transformFrom is Query;

            QFinderPredicate(definition, suffixTransformB, "From");

            annotation { "Name" : "Transform to", "Filter" : BodyType.MATE_CONNECTOR }
            definition.transformTo is Query;

            QFinderPredicate(definition, suffixTransformC, "To");

            annotation { "Name" : "Copy part" }
            definition.transformCopyPart is boolean;
        }
        else if (definition.featureType == FeatureType.BOOLEAN)
        {
            // Boolean parameters.
            annotation { "Name" : "Boolean tools", "Filter" : EntityType.BODY }
            definition.boolTools is Query;

            QFinderPredicate(definition, suffixBooleanA, "Tools");
        }
        else if (definition.featureType == FeatureType.FILLET)
        {
            // Fillet parameters.
            annotation { "Name" : "Entities", "Filter" : EntityType.EDGE || EntityType.FACE }
            definition.filletEntities is Query;

            QFinderPredicate(definition, suffixFillet, "Entities");

            annotation { "Name" : "Radius" }
            isLength(definition.filletRadius, LENGTH_BOUNDS);

            annotation { "Name" : "Tangent propagation ", "Default" : true }
            definition.filletTangentPropagation is boolean;

            annotation { "Name" : "Allow edge overflow  " }
            definition.filletAllowEdgeOverflow is boolean;

            annotation { "Name" : "Smooth corners " }
            definition.filletSmoothCorners is boolean;
        }
        else if (definition.featureType == FeatureType.DELETE_PART)
        {
            // Delete part parameters.
            annotation { "Name" : "Entities", "Filter" : EntityType.BODY }
            definition.deleteEntities is Query;

            QFinderPredicate(definition, suffixDeletePart, "Entities");
        }
        else if (definition.featureType == FeatureType.DELETE_FACE)
        {
            // Delete face parameters.
            annotation { "Name" : "Entities", "Filter" : EntityType.FACE }
            definition.deleteFaceEntities is Query;

            QFinderPredicate(definition, suffixDeleteFace, "Entities");

            annotation { "Name" : "Include fillet" }
            definition.includeFillet is boolean;

            annotation { "Name" : "Cap void" }
            definition.capVoid is boolean;

            annotation { "Name" : "Leave open", "Default" : true }
            definition.leaveOpen is boolean;
        }
        else if (definition.featureType == FeatureType.MOVE_FACE)
        {
            // Move face parameters.
            annotation { "Name" : "Move face type" }
            definition.moveFaceType is MoveFaceType;

            annotation { "Name" : "Entities", "Filter" : EntityType.FACE }
            definition.moveFaceEntities is Query;

            QFinderPredicate(definition, suffixMoveFace, "Entities");

            if (definition.moveFaceType == MoveFaceType.TRANSLATE)
            {
                annotation { "Name" : "Direction", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION, "MaxNumberOfPicks" : 1 }
                definition.moveFaceDirection is Query;
            }
            else if (definition.moveFaceType == MoveFaceType.ROTATE)
            {
                annotation { "Name" : "Axis", "Filter" : QueryFilterCompound.ALLOWS_AXIS, "MaxNumberOfPicks" : 1 }
                definition.moveFaceAxis is Query;
            }

            if (definition.moveFaceType != MoveFaceType.ROTATE)
            {
                annotation { "Name" : "Distance" }
                isLength(definition.moveFaceDistance, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }
            else
            {
                annotation { "Name" : "Angle" }
                isAngle(definition.moveFaceAngle, { (degree) : [-360, 0, 360] } as AngleBoundSpec);
            }

            annotation { "Name" : "Up to entity", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
            definition.moveFaceUpToMate is Query;
        }
        else if (definition.featureType == FeatureType.MATE_CONNECTOR)
        {
            // Mate connector parameters.
            annotation { "Name" : "Locations", "Filter" : BodyType.MATE_CONNECTOR }
            definition.mCLocations is Query;

            QFinderPredicate(definition, suffixMCLocations, "Locations");

            annotation { "Name" : "Primary axis", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION, "MaxNumberOfPicks" : 1 }
            definition.mCPrimaryAxis is Query;

            QFinderPredicate(definition, suffixMCPrimaryAxis, "Primary");

            annotation { "Name" : "Opposite direction" }
            definition.mCPrimaryOppositeDirection is boolean;

            annotation { "Name" : "Secondary axis", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION, "MaxNumberOfPicks" : 1 }
            definition.mCSecondaryAxis is Query;

            QFinderPredicate(definition, suffixMCSecondaryAxis, "Secondary");

            annotation { "Name" : "Rotation" }
            isAngle(definition.mCRotation, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

            annotation { "Name" : "Owner body", "Filter" : EntityType.BODY, "MaxNumberOfPicks" : 1 }
            definition.mCOwnerBody is Query;

            QFinderPredicate(definition, suffixMCOwnerBody, "Owner body");
        }
        else if (definition.featureType == FeatureType.DERIVE)
        {
            // Derive parameters.
            annotation { "Name" : "Part Studio" }
            definition.partStudio is PartStudioData;

            annotation { "Name" : "Entities", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR }
            definition.deriveLocation is Query;

            QFinderPredicate(definition, suffixDerive, "Entities");
        }

        // Boolean, suppression, part property and link parameters.
        if (definition.boolType != BoolType.NEW)
        {
            boolPredicate(definition);
        }

        logicPredicate(definition);
        partPropertiesPredicate(definition);
        cadsharpUrlPredicate(definition);
    }
    {
        // Runs the sub feature only if the logic is true.
        if (logicCheck(context, id, definition))
        {
            // Collects the tools, targets and pattern references for the later steps.
            definition.boolMap = {
                    "tools" : qNothing(),
                    "targets" : qNothing(),
                    "toDelete" : qNothing()
                };

            var entities;
            definition.queriesToTransform = qNothing();

            // Extrudes each selected face.
            if (definition.featureType == FeatureType.EXTRUDE)
            {
                definition.extrudeFaces = qUnion([definition.extrudeFaces, QFinderFunction(context, definition, suffixExtrude)]);
                const evFaces = evaluateQuery(context, definition.extrudeFaces);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.extrudeFaces]);

                for (var i = 0; i < size(evFaces); i += 1)
                {
                    GEO::extrude(context, id + i + "extrude1", {
                                "entities" : evFaces[i],
                                "endBound" : BoundingType.BLIND,
                                "depth" : definition.extrudeDepth
                            });

                    definition.boolMap.tools = qUnion([definition.boolMap.tools, qCreatedBy(id + i + "extrude1", EntityType.BODY)]);
                }
            }
            else if (definition.featureType == FeatureType.REVOLVE)
            {
                // Revolves the faces about the z axis of the mate connector.
                const axisCsys = evMateConnector(context, {
                            "mateConnector" : definition.revolveAxis
                        });

                var sign = definition.revolveOppositeDir ? -1 : 1;

                // A negative angle is turned into a positive angle about the flipped axis.
                if (definition.revolveAngle < 0)
                {
                    definition.revolveAngle = abs(definition.revolveAngle);
                    sign = sign * -1;
                }

                definition.revolveEntitites = qUnion([definition.revolveEntitites, QFinderFunction(context, definition, suffixRevolve)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.revolveEntitites]);

                opRevolve(context, id + "revolve1", {
                            "entities" : definition.revolveEntitites,
                            "axis" : line(axisCsys.origin, axisCsys.zAxis * sign),
                            "angleForward" : definition.revolveAngle
                        });

                definition.boolMap.tools = qCreatedBy(id + "revolve1", EntityType.BODY);
            }
            else if (definition.featureType == FeatureType.SWEEP)
            {
                // Sweeps the profile along the path.
                definition.sweepProfile = qUnion([definition.sweepProfile, QFinderFunction(context, definition, suffixSweepProfile)]);
                definition.sweepPath = qUnion([definition.sweepPath, QFinderFunction(context, definition, suffixSweepPath)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.sweepProfile, definition.sweepPath]);

                opSweep(context, id + "sweep1", {
                            "profiles" : definition.sweepProfile,
                            "path" : definition.sweepPath,
                            "keepProfileOrientation" : definition.sweepKeepProfileOrientation,
                            "lockFaces" : definition.sweepLockFaces
                        });

                definition.boolMap.tools = qCreatedBy(id + "sweep1", EntityType.BODY);
            }
            else if (definition.featureType == FeatureType.MIRROR)
            {
                // Mirrors the entities across a plane.
                definition = logicMirror(context, id, definition);
            }
            else if (definition.featureType == FeatureType.TRANSFORM)
            {
                // Moves or copies the bodies from one mate connector to one or more others.
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.transformEntities, definition.transformFrom, definition.transformTo, QFinderFunction(context, definition, suffixTransformB), QFinderFunction(context, definition, suffixTransformC)]);

                const from = evMateConnector(context, {
                                "mateConnector" : !definition["queryFinder" ~ suffixTransformB] ? definition.transformFrom : QFinderFunction(context, definition, suffixTransformB)
                            })->plane();

                // Create transforms.
                var transforms = [];
                var names = [];
                var count = 0;
                const evMates = evaluateQuery(context, !definition["queryFinder" ~ suffixTransformC] ? definition.transformTo : QFinderFunction(context, definition, suffixTransformC));

                for (var i = 0; i < size(evMates); i += 1)
                {
                    const to = evMateConnector(context, {
                                    "mateConnector" : evMates[i]
                                })->plane();

                    const myTransform = transform(from, to);
                    transforms = append(transforms, myTransform);
                    names = append(names, "Copy" ~ i);
                }

                var transformEntities = definition.transformEntities;
                transformEntities = qUnion([transformEntities, QFinderFunction(context, definition, suffixTransformA)]);

                // Copies in place first so that the original is kept.
                if (definition.transformCopyPart && size(transforms) <= 1)
                {
                    opPattern(context, id + "patternTransform", {
                                "entities" : transformEntities,
                                "transforms" : [transform(XY_PLANE, XY_PLANE)],
                                "instanceNames" : ["Copy"]
                            });

                    transformEntities = qCreatedBy(id + "patternTransform", EntityType.BODY);
                }

                // Transforms once for a single destination, otherwise patterns to each one.
                if (size(transforms) <= 1)
                {
                    opTransform(context, id + "transformTransform", {
                                "bodies" : transformEntities,
                                "transform" : transforms[0]
                            });
                }
                else
                {
                    opPattern(context, id + "patternTransformTo", {
                                "entities" : transformEntities,
                                "transforms" : transforms,
                                "instanceNames" : names
                            });
                }

                definition.boolMap.tools = transformEntities;
            }
            else if (definition.featureType == FeatureType.BOOLEAN)
            {
                // Uses the selected bodies as boolean tools.
                definition.boolTools = qUnion([definition.boolTools, QFinderFunction(context, definition, suffixBooleanA)]);
                definition.boolMap.tools = definition.boolTools;

                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.boolTools, definition.boolMap.tools]);

                if (definition.boolType == BoolType.NEW)
                {
                    // opPattern(context, id + "patternBool", {
                    //             "entities" : definition.boolTools,
                    //             "transforms" : [transform(XY_PLANE, XY_PLANE)],
                    //             "instanceNames" : ["Copy"]
                    //         });
                }
            }
            else if (definition.featureType == FeatureType.FILLET)
            {
                // Fillets the selected edges and faces.
                definition.filletEntities = qUnion([definition.filletEntities, QFinderFunction(context, definition, suffixFillet)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.filletEntities]);

                opFillet(context, id + "fillet1", {
                            "entities" : definition.filletEntities,
                            "radius" : definition.filletRadius,
                            "tangentPropagation" : definition.filletTangentPropagation,
                            "allowEdgeOverflow" : definition.filletAllowEdgeOverflow,
                            "smoothCorners" : definition.filletSmoothCorners
                        });
            }
            else if (definition.featureType == FeatureType.DELETE_PART)
            {
                // Deletes the selected bodies, including the composite parts that contain them.
                var toDelete = definition.deleteEntities;
                toDelete = qUnion([toDelete, qOwnerBody(QFinderFunction(context, definition, suffixDeletePart))]);

                toDelete = qUnion([toDelete, qContainedInCompositeParts(definition.deleteEntities)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, toDelete]);

                opDeleteBodies(context, id + "deleteBodiesPart", {
                            "entities" : toDelete
                        });
            }
            else if (definition.featureType == FeatureType.DELETE_FACE)
            {
                // Deletes the selected faces.
                definition.deleteFaceEntities = qUnion([definition.deleteFaceEntities, QFinderFunction(context, definition, suffixDeleteFace)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.deleteFaceEntities]);

                opDeleteFace(context, id + "deleteFace", {
                            "deleteFaces" : definition.deleteFaceEntities,
                            "includeFillet" : definition.includeFillet,
                            "capVoid" : definition.capVoid,
                            "leaveOpen" : definition.leaveOpen
                        });
            }
            else if (definition.featureType == FeatureType.MOVE_FACE)
            {
                // Moves faces by offset, translation or rotation.
                definition.moveFaceEntities = qUnion([definition.moveFaceEntities, QFinderFunction(context, definition, suffixMoveFace)]);
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.moveFaceEntities]);

                var axisLine = undefined;
                if (definition.moveFaceType == MoveFaceType.ROTATE)
                {
                    axisLine = evAxis(context, {
                                "axis" : definition.moveFaceAxis
                            });
                }

                // Measure up to entity.
                if (!isQueryEmpty(context, definition.moveFaceUpToMate))
                {
                    const mateCSys = evMateConnector(context, {
                                "mateConnector" : definition.moveFaceUpToMate
                            });

                    const face = qNthElement(definition.moveFaceEntities, 0);
                    const facePlane = evFaceTangentPlane(context, {
                                "face" : face,
                                "parameter" : vector(0.5, 0.5)
                            });

                    const localVector = worldToPlane3D(facePlane, mateCSys.origin);
                    const sign = localVector[2] < 0 ? -1 : 1;

                    if (definition.moveFaceType != MoveFaceType.ROTATE)
                    {
                        var distance = evDistance(context, {
                                    "side0" : face,
                                    "side1" : mateCSys.origin
                                }).distance;

                        definition.moveFaceDistance += distance * sign;
                    }
                    else // Rotation.
                    {
                        const dir1 = facePlane.origin - axisLine.origin;
                        const dir2 = mateCSys.origin - axisLine.origin;
                        const thisAngle = angleBetween(dir1, dir2, axisLine.direction);
                        const adjustmentAngle = sign < 0 ? 360 * degree : 0 * degree;
                        definition.moveFaceAngle += (thisAngle + adjustmentAngle);
                    }
                }

                // Offsets the faces, or builds a translation or rotation transform and moves them.
                if (definition.moveFaceType == MoveFaceType.OFFSET)
                {
                    opOffsetFace(context, id + "offsetFace1", {
                                "moveFaces" : definition.moveFaceEntities,
                                "offsetDistance" : definition.moveFaceDistance
                            });
                }
                else
                {
                    var thisTransform;

                    if (definition.moveFaceType == MoveFaceType.TRANSLATE)
                    {
                        debug(context, definition.moveFaceDirection, DebugColor.RED);

                        if (definition.moveFaceDirection is Query)
                        {
                            const direction = extractDirection(context, definition.movefaceDirection);
                            thisTransform = transform(direction * definition.moveFaceDistance);
                        }
                    }
                    else if (definition.moveFaceType == MoveFaceType.ROTATE)
                    {
                        thisTransform = rotationAround(axisLine, definition.moveFaceAngle);
                    }

                    opMoveFace(context, id + "moveFace1", {
                                "moveFaces" : definition.moveFaceEntities,
                                "transform" : thisTransform
                            });
                }


            }
            else if (definition.featureType == FeatureType.MATE_CONNECTOR)
            {
                // Adds a mate connector at each location.
                definition.mCLocations = qUnion([definition.mCLocations, QFinderFunction(context, definition, suffixMCLocations)]);
                const evMCLocations = evaluateQuery(context, definition.mCLocations);
                const qtyMC = size(evMCLocations);

                // Selections found by the query finder replace the manual selections.
                const qMCOwnerBody = QFinderFunction(context, definition, suffixMCOwnerBody);
                definition.mCOwnerBody = isQueryEmpty(context, qMCOwnerBody) ? definition.mCOwnerBody : qMCOwnerBody;

                const qPrimaryDirection = QFinderFunction(context, definition, suffixMCPrimaryAxis);
                definition.mCPrimaryAxis = isQueryEmpty(context, qPrimaryDirection) ? definition.mCPrimaryAxis : qPrimaryDirection;

                const qSecondaryDirection = QFinderFunction(context, definition, suffixMCSecondaryAxis);
                definition.mCSecondaryAxis = isQueryEmpty(context, qSecondaryDirection) ? definition.mCSecondaryAxis : qSecondaryDirection;

                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.mCLocations, definition.mCOwnerBody, definition.mCPrimaryAxis, definition.mCSecondaryAxis]);

                // Builds the axes of each new mate connector.
                for (var i = 0; i < qtyMC; i += 1)
                {
                    const thisMC = evMCLocations[i];
                    const thisCSys = evMateConnector(context, {
                                "mateConnector" : thisMC
                            });

                    var primary = definition.mCPrimaryAxis;
                    var secondary = definition.mCSecondaryAxis;

                    if (isQueryEmpty(context, primary))
                    {
                        primary = thisCSys.zAxis;
                    }
                    else
                    {
                        primary = extractDirection(context, primary);
                    }

                    if (!isQueryEmpty(context, secondary))
                    {
                        secondary = extractDirection(context, secondary);

                        // Force xDir to be perpendicular to mateNormal.
                        secondary = normalize(cross(primary,
                                cross(secondary, primary)));
                    }
                    else
                    {
                        secondary = thisCSys.xAxis;
                    }

                    if (definition.mCPrimaryOppositeDirection)
                    {
                        primary = -primary;
                    }

                    // Manually rotate the direction vector.
                    secondary = rotateAroundAxis(secondary, primary, definition.mCRotation);

                    opMateConnector(context, id + "mateConnectorMC" + i, {
                                "coordSystem" : coordSystem(thisCSys.origin, secondary, primary),
                                "owner" : definition.mCOwnerBody
                            });

                }
            }
            else if (definition.featureType == FeatureType.DERIVE)
            {
                // Instantiates the other part studio at the mate connector.
                definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.deriveLocation, QFinderFunction(context, definition, suffixDerive)]);

                const instantiator = newInstantiator(id + "inst", {});

                const toPlane = evMateConnector(context, {
                                "mateConnector" : !definition["queryFinder" ~ suffixDerive] ? definition.deriveLocation : QFinderFunction(context, definition, suffixDerive)
                            })->plane();
                const instance = addInstance(instantiator, definition.partStudio, { "configuration" : { definition.configName : definition.configValue }, "transform" : transform(XY_PLANE, toPlane) });

                instantiate(context, instantiator);

                const instantiatedBodies = qCreatedBy(id + "inst", EntityType.BODY);
                const instantiatedSolids = qBodyType(instantiatedBodies, BodyType.SOLID);
                const instantiatedFaces = qCreatedBy(id + "inst", EntityType.FACE);

                definition.boolMap.tools = qUnion([definition.boolMap.tools, instantiatedSolids]);
            }

            // Applies the boolean, part properties and pattern transform to the result.
            definition.boolMap.targets = qUnion([definition.targets, QFinderFunction(context, definition, suffixBooleanB)]);

            if (definition.boolType != BoolType.NEW &&
                definition.featureType != FeatureType.DELETE_PART)
                definition.boolMap.tools = boolFunction(context, id, definition, definition.boolMap.targets, definition.boolMap.tools);

            partPropertiesFunction(context, id, definition, definition.boolMap.tools);

            if (!isQueryEmpty(context, definition.queriesToTransform))
                transformResultIfNecessary(context, id, getRemainderPatternTransform(context, {
                                "references" : definition.queriesToTransform
                            }));
        }
    });

/**
 * Rotates a direction vector around an axis by an angle. Works for unitless direction vectors.
 *
 * @param v {Vector} : Direction to rotate.
 * @param axis {Vector} : Axis of rotation.
 * @param angle {angle} : Angle of rotation.
 *
 * @return {Vector} : The rotated direction.
 */
function rotateAroundAxis(v is Vector, axis is Vector, angle is ValueWithUnits) returns Vector
{
    var k = normalize(axis);
    if (norm(k) < 1e-9) // A degenerate axis means no rotation.
        return v;

    var c = cos(angle);
    var s = sin(angle);

    // Rodrigues' formula: v' = v*c + (k×v)*s + k*(k·v)*(1-c)
    return v * c + cross(k, v) * s + k * (dot(k, v) * (1 - c));
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the suppression settings parameters.
 *
 * @param definition {map} : Feature definition.
 */
export predicate logicPredicate(definition)
{
    annotation { "Group Name" : "Suppression settings", "Collapsed By Default" : true }
    {
        // Name and drive type parameters.
        annotation { "Name" : "Name", "Default" : "Extrude", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE, UIHint.VARIABLE_NAME] }
        definition.name is string;

        annotation { "Name" : "Operation type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.driveType is DriveType;

        // Logic parameters.
        if (definition.driveType == DriveType.EXPRESSION)
        {
            annotation { "Name" : "Logic statement", "Description" : "Can be logic statement resulting in true or false. Can be binary 1 or 0.", "Default" : "true" }
            isAnything(definition.logicStatement);
        }
        else if (definition.driveType == DriveType.SELECT_FEATURES)
        {
            annotation { "Name" : "Dependancies" }
            definition.featureList is FeatureList;

            annotation { "Name" : "Selection logic" }
            definition.selectionLogic is SelectionLogic;
        }

        annotation { "Name" : "Reverse logic" }
        definition.reverseLogic is boolean;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the part property parameters.
 *
 * @param definition {map} : Feature definition.
 */
export predicate partPropertiesPredicate(definition)
{
    annotation { "Group Name" : "Part properties", "Collapsed By Default" : true }
    {
        // Name parameters.
        annotation { "Name" : "Part name" }
        definition.partNameBool is boolean;

        if (definition.partNameBool)
        {
            annotation { "Name" : "Part name", "Default" : "\"myPartName\"", "Description" : "Try placing your text within quotations  \"myPartName\"." }
            isAnything(definition.partName);
        }

        // Part number parameters.
        annotation { "Name" : "Part number" }
        definition.partNumberBool is boolean;

        if (definition.partNumberBool)
        {
            annotation { "Name" : "Part number", "Default" : "\"myPartNumber\"", "Description" : "Try placing your text within quotations  \"myPartName\"." }
            isAnything(definition.partNumber);
        }

        // Release and BOM parameters.
        annotation { "Name" : "Not revision managed" }
        definition.notRevisionManaged is boolean;

        annotation { "Name" : "Exclude from BOM" }
        definition.excludeFromBom is boolean;
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the name, part number, revision and BOM properties of the resulting entities.
 *
 * @param definition {map} : Feature definition.
 * @param entities {query} : Bodies to set the properties on.
 */
export function partPropertiesFunction(context is Context, id is Id, definition, entities)
{
    // Sets the part name.
    if (definition.partNameBool && !isUndefinedOrEmptyString(definition.partName))
    {
        setProperty(context, {
                    "entities" : entities,
                    "propertyType" : PropertyType.NAME,
                    "value" : toString(definition.partName)
                });
    }

    // Sets the part number.
    if (definition.partNameBool && !isUndefinedOrEmptyString(definition.partNumber))
    {
        setProperty(context, {
                    "entities" : entities,
                    "propertyType" : PropertyType.PART_NUMBER,
                    "value" : toString(definition.partNumber)
                });
    }

    // Sets "Not revision managed".
    if (definition.notRevisionManaged)
    {
        setProperty(context, {
                    "entities" : entities,
                    "propertyType" : PropertyType.CUSTOM,
                    "customPropertyId" : "57f3fb8efa3416c06701d61d",
                    "value" : "true"
                });
    }

    // Sets "Exclude from BOM".
    if (definition.excludeFromBom)
    {
        setProperty(context, {
                    "entities" : entities,
                    "propertyType" : PropertyType.EXCLUDE_FROM_BOM,
                    "value" : definition.excludeFromBom
                });
    }
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Defines the boolean operation parameters.
 *
 * @param definition {map} : Feature definition.
 */
export predicate boolPredicate(definition)
{
    // Merge parameters.
    if (definition.boolType != BoolType.NEW)
    {
        annotation { "Name" : "Merge with all" }
        definition.mergeWithAll is boolean;
    }

    if (definition.boolType == BoolType.SUBTRACT || definition.boolType == BoolType.Intersect)
    {
        annotation { "Name" : "Keep tools" }
        definition.keepTools is boolean;
    }

    if (definition.boolType != BoolType.NEW && !definition.mergeWithAll)
    {
        annotation { "Name" : "Targets", "Filter" : EntityType.BODY }
        definition.targets is Query;

        QFinderPredicate(definition, suffixBooleanB, "Targets");
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Performs the selected boolean operation between the tools and the targets.
 *
 * @param definition {map} : Feature definition.
 * @param targets {query} : Bodies to merge with.
 * @param tools {query} : Bodies created or selected by the sub feature.
 *
 * @return {query} : Bodies created by the boolean operation.
 */
export function boolFunction(context is Context, id is Id, definition, targets, tools) returns Query
{
    var boolOpType;

    // Picks the operation and adds all other solids when merging with all.
    if (definition.boolType == BoolType.ADD)
    {
        if (definition.mergeWithAll)
            targets = qUnion([targets, qAllNonMeshSolidBodies()]);

        boolOpType = BooleanOperationType.UNION;
        tools = qUnion([targets, tools]);
        definition.keepTools = false;
    }
    else if (definition.boolType == BoolType.SUBTRACT)
    {
        if (definition.mergeWithAll)
            targets = qUnion([targets, qSubtraction(qAllNonMeshSolidBodies(), tools)]);

        boolOpType = BooleanOperationType.SUBTRACTION;
    }
    else if (definition.boolType == BoolType.Intersect)
    {
        if (definition.mergeWithAll)
            targets = qUnion([targets, qSubtraction(qAllNonMeshSolidBodies(), tools)]);

        boolOpType = BooleanOperationType.SUBTRACT_COMPLEMENT;
    }

    // Performs the boolean.
    opBoolean(context, id + "boolean1", {
                "tools" : tools,
                "targets" : targets,
                "operationType" : boolOpType,
                "keepTools" : definition.keepTools
            });

    return qCreatedBy(id + "boolean1", EntityType.BODY);
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns whether the sub feature should run, from the logic statement or the selected features.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {boolean} : True if the sub feature should run.
 */
export function logicCheck(context is Context, id is Id, definition) returns boolean
{
    var toReturn;

    // Reads the logic statement, which is a boolean or a 1.
    if (definition.driveType == DriveType.EXPRESSION)
    {
        if (definition.logicStatement is boolean)
        {
            toReturn = definition.logicStatement;
        }
        else
        {
            toReturn = definition.logicStatement == 1;
        }
    }
    else if (definition.driveType == DriveType.SELECT_FEATURES) // Returns false if any features did not return a query.
    {

        // const fList = featureList(definition.featureList);
        // const fValues = valuesSortedById(context, fList);

        // All parts created by features
        // debug(context, qCreatedBy(fList), DebugColor.RED);

        // Array of sub feature function id's
        // debug(context, fValues, DebugColor.RED);

        // Counts the features in the list that do and do not return geometry.
        var countEmpty = 0;
        var countFull = 0;
        const listSize = definition.featureList->size();

        for (var feature in definition.featureList)
        {
            const noQuery = evaluateQuery(context, qCreatedBy(feature.key))->size() == 0;

            if (noQuery)
            {
                countEmpty += 1;

                reportFeatureInfo(context, id, "Dependancies only work with features that create geometry like: Extrude, Sketch, Boolean, etc...");
            }
            else
            {
                countFull += 1;
            }
        }

        // Applies the selection logic to the counts.
        if (definition.selectionLogic == SelectionLogic.IF_ALL_ARE_TRUE)
        {
            toReturn = listSize == countFull;
        }
        else if (definition.selectionLogic == SelectionLogic.IF_ONE_IS_TRUE)
        {
            toReturn = countFull > 0;
        }
        else if (definition.selectionLogic == SelectionLogic.IF_ALL_ARE_FALSE)
        {
            toReturn = listSize == countEmpty;
        }
        else if (definition.selectionLogic == SelectionLogic.IF_ONE_IS_FALSE)
        {
            toReturn = countEmpty > 0;
        }
    }

    // Reverses the result if requested.
    return definition.reverseLogic ? !toReturn : toReturn;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Mirrors the selected entities across a mate connector or planar face.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The definition with the mirrored bodies set as boolean tools.
 */
function logicMirror(context is Context, id is Id, definition)
{
    // Uses the mate connector plane if one is selected, otherwise the plane of the face.
    const mateConnectorCSys = try silent(evMateConnector(context, { "mateConnector" : definition.mirrorPlane }));

    var planeResult;
    if (mateConnectorCSys != undefined)
    {
        planeResult = plane(mateConnectorCSys);
    }
    else
    {
        definition.mirrorPlane = qGeometry(definition.mirrorPlane, GeometryType.PLANE);
        planeResult = try(evPlane(context, { "face" : definition.mirrorPlane }));
    }

    if (planeResult == undefined)
        throw regenError(ErrorStringEnum.MIRROR_NO_PLANE, ["mirrorPlane"]);

    definition.mirrorPlaneCalculated = planeResult;
    const transform = mirrorAcross(planeResult);

    // Adds the query finder results to the selection.
    definition.mirrorEntities = qUnion([definition.mirrorEntities, QFinderFunction(context, definition, suffixMirror)]);
    definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.mirrorEntities]);
    definition.queriesToTransform = qUnion([definition.queriesToTransform, definition.mirrorPlane]);

    // Patterns a mirrored copy and deletes the original if requested.
    opPattern(context, id + "pattern1", {
                "entities" : definition.mirrorEntities,
                "transforms" : [mirrorAcross(planeResult)],
                "instanceNames" : ["Copy"]
            });

    if (definition.mirrorDeleteOriginal)
    {
        opDeleteBodies(context, id + "deleteBodiesMirrorOriginal", {
                    "entities" : definition.mirrorEntities
                });
    }

    definition.boolMap.tools = qCreatedBy(id + "pattern1", EntityType.BODY);

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the query finder visibility and default values for every selection of the feature.
 *
 * @param definition {map} : Current definition.
 * @param oldDefinition {map} : Definition before the change.
 *
 * @return {map} : The updated definition.
 */
function setQFinderDefaults(context is Context, definition is map, oldDefinition is map)
{
    // Extrude.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixExtrude);

    // Revolve.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixRevolve);

    // Sweep Profile.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixSweepProfile);

    // Sweep Path.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : false,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : true,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixSweepPath);

    // Mirror.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : true,
                "vertices" : false,
                "edges" : false,
                "surfaces" : true,
                "faces" : false,
                "solids" : true,
                "composites" : true,
                "mateConnectors" : true
            }, suffixMirror);

    // Transform A.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : true,
                "showSolids" : true,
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
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixTransformA);

    // Transform B.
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
            }, suffixTransformB);

    // Transform C.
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
            }, suffixTransformC);

    // Boolean A.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : false,
                "showMateConnectors" : false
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
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixBooleanA);

    // Boolean B.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : false,
                "showMateConnectors" : false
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
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixBooleanB);

    // Fillet.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : true,
                "surfaces" : false,
                "faces" : false,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixFillet);

    // Delete Part.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : true,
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
                "solids" : true,
                "composites" : false,
                "mateConnectors" : false
            }, suffixDeletePart);

    // Delete Face.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixDeleteFace);

    // Move Face.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : false,
                "vertices" : false,
                "edges" : false,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : false
            }, suffixMoveFace);

    // MC Locations.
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
            }, suffixMCLocations);

    // MC Owner body.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : false,
                "showIncludeSketchEntities" : false,
                "showWires" : true,
                "showVertices" : false,
                "showEdges" : false,
                "showSurfaces" : true,
                "showFaces" : false,
                "showSolids" : true,
                "showComposites" : true,
                "showMateConnectors" : false
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : false,
                "includeSketchEntities" : false,
                "wires" : true,
                "vertices" : false,
                "edges" : false,
                "surfaces" : true,
                "faces" : false,
                "solids" : true,
                "composites" : true,
                "mateConnectors" : true
            }, suffixMCOwnerBody);

    // MC Primary direction.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : true,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : true,
                "includeSketchEntities" : true,
                "wires" : false,
                "vertices" : false,
                "edges" : true,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : true
            }, suffixMCPrimaryAxis);

    // MC Secondary direction.
    definition = QFinderSetDefaultsAndVisibility(context, definition, oldDefinition, {
                "showExclude" : true,
                "showIncludeConstructionEntities" : true,
                "showIncludeSketchEntities" : true,
                "showWires" : false,
                "showVertices" : false,
                "showEdges" : true,
                "showSurfaces" : false,
                "showFaces" : true,
                "showSolids" : false,
                "showComposites" : false,
                "showMateConnectors" : true
            }, {
                "queryFinder" : false,
                "searchType" : SearchType.ATTRIBUTE,
                "includeConstructionEntities" : true,
                "includeSketchEntities" : true,
                "wires" : false,
                "vertices" : false,
                "edges" : true,
                "surfaces" : false,
                "faces" : true,
                "solids" : false,
                "composites" : false,
                "mateConnectors" : true
            }, suffixMCSecondaryAxis);

    // Derive.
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
            }, suffixDerive);

    return definition;
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Applies the CADSharp URL editing logic and resets the query finder defaults and name when the feature type changes.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has specified.
 *
 * @return {map} : Returns the updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    if (oldDefinition.featureType != definition.featureType)
    {
        definition = setQFinderDefaults(context, definition, oldDefinition); // Heavy operation, should only run if feature type is changed.
        definition.name = FEATURE_NAMES_MAP[definition.featureType];
    }

    return definition;
}




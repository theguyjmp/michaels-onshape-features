
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1605;
import(path : "onshape/std/geometry.fs", version : "1605.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports the feature's icon.
icon::import(path : "2b5dace4796ab224d32d528e", version : "296e72da315ade26112b660f");
// icon::import(path : "f411903cd26b998e927296aa", version : "8c738b9f1b9ddab6a8fc205f");

// Imports functions for this feature studio.
export import(path : "c7c08274a0d273b9a5f5b47d/4004933772e36896e90f39bc/f0868abba1da15c8f6e98137", version : "f8c4144ba783d32765d1f0c7");
export import(path : "c7c08274a0d273b9a5f5b47d/9cc283975b51cc46c93878d1/dac5baeb73168dedecff52b9", version : "44ded57474bda15f5b3c3fbd");

// Do not update this function.
export import(path : "c7c08274a0d273b9a5f5b47d/98eb6173a5b1884ad999fb26/d52fc39f16fccc0799e50f5c", version : "9cb62f743bcf09b2a3020f32");

annotation {
        "Feature Type Name" : "Drawer Slides",
        "Editing Logic Function" : "editLogic",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Places drawer slides and corresponding holes. <br>",
    }
export const slides = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Cabinet parameters.
        annotation { "Name" : "Inside (Left)", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
        definition.cabinetSideLeft is Query;

        annotation { "Name" : "Inside (Right)", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
        definition.cabinetSideRight is Query;

        annotation { "Name" : "Bottom entity", "Filter" : EntityType.FACE || EntityType.VERTEX || EntityType.EDGE, "MaxNumberOfPicks" : 1 }
        definition.boundaryBottom is Query;

        // Slide parameters.
        annotation { "Group Name" : "Select slide", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Same studio", "Default" : false }
            definition.sameStudioBoolean is boolean;

            if (definition.sameStudioBoolean)
            {
                annotation { "Name" : "Same studio hinge", "Filter" : EntityType.BODY }
                definition.sameStudioProfile is Query;

                annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.sameStudioProfileOriginMate is Query;
            }
            else
            {
                annotation { "Name" : "Other studio slide" }
                definition.otherStudioProfileDef is PartStudioData;

                annotation { "Name" : "Offset (In / Out)" }
                isLength(definition.otherStudioOffsetX, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                annotation { "Name" : "Offset (Up / Down)" }
                isLength(definition.otherStudioOffsetY, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                annotation { "Name" : "Offset (Right / Left)" }
                isLength(definition.otherStudioOffsetZ, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
            }
        }

        annotation { "Group Name" : "Suppress by logic", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Suppress by logic (1 or 0)" }
            isReal(definition.suppressed, { (unitless) : [0, 1, 1] } as RealBoundSpec);

            annotation { "Name" : "Reverse logic", "Default" : false, "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.DISPLAY_SHORT] }
            definition.reverseLogic is boolean;

            annotation { "Name" : "Status", "Default" : "Status: Unsuppressed", "UIHint" : [UIHint.READ_ONLY, UIHint.DISPLAY_SHORT] }
            definition.status is string;
        }
        
        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        if (!suppressByLogicFunctionPascoe(id, context, definition).bool)
        {
            var transformPlanesArray = [];

            // Builds the placement plane from the left face and the bottom entity.
            const face = definition.cabinetSideLeft;
            var topPlane = evFaceTangentPlane(context, {
                    "face" : face,
                    "parameter" : vector(0, 1)
                });


            var measurePlane = plane(topPlane.origin, yAxis(topPlane), topPlane.normal);

            const topStartDistance = evDistance(context, {
                            "side0" : measurePlane,
                            "side1" : definition.boundaryBottom
                        }).distance;

            // Finds the mirror plane halfway between the two sides.
            const halfWidth = measuringFunctionPascoe(id, context, 1, qUnion([definition.cabinetSideLeft, definition.cabinetSideRight]), false) / 2;
            topPlane = plane(planeToWorld3D(topPlane) * vector(0 * inch, -topStartDistance, 0 * inch), topPlane.normal, topPlane.x);
            var mirrorPlane = plane(planeToWorld3D(topPlane) * vector(0 * inch, 0 * inch, halfWidth), topPlane.normal, topPlane.x);


            const p1 = plane(planeToWorld3D(topPlane) * vector(definition.otherStudioOffsetX, definition.otherStudioOffsetY, definition.otherStudioOffsetZ), topPlane.normal, topPlane.x);
            // const startPlane = plane(planeToWorld3D(topPlane) * vector(definition.otherStudioOffsetX, 0 * inch, definition.otherStudioOffsetZ), topPlane.normal, topPlane.x);

            transformPlanesArray = append(transformPlanesArray, p1);

            // Derives the slide parts onto the placement plane.
            var toDelete = 0;
            const otherStudioOrigin = coordSystem(WORLD_ORIGIN, XY_PLANE.x, -XZ_PLANE.normal);

            const derivedParts = deriveFunctionPascoe(id, context,
                definition.sameStudioBoolean,
                definition.sameStudioProfile,
                definition.sameStudioProfileOriginMate,
                otherStudioOrigin,
                definition.otherStudioProfileDef,
                0 * inch, // definition.otherStudioOffsetX,
                0 * inch, // definition.otherStudioOffsetY,
                0 * inch, // definition.otherStudioOffsetZ,
                false, // definition.oppositeDirectionMateAxis,
                AxisType.PLUS_X, // definition.secondaryAxisType,
                transformPlanesArray,
                1);

            var parts = qBodyType(derivedParts, BodyType.SOLID);
            toDelete = qSubtraction(derivedParts, parts);

            // Mirror
            var mirroredParts = qNothing();

            // Copies the parts, then mirrors the originals to the other side.
            // Copy parts.
            opPattern(context, id + "patternCopy", {
                        "entities" : parts,
                        "transforms" : [transform(XY_PLANE, XY_PLANE)],
                        "instanceNames" : ["Mirrorred"]
                    });

            mirroredParts = qCreatedBy(id + "patternCopy", EntityType.BODY);


            opTransform(context, id + "transform1", {
                        "bodies" : parts,
                        "transform" : mirrorAcross(mirrorPlane)
                    });

            parts = qUnion([parts, mirroredParts]);


            // Subtracts the slides from all other solid parts.
            opBoolean(context, id + "boolean1", {
                        "tools" : parts,
                        "targets" : qSubtraction(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), parts), // qOwnerBody(face),
                        "operationType" : BooleanOperationType.SUBTRACTION,
                        "keepTools" : true
                    });

            // Deletes the derived bodies that are not solids.
            if (toDelete != 0 && !definition.sameStudioBoolean)
            {
                try silent
                {
                    opDeleteBodies(context, id + "Spring_Cleaning", {
                                "entities" : toDelete
                            });
                }
            }
        }

    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Applies the CADSharp URL editing logic and updates the suppression status text.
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

    definition.status = suppressByLogicFunctionPascoe(id, context, definition).status;

    return definition;
}

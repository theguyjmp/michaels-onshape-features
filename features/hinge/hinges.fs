
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1605;
import(path : "onshape/std/geometry.fs", version : "1605.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports the feature icon and functions for this feature studio.
icon::import(path : "ecf580c1ec73f41d8671a74f", version : "e75835d906edaaa578943a86");
export import(path : "c7c08274a0d273b9a5f5b47d/4004933772e36896e90f39bc/f0868abba1da15c8f6e98137", version : "f8c4144ba783d32765d1f0c7");
export import(path : "c7c08274a0d273b9a5f5b47d/9cc283975b51cc46c93878d1/dac5baeb73168dedecff52b9", version : "44ded57474bda15f5b3c3fbd");

// Do not update this function.
export import(path : "c7c08274a0d273b9a5f5b47d/98eb6173a5b1884ad999fb26/d52fc39f16fccc0799e50f5c", version : "9cb62f743bcf09b2a3020f32");

// Number of hinges for each quantity option.
const HINGE_QTY_MAP = {
        HingeQty.ONE : 1,
        HingeQty.TWO : 2,
        HingeQty.THREE : 3,
        HingeQty.FOUR : 4,
        HingeQty.FIVE : 5,
        HingeQty.SIX : 6,
        HingeQty.SEVEN : 7,
        HingeQty.EIGHT : 8,
    };

/**
 * Enum for the hinge input type.
 *
 * @value STANDARD : Hinges placed from a door side face.
 * @value CABINET : Hinges placed from the inside faces of a cabinet.
 */
export enum InputType
{
    annotation { "Name" : "Standard" }
    STANDARD,
    annotation { "Name" : "Cabinet" }
    CABINET
}

/**
 * Enum for the cabinet side that gets hinges.
 *
 * @value LEFT : Left.
 * @value DOUBLE : Both sides.
 * @value RIGHT : Right.
 */
export enum Location
{
    annotation { "Name" : "Left" }
    LEFT,
    annotation { "Name" : "Double" }
    DOUBLE,
    annotation { "Name" : "Right" }
    RIGHT
}

/**
 * Enum for the quantity of hinges.
 *
 * @value ONE : 1.
 * @value TWO : 2.
 * @value THREE : 3.
 * @value FOUR : 4.
 * @value FIVE : 5.
 * @value SIX : 6.
 * @value SEVEN : 7.
 * @value EIGHT : 8.
 */
export enum HingeQty
{
    annotation { "Name" : "1" }
    ONE,
    annotation { "Name" : "2" }
    TWO,
    annotation { "Name" : "3" }
    THREE,
    annotation { "Name" : "4" }
    FOUR,
    annotation { "Name" : "5" }
    FIVE,
    annotation { "Name" : "6" }
    SIX,
    annotation { "Name" : "7" }
    SEVEN,
    annotation { "Name" : "8" }
    EIGHT
}

annotation {
        "Feature Type Name" : "Hinges",
        "Editing Logic Function" : "editLogic",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Creates hinges and corresponding holes. <br>", 
    }
export const hinges = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Input type parameters.
        annotation { "Name" : "Type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.inputType is InputType;

        if (definition.inputType == InputType.STANDARD)
        {
            annotation { "Name" : "Door side", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            definition.doorSide is Query;
        }
        else
        {
            annotation { "Name" : "Inside (Left)", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            definition.cabinetSideLeft is Query;

            annotation { "Name" : "Inside (Right)", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            definition.cabinetSideRight is Query;

            annotation { "Name" : "Top entity", "Filter" : EntityType.FACE || EntityType.VERTEX || EntityType.EDGE, "MaxNumberOfPicks" : 1 }
            definition.boundaryTop is Query;

            annotation { "Name" : "Bottom entity", "Filter" : EntityType.FACE || EntityType.VERTEX || EntityType.EDGE, "MaxNumberOfPicks" : 1 }
            definition.boundaryBottom is Query;
        }

        // Placement parameters.
        if (definition.inputType == InputType.CABINET)
        {
            annotation { "Name" : "Location", "Default" : Location.DOUBLE, "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.location is Location;
        }
        else
        {
            annotation { "Name" : "Hinge direction", "UIHint" : UIHint.OPPOSITE_DIRECTION, "Default" : false }
            definition.hingeDirection is boolean;
        }

        // Hinge profile parameters.
        annotation { "Group Name" : "Select hinge", "Collapsed By Default" : false }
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
                annotation { "Name" : "Other studio hinge" }
                definition.otherStudioProfileDef is PartStudioData;

                annotation { "Name" : "Offset x" }
                isLength(definition.otherStudioOffsetX, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                annotation { "Name" : "Offset y" }
                isLength(definition.otherStudioOffsetY, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                annotation { "Name" : "Offset z" }
                isLength(definition.otherStudioOffsetZ, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
            }
        }

        // Quantity and spacing parameters.
        annotation { "Name" : "Hinge qty", "Default" : HingeQty.TWO, "UIHint" : UIHint.SHOW_LABEL }
        definition.hingeQty is HingeQty;

        annotation { "Name" : "Equally spaced", "Default" : true }
        definition.equallySpaced is boolean;

        annotation { "Name" : "Hinge 1 from top" }
        isLength(definition.h1, { (inch) : [-1e5, 3, 1e5] } as LengthBoundSpec);

        if (definition.equallySpaced)
        {
            if (definition.inputType == InputType.STANDARD)
            {
                annotation { "Name" : "Bottom hinge from top" }
                isLength(definition.hBottom, { (inch) : [-1e5, 3, 1e5] } as LengthBoundSpec);
            }
            else
            {
                annotation { "Name" : "Bottom hinge from bottom" }
                isLength(definition.reference2, { (inch) : [-1e5, 3, 1e5] } as LengthBoundSpec);
            }
        }
        else
        {
            if (definition.hingeQty == HingeQty.TWO || definition.hingeQty == HingeQty.THREE || definition.hingeQty == HingeQty.FOUR || definition.hingeQty == HingeQty.FIVE || definition.hingeQty == HingeQty.SIX || definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
            {
                annotation { "Name" : "Hinge 2 from top" }
                isLength(definition.h2, { (inch) : [-1e5, 12, 1e5] } as LengthBoundSpec);

                if (definition.hingeQty == HingeQty.THREE || definition.hingeQty == HingeQty.FOUR || definition.hingeQty == HingeQty.FIVE || definition.hingeQty == HingeQty.SIX || definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
                {
                    annotation { "Name" : "Hinge 3 from top" }
                    isLength(definition.h3, { (inch) : [-1e5, 18, 1e5] } as LengthBoundSpec);

                    if (definition.hingeQty == HingeQty.FOUR || definition.hingeQty == HingeQty.FIVE || definition.hingeQty == HingeQty.SIX || definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
                    {
                        annotation { "Name" : "Hinge 4 from top" }
                        isLength(definition.h4, { (inch) : [-1e5, 24, 1e5] } as LengthBoundSpec);

                        if (definition.hingeQty == HingeQty.FIVE || definition.hingeQty == HingeQty.SIX || definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
                        {
                            annotation { "Name" : "Hinge 5 from top" }
                            isLength(definition.h5, { (inch) : [-1e5, 30, 1e5] } as LengthBoundSpec);

                            if (definition.hingeQty == HingeQty.SIX || definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
                            {
                                annotation { "Name" : "Hinge 6 from top" }
                                isLength(definition.h6, { (inch) : [-1e5, 36, 1e5] } as LengthBoundSpec);
                                if (definition.hingeQty == HingeQty.SEVEN || definition.hingeQty == HingeQty.EIGHT)
                                {
                                    annotation { "Name" : "Hinge 7 from top" }
                                    isLength(definition.h7, { (inch) : [-1e5, 42, 1e5] } as LengthBoundSpec);

                                    if (definition.hingeQty == HingeQty.EIGHT)
                                    {
                                        annotation { "Name" : "Hinge 8 from top" }
                                        isLength(definition.h8, { (inch) : [-1e5, 48, 1e5] } as LengthBoundSpec);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // Suppression parameters.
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
        // Skips the whole feature when suppressed by logic.
        if (!suppressByLogicFunctionPascoe(id, context, definition).bool)
        {
            var transformPlanesArray = [];

            // Finds the top corner and top middle of the reference face.
            const face = definition.inputType == InputType.STANDARD ? definition.doorSide : definition.cabinetSideLeft;
            var topPlane = evFaceTangentPlane(context, {
                    "face" : face,
                    "parameter" : vector(0, 1)
                });
            const topMid = evFaceTangentPlane(context, {
                        "face" : face,
                        "parameter" : vector(.5, 1)
                    });

            // Sets the distances of the top and bottom hinges.
            var hTop = definition.h1;
            var hBottom = definition.inputType == InputType.STANDARD ? definition.hBottom : 0 * inch;
            var startingTop = 0 * inch;
            var startingBottom = 0 * inch;
            var mirrorPlane = plane(topMid.origin, topMid.x, yAxis(topMid));

            // A cabinet is measured between its top and bottom entities and mirrored about its middle.
            if (definition.inputType == InputType.CABINET)
            {   
                var measurePlane = plane(topPlane.origin, yAxis(topPlane), topPlane.normal);

                const topStartDistance = evDistance(context, {
                                "side0" : measurePlane,
                                "side1" : definition.boundaryTop
                            }).distance;
                
                const halfWidth = measuringFunctionPascoe(id, context, 1, qUnion([definition.cabinetSideLeft, definition.cabinetSideRight]), false)/2;
                topPlane = plane(planeToWorld3D(topPlane) * vector(0 * inch, -topStartDistance, 0 * inch), topPlane.normal, topPlane.x);
                mirrorPlane = plane(planeToWorld3D(topPlane) * vector(0 * inch, 0 * inch, halfWidth), topPlane.normal, topPlane.x);
                measurePlane = plane(topPlane.origin, yAxis(topPlane), topPlane.normal);

                const bottomStartDistance = evDistance(context, {
                                "side0" : measurePlane,
                                "side1" : definition.boundaryBottom
                            }).distance;

                hBottom = bottomStartDistance - definition.reference2;
            }
            
            // Creates the plane of the first hinge and the plane that the other hinges are measured from.
            const p1 = plane(planeToWorld3D(topPlane) * vector(definition.otherStudioOffsetX, -hTop + definition.otherStudioOffsetY, definition.otherStudioOffsetZ), topPlane.normal, topPlane.x);
            const startPlane = plane(planeToWorld3D(topPlane) * vector(definition.otherStudioOffsetX, 0 * inch, definition.otherStudioOffsetZ), topPlane.normal, topPlane.x);

            transformPlanesArray = append(transformPlanesArray, p1);

            // Creates a plane for each remaining hinge.
            if (definition.hingeQty != HingeQty.ONE)
            {
                if (definition.equallySpaced)
                {
                    var total = hBottom - hTop;
                    const spacing = total / (HINGE_QTY_MAP[definition.hingeQty] - 1);

                    for (var i = 0; i < HINGE_QTY_MAP[definition.hingeQty]; i += 1)
                    {
                        const p = plane(planeToWorld3D(p1) * vector(0 * inch, -spacing * i, 0 * inch), p1.normal, p1.x);
                        transformPlanesArray = append(transformPlanesArray, p);
                    }
                }
                else
                {
                    const p2 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h2, 0 * inch), p1.normal, p1.x);
                    transformPlanesArray = append(transformPlanesArray, p2);

                    if (HINGE_QTY_MAP[definition.hingeQty] > 2)
                    {
                        const p3 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h3, 0 * inch), p1.normal, p1.x);
                        transformPlanesArray = append(transformPlanesArray, p3);

                        if (HINGE_QTY_MAP[definition.hingeQty] > 3)
                        {
                            const p4 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h4, 0 * inch), p1.normal, p1.x);
                            transformPlanesArray = append(transformPlanesArray, p4);

                            if (HINGE_QTY_MAP[definition.hingeQty] > 4)
                            {
                                const p5 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h5, 0 * inch), p1.normal, p1.x);
                                transformPlanesArray = append(transformPlanesArray, p5);

                                if (HINGE_QTY_MAP[definition.hingeQty] > 5)
                                {
                                    const p6 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h6, 0 * inch), p1.normal, p1.x);
                                    transformPlanesArray = append(transformPlanesArray, p6);

                                    if (HINGE_QTY_MAP[definition.hingeQty] > 6)
                                    {
                                        const p7 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h7, 0 * inch), p1.normal, p1.x);
                                        transformPlanesArray = append(transformPlanesArray, p7);

                                        if (HINGE_QTY_MAP[definition.hingeQty] > 7)
                                        {
                                            const p8 = plane(planeToWorld3D(startPlane) * vector(0 * inch, -definition.h8, 0 * inch), p1.normal, p1.x);
                                            transformPlanesArray = append(transformPlanesArray, p8);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // Derives the hinge parts onto the planes.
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

            // Solid bodies are the hinges. Everything else derived is deleted later.
            var parts = qBodyType(derivedParts, BodyType.SOLID);
            toDelete = qSubtraction(derivedParts, parts);
            
            // Mirror boolean.
            var mirrorBool = definition.inputType == InputType.STANDARD? definition.hingeDirection : definition.location != Location.LEFT;
            var mirroredParts = qNothing();

            if (mirrorBool)
            {
                if (definition.location == Location.DOUBLE)
                {
                    // Copy parts.
                    opPattern(context, id + "patternCopy", {
                            "entities" : parts,
                            "transforms" : [transform(XY_PLANE, XY_PLANE)],
                            "instanceNames" : ["Mirrorred"]
                    });
                    
                    mirroredParts = qCreatedBy(id + "patternCopy", EntityType.BODY);
                    
                }
                
                opTransform(context, id + "transform1", {
                            "bodies" : parts,
                            "transform" : mirrorAcross(mirrorPlane)
                        });
                        
                parts = qUnion([parts, mirroredParts]);
            }

            // Cuts the hinge holes into the other solid bodies.
            opBoolean(context, id + "boolean1", {
                        "tools" : parts,
                        "targets" : qSubtraction(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), parts), // qOwnerBody(face),
                        "operationType" : BooleanOperationType.SUBTRACTION,
                        "keepTools" : true
                    });

            // Deletes the extra derived bodies.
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

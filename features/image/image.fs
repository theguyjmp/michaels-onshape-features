
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1890;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1890.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports an icon.
icon::import(path : "80ee78dc0c18250fb228247a", version : "29e191b48a1c18b14b894e21");

/**
 * Enum for how the image size is given.
 *
 * @value VALUE : Value.
 * @value UP_TO_ENTITY : Up to entity.
 */
export enum SizeMethod
{
    annotation { "Name" : "Value" }
    VALUE,
    annotation { "Name" : "Up to entity" }
    UP_TO_ENTITY,
    // annotation { "Name" : "Image reference" }
    // IMAGE_REFERENCE,
    // annotation { "Name" : "Between two entities" }
    // BETWEEN_TWO_ENTITIES
}

/**
 * Enum for which image dimension drives the size.
 *
 * @value WIDTH : Width.
 * @value HEIGHT : Height.
 * @value REFERENCE : Reference.
 */
export enum SizeOrientation
{
    annotation { "Name" : "Width" }
    WIDTH,
    annotation { "Name" : "Height" }
    HEIGHT,
    annotation { "Name" : "Reference" }
    REFERENCE,
    // annotation { "Name" : "Diagonal" }
    // DIAGONAL
}

annotation { "Feature Type Name" : "Image",
        "Icon" : icon::BLOB_DATA,
        "Manipulator Change Function" : "manipChange",
        "Editing Logic Function" : "editLogic",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Inserts an image directly into the part studio without having to sketch. <br>",}
export const image = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Placement and image parameters.
        annotation { "Name" : "Size orientation", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.sizeOrientation is SizeOrientation;

        annotation { "Name" : "Location", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.location is Query;

        annotation { "Name" : "Image" }
        definition.image is ImageData;

        // Size parameters.
        if (definition.sizeOrientation != SizeOrientation.REFERENCE)
        {
            annotation { "Name" : "Size input", "UIHint" : [UIHint.SHOW_LABEL, UIHint.REMEMBER_PREVIOUS_VALUE] }
            definition.sizeMethod is SizeMethod;

            if (definition.sizeMethod == SizeMethod.VALUE)
            {
                if (definition.sizeOrientation == SizeOrientation.WIDTH)
                {
                    annotation { "Name" : "Image width", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isLength(definition.imageWidth, { (inch) : [.1, 6, 10000] } as LengthBoundSpec);
                }
                else if (definition.sizeOrientation == SizeOrientation.HEIGHT)
                {
                    annotation { "Name" : "Image height", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isLength(definition.imageHeight, { (inch) : [.1, 6, 10000] } as LengthBoundSpec);
                }
                // else if (definition.sizeOrientation == SizeOrientation.DIAGONAL)
                // {
                //     annotation { "Name" : "Image width", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                //     isLength(definition.imageDiagonal, { (inch) : [.1, 6, 10000] } as LengthBoundSpec);
                // }
            }
            else if (definition.sizeMethod == SizeMethod.UP_TO_ENTITY)
            {
                annotation { "Name" : "Up to entity", "Filter" : EntityType.VERTEX || EntityType.EDGE || EntityType.FACE || EntityType.BODY, "MaxNumberOfPicks" : 1 }
                definition.upToEntity is Query;

                annotation { "Name" : "Offset" }
                isLength(definition.upToOffset, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }
        }
        else
        {
            // Reference scaling parameters.
            annotation { "Name" : "Reference length" }
            isLength(definition.referenceLength, { (inch) : [-10000, 1.0, 10000] } as LengthBoundSpec);

            annotation { "Name" : "Refresh", "UIHint" : UIHint.OPPOSITE_DIRECTION_CIRCULAR }
            definition.refresh is boolean;

            annotation { "Name" : "Needs refresh", "UIHint" : UIHint.ALWAYS_HIDDEN }
            definition.needsRefresh is boolean;

            annotation { "Name" : "x1", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isLength(definition.x1, { (inch) : [-10000, 1, 10000] } as LengthBoundSpec);

            annotation { "Name" : "y1", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isLength(definition.y1, { (inch) : [-10000, 1, 10000] } as LengthBoundSpec);

            annotation { "Name" : "x2", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isLength(definition.x2, { (inch) : [-10000, -1, 10000] } as LengthBoundSpec);

            annotation { "Name" : "y2", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isLength(definition.y2, { (inch) : [-10000, 1, 10000] } as LengthBoundSpec);

            annotation { "Name" : "Reference scale", "UIHint" : UIHint.ALWAYS_HIDDEN }
            isReal(definition.refScale, { (unitless) : [-10000, 1, 10000] } as RealBoundSpec);
        }

        // Rotation, centering and appearance parameters.
        annotation { "Group Name" : "Settings", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Rotate" }
            isAngle(definition.rotate, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

            annotation { "Name" : "X center (%)" }
            isReal(definition.centerX, { (unitless) : [0, 50, 100] } as RealBoundSpec);

            annotation { "Name" : "Y center (%)" }
            isReal(definition.centerY, { (unitless) : [0, 50, 100] } as RealBoundSpec);

            annotation { "Name" : "Aspect ratio (%)" }
            isReal(definition.ratio, { (unitless) : [.1, 100, 10000] } as RealBoundSpec);

            annotation { "Name" : "Alpha (0 to 10)", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            isInteger(definition.alpha, { (unitless) : [1, 10, 10] } as IntegerBoundSpec);

            annotation { "Name" : "Remove borders", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
            definition.removeBorders is boolean;
        }
        
        // Adds the CADSharp link to the dialog.
        cadsharpUrlPredicate(definition);
    }
    {
        var toDelete = qNothing();

        // Gets the plane of the location mate connector.
        definition.evalPlane = plane(evMateConnector(context, {
                        "mateConnector" : definition.location
                    }));

        // Rotate image.
        definition.evalPlane = rotationAround(line(definition.evalPlane.origin, definition.evalPlane.normal), -definition.rotate) * definition.evalPlane;

        // Sizes the image from the distance to the up to entity.
        if (definition.sizeMethod == SizeMethod.UP_TO_ENTITY)
        {
            var measurePlane;

            // Calculates the sketch corners from the width or the height.
            if (definition.sizeOrientation == SizeOrientation.WIDTH || definition.sizeOrientation == SizeOrientation.REFERENCE)
                measurePlane = plane(definition.evalPlane.origin, definition.evalPlane.x, yAxis(definition.evalPlane));
            else if (definition.sizeOrientation == SizeOrientation.HEIGHT)
                measurePlane = plane(definition.evalPlane.origin, yAxis(definition.evalPlane), definition.evalPlane.x);

            const measured = evDistance(context, {
                            "side0" : measurePlane,
                            "side1" : definition.upToEntity
                        }).distance; // .sides[1].point;

            definition.imageWidth = (measured - definition.upToOffset) * 2;
            definition.imageHeight = (measured - definition.upToOffset) * 2;
            addDebugEntities(context, definition.upToEntity, DebugColor.CYAN);
        }

        if (definition.sizeOrientation == SizeOrientation.WIDTH || definition.sizeOrientation == SizeOrientation.REFERENCE)
        {
            // Center X & Y calculations
            definition.image.imageHeight *= definition.ratio / 100;
            definition.aspectRatio = definition.image.imageHeight / definition.image.imageWidth;

            // Percentage move is from the center, so width needs to be doubled to account for this.
            definition.imageWidth *= 2;

            definition.firstCornerX = -definition.imageWidth / 2 * definition.centerX / 100;
            definition.firstCornerY = -definition.imageWidth / 2 * definition.aspectRatio * definition.centerY / 100;
            definition.secondCornerX = definition.imageWidth / 2 * (1 - definition.centerX / 100);
            definition.secondCornerY = definition.imageWidth / 2 * definition.aspectRatio * (1 - definition.centerY / 100);
        }
        else if (definition.sizeOrientation == SizeOrientation.HEIGHT)
        {
            // Center X & Y calculations
            definition.image.imageWidth *= definition.ratio / 100;
            definition.aspectRatio = definition.image.imageWidth / definition.image.imageHeight;

            // Percentage move is from the center, so width needs to be doubled to account for this.
            definition.imageHeight *= 2;

            definition.firstCornerY = -definition.imageHeight / 2 * definition.centerY / 100;
            definition.firstCornerX = -definition.imageHeight / 2 * definition.aspectRatio * definition.centerX / 100;
            definition.secondCornerY = definition.imageHeight / 2 * (1 - definition.centerY / 100);
            definition.secondCornerX = definition.imageHeight / 2 * definition.aspectRatio * (1 - definition.centerX / 100);
        }

        // Adds the manipulators and the line of the reference length.
        if (definition.sizeOrientation == SizeOrientation.REFERENCE)
        {
            const p1 = planeToWorld(definition.evalPlane, vector(definition.firstCornerX, definition.firstCornerY));
            const p2 = planeToWorld(definition.evalPlane, vector(definition.secondCornerX, definition.firstCornerY));

            // Places the reference points relative to the bottom edge of the image.
            var referencePlane = plane(p1, definition.evalPlane.normal, p2 - p1);

            var ref1 = planeToWorld3D(referencePlane) * vector(definition.x1, definition.y1, 0 * inch);
            var ref2 = planeToWorld3D(referencePlane) * vector(definition.x2, definition.y2, 0 * inch);

            const manip1 = linearManipulator({
                        "base" : planeToWorld(referencePlane, vector(0 * inch, definition.y1)),
                        "direction" : referencePlane.x,
                        "offset" : definition.x1
                    });

            const manip2 = linearManipulator({
                        "base" : planeToWorld(referencePlane, vector(definition.x1, 0 * inch)),
                        "direction" : yAxis(referencePlane),
                        "offset" : definition.y1
                    });

            const manip3 = linearManipulator({
                        "base" : planeToWorld(referencePlane, vector(0 * inch, definition.y2)),
                        "direction" : referencePlane.x,
                        "offset" : definition.x2
                    });

            const manip4 = linearManipulator({
                        "base" : planeToWorld(referencePlane, vector(definition.x2, 0 * inch)),
                        "direction" : yAxis(referencePlane),
                        "offset" : definition.y2
                    });

            // Will not rotate with part. Using linear manip instead
            // const manip1 = triadManipulator({
            //             "base" : referencePlane.origin,
            //             "offset" : vector(definition.x1, definition.y1, 0 * inch)
            //         });

            var manipulatorDef = {};
            manipulatorDef.manip1 = manip1;
            manipulatorDef.manip2 = manip2;
            manipulatorDef.manip3 = manip3;
            manipulatorDef.manip4 = manip4;
            addManipulators(context, id, manipulatorDef);

            if (definition.needsRefresh)
            {
                // Draws the line three times so that the debug color is brighter. Yellow means a refresh is needed.
                addDebugLine(context, ref1, ref2, DebugColor.YELLOW);
                addDebugLine(context, ref1, ref2, DebugColor.YELLOW);
                addDebugLine(context, ref1, ref2, DebugColor.YELLOW);
            }
            else
            {
                addDebugLine(context, ref1, ref2, DebugColor.GREEN);
                addDebugLine(context, ref1, ref2, DebugColor.GREEN);
                addDebugLine(context, ref1, ref2, DebugColor.GREEN);
            }
        }

        // Onshape doesn't support transparency, so up to 10 transparent images are stacked to make it opaque.
        for (var i = 0; i < definition.alpha; i += 1)
        {
            createImage(context, id + i, definition);
        }

        // Deletes temporary bodies.
        if (!isQueryEmpty(context, toDelete))
            opDeleteBodies(context, id + "deleteBodiesCleanUp", {
                        "entities" : toDelete
                    });
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates one image sketch on the location plane.
 *
 * @param definition {map} : Feature definition holding the image, plane and corners.
 */
function createImage(context, id, definition)
{
    const evalPlane = plane(evMateConnector(context, {
                    "mateConnector" : definition.location
                }));

    var sketch1 = newSketchOnPlane(context, id + "sketch1", {
            "sketchPlane" : definition.evalPlane
        });

    // Places the image between the calculated corners.
    skImage(sketch1, "image1", {
                "blobInfo" : definition.image,
                "firstCorner" : vector(definition.firstCornerX, definition.firstCornerY),
                "secondCorner" : vector(definition.secondCornerX, definition.secondCornerY)
            });

    skSolve(sketch1);

    // Hides the sketch borders by shrinking the sketch and moving it back to the plane.
    if (definition.removeBorders)
    {
        const entities = qCreatedBy(id + "sketch1", EntityType.BODY);

        opTransform(context, id + "transform1", {
                    "bodies" : entities,
                    "transform" : scaleUniformly(.00001, evalPlane.origin)
                });

        opTransform(context, id + "transform2", {
                    "bodies" : entities,
                    "transform" : transform(evalPlane, XY_PLANE)
                });
    }
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Stores the dragged reference points and marks the reference as needing a refresh.
 *
 * @param definition {map} : Feature definition.
 * @param newManipulators {map} : Changed manipulators.
 *
 * @return {map} : The updated definition.
 */
export function manipChange(context is Context, definition is map, newManipulators is map) returns map
{
    if (definition.sizeOrientation == SizeOrientation.REFERENCE)
    {
        if (newManipulators["manip1"] is map)
            definition.x1 = newManipulators["manip1"].offset;

        if (newManipulators["manip2"] is map)
            definition.y1 = newManipulators["manip2"].offset;

        if (newManipulators["manip3"] is map)
            definition.x2 = newManipulators["manip3"].offset;

        if (newManipulators["manip4"] is map)
            definition.y2 = newManipulators["manip4"].offset;

        definition.needsRefresh = true;
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the reference scale and rescales the image when the reference length changes or on refresh.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Definition after the change.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : The updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    
    // Calculates the scale from the distance between the reference points.
    if (definition.sizeOrientation == SizeOrientation.REFERENCE)
    {
        const ref1 = vector(definition.x1, definition.y1, 0 * inch);
        const ref2 = vector(definition.x2, definition.y2, 0 * inch);

        const refDistance = evDistance(context, {
                        "side0" : ref1,
                        "side1" : ref2
                    }).distance;

        definition.refScale = definition.referenceLength / refDistance;
        definition.sizeMethod = SizeMethod.VALUE;
    }

    // Applies the scale to the image and reference points.
    if (definition.sizeOrientation == SizeOrientation.REFERENCE && (oldDefinition.referenceLength != definition.referenceLength || definition.refresh))
    {
        definition.imageWidth *= definition.refScale;
        definition.imageHeight *= definition.refScale;
        definition.x1 *= definition.refScale;
        definition.x2 *= definition.refScale;
        definition.y1 *= definition.refScale;
        definition.y2 *= definition.refScale;

        const ref1 = vector(definition.x1, definition.y1, 0 * inch);
        const ref2 = vector(definition.x2, definition.y2, 0 * inch);

        const refDistance = evDistance(context, {
                        "side0" : ref1,
                        "side1" : ref2
                    }).distance;

        definition.refScale = definition.referenceLength / refDistance;

        definition.refresh = false;
        definition.needsRefresh = false;
    }

    return definition;
}



//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2180;
import(path : "onshape/std/common.fs", version : "2180.0");

// Imports an icon.
icon::import(path : "2674c1d0e69800714c7c6573", version : "d4ddaaaee58e26e19a7f3c56");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Tools
import(path : "c7c08274a0d273b9a5f5b47d/119d2395f2a061bfb69f36ad/9064c2e0210d7464ff67c66d", version : "d09cc7609a63197abf768549");


/**
 * Enum for what the imprint creates or changes.
 *
 * @value NEW : New.
 * @value ADD : Add.
 * @value REMOVE : Sub.
 * @value INTERSECT : Intersect.
 * @value SPLIT : Split.
 * @value SURFACE : Surface.
 */
export enum ScopeType
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Sub" }
    REMOVE,
    annotation { "Name" : "Intersect" }
    INTERSECT,
    annotation { "Name" : "Split" }
    SPLIT,
    annotation { "Name" : "Surface" }
    SURFACE
}

/**
 * Enum for the settings tab that is shown.
 *
 * @value SIZE : Scale.
 * @value LOCATION : Move.
 * @value OTHER : Other.
 */
export enum SettingsMenu
{
    annotation { "Name" : "Scale" }
    SIZE,
    annotation { "Name" : "Move" }
    LOCATION,
    annotation { "Name" : "Other" }
    OTHER,
}

/**
 * Enum for the sketch dimension that the size sets.
 *
 * @value WIDTH : Width.
 * @value HEIGHT : Height.
 */
export enum SizeOrientation
{
    annotation { "Name" : "Width" }
    WIDTH,
    annotation { "Name" : "Height" }
    HEIGHT,
}

/**
 * Enum for how the sketch is turned into geometry.
 *
 * @value EXTRUDE_UP_TO_PART : Extrude up to part.
 * @value EXTRUDE_UP_TO_FACE : Extrude up to face.
 * @value THICKEN_FROM_FACE : Thicken from face.
 */
export enum Method
{
    annotation { "Name" : "Extrude up to part" }
    EXTRUDE_UP_TO_PART,
    annotation { "Name" : "Extrude up to face" }
    EXTRUDE_UP_TO_FACE,
    annotation { "Name" : "Thicken from face" }
    THICKEN_FROM_FACE,
}

/**
 * Enum for the point of the sketch bounding box that is placed on the target.
 *
 * @value TOP_LEFT : Top left.
 * @value TOP_CENTER : Top center.
 * @value TOP_RIGHT : Top right.
 * @value MID_LEFT : Middle left.
 * @value CENTER : Center.
 * @value MID_RIGHT : Middle right.
 * @value BOTTOM_LEFT : Bottom left.
 * @value BOTTOM_CENTER : Bottom center.
 * @value BOTTOM_RIGHT : Bottom right.
 */
export enum Position
{
    annotation { "Name" : "Top left" }
    TOP_LEFT,
    annotation { "Name" : "Top center" }
    TOP_CENTER,
    annotation { "Name" : "Top right" }
    TOP_RIGHT,
    annotation { "Name" : "Middle left" }
    MID_LEFT,
    annotation { "Name" : "Center" }
    CENTER,
    annotation { "Name" : "Middle right" }
    MID_RIGHT,
    annotation { "Name" : "Bottom left" }
    BOTTOM_LEFT,
    annotation { "Name" : "Bottom center" }
    BOTTOM_CENTER,
    annotation { "Name" : "Bottom right" }
    BOTTOM_RIGHT,
}

annotation {
        "Feature Type Name" : "Imprint",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Imprints a sketch via extrude. <br>",
        "Editing Logic Function" : "EditLogic",
        "Manipulator Change Function" : "ManipulatorChange" }
export const imprint = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Hidden parameter that records whether the target is a face.
        annotation { "Name" : "isFace", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
        definition.isFace is boolean;

        // Scope and target parameters.
        annotation { "Name" : "Scope", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.scopeType is ScopeType;

        annotation { "Name" : "Target face", "Filter" : EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.INITIAL_FOCUS }
        definition.face is Query;

        if (!definition.isFace)
        {
            annotation { "Name" : "Up to face", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
            definition.referenceFace is Query;
        }

        // Sketch profile parameters.
        annotation {
                    "Default Purpose" : "ONSHAPE_WELDMENT_PROFILE",
                    "Name" : "Sketch profile",
                    "Filter" : PartStudioItemType.SKETCH,
                    "MaxNumberOfPicks" : 1,
                    "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.DISPLAY_SHORT]
                }
        definition.profileSketch is PartStudioData;

        annotation { "Group Name" : "Settings", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Settings", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.settingsMenu is SettingsMenu;

            // Size parameters.
            if (definition.settingsMenu == SettingsMenu.SIZE)
            {
                if (definition.isFace)
                {
                    annotation { "Name" : "Auto size", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    definition.autoSize is boolean;
                }

                if (!definition.autoSize || !definition.isFace)
                {
                    annotation { "Name" : "Size orientation", "UIHint" : [UIHint.SHOW_LABEL, UIHint.REMEMBER_PREVIOUS_VALUE] }
                    definition.sizeOrientation is SizeOrientation;
                }

                if (definition.autoSize && definition.isFace)
                {
                    annotation { "Name" : "Offset", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isLength(definition.offset, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
                }
                else
                {
                    annotation { "Name" : "Size", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isLength(definition.size, { (inch) : [-10000, 1.0, 10000] } as LengthBoundSpec);
                }

                if (definition.scopeType == ScopeType.NEW || definition.scopeType == ScopeType.ADD || definition.scopeType == ScopeType.REMOVE || definition.scopeType == ScopeType.INTERSECT)
                {
                    annotation { "Name" : "Depth", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isLength(definition.depth, { (inch) : [-10000, 0.1, 10000] } as LengthBoundSpec);
                }
            }
            // Location parameters.
            else if (definition.settingsMenu == SettingsMenu.LOCATION)
            {
                annotation { "Name" : "Sketch reference", "Default" : Position.CENTER, "UIHint" : [UIHint.SHOW_LABEL, UIHint.REMEMBER_PREVIOUS_VALUE] }
                definition.sketchReference is Position;

                if (definition.isFace)
                {
                    annotation { "Name" : "X face position %", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isInteger(definition.facePositionX, { (unitless) : [0, 50, 100] } as IntegerBoundSpec);

                    annotation { "Name" : "Y face position %", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                    isInteger(definition.facePositionY, { (unitless) : [0, 50, 100] } as IntegerBoundSpec);
                }

                annotation { "Name" : "Offset X", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isLength(definition.dx, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Offset X", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isLength(definition.dy, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Offset X", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isLength(definition.dz, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);

                annotation { "Name" : "Rotation" }
                isAngle(definition.rotation, { (degree) : [-360, 0, 360] } as AngleBoundSpec);

                annotation { "Name" : "Reference direction", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION, "MaxNumberOfPicks" : 1 }
                definition.referenceDirection is Query;
            }
            // Method and appearance parameters.
            else if (definition.settingsMenu == SettingsMenu.OTHER)
            {
                annotation { "Name" : "Method", "UIHint" : [UIHint.SHOW_LABEL, UIHint.REMEMBER_PREVIOUS_VALUE] }
                definition.method is Method;

                annotation { "Name" : "Include inner sketch faces", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                definition.includeInnerFaces is boolean;

                annotation { "Name" : "Color (Hex)", "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.DISPLAY_SHORT], "Default" : true }
                definition.colorResults is boolean;

                annotation { "Name" : "Color", "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.DISPLAY_SHORT], "Default" : "C0E431" }
                definition.color is string;

                annotation { "Name" : "Show hint", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
                definition.showHelpNotice is boolean;
            }
        }

        // Link to CADSharp.
        cadsharpUrlPredicate(definition);
    }
    {
        var message = undefined;

        if (definition.showHelpNotice)
        {
            message = "HINT: This feature will remember your sketch selection if you store it in your Custom Frame Library.";
        }

        var toDelete = qNothing();

        // Brings in the sketch profile.
        const getSketchQueryMap = GetSketchQuery(context, id, definition);
        var sketchQuery = getSketchQueryMap.sketchQuery;
        toDelete = qUnion([toDelete, getSketchQueryMap.toDelete, sketchQuery]);

        // Gets the plane of the sketch and the default target plane.
        var fromPlane = evOwnerSketchPlane(context, {
                "entity" : sketchQuery
            });

        var toPlane = XY_PLANE;

        // Finds the size of the sketch.
        const bbox = evBox3d(context, {
                    "topology" : sketchQuery,
                    "cSys" : coordSystem(fromPlane),
                    "tight" : true
                });

        const boxWidth = bbox.maxCorner[0] - bbox.minCorner[0];
        const boxHeight = bbox.maxCorner[1] - bbox.minCorner[1];

        // Sketch starting origin.
        var TRC = bbox.maxCorner; // Top-right corner.
        var BLC = bbox.minCorner; // Bottom-left corner.

        var TLC = vector(BLC[0], TRC[1], TRC[2]);
        var TCC = vector((BLC[0] + TRC[0]) / 2, TRC[1], TRC[2]);
        var MLC = vector(BLC[0], (BLC[1] + TRC[1]) / 2, TRC[2]);
        var Center = vector((BLC[0] + TRC[0]) / 2, (BLC[1] + TRC[1]) / 2, TRC[2]);
        var MRC = vector(TRC[0], (BLC[1] + TRC[1]) / 2, TRC[2]);
        var BCC = vector((BLC[0] + TRC[0]) / 2, BLC[1], TRC[2]);
        var BRC = vector(TRC[0], BLC[1], TRC[2]);

        // Picks the sketch point that will be placed on the target.
        var selectedSketchOrigin = switch (definition.sketchReference) {
                Position.TOP_LEFT : TLC,
                Position.TOP_CENTER : TCC,
                Position.TOP_RIGHT : TRC,
                Position.MID_LEFT : MLC,
                Position.CENTER : Center,
                Position.MID_RIGHT : MRC,
                Position.BOTTOM_LEFT : BLC,
                Position.BOTTOM_CENTER : BCC,
                Position.BOTTOM_RIGHT : BRC,
            };

        fromPlane = plane(selectedSketchOrigin, fromPlane.normal, fromPlane.x);

        // Sizes the sketch to fit the face, leaving the offset on each side.
        if (definition.isFace && definition.autoSize)
        {
            const faceTanPlane = evFaceTangentPlane(context, {
                        "face" : definition.face,
                        "parameter" : vector(0.5, 0.5)
                    });

            const bboxFace = evBox3d(context, {
                        "topology" : definition.face,
                        "cSys" : coordSystem(faceTanPlane),
                        "tight" : true
                    });

            const boxWidthFace = bboxFace.maxCorner[0] - bboxFace.minCorner[0];
            const boxHeightFace = bboxFace.maxCorner[1] - bboxFace.minCorner[1];

            // Finds the smallest ratio.
            definition.sizeOrientation = (boxWidthFace / boxWidth) < (boxHeightFace / boxHeight) ? SizeOrientation.WIDTH : SizeOrientation.HEIGHT;

            if (definition.sizeOrientation == SizeOrientation.WIDTH)
            {
                definition.size = boxWidthFace - (definition.offset * 2);
            }
            else
            {
                definition.size = boxHeightFace - (definition.offset * 2);
            }
        }

        // Calculates the scale factor from the chosen dimension.
        var scaleFactor = 1;

        if (definition.sizeOrientation == SizeOrientation.WIDTH)
        {
            scaleFactor = definition.size / boxWidth;
        }
        else
        {
            scaleFactor = definition.size / boxHeight;
        }

        // Finds the target plane from the face position or the mate connector.
        if (definition.isFace)
        {
            toPlane = evFaceTangentPlane(context, {
                        "face" : definition.face,
                        "parameter" : vector(definition.facePositionX / 100, definition.facePositionY / 100)
                    });
        }
        else
        {
            toPlane = evMateConnector(context, {
                            "mateConnector" : definition.face
                        })->plane();
        }

        // Creates manipulators for the X and Y offsets.
        const manip1 = linearManipulator({
                    "base" : planeToWorld(toPlane, vector(0 * inch, definition.dy)),
                    "direction" : toPlane.x,
                    "offset" : definition.dx
                });

        const manip2 = linearManipulator({
                    "base" : planeToWorld(toPlane, vector(definition.dx, 0 * inch)),
                    "direction" : yAxis(toPlane),
                    "offset" : definition.dy
                });

        // A triad manipulator will not rotate with the part, so linear manipulators are used instead.
        // const manip1 = triadManipulator({
        //             "base" : toPlane.origin,
        //             "offset" : vector(definition.x1, definition.y1, 0 * inch)
        //         });

        var manipulatorDef = {};
        manipulatorDef.manip1 = manip1;
        manipulatorDef.manip2 = manip2;
        addManipulators(context, id, manipulatorDef);

        // Applies the offsets to the target plane.
        toPlane = plane(planeToWorld3D(toPlane) * vector(definition.dx, definition.dy, definition.dz), toPlane.normal, toPlane.x);

        // Move the toPlane away so that extrude upToFace and upToPart will work.
        const tempToPlane = plane(toWorld(coordSystem(toPlane), vector(0 * inch, 0 * inch, 50 * inch)), toPlane.normal, toPlane.x);

        var normalPlane = toPlane;

        try silent
        {
            // Adjust toPlane to face normal.
            const ray = evRaycast(context, {
                        "entities" : qOwnedByBody(qOwnerBody(definition.face), EntityType.FACE),
                        "ray" : line(tempToPlane.origin, -tempToPlane.normal),
                        "closest" : true
                    });

            const hitFace = ray[0].entity;

            normalPlane = evFaceTangentPlane(context, {
                        "face" : hitFace,
                        "parameter" : vector(ray[0].parameter[0], ray[0].parameter[1])
                    });
        }

        const normalPlaneOriginal = normalPlane;

        // Applies the rotation and the reference direction.
        var angle = definition.rotation;
        var normalPlaneAngle = angle;

        if (!isQueryEmpty(context, definition.referenceDirection))
        {
            angle = angle + angleBetween(toPlane.x, extractDirection(context, definition.referenceDirection), toPlane.normal);
            normalPlaneAngle = normalPlaneAngle + angleBetween(normalPlane.x, extractDirection(context, definition.referenceDirection), normalPlane.normal);
        }

        toPlane = rotationAround(line(toPlane.origin, toPlane.normal), angle) * toPlane;
        normalPlane = rotationAround(line(normalPlane.origin, normalPlane.normal), angle) * normalPlane;

        // Keeps the plane on the target for the debug geometry.
        const debugProjectOrigin = toPlane.origin;
        const originalToPlane = toPlane;

        // Creates the transforms for each copy of the sketch.
        const transformScaleDebugNormal = scaleNonuniformly(scaleFactor, scaleFactor, 1, coordSystem(normalPlane));
        const transformLocationDebugNormal = transform(fromPlane, normalPlane);

        const transformScaleDebug = scaleNonuniformly(scaleFactor, scaleFactor, 1, coordSystem(toPlane));
        const transformLocationDebug = transform(fromPlane, toPlane);

        // Move the toPlane away so that extrude upToFace and upToPart will work.
        toPlane = plane(toWorld(coordSystem(toPlane), vector(0 * inch, 0 * inch, 50 * inch)), toPlane.normal, toPlane.x);
        normalPlane = plane(toWorld(coordSystem(normalPlane), vector(0 * inch, 0 * inch, 50 * inch)), normalPlane.normal, normalPlane.x);

        const transformScale = scaleNonuniformly(scaleFactor, scaleFactor, 1, coordSystem(toPlane));
        const transformLocation = transform(fromPlane, toPlane);

        const transformScaleNormalPlane = scaleNonuniformly(scaleFactor, scaleFactor, 1, coordSystem(normalPlane));
        const transformLocationNormalPlane = transform(fromPlane, normalPlane);

        debug(context, boxWidth, DebugColor.RED);

        // Copies the sketch to each of the positions.
        var patternId = "patternLogo";

        try
        {
            opPattern(context, id + patternId, {
                        "entities" : sketchQuery,
                        "transforms" : [transformScale * transformLocation, transformScaleDebug * transformLocationDebug, transformScaleNormalPlane * transformLocationNormalPlane, transformScaleDebugNormal * transformLocationDebugNormal, transformScaleDebug * transformLocationDebug],
                        "instanceNames" : ["sketchCopy", "sketchDebug", "normalPlaneSketch", "sketchDebugNormal", "simpleExtrude"]
                    });
        }
        catch
        {
            // Pattern would randomly not work if only some of the sketch faces were used.
            // This work around uses the faces from extracted surfaces instead.

            opExtractSurface(context, id + "extractFace1", {
                        "faces" : sketchQuery,
                        "tangentPropagation" : false,
                        "offset" : 0 * inch,
                        "useFacesAroundToTrimOffset" : false,
                    });

            sketchQuery = qCreatedBy(id + "extractFace1", EntityType.FACE);
            const extractedBodies = qCreatedBy(id + "extractFace1", EntityType.BODY);
            toDelete = qUnion([toDelete, extractedBodies]);

            patternId = "patternLogoTry2";

            opPattern(context, id + patternId, {
                        "entities" : sketchQuery,
                        "transforms" : [transformScale * transformLocation, transformScaleDebug * transformLocationDebug, transformScaleNormalPlane * transformLocationNormalPlane, transformScaleDebugNormal * transformLocationDebugNormal, transformScaleDebug * transformLocationDebug],
                        "instanceNames" : ["sketchCopy", "sketchDebug", "normalPlaneSketch", "sketchDebugNormal", "simpleExtrude"]
                    });
        }

        // Gets each copy and marks it all for deletion.
        var patternedFaces = qPatternInstances(id + patternId, "sketchCopy", EntityType.FACE); // qCreatedBy(id + patternId, EntityType.FACE);
        const debugEdges = qPatternInstances(id + patternId, "sketchDebug", EntityType.EDGE);
        const normalPlanePatternedFaces = qPatternInstances(id + patternId, "normalPlaneSketch", EntityType.FACE);
        const debugEdgesNormal = qPatternInstances(id + patternId, "sketchDebugNormal", EntityType.EDGE);
        const simpleExtrudeFaces = qPatternInstances(id + patternId, "simpleExtrude", EntityType.FACE);
        toDelete = qUnion([toDelete, patternedFaces, debugEdges, normalPlanePatternedFaces, debugEdgesNormal, simpleExtrudeFaces]);

        var logoQuery;
        var toColor;

        // A mate connector target extrudes up to the reference face.
        if (!definition.isFace)
        {
            definition.face = definition.referenceFace;
        }

        // Sets the sign and amount of the depth for the scope.
        if ((definition.scopeType == ScopeType.REMOVE || definition.scopeType == ScopeType.INTERSECT) && definition.depth >= 0 * inch)
        {
            definition.depth = -definition.depth;
        }
        else if (definition.scopeType == ScopeType.SPLIT || definition.scopeType == ScopeType.SURFACE)
        {
            definition.depth = .1 * inch;
        }

        // Builds the extrude up to the face, offset by the depth.
        var def = {
            "entities" : normalPlanePatternedFaces,
            "direction" : -normalPlane.normal,
            "endBound" : BoundingType.UP_TO_SURFACE,
            "endBoundEntity" : definition.face,
            "endTranslationalOffset" : 0 * inch,
            "startBound" : BoundingType.UP_TO_SURFACE,
            "startBoundEntity" : definition.face,
            "isStartBoundOpposite" : false,
            "startTranslationalOffset" : definition.depth
        };

        // A negative depth offsets the end bound instead of the start bound.
        if (definition.depth < 0 * inch)
        {
            def = {
                    "entities" : normalPlanePatternedFaces,
                    "direction" : -normalPlane.normal,
                    "endBound" : BoundingType.UP_TO_SURFACE,
                    "endBoundEntity" : definition.face,
                    "endTranslationalOffset" : -definition.depth,
                    "startBound" : BoundingType.UP_TO_SURFACE,
                    "startBoundEntity" : definition.face,
                    "isStartBoundOpposite" : false,
                    "startTranslationalOffset" : 0 * inch
                };
        }

        var originalDef = def;

        // Extrudes up to the whole part instead of the face.
        if (definition.method == Method.EXTRUDE_UP_TO_PART)
        {
            def.endBoundEntity = qOwnerBody(definition.face);
            def.endBound = BoundingType.UP_TO_BODY;
            def.startBoundEntity = qOwnerBody(definition.face);
            def.startBound = BoundingType.UP_TO_BODY;
        }

        var failedExtrude = false;

        try
        {
            var extrudeId = "defaultExtrude";
            var usedNormalPlane = false;

            // Tries the copy facing the surface normal, then the copy facing the target plane, then a blind extrude.
            try silent
            {
                opExtrude(context, id + extrudeId, def);

                addDebugEntities(context, debugEdgesNormal, DebugColor.RED);
                addDebugLine(context, originalToPlane.origin, normalPlaneOriginal.origin, DebugColor.CYAN);
                addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);
                addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);
                addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);

                usedNormalPlane = true;
            }
            catch
            {
                try silent
                {
                    originalDef.entities = patternedFaces;
                    originalDef.direction = -toPlane.normal;
                    extrudeId = "secondaryExtrude";
                    opExtrude(context, id + extrudeId, originalDef);

                    // patternedFaces = normalPlanePatternedFaces;

                    if (definition.method == Method.EXTRUDE_UP_TO_PART)
                    {
                        message = "Projection \"Up to part\" failed: attempting \"Up to face\" instead. Make sure your logo is completely on the part.";
                    }

                    addDebugEntities(context, debugEdges, DebugColor.RED);
                    addDebugLine(context, originalToPlane.origin, debugProjectOrigin, DebugColor.CYAN);
                    addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);
                    addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);
                    addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);
                }
                catch
                {
                    def = {
                            "entities" : simpleExtrudeFaces,
                            "direction" : definition.depth < 0 ? -toPlane.normal : toPlane.normal,
                            "endBound" : BoundingType.BLIND,
                            "endDepth" : abs(definition.depth),
                        };

                    extrudeId = "simpleExtrude";
                    opExtrude(context, id + extrudeId, def);
                }

                addDebugEntities(context, debugEdges, DebugColor.RED);
                addDebugLine(context, originalToPlane.origin, debugProjectOrigin, DebugColor.CYAN);
                addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);
                addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);
                addDebugPoint(context, originalToPlane.origin, DebugColor.CYAN);

                usedNormalPlane = false;
            }

            // Gets the results of the extrude.
            logoQuery = qCreatedBy(id + extrudeId, EntityType.BODY);
            toColor = logoQuery;
            const extrudedFaces = qCreatedBy(id + extrudeId, EntityType.FACE);
            const capFaces = qCapEntity(id + extrudeId, CapType.END, EntityType.FACE);
            const capEdges = qCapEntity(id + extrudeId, CapType.END, EntityType.EDGE);

            // Handles the scopes that color, split or extract before the boolean.
            if (definition.scopeType == ScopeType.ADD)
            {
                toColor = qCreatedBy(id + extrudeId, EntityType.FACE);
            }
            else if (definition.scopeType == ScopeType.SPLIT)
            {
                toDelete = qUnion([toDelete, logoQuery]);

                // Splits the faces under the sketch with the debug edges.
                const facesToSplit = findFacesToSplit(context, id, definition, toPlane, patternedFaces);

                const tools = usedNormalPlane ? debugEdgesNormal : debugEdges;
                const direction = usedNormalPlane ? normalPlane.normal : toPlane.normal;

                opSplitFace(context, id + "splitFaceLogo", {
                            "faceTargets" : facesToSplit,
                            "edgeTools" : tools,
                            "projectionType" : "DIRECTION",
                            "direction" : direction,
                        });


                // Finds matching split faces, as qSplit was not working here.
                const evalCapFaces = evaluateQuery(context, capFaces);
                toColor = qNothing();

            // Not working well for coloring split faces.
                // for (var i = 0; i < size(evalCapFaces); i += 1)
                // {
                //     const thisFace = evalCapFaces[i];
                //     const reference = evApproximateCentroid(context, {
                //                 "entities" : thisFace
                //             });

                //     const closestFace = qClosestTo(qOwnedByBody(qOwnerBody(definition.face), EntityType.FACE), reference);
                //     toColor = qUnion([toColor, closestFace]);
                // }
            }
            // Replaces the solid with a surface taken from its end faces.
            else if (definition.scopeType == ScopeType.SURFACE)
            {
                toDelete = qUnion([toDelete, logoQuery]);

                opExtractSurface(context, id + "extractFace", {
                            "faces" : capFaces,
                            "tangentPropagation" : true,
                            "offset" : -0.001 * inch,
                            "useFacesAroundToTrimOffset" : false,
                        // "redundancyType" : ExtractSurfaceRedundancyTypeoptional
                        });

                logoQuery = qCreatedBy(id + "extractFace", EntityType.BODY);
                toColor = logoQuery;
            }

            // Combines the result with the target body.
            if (definition.scopeType == ScopeType.ADD || definition.scopeType == ScopeType.REMOVE || definition.scopeType == ScopeType.INTERSECT)
            {
                var booleanDef;
                var target = qOwnerBody(definition.face);

                if (definition.scopeType == ScopeType.ADD)
                {
                    booleanDef = {
                            "tools" : qUnion([target, logoQuery]),
                            "operationType" : BooleanOperationType.UNION
                        };
                }
                else if (definition.scopeType == ScopeType.REMOVE)
                {
                    booleanDef = {
                            "tools" : logoQuery,
                            "targets" : target,
                            "operationType" : BooleanOperationType.SUBTRACTION
                        };
                }
                else if (definition.scopeType == ScopeType.INTERSECT)
                {
                    booleanDef = {
                            "tools" : target,
                            "targets" : logoQuery,
                            "operationType" : BooleanOperationType.SUBTRACT_COMPLEMENT,
                            "keepTools" : true
                        };
                }

                opBoolean(context, id + "booleanLogo", booleanDef);

                if (definition.scopeType == ScopeType.INTERSECT)
                {
                    opBoolean(context, id + "booleanSubtractIntersect", {
                                "tools" : logoQuery,
                                "targets" : target,
                                "operationType" : BooleanOperationType.SUBTRACTION,
                                "keepTools" : true
                            });
                }

                if (definition.scopeType == ScopeType.REMOVE)
                {
                    toColor = qCreatedBy(id + "booleanLogo", EntityType.FACE);
                }
            }

            // Groups and names the new bodies.
            if (definition.scopeType == ScopeType.NEW || definition.scopeType == ScopeType.SURFACE)
            {
                opCreateCompositePart(context, id + "compositePartLogo", {
                            "bodies" : logoQuery,
                            "closed" : true
                        });

                logoQuery = qCreatedBy(id + "compositePartLogo", EntityType.BODY);
                toColor = logoQuery;

                setProperty(context, {
                            "entities" : logoQuery,
                            "propertyType" : PropertyType.NAME,
                            "value" : "Logo"
                        });
            }

            // Sets the appearance of the result.
            var thisColor = color(1, 1, 1);

            if (definition.colorResults)
            {
                const rgb = hexToRGB(definition.color);

                thisColor = color(rgb[0] / 255, rgb[1] / 255, rgb[2] / 255);
            }

            try silent
            {
                if (definition.colorResults)
                {
                    setProperty(context, {
                                "entities" : toColor,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : thisColor
                            });
                }
                else
                {
                    if (definition.scopeType == ScopeType.NEW || definition.scopeType == ScopeType.SURFACE)
                    {
                        setProperty(context, {
                                    "entities" : toColor,
                                    "propertyType" : PropertyType.APPEARANCE,
                                    "value" : color(1, 1, 1)
                                });
                    }
                }
            }
        }
        catch
        {
            message = "Projection failed: Make sure your logo is completely on the part.";
            failedExtrude = true;

            addDebugEntities(context, debugEdgesNormal, DebugColor.RED);
            addDebugLine(context, originalToPlane.origin, normalPlaneOriginal.origin, DebugColor.CYAN);
            addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);
            addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);
            addDebugPoint(context, normalPlaneOriginal.origin, DebugColor.CYAN);
        }

        // Deletes the helper geometry.
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });

        // Reports the hint or failure message.
        if (!isUndefinedOrEmptyString(message))
        {
            reportFeatureInfo(context, id, message);
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the faces of the target body that lie under the sketch faces.
 *
 * @param definition {map} : Feature definition, which supplies the target face.
 * @param toPlane {Plane} : Target plane. Rays are cast against its normal.
 * @param patternedFaces {query} : Sketch faces to cast rays from.
 *
 * @return {query} : Returns the faces that were hit.
 */
function findFacesToSplit(context, id, definition, toPlane, patternedFaces)
{
    // Surface parameters sampled on each sketch face.
    const checkLocations = [
            vector(0.0, 0.0),
            vector(0.0, 0.5),
            vector(0.0, 1.0),
            vector(0.5, 0.0),
            vector(0.5, 0.5),
            vector(0.5, 1.0),
            vector(1.0, 0.0),
            vector(1.0, 0.5),
            vector(1.0, 1.0)
        ];

    var toReturn = qNothing();
    const evFaces = evaluateQuery(context, patternedFaces);

    // Casts a ray from each sample point and collects the faces hit.
    for (var i = 0; i < size(checkLocations); i += 1)
    {
        for (var k = 0; k < size(evFaces); k += 1)
        {
            const rayOrigin = evFaceTangentPlane(context, {
                            "face" : evFaces[k],
                            "parameter" : checkLocations[i]
                        }).origin;

            const ray = evRaycast(context, {
                        "entities" : qOwnedByBody(qOwnerBody(definition.face), EntityType.FACE),
                        "ray" : line(rayOrigin, -toPlane.normal),
                        "closest" : true
                    });

            const hitFace = ray[0].entity;

            toReturn = qUnion([toReturn, hitFace]);
        }
    }

    return toReturn;
}

// Borrowed from Neil's frame feature, Thanks Neil!

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Instantiates the sketch profile and returns its faces.
 *
 * @param definition {map} : Feature definition with the keys profileSketch and includeInnerFaces.
 *
 * @return {{
 *              @field sketchQuery {query} : Faces of the sketch profile.
 *              @field toDelete {query} : Vertices and edges of the sketch profile.
 * }}
 */
function GetSketchQuery(context is Context, id is Id, definition is map)
{
    var toReturn = {};
    toReturn.toDelete = qNothing();
    toReturn.sketchQuery = qNothing();

    // Prepares the instantiator for the sketch.
    const profileId = id + "sketch";
    const instantiator = newInstantiator(profileId);

    // Selections from element libraries pass in qEverything(EntityType.BODY), which needs to be filtered
    // Sketch selections outside element libraries should be unaffected.
    verify(definition.profileSketch.partQuery != undefined, ErrorStringEnum.FRAME_SELECT_PROFILE, {
                "faultyParameters" : ["profileSketch"] });
    definition.profileSketch.partQuery = definition.profileSketch.partQuery->qSketchFilter(SketchObject.YES);

    // Adds and creates the sketch instance.
    try silent
    {
        addInstance(instantiator, definition.profileSketch, {});
    }
    catch
    {
        throw regenError(ErrorStringEnum.FRAME_SELECT_PROFILE, ["profileSketch"]);
    }
    instantiate(context, instantiator);

    // Gets the sketch faces and the geometry to delete later.
    toReturn.sketchQuery = qCreatedBy(profileId, EntityType.FACE);
    toReturn.toDelete = qUnion([qCreatedBy(profileId, EntityType.VERTEX), qCreatedBy(profileId, EntityType.EDGE)]);

    if (!definition.includeInnerFaces)
    {
        // Get all one-sided edges of the input faces.
        const oneSidedEdges = qEdgeTopologyFilter(qEdgeAdjacent(toReturn.sketchQuery, EntityType.EDGE), EdgeTopology.ONE_SIDED);

        // Get all the faces touching the one sided edges.
        toReturn.sketchQuery = qAdjacent(oneSidedEdges, AdjacencyType.EDGE, EntityType.FACE);
    }

    return toReturn;
}

/**
 * Returns the red, green and blue values of a hex color string.
 *
 * @param hex {string} : Six hex characters as RRGGBB, without the number sign.
 *
 * @return {array} : Returns three numbers from 0 to 255, or zeros if the length is not six.
 */
function hexToRGB(hex)
{
    // Remove the '#' symbol if present.
    // var hex = hexColor.replace("#", "");

    // Split the hex color string into an array of characters.
    const hexArray = splitIntoCharacters(hex);

    // Ensures that the array has 6 characters (RRGGBB).
    if (size(hexArray) != 6)
    {
        // Returns black for invalid input.
        return [0, 0, 0]; // Default to black or another appropriate value.
    }

    // Define a map to convert hex characters to decimal values.
    const hexMap = {
            '0' : 0, '1' : 1, '2' : 2, '3' : 3, '4' : 4, '5' : 5, '6' : 6, '7' : 7,
            '8' : 8, '9' : 9, 'A' : 10, 'B' : 11, 'C' : 12, 'D' : 13, 'E' : 14, 'F' : 15,
            'a' : 10, 'b' : 11, 'c' : 12, 'd' : 13, 'e' : 14, 'f' : 15
        };

    // Convert each character to its corresponding decimal value.
    const r = 16 * hexMap[hexArray[0]] + hexMap[hexArray[1]];
    const g = 16 * hexMap[hexArray[2]] + hexMap[hexArray[3]];
    const b = 16 * hexMap[hexArray[4]] + hexMap[hexArray[5]];

    return [r, g, b];
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Writes the dragged manipulator offsets to the definition.
 *
 * @param definition {map} : Feature definition.
 * @param newManipulators {map} : Manipulators that were changed.
 *
 * @return {map} : Returns the updated definition.
 */
export function ManipulatorChange(context is Context, definition is map, newManipulators is map) returns map
{
    if (newManipulators["manip1"] is map)
        definition.dx = newManipulators["manip1"].offset;

    if (newManipulators["manip2"] is map)
        definition.dy = newManipulators["manip2"].offset;

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Resets the offsets and detects the type of target when the target selection changes.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : Returns the updated definition.
 */
export function EditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    if (oldDefinition.face != definition.face)
    {
        definition.dx = 0 * inch;
        definition.dy = 0 * inch;
        definition.dy = 0 * inch;

        // An empty selection or a face counts as a face target.
        if (!isQueryEmpty(context, qEntityFilter(definition.face, EntityType.FACE)) || isQueryEmpty(context, definition.face))
        {
            definition.isFace = true;
        }
        else
        {
            definition.isFace = false;
        }
    }

    return definition;
}


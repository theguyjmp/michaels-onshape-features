
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1605;
import(path : "onshape/std/geometry.fs", version : "1605.0");

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// References:
// Multi variable - https://cad.onshape.com/documents/5b149a2e62fd9a4d311d3acf/v/3b9130be6cdda2b90f41a49e/e/9bfaabe7652c8cc78902056b

// Imports an icon, the door part studio and supporting studios.
icon::import(path : "107e1c27bee91836ca6f6548", version : "baecac10055c82481a228c6a");
door::import(path : "68881fd32bbdeed0456a30f4", version : "f18c9733ea7dabc9a050f1b0");
export import(path : "c7c08274a0d273b9a5f5b47d/0e2196c32b0b5b68264fb055/f0868abba1da15c8f6e98137", version : "e4fb18949b9851941fef2cd4");
export import(path : "c7c08274a0d273b9a5f5b47d/9cc283975b51cc46c93878d1/dac5baeb73168dedecff52b9", version : "44ded57474bda15f5b3c3fbd");
export import(path : "c7c08274a0d273b9a5f5b47d/98df4e0add2de4723287b7ae/0a6ca3372b885f4c55a46bf3", version : "83102ddc20bcf2eb86c6f1a5");

annotation {
        "Feature Type Name" : "Door",
        "Editing Logic Function" : "editLogic",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Creates doors using sketch faces as location guides. <br>",
    }
export const door = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Name and placement parameters.
        annotation { "Name" : "Name", "Default" : "Door" }
        definition.name is string;

        annotation { "Name" : "Sketch face", "Filter" : EntityType.FACE }
        definition.face is Query;

        annotation { "Name" : "Flip placement", "UIHint" : UIHint.PRIMARY_AXIS }
        definition.oppositeDirectionMateAxis1 is boolean;

        // Main door dimension parameters.
        annotation { "Group Name" : "Main", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Door thickness" }
            isLength(definition.thickness, { (inch) : [-1e5, 1.75, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Face Offset" }
            isLength(definition.faceOffset, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Clearance around door" }
            isLength(definition.clearanceDoor, { (inch) : [-1e5, .125, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Clearance below door" }
            isLength(definition.clearanceDoorBottom, { (inch) : [-1e5, .5, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Double door" }
            definition.doubleDoor is boolean;

            if (definition.doubleDoor)
            {
                annotation { "Name" : "Clearance between doors" }
                isLength(definition.doubleDoorGap, { (inch) : [-1e5, .125, 1e5] } as LengthBoundSpec);
            }

            // annotation { "Name" : "Closed composite", "Default" : true }
            // definition.closedComposite is boolean;
        }

        // Rail parameters.
        annotation { "Group Name" : "Rails", "Collapsed By Default" : true }
        {

            annotation { "Name" : "Rail width (top)" }
            isLength(definition.railTop, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Rail width (bottom)" }
            isLength(definition.railBottom, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Rail width (middle)" }
            isLength(definition.railMiddle, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);
        }

        // Stile parameters.
        annotation { "Group Name" : "Stiles", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Stile qty (middle)" }
            isInteger(definition.stileQty, { (unitless) : [0, 0, 10000] } as IntegerBoundSpec);

            annotation { "Name" : "Stile width (left)" }
            isLength(definition.stileLeft, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Stile width (right)" }
            isLength(definition.stileRight, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Stile width (middle)" }
            isLength(definition.stileMiddle, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);
        }
        // Panel profile parameters.
        annotation { "Group Name" : "Panel", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Panel profile" }
            definition.panelProfile is boolean;

            if (definition.panelProfile)
            {
                annotation { "Name" : "Same studio profile", "Default" : true }
                definition.sameStudioBoolean is boolean;

                if (definition.sameStudioBoolean == true)
                {
                    annotation { "Name" : "Profile to sweep", "Filter" : EntityType.FACE }
                    definition.sameStudioProfile is Query;

                    // When selecting mate connectors, I prefer having the default option to pick an existing mate connector, then a button to make create a connector. See below:
                    annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                    definition.sameStudioProfileOriginMate is Query;
                }
                else
                {
                    annotation { "Name" : "Profile to sweep" }
                    definition.otherStudioProfileDef is PartStudioData;

                    annotation { "Name" : "Profile Origin", "UIHint" : "HORIZONTAL_ENUM" }
                    definition.otherStudioOrigin is OTHER_STUDIO_ORIGIN;

                    if (definition.otherStudioOrigin == OTHER_STUDIO_ORIGIN.PART)
                    {
                        annotation { "Name" : "Origin Placement" }
                        definition.otherOriginPlacement is OTHER_ORIGIN_PLACEMENT;
                    }

                    annotation { "Name" : "Offset x" }
                    isLength(definition.otherStudioOffsetX, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                    annotation { "Name" : "Offset y" }
                    isLength(definition.otherStudioOffsetY, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
                }

                // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
                // To have the flip arrow on the next row use this: "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }

                annotation { "Name" : "Flip primary axis", "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW], "Default" : true }
                definition.oppositeDirectionMateAxis is boolean;

                annotation { "Name" : "Reorient secondary axis", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : AxisType.MINUS_Y } // The default enum selection is PLUS_X.
                definition.secondaryAxisType is AxisType;
            }
        }
        // Jamb and architrave profile parameters.
        annotation { "Group Name" : "Jamb / architrave", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Jamb & architrave" }
            definition.jambAndArchitrave is boolean;

            if (definition.jambAndArchitrave)
            {
                annotation { "Name" : "Same studio profile", "Default" : true }
                definition.sameStudioBoolean2 is boolean;

                if (definition.sameStudioBoolean2 == true)
                {
                    annotation { "Name" : "Profile to sweep", "Filter" : EntityType.FACE }
                    definition.sameStudioProfile2 is Query;

                    // When selecting mate connectors, I prefer having the default option to pick an existing mate connector, then a button to make create a connector. See below:
                    annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                    definition.sameStudioProfileOriginMate2 is Query;
                }
                else
                {
                    annotation { "Name" : "Profile to sweep" }
                    definition.otherStudioProfileDef2 is PartStudioData;

                    annotation { "Name" : "Profile Origin", "UIHint" : "HORIZONTAL_ENUM" }
                    definition.otherStudioOrigin2 is OTHER_STUDIO_ORIGIN;

                    if (definition.otherStudioOrigin2 == OTHER_STUDIO_ORIGIN.PART)
                    {
                        annotation { "Name" : "Origin Placement" }
                        definition.otherOriginPlacement2 is OTHER_ORIGIN_PLACEMENT;
                    }

                    annotation { "Name" : "Offset x" }
                    isLength(definition.otherStudioOffsetX2, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

                    annotation { "Name" : "Offset y" }
                    isLength(definition.otherStudioOffsetY2, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
                }

                // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
                // To have the flip arrow on the next row use this: "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }

                annotation { "Name" : "Flip primary axis", "Default" : false, "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }
                definition.oppositeDirectionMateAxis2 is boolean;

                annotation { "Name" : "Reorient secondary axis", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : AxisType.PLUS_Y } // The default enum selection is PLUS_X.
                definition.secondaryAxisType2 is AxisType;
            }
        }

        // Middle rail parameters.
        annotation { "Name" : "Middle rails", "Item name" : "middle rail", "Item label template" : "Middle rail", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
        definition.groups is array;
        for (var group in definition.groups)
        {
            annotation { "Name" : "Distance from rail below" }
            isLength(group.fromRailBelowg, { (inch) : [-1e5, 20, 1e5] } as LengthBoundSpec);

            annotation { "Name" : "Override settings" }
            group.overrideSettings is boolean;

            if (group.overrideSettings)
            {
                annotation { "Name" : "Rail width (middle)" }
                isLength(group.railMiddleg, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);

                annotation { "Name" : "Stile qty (middle)" }
                isInteger(group.stileQtyg, { (unitless) : [0, 1, 10000] } as IntegerBoundSpec);

                annotation { "Name" : "Stile width (middle)" }
                isLength(group.stileMiddleg, { (inch) : [-1e5, 6, 1e5] } as LengthBoundSpec);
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

        cadsharpUrlPredicate(definition);
    }
    {
        // Builds the doors only when not suppressed by logic.
        if (!suppressByLogicFunctionPascoe(id, context, definition).bool)
        {
            const instantiator = newInstantiator(id + "inst1", {});
            var queries = [];
            var mirrorPlanes = [];
            var toDelete = 0;
            var toColor = 0;

            // Create empty arrays for storing looped values below.
            var rail = {};
            var stile = {};
            rail.width = [];
            stile.qty = [definition.stileQty];
            stile.width = [];
            var fromRailBelow = [];

            // Duplicates values 8 times within each array.
            for (var i = 0; i < 8; i += 1)
            {
                rail.width = append(rail.width, definition.railMiddle);
                stile.width = append(stile.width, definition.stileMiddle);
                stile.qty = append(stile.qty, definition.stileQty);
                fromRailBelow = append(fromRailBelow, 8 * inch);
            }

            // Replaces array values as they are input by the user.
            for (var i = 0; i < size(definition.groups); i += 1)
            {
                fromRailBelow[i] = definition.groups[i].fromRailBelowg;

                if (definition.groups[i].overrideSettings)
                {
                    rail.width[i] = definition.groups[0].railMiddleg;
                    stile.qty[i + 1] = definition.groups[i].stileQtyg;
                    stile.width[i + 1] = definition.groups[i].stileMiddleg;
                }
            }

            // Loops through each selected face to add a door instance.
            const faces = evaluateQuery(context, definition.face);

            for (var k = 0; k < size(faces); k += 1)
            {
                try
                {
                    // Finds the bottom and top edges of the face.
                    const evalPlane = evFaceTangentPlane(context, {
                                "face" : faces[k],
                                "parameter" : vector(0.5, 0.0)
                            });

                    const edges = qAdjacent(faces[k], AdjacencyType.EDGE, EntityType.EDGE);
                    const closestDownward = qClosestTo(edges, vector(0, 0, -1000) * inch);
                    // debug(context, qIntersection([edges, closestDownward]), DebugColor.RED);
                    const closestUpward = qClosestTo(edges, vector(0, 0, 1000) * inch);
                    const bottomEdge = qClosestTo(closestDownward, evalPlane.origin);
                    const topEdge = qParallelEdges(closestUpward, bottomEdge);

                    // Measures the width and height.
                    const width = evLength(context, {
                                "entities" : bottomEdge
                            });
                    const height = evDistance(context, {
                                    "side0" : bottomEdge,
                                    "side1" : topEdge
                                }).distance;

                    // Calculates the door position and its mirror plane.
                    const direction = !definition.oppositeDirectionMateAxis1 ? 1 : -1;
                    var newOrigin = planeToWorld3D(evalPlane) * (vector(0 * inch, 0 * inch, (-definition.thickness / 2 - definition.faceOffset) * direction));
                    var newPosition = plane(newOrigin, cross(evalPlane.normal, evalPlane.x), evalPlane.x * direction);
                    mirrorPlanes = append(mirrorPlanes, plane(newPosition.origin, newPosition.x, yAxis(newPosition)));

                    // Adds an instance of the door with the dialog values as its configuration.
                    var q = addInstance(instantiator, door::build,
                    { "configuration" : {
                                "x" : width,
                                "y" : definition.thickness,
                                "z" : height,
                                "stileLeft" : definition.stileLeft,
                                "stileRight" : definition.stileRight,
                                "railTop" : definition.railTop,
                                "railBottom" : definition.railBottom,
                                "clearanceDoor" : definition.clearanceDoor,
                                "clearanceDoorBottom" : definition.clearanceDoorBottom,
                                "doubleDoor" : definition.doubleDoor,
                                "doubleDoorGap" : definition.doubleDoorGap,
                                "name" : definition.name,
                                "rail1Width" : rail.width[0],
                                "rail2Width" : rail.width[1],
                                "rail3Width" : rail.width[2],
                                "rail4Width" : rail.width[3],
                                "rail5Width" : rail.width[4],
                                "rail6Width" : rail.width[5],
                                "rail7Width" : rail.width[6],
                                "panel1Height" : fromRailBelow[0],
                                "panel2Height" : fromRailBelow[1],
                                "panel3Height" : fromRailBelow[2],
                                "panel4Height" : fromRailBelow[3],
                                "panel5Height" : fromRailBelow[4],
                                "panel6Height" : fromRailBelow[5],
                                "panel7Height" : fromRailBelow[6],
                                "List_VRUGRzcbN4XQ93" : size(definition.groups) == 0 ? "_" ~ "0" : "_" ~ toString(size(definition.groups)), // Middle rail qty 0 - 7.
                                "stile1Qty" : stile.qty[0],
                                "stile2Qty" : stile.qty[1],
                                "stile3Qty" : stile.qty[2],
                                "stile4Qty" : stile.qty[3],
                                "stile5Qty" : stile.qty[4],
                                "stile6Qty" : stile.qty[5],
                                "stile7Qty" : stile.qty[6],
                                "stile8Qty" : stile.qty[7],
                                "stileWidthAt1" : stile.width[0],
                                "stileWidthAt2" : stile.width[1],
                                "stileWidthAt3" : stile.width[2],
                                "stileWidthAt4" : stile.width[3],
                                "stileWidthAt5" : stile.width[4],
                                "stileWidthAt6" : stile.width[5],
                                "stileWidthAt7" : stile.width[6],
                                "stileWidthAt8" : stile.width[7],
                            // "closedComposite" : definition.closedComposite
                            },
                            "transform" : transform(XY_PLANE, newPosition)
                        });

                    queries = append(queries, q);
                    q = append(queries, q);

                }
                catch
                {
                }
            }

            // }

            // Creates the instances.
            instantiate(context, instantiator);

            var smallerSurfaces = 0;
            var largestSurfaces = 0;

            // Separates the solids from the sketch surfaces of each door.
            for (var k = 0; k < size(faces); k += 1)
            {
                const parts = qBodyType(queries[k], BodyType.SOLID);
                const surfaces = qBodyType(queries[k], BodyType.SHEET);
                const surfaceFaces = qOwnedByBody(surfaces, EntityType.FACE);
                const nonSolidBodies = qSubtraction(queries[k], parts);
                largestSurfaces = largestSurfaces == 0 ? qLargest(surfaceFaces) : qUnion([largestSurfaces, qLargest(surfaceFaces)]);
                smallerSurfaces = smallerSurfaces == 0 ? qSubtraction(surfaceFaces, largestSurfaces) : qUnion([smallerSurfaces, qSubtraction(surfaceFaces, largestSurfaces)]);
                toDelete = toDelete == 0 ? nonSolidBodies : qUnion([toDelete, nonSolidBodies]);
            }

            // Evaluate paths & prepare for transforms.

            // Sweeps the panel profile.
            if (definition.panelProfile)
            {
                try
                {
                    const pathFaces = evaluateQuery(context, smallerSurfaces);

                    // Required for opPattern.
                    var queryPaths = [];
                    var transforms = [];
                    var instanceNames = [];
                    var transformPlanes = [];

                    // Finds the path edges and profile plane of each panel face.
                    var count = -1;
                    for (var edges in pathFaces)
                    {
                        count = count + 1;

                        var loopedEdges;
                        var sketchEntityLogic = evaluateQuery(context, qSketchFilter(pathFaces[count], SketchObject.YES));

                        if (size(sketchEntityLogic) == 1)
                        {
                            var trackingQs = [];
                            for (var edge in evaluateQuery(context, definition.excludedEdges))
                            {
                                const edgeTracking = startTracking(context, { "subquery" : edge, "lastOperationId" : lastModifyingOperationId(context, edge) });
                                trackingQs = append(trackingQs, edgeTracking);
                            }
                            loopedEdges = qSubtraction(qAdjacent(pathFaces[count], AdjacencyType.VERTEX, EntityType.EDGE), qUnion(trackingQs));
                        }
                        else
                        {
                            // loopedEdges =
                            //     qSubtraction(
                            //     qAdjacent(pathFaces[count], AdjacencyType.EDGE, EntityType.EDGE),
                            //     definition.excludedEdges
                            //     );

                            loopedEdges = qAdjacent(pathFaces[count], AdjacencyType.VERTEX, EntityType.EDGE);
                        }

                        const evalLoopedEdges = evaluateQuery(context, loopedEdges);
                        const tangentPlane = evFaceTangentPlaneAtEdge(context, {
                                    "edge" : evalLoopedEdges[0],
                                    "face" : pathFaces[count],
                                    "parameter" : .5,
                                    "usingFaceOrientation" : true
                                });
                        const edgeTangent = evEdgeTangentLine(context, {
                                    "edge" : evalLoopedEdges[0],
                                    "parameter" : .5,
                                    "face" : pathFaces[count]
                                });
                        const xDirection = -cross(edgeTangent.direction, tangentPlane.normal);
                        const normalTangentPlane = plane(tangentPlane.origin, edgeTangent.direction, xDirection);

                        // Required for opPattern.
                        queryPaths = append(queryPaths, loopedEdges);
                        instanceNames = append(instanceNames, "face" ~ count);
                        transformPlanes = append(transformPlanes, normalTangentPlane);
                    }

                    // Patterns profile to each selected path.

                    const profileFunction = profileFunctionPascoe(id, context,
                        definition.sameStudioBoolean,
                        definition.sameStudioProfile,
                        definition.sameStudioProfileOriginMate,
                        definition.otherStudioProfileDef,
                        definition.otherStudioOrigin,
                        definition.otherOriginPlacement,
                        definition.otherStudioOffsetX,
                        definition.otherStudioOffsetY,
                        definition.oppositeDirectionMateAxis,
                        definition.secondaryAxisType,
                        transformPlanes,
                        1);

                    toDelete = toDelete == 0 ? profileFunction.toDelete : qUnion([toDelete, profileFunction.toDelete]);

                    // Sweeps profiles.

                    var queryParts;
                    var pairs;
                    var partsToMirror = [];
                    var mirrorTransforms = [];
                    var mirrorIdArray = [];
                    var count2 = -1;
                    var count3 = -1;

                    // Sweeps each profile and groups the parts in pairs for mirroring.
                    for (var edges in transformPlanes)
                    {
                        count2 = count2 + 1;

                        // Finds each patterned instance. instanceNames is an array.
                        var profileFace = profileFunction.profiles["profile" ~ count2];
                        toDelete = toDelete == 0 ? profileFace : qUnion([toDelete, profileFace]);
                        var sweptParts = qNothing();

                        try
                        {
                            opSweep(context, id + "sweep1" + count2, {
                                        "profiles" : profileFace,
                                        "path" : queryPaths[count2]
                                    });

                            sweptParts = qCreatedBy(id + "sweep1" + count2, EntityType.BODY);
                            queryParts = count2 == 0 ? sweptParts : qUnion([queryParts, sweptParts]);
                            toColor = toColor == 0 ? sweptParts : qUnion([toColor, sweptParts]);
                        }

                        // Checks if the count is even.
                        if (count2 % 2 == 0)
                        {
                            pairs = sweptParts;
                        }
                        else // The count is odd.
                        {
                            count3 = count3 + 1;
                            pairs = qUnion([pairs, sweptParts]);
                            partsToMirror = append(partsToMirror, pairs);
                            mirrorTransforms = append(mirrorTransforms, mirrorAcross(mirrorPlanes[count3]));
                            mirrorIdArray = append(mirrorIdArray, toString(count3));
                            pairs = qNothing();
                        }

                        var patternedSurfaces = qPatternInstances(id + "pattern1", instanceNames[count2], EntityType.FACE);
                        // surfacesToDelete = qUnion([surfacesToDelete, patternedSurfaces]);
                    }

                    const patternId = id + "pattern"; // Thanks Alex!

                    // Mirrors each pair of panel parts.
                    for (var i = 0; i < size(faces); i += 1)
                    {
                        opPattern(context, patternId + "pattern" + i, {
                                    "entities" : partsToMirror[i],
                                    "transforms" : [mirrorTransforms[i]],
                                    "instanceNames" : [toString(i)]
                                });
                    }
                }
            }
            // Sweeps the jamb and architrave profile.
            if (definition.jambAndArchitrave)
            {
                try
                {
                    const pathFaces = evaluateQuery(context, largestSurfaces);

                    // Required for opPattern.
                    var queryPaths = [];
                    var transforms = [];
                    var instanceNames = [];
                    var transformPlanes = [];

                    var count = -1;
                    // Finds the path edges and profile plane of each outer face.
                    for (var edges in pathFaces)
                    {
                        count = count + 1;

                        var loopedEdges;
                        var sketchEntityLogic = evaluateQuery(context, qSketchFilter(pathFaces[count], SketchObject.YES));

                        if (size(sketchEntityLogic) == 1)
                        {
                            var trackingQs = [];
                            for (var edge in evaluateQuery(context, definition.excludedEdges))
                            {
                                const edgeTracking = startTracking(context, { "subquery" : edge, "lastOperationId" : lastModifyingOperationId(context, edge) });
                                trackingQs = append(trackingQs, edgeTracking);
                            }
                            loopedEdges = qSubtraction(qAdjacent(pathFaces[count], AdjacencyType.VERTEX, EntityType.EDGE), qUnion(trackingQs));
                        }
                        else
                        {
                            const e = qAdjacent(pathFaces[count], AdjacencyType.VERTEX, EntityType.EDGE);

                            const evalPlane = evFaceTangentPlane(context, {
                                        "face" : pathFaces[count],
                                        "parameter" : vector(0.5, 0.0)
                                    });

                            const bottomEdge = qClosestTo(e, evalPlane.origin);

                            // Remove bottom edge.
                            loopedEdges = qSubtraction(e, bottomEdge);

                            // loopedEdges = qAdjacent(pathFaces[count], AdjacencyType.VERTEX, EntityType.EDGE);
                        }

                        const evalLoopedEdges = evaluateQuery(context, loopedEdges);
                        const tangentPlane = evFaceTangentPlaneAtEdge(context, {
                                    "edge" : evalLoopedEdges[0],
                                    "face" : pathFaces[count],
                                    "parameter" : .5,
                                    "usingFaceOrientation" : true
                                });
                        const edgeTangent = evEdgeTangentLine(context, {
                                    "edge" : evalLoopedEdges[0],
                                    "parameter" : .5,
                                    "face" : pathFaces[count]
                                });
                        const xDirection = -cross(edgeTangent.direction, tangentPlane.normal);
                        var normalTangentPlane = plane(tangentPlane.origin, edgeTangent.direction, xDirection);
                        normalTangentPlane = plane(planeToWorld(normalTangentPlane, vector(-definition.clearanceDoor, 0 * inch)), normalTangentPlane.normal, normalTangentPlane.x);

                        // Required for opPattern.
                        queryPaths = append(queryPaths, loopedEdges);
                        instanceNames = append(instanceNames, "face" ~ count);
                        transformPlanes = append(transformPlanes, normalTangentPlane);
                    }

                    // Patterns profile to each selected path.

                    const profileFunction = profileFunctionPascoe(id, context,
                        definition.sameStudioBoolean2,
                        definition.sameStudioProfile2,
                        definition.sameStudioProfileOriginMate2,
                        definition.otherStudioProfileDef2,
                        definition.otherStudioOrigin2,
                        definition.otherOriginPlacement2,
                        definition.otherStudioOffsetX2,
                        definition.otherStudioOffsetY2,
                        definition.oppositeDirectionMateAxis2,
                        definition.secondaryAxisType2,
                        transformPlanes,
                        2);

                    toDelete = toDelete == 0 ? profileFunction.toDelete : qUnion([toDelete, profileFunction.toDelete]);

                    // Sweeps profiles.

                    var queryParts;
                    var count2 = -1;

                    // Sweeps each profile.
                    for (var edges in transformPlanes)
                    {
                        count2 = count2 + 1;

                        // Finds each patterned instance. instanceNames is an array.
                        var profileFace = profileFunction.profiles["profile" ~ count2];
                        toDelete = toDelete == 0 ? profileFace : qUnion([toDelete, profileFace]);

                        try
                        {
                            opSweep(context, id + "sweep2" + count2, {
                                        "profiles" : profileFace,
                                        "path" : queryPaths[count2]
                                    });

                            var sweptParts = qCreatedBy(id + "sweep2" + count2, EntityType.BODY);
                            queryParts = count2 == 0 ? sweptParts : qUnion([queryParts, sweptParts]);
                            toColor = toColor == 0 ? sweptParts : qUnion([toColor, sweptParts]);
                        }

                        var patternedSurfaces = qPatternInstances(id + "pattern2", instanceNames[count2], EntityType.FACE);
                        // surfacesToDelete = qUnion([surfacesToDelete, patternedSurfaces]);
                    }
                }
            }

            // Deletes the temporary bodies and colors the swept parts white.
            if (toDelete != 0)
            {
                opDeleteBodies(context, id + "Spring_Cleaning", {
                            "entities" : toDelete
                        });
            }
            if (toColor != 0)
            {
                setProperty(context, {
                            "entities" : toColor,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(1, 1, 1)
                        });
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

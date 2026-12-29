
//_________________________________________________________________________________________________________________________
//
// This is a derivation of Selection fillet from Evan Reese. Thanks Evan!
// https://cad.onshape.com/documents/03d360e7ad4f6762d65fac6f/v/8f03a7b2c9db15fd84e88b8a/e/7aa592d4ddb8c61a41a92b43
//_________________________________________________________________________________________________________________________

FeatureScript 1847;
// Imports the standard libraries and enums used by the dialog.
import(path : "onshape/std/geometry.fs", version : "1847.0");
import(path : "onshape/std/feature.fs", version : "1847.0");
export import(path : "onshape/std/filletcrosssection.gen.fs", version : "1847.0");
export import(path : "onshape/std/chamfertype.gen.fs", version : "1847.0");
import(path : "onshape/std/valueBounds.fs", version : "1847.0");

// Imports an icon.
icon::import(path : "87a52fbbeb14b16930eb25df", version : "58cafb9b6e4d066a1da26742");

/**
 * Enum for the type of blend. Only fillet is wired up in this feature.
 *
 * @value Fillet : Fillet.
 * @value Chamfer : Chamfer.
 */
export enum featureType
{
    Fillet,
    Chamfer
}

// Bounds for the fillet radius.
export const QF_LENGTH_BOUNDS =
{
            (meter) : [0, 0.025, 500],
            (centimeter) : 2.5,
            (millimeter) : .3,
            (inch) : .01,
            (foot) : 0.1,
            (yard) : 0.025
        } as LengthBoundSpec;

// Bounds for the minimum and maximum edge lengths.
export const MIN_LENGTH_BOUNDS =
{
            (meter) : [0, 0.025, 500],
            (centimeter) : .1,
            (millimeter) : 1,
            (inch) : .125,
            (foot) : 0.1,
            (yard) : 0.025
        } as LengthBoundSpec;


/**
 * Enum for the kind of geometry a selection starts from.
 *
 * @value EDGE : Edge.
 * @value FACE : Face.
 * @value FEATURE : Feature.
 * @value BODY : Body.
 */
export enum selectionType
{
    annotation { "Name" : "Edge" }
    EDGE,
    annotation { "Name" : "Face" }
    FACE,
    annotation { "Name" : "Feature" }
    FEATURE,
    annotation { "Name" : "Body" }
    BODY
}

/**
 * Enum for how a selection combines with the running selection.
 *
 * @value ADD : Add.
 * @value SUBTRACT : Subtract.
 * @value INTERSECT : Intersect.
 */
export enum inclusionType
{
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT,
    annotation { "Name" : "Intersect" }
    INTERSECT
}

/**
 * Enum for how an edge selection is expanded.
 *
 * @value MATCHING : Matching.
 * @value TANGENT : Tangent connected.
 * @value LOOP : Loop or chain connected.
 * @value PARALLEL : Parallel.
 * @value NONE : None.
 */
export enum edgeSelection
{
    annotation { "Name" : "Matching" }
    MATCHING,
    annotation { "Name" : "Tangent connected" }
    TANGENT,
    annotation { "Name" : "Loop/chain connected" }
    LOOP,
    annotation { "Name" : "Parallel" }
    PARALLEL,
    annotation { "Name" : "None" }
    NONE,
}

/**
 * Enum for how a face selection is expanded.
 *
 * @value MATCHING : Matching.
 * @value PROTRUSION : Protrusion.
 * @value POCKET : Pocket.
 * @value HOLE : Hole.
 * @value TANGENT : Tangent connected.
 * @value BOUNDED : Bounded faces.
 * @value PARALLEL : Parallel.
 * @value NONE : None.
 */
export enum faceSelection
{
    annotation { "Name" : "Matching" }
    MATCHING,
    annotation { "Name" : "Protrusion" }
    PROTRUSION,
    annotation { "Name" : "Pocket" }
    POCKET,
    annotation { "Name" : "Hole" }
    HOLE,
    annotation { "Name" : "Tangent connected" }
    TANGENT,
    annotation { "Name" : "Bounded faces" }
    BOUNDED,
    annotation { "Name" : "Parallel" }
    PARALLEL,
    annotation { "Name" : "None" }
    NONE,

}

/**
 * Enum for which edges of the selected bodies are used.
 *
 * @value ALL : All.
 * @value CONVEXITY : Convexity.
 * @value DIRECTION : Direction.
 * @value LENGTH : Edge length.
 */
export enum bodySelection
{
    annotation { "Name" : "All" }
    ALL,
    annotation { "Name" : "Convexity" }
    CONVEXITY,
    annotation { "Name" : "Direction" }
    DIRECTION,
    annotation { "Name" : "Edge length" }
    LENGTH,
}

// Bounds for the chamfer angle, used only by the commented out chamfer options.
const CHAMFER_ANGLE_BOUNDS =
{
            (degree) : [0.1, 45, 179.9],
            (radian) : 0.25 * PI
        } as AngleBoundSpec;


annotation { "Feature Type Name" : "Multi fillet", "Icon" : icon::BLOB_DATA }
export const multiFillet = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // annotation { "Name" : "Feature type", "UIHint" : "HORIZONTAL_ENUM" }
        // definition.featureType is featureType;

        // Pause parameter, which previews the selection without filleting.
        annotation { "Name" : "Pause regeneration", "Default" : false }
        definition.pause is boolean;

        // Selection parameters, one array item per selection step.
        annotation {
                    "Name" : "Build a selection",
                    "Item name" : "Selection",
                    "Item label template" : "#name",
                    "UIHint" : [UIHint.ALLOW_QUERY_ORDER, UIHint.COLLAPSE_ARRAY_ITEMS] }
        definition.seeds is array;
        for (var seed in definition.seeds)
        {
            annotation { "Name" : "Name", "Default" : "Selection ##" } // Hidden name to combine itemName and prefix.
            seed.name is string;

            annotation { "Name" : "Boolean type", "UIHint" : "HORIZONTAL_ENUM", "UIHint" : "SHOW_LABEL" }
            seed.inclType is inclusionType;

            annotation { "Name" : "Selection seed type", "UIHint" : "HORIZONTAL_ENUM", "UIHint" : "SHOW_LABEL" }
            seed.selType is selectionType;

            // Edge seed parameters.
            if (seed.selType == selectionType.EDGE)
            {
                annotation { "Name" : "Selection method", "Default" : edgeSelection.NONE }
                seed.edgeSelection is edgeSelection;

                if (seed.edgeSelection != edgeSelection.LOOP)
                {
                    annotation { "Name" : "Seed edges", "Filter" : EntityType.EDGE && EdgeTopology.TWO_SIDED, "UIHint" : "INITIAL_FOCUS" }
                    seed.edges is Query;
                }
                else
                {
                    annotation { "Name" : "Faces forming loop", "Filter" : EntityType.FACE }
                    seed.edgeLoop is Query;
                }


                // TODO add tolerance
                // if (seed.edgeSelection == edgeSelection.MATCHING)
                // {
                //     annotation { "Name" : "Tolerance +/-", "UIHint" : "MATCH_LAST_ARRAY_ITEM", "UIHint" : "DISPLAY_SHORT" }
                //     isLength(seed.lengthTol, { (millimeter) : [0, 0, 500000] } as LengthBoundSpec);
                // }

                // TODO add tolerance
                // if (seed.edgeSelection == edgeSelection.PARALLEL)
                // {
                //     annotation { "Name" : "Tolerance +/-", "UIHint" : "MATCH_LAST_ARRAY_ITEM", "UIHint" : "DISPLAY_SHORT" }
                //     isAngle(seed.parallelTol, { (degree) : [0, 0, 360] } as AngleBoundSpec);
                // }


            }
            // Face seed parameters.
            else if (seed.selType == selectionType.FACE)
            {
                annotation { "Name" : "Selection method", "Default" : faceSelection.MATCHING }
                seed.faceSelection is faceSelection;

                if (seed.faceSelection == faceSelection.BOUNDED)
                {
                    annotation { "Name" : "Bounding entities", "Filter" : EntityType.FACE || EntityType.EDGE }
                    seed.bounding is Query;

                    annotation { "Name" : "Bounded face", "Filter" : EntityType.FACE }
                    seed.bounded is Query;
                }
                else
                {
                    annotation { "Name" : "Seed faces", "Filter" : EntityType.FACE }
                    seed.faces is Query;
                }

                // TODO add tolerance
                // if (seed.faceSelection == faceSelection.PARALLEL)
                // {
                //     annotation { "Name" : "Tolerance +/-", "UIHint" : "MATCH_LAST_ARRAY_ITEM", "UIHint" : "DISPLAY_SHORT" }
                //     isAngle(seed.parallelFaceTol, { (degree) : [0, 0, 360]} as AngleBoundSpec);
                // }

            }
            // Body seed parameters.
            else if (seed.selType == selectionType.BODY)
            {
                annotation { "Name" : "Selection method", "Default" : bodySelection.ALL }
                seed.bodySelection is bodySelection;
                
                annotation { "Name" : "Bodies to fillet", "Filter" : EntityType.BODY }
                seed.bodies is Query;

                if (seed.bodySelection == bodySelection.CONVEXITY)
                {
                    annotation { "Name" : "Convex edges", "Default" : true }
                    seed.convex is boolean;
                    annotation { "Name" : "Concave edges", "Default" : true }
                    seed.concave is boolean;
                }

                else if (seed.bodySelection == bodySelection.DIRECTION)
                {
                    annotation { "Name" : "Direction", "Filter" : QueryFilterCompound.ALLOWS_DIRECTION, "MaxNumberOfPicks" : 1 }
                    seed.direction is Query;
                    annotation { "Name" : "Tolerance" }
                    isAngle(seed.directionTol, { (degree) : [0, 3, 360] } as AngleBoundSpec);
                }

                else if (seed.bodySelection == bodySelection.LENGTH)
                {

                    // May want to move min/max length to a "final cleanup" section outside of the array.
                    annotation { "Name" : "Minimum length", "UIHint" : "DISPLAY_SHORT" }
                    seed.minLengthBool is boolean;
                    annotation { "Name" : "Minimum length", "UIHint" : "DISPLAY_SHORT" }
                    isLength(seed.minLength, MIN_LENGTH_BOUNDS);

                    annotation { "Name" : "Maximum length", "UIHint" : "DISPLAY_SHORT" }
                    seed.maxLengthBool is boolean;
                    annotation { "Name" : "Maximum length", "UIHint" : "DISPLAY_SHORT" }
                    isLength(seed.maxLength, MIN_LENGTH_BOUNDS);
                }
            }
            // Feature seed parameters.
            else if (seed.selType == selectionType.FEATURE)
            {
                annotation { "Name" : "Parent features" }
                seed.features is FeatureList;

                annotation { "Name" : "Cap edges", "Default" : true }
                seed.capEntitiesBool is boolean;

                annotation { "Name" : "Non cap edges", "Default" : true }
                seed.nonCapEntitiesBool is boolean;

            }

            // Selection behaviour parameters.
            annotation { "Name" : "Keep selection static", "Description" : "Keeps edges within a single fillet operations." }
            seed.keepStatic is boolean;

            if (!seed.keepStatic)
            {
                annotation { "Name" : "Fillet remaining edges", "Description" : "Fillets edges created by the fillet." }
                seed.filletRemaining is boolean;
            }
        }

        // TODO add "Clean up selection" param group////
        // MIN LENGTH and MIN GAP (but not touching)
        // (maybe make the gap a function of definition.radius)
        // maybe have a simple "similarity index" which wraps a lot of comparisons into one thing, like length, curve type, and curvature at a few points.
        // if (definition.featureType == featureType.Fillet)
        // {
        // Fillet profile parameters.
        annotation { "Name" : "Cross section" }
        definition.section is FilletCrossSection;
        annotation { "Name" : "Radius", "UIHint" : "REMEMBER_PREVIOUS_VALUE" }
        isLength(definition.radius, QF_LENGTH_BOUNDS);
        if (definition.section == FilletCrossSection.CONIC)
        {
            annotation { "Name" : "Rho" }
            isReal(definition.rho, { (unitless) : [0, 0.5, 1] } as RealBoundSpec);
        }
        else if (definition.section == FilletCrossSection.CURVATURE)
        {
            annotation { "Name" : "Magnitude" }
            isReal(definition.magnitude, { (unitless) : [0, 0.5, 1] } as RealBoundSpec);
        }

        if (definition.section != FilletCrossSection.CURVATURE)
        {
            annotation { "Name" : "Allow Edge Overflow" }
            definition.overflow is boolean;
        }
        // }
        // else if (definition.featureType == featureType.Chamfer)
        // {
        //     if (definition.chamferType != undefined)
        //     {
        //         annotation { "Name" : "Chamfer type" }
        //         definition.chamferType is ChamferType;
        //     }

        //     //first quantity input (length)
        //     if (definition.chamferType != ChamferType.TWO_OFFSETS)
        //     {
        //         annotation { "Name" : "Distance" }
        //         isLength(definition.width, BLEND_BOUNDS);
        //     }
        //     else
        //     {
        //         annotation { "Name" : "Distance 1" }
        //         isLength(definition.width1, BLEND_BOUNDS);
        //     }

        //     //opposite direction button
        //     if (definition.chamferType == ChamferType.OFFSET_ANGLE ||
        //         definition.chamferType == ChamferType.TWO_OFFSETS)
        //     {
        //         annotation { "Name" : "Opposite direction", "Default" : false, "UIHint" : UIHint.OPPOSITE_DIRECTION }
        //         definition.oppositeDirection is boolean;
        //     }

        //     //second quantity input (length or angle depending on type)
        //     if (definition.chamferType == ChamferType.TWO_OFFSETS)
        //     {
        //         annotation { "Name" : "Distance 2" }
        //         isLength(definition.width2, BLEND_BOUNDS);
        //     }
        //     else if (definition.chamferType == ChamferType.OFFSET_ANGLE)
        //     {
        //         annotation { "Name" : "Angle" }
        //         isAngle(definition.angle, CHAMFER_ANGLE_BOUNDS);
        //     }
        // }

        // Operation parameters.
        annotation { "Name" : "Tangent propagation", "Default" : true }
        definition.tangentPropagation is boolean;

        annotation { "Name" : "Cycle", "Description" : "Create separate fillet operations per edge.", "Default" : true }
        definition.cycle is boolean;

        // if (definition.cycle)
        // {
        //     annotation { "Group Name" : "Cycle", "Driving Parameter" : "cycle", "Collapsed By Default" : false }
        //     {
        //         annotation { "Name" : "Cycle multiple operations", "Default" : true, "UIHint" : UIHint.READ_ONLY }
        //         definition.cycleOp is boolean;

        //         // annotation { "Name" : "Re-order count" }
        //         // isInteger(definition.cycleShiftCount, { (unitless) : [0, 0, 10000] } as IntegerBoundSpec);

        //         // annotation { "Name" : "Re-order", "UIHint" : UIHint.OPPOSITE_DIRECTION_CIRCULAR }
        //         // definition.reOrder is boolean;
        //     }
        // }
    }

    // END UI. LET'S DO THIS THING (execute feature) //
    {
        // DO I NEED THESE HERE OR CAN I DECLARE IN THE FOR LOOP?   
        // No, you do not need to declare most of these outside the loop. Only the ones that are to remember the previous loops variable.
        
        var runningQuery = qNothing();
        // var finalArray = [qNothing()]; // First element is empty
        var elementMap = { "query" : qNothing(), "filletRemaining" : false, "keepStatic" : false };
        var infoArray = [];
        var tangentConEdges;
        var matchingEdges;
        var parallelEdges;
        var loopFaces;
        var loopEdges;
        var matchingFaces;
        var parallelFaces;
        var protrusion;
        var pocket;
        var hole;
        var boundedFace;
        var bounding;
        var tangentFaces;
        var faceBoundary;
        var concaveEdges;
        var convexEdges;
        var featureEdges;

        // Pre loop variables.
        var ownerBody;
        var ownerEdges;
        var ownerFaces;
        var bodyEdges;
        var bodyEdgesArray;
        var direction;
        var directionTol;
        var directionEdges;
        var underMin; // Body edges that are too short.
        var overMax; // Body edges that are too long.
        var seeds;
        var edges;
        var edgesArray;
        var faces;
        var selectedFaces;
        var faceQuery;
        var faceEdges;
        var bodies;
        var bodiesArray;
        var features;
        var select;
        var edgeSel;
        var faceSel;
        var bodySel;
        var bounded;
        var selectionQuery = [];
        var mainCount = size(definition.seeds);

        // Start for loop for main array parameter.
        for (var i = 0; i < mainCount; i += 1)
        {
            // Reset all query variables.
            edges = qNothing();
            faces = qNothing();
            tangentConEdges = qNothing();
            matchingEdges = qNothing();
            parallelEdges = qNothing();
            loopFaces = qNothing();
            loopEdges = qNothing();
            selectedFaces = qNothing();
            matchingFaces = qNothing();
            parallelFaces = qNothing();
            protrusion = qNothing();
            pocket = qNothing();
            hole = qNothing();
            boundedFace = qNothing();
            bounding = qNothing();
            bounded = qNothing();
            tangentFaces = qNothing();
            faceBoundary = qNothing();
            faceQuery = qNothing();
            faceEdges = qNothing();
            concaveEdges = qNothing();
            convexEdges = qNothing();
            bodyEdges = qNothing();
            directionEdges = qNothing();
            convexEdges = qNothing();
            concaveEdges = qNothing();
            featureEdges = qNothing();

            // Process user selections.
            seeds = definition.seeds[i]; // Finds one "Add Selection" instance with all of its UI selections (map).
            bodies = seeds.bodies;
            bodiesArray = evaluateQuery(context, bodies);
            features = seeds.features;
            select = seeds.inclType; // ADD, SUBTRACT, or INTERSECT.
            edgeSel = seeds.edgeSelection; // Edge selection type.
            faceSel = seeds.faceSelection; // Face selection type.
            bodySel = seeds.bodySelection; // Body selection type.
            direction = extractDirection(context, seeds.direction);
            directionTol = seeds.directionTol;
            loopFaces = seeds.edgeLoop;
            boundedFace = seeds.bounded;
            bounding = seeds.bounding;

            // Edge selection operations.
            if (seeds.selType == selectionType.EDGE)
            {
                edges = seeds.edges; // Query of all edges selected in one selection box.
                edgesArray = evaluateQuery(context, edges); // Array of the individual edges.
                ownerBody = qOwnerBody(edges);
                ownerEdges = qOwnedByBody(ownerBody, EntityType.EDGE);

                // Expands the edges by the chosen selection method.
                if (edgeSel == edgeSelection.TANGENT)
                {
                    tangentConEdges = qTangentConnectedEdges(edges);
                }
                else if (edgeSel == edgeSelection.LOOP)
                {
                    loopEdges = qLoopEdges(loopFaces);
                }
                else if (edgeSel == edgeSelection.PARALLEL)
                {
                    parallelEdges = qParallelEdges(ownerEdges, edges);
                }
                else if (edgeSel == edgeSelection.MATCHING)
                {
                    matchingEdges = qMatching(edges);
                }
            }
            // Face selection operations.
            if (seeds.selType == selectionType.FACE)
                faces = seeds.faces; // Query of all faces selected in one selection box.
            selectedFaces = faces;
            {
                // Expands the faces by the chosen selection method.
                if (faceSel == faceSelection.MATCHING)
                {
                    matchingFaces = qMatching(faces);
                }
                else if (faceSel == faceSelection.TANGENT)
                {
                    tangentFaces = qTangentConnectedFaces(faces);
                }
                else if (faceSel == faceSelection.BOUNDED)
                {
                    // Finds the faces enclosed by the bounding entities, starting from each bounded face.
                    for (var face in evaluateQuery(context, boundedFace))
                    {
                        bounded = qUnion([bounded, qFaceOrEdgeBoundedFaces(qUnion([face, bounding]))]);
                    }
                }
                else if (faceSel == faceSelection.PARALLEL)
                {
                    parallelFaces = [];
                    // Check each face selection against every ownerBody face.
                    for (var face in evaluateQuery(context, faces))
                    {
                        ownerBody = qOwnerBody(face);
                        ownerFaces = qOwnedByBody(ownerBody, EntityType.FACE);
                        var facePlane;
                        try silent
                        {
                            facePlane = evPlane(context, {
                                        "face" : face
                                    });
                            parallelFaces = append(parallelFaces, qParallelPlanes(ownerFaces, facePlane, true));
                        }
                    }
                    parallelFaces = qUnion([qUnion(parallelFaces), faces]);
                }
                else if (faceSel == faceSelection.PROTRUSION)
                {
                    // Finds protrusion, pocket or hole faces from the seed faces.
                    protrusion = qConvexConnectedFaces(faces);
                }
                else if (faceSel == faceSelection.POCKET)
                {
                    pocket = qConcaveConnectedFaces(faces);
                }
                else if (faceSel == faceSelection.HOLE)
                {
                    hole = qHoleFaces(faces);
                }
                faceQuery = qUnion([parallelFaces, matchingFaces, tangentFaces, selectedFaces, pocket, protrusion, hole, bounded]);
                // Find the loop edges for each selected face.
                faceEdges = [];
                for (var face in evaluateQuery(context, faceQuery))
                {
                    faceEdges = append(faceEdges, qLoopEdges(face));
                }
                faceEdges = qUnion([qUnion(faceEdges), faceBoundary]);
            }
            // Body selection operations.
            if (seeds.selType == selectionType.BODY)
            {
                ownerBody = seeds.bodies;
                bodyEdges = qOwnedByBody(ownerBody, EntityType.EDGE);
                bodyEdgesArray = evaluateQuery(context, bodyEdges);

                // Find concave and convex edges.
                if (bodySel == bodySelection.CONVEXITY)
                {
                    // Keeps the convex edges.
                    if (seeds.convex)
                    {
                        convexEdges = [];
                        for (var convexEdge in bodyEdgesArray)
                        {
                            const convexity =
                            try silent(evEdgeConvexity(context, { "edge" : convexEdge }));
                            if (convexity == EdgeConvexityType.CONVEX)
                            {
                                convexEdges = append(convexEdges, convexEdge);
                            }
                        }
                        convexEdges = qUnion(convexEdges);
                    }
                    // Keeps the concave edges.
                    if (seeds.concave)
                    {

                        concaveEdges = [];
                        for (var concaveEdge in bodyEdgesArray)
                        {
                            const concaveity =
                            try silent(evEdgeConvexity(context, { "edge" : concaveEdge
                                        }));
                            if (concaveity == EdgeConvexityType.CONCAVE)
                            {
                                concaveEdges = append(concaveEdges, concaveEdge);
                            }
                        }
                        concaveEdges = qUnion(concaveEdges);
                    }
                    bodyEdges = qUnion([convexEdges, concaveEdges]);
                }
                else if (bodySel == bodySelection.DIRECTION)
                {
                    // Keeps the straight edges that run along the chosen direction, either way.
                    directionEdges = [];
                    for (var edge in bodyEdgesArray)
                    {
                        if (evCurveDefinition(context, { "edge" : edge }) is Line == true)
                        {
                            var angle = angleBetween(direction, extractDirection(context, edge));
                            var negAngle = angleBetween(-direction, extractDirection(context, edge));
                            if (angle < directionTol || negAngle < directionTol)
                            {
                                directionEdges = append(directionEdges, edge);
                            }
                        }
                    }
                    bodyEdges = qUnion(directionEdges);
                }
                else if (bodySel == bodySelection.LENGTH)
                {

                    // Removes the edges that fall outside the length limits.
                    bodyEdgesArray = [];
                    underMin = [];
                    overMax = [];
                    if (seeds.minLengthBool)
                    {
                        for (var edge in evaluateQuery(context, bodyEdges))
                        {
                            if (evLength(context, {
                                            "entities" : edge
                                        }) <= seeds.minLength)
                            {
                                underMin = append(underMin, edge);
                            }
                        }
                        underMin = qUnion(underMin);
                    }
                    else
                    {
                        underMin = qNothing();
                    }
                    if (seeds.maxLengthBool)
                    {
                        for (var edge in evaluateQuery(context, bodyEdges))
                        {
                            if (evLength(context, {
                                            "entities" : edge
                                        }) >= seeds.maxLength)
                            {
                                overMax = append(overMax, edge);
                            }
                        }
                        overMax = qUnion(overMax);
                    }
                    else
                    {
                        overMax = qNothing();
                    }
                    bodyEdges = qSubtraction(bodyEdges, qUnion([underMin, overMax]));
                }
            }
            // Feature selection operations.
            if (seeds.selType == selectionType.FEATURE)
            {
                featureEdges = qCreatedBy(features, EntityType.EDGE);
            }

            // Add to or subtract from running query.
            selectionQuery = qUnion([edges, tangentConEdges, matchingEdges, parallelEdges, loopEdges, faceEdges, bodyEdges, featureEdges]);



            // Info for this query.
            var thisInfoMap = elementMap;
            thisInfoMap.query = selectionQuery;
            thisInfoMap.filletRemaining = seeds.filletRemaining;

            // Keep selection static.
            if (seeds.keepStatic)
            {
                // finalArray = append(finalArray, selectionQuery);
                thisInfoMap.keepStatic = true;
                thisInfoMap.query = selectionQuery;
            }

            infoArray = append(infoArray, thisInfoMap);

            // Dynamic selection.
            if (select == inclusionType.ADD)
            {
                runningQuery = qUnion([runningQuery, selectionQuery]);
            }
            else if (select == inclusionType.SUBTRACT)
            {
                runningQuery = qSubtraction(runningQuery, selectionQuery);
            }
            else if (select == inclusionType.INTERSECT)
            {
                runningQuery = qIntersection([runningQuery, selectionQuery]);
            }

        } // End loop.

        // Find tangent edges on selected edges.
        var runningQueryArray = evaluateQuery(context, runningQuery);
        var tangentEdges = [];
        for (var tangentEdge in runningQueryArray)
        {
            const tangency =
            try silent(evEdgeConvexity(context, { "edge" : tangentEdge }));
            if (tangency == EdgeConvexityType.SMOOTH)
            {
                tangentEdges = append(tangentEdges, tangentEdge);
            }
        }
        tangentEdges = qUnion(tangentEdges);

        var exclusions = qUnion([qEdgeTopologyFilter(runningQuery, EdgeTopology.LAMINAR), tangentEdges]);
        var finalQuery = qSubtraction(runningQuery, exclusions);

        // Highlights the selection when paused, otherwise fillets it.
        if (definition.pause)
        {
            debug(context, finalQuery, DebugColor.YELLOW);
            debug(context, finalQuery, DebugColor.CYAN);
            debug(context, finalQuery, DebugColor.CYAN);
        }
        else
        {
            // Fillets everything at once, unless cycling.
            if (!definition.cycle)
            {
                // if (definition.featureType == featureType.Fillet)
                // {
                opFillet(context, id + "fillet1", {
                            "entities" : finalQuery,
                            "radius" : definition.radius,
                            "tangentPropagation" : definition.tangentPropagation,
                            "crossSection" : definition.section,
                            "rho" : definition.rho,
                            "magnitude" : definition.magnitude,
                            "allowEdgeOverflow" : definition.overflow
                        });

                // }
                // else if (definition.featureType == featureType.Chamfer)
                // {
                //     opChamfer(context, id + "chamfer1", {
                //                 "entities" : finalQuery,
                //                 "chamferType" : definition.chamferType,
                //                 "width" : definition.width,
                //                 "width1" : definition.width1,
                //                 "width2" : definition.width2,
                //                 "angle" : definition.angle,
                //                 "oppositeDirection" : definition.oppositeDirection,
                //                 "tangentPropagation" : definition.tangentPropagation
                //             });

                //     // addDebugEntities(context, qCreatedBy(id + "chamfer1", EntityType.FACE), DebugColor.GREEN);
                // }
            }
            else // Cycle
            {
                if (!isQueryEmpty(context, finalQuery))
                {
                    // Counts successes and failures for the final report.
                    var filletCount = 0;
                    var failedCount = 0;
                    const initialQuery = makeRobustQuery(context, finalQuery);
                    const evInitialQuery = evaluateQuery(context, initialQuery);
                    // var debugFacesQuery = qNothing();

                    // Could not get this to work. Either new tangent edges would not be recognized or an infinite loop would be created. Reverting back to original attempt.
                    // Re-order selection
                    // var tempArray = evaluateQuery(context, initialQuery);

                    // for (var i = 0; i < definition.cycleShiftCount; i += 1)
                    // {
                    //     tempArray = append(tempArray, tempArray[0]);
                    //     tempArray = removeElementAt(tempArray, 0);
                    // }
                    // finalQuery = qUnion(tempArray);

                    var qOverflow = qNothing();

                    // Creates a separate fillet operation for each tangent connected edge.
                    for (var i = 0; size(evaluateQuery(context, finalQuery)) > 0; i += 1)
                    {
                        // Infinite loop fail safe.
                        if (i > 200)
                        {
                            reportFeatureInfo(context, id, "Fillet count exceeded limit of 200.");
                            continue;
                        }

                        // Picks the edges for this operation, starting from the first edge left.
                        const evQuery = evaluateQuery(context, finalQuery);
                        const tProp = !isQueryEmpty(context, qIntersection([evQuery[0], qOverflow])) ? true : definition.tangentPropagation;
                        const thisInfoMap = getQueryInfo(context, infoArray, elementMap, evQuery[0]);
                        var thisQuery = thisInfoMap.keepStatic ? thisInfoMap.query : qTangentConnectedEdges(evQuery[0]);

                        thisQuery = qSubtraction(thisQuery, exclusions);

                        if (!definition.tangentPropagation)
                        {
                            thisQuery = qIntersection([finalQuery, thisQuery]);
                        }
                        finalQuery = qSubtraction(finalQuery, thisQuery);

                        // Skips over failed fillets so the remaining edges are still tried.
                        try silent
                        {
                            // if (definition.featureType == featureType.Fillet)
                            // {
                            filletCount += 1;

                            opFillet(context, id + i + "fillet2", {
                                        "entities" : thisQuery,
                                        "radius" : definition.radius,
                                        "tangentPropagation" : tProp,
                                        "crossSection" : definition.section,
                                        "rho" : definition.rho,
                                        "magnitude" : definition.magnitude,
                                        "allowEdgeOverflow" : definition.overflow
                                    });

                            if (thisInfoMap.filletRemaining) // If fillet remaining was selected, adds edges created by the fillet to the fillet query.
                            {
                                const thisOverflow = qCreatedBy(id + i + "fillet2", EntityType.EDGE);
                                qOverflow = qUnion([qOverflow, thisOverflow]);
                                finalQuery = qUnion([thisOverflow, finalQuery]);
                            }
                            // }
                            // else if (definition.featureType == featureType.Chamfer)
                            // {
                            //     opChamfer(context, id + i + "chamfer2", {
                            //                 "entities" : thisQuery,
                            //                 "chamferType" : definition.chamferType,
                            //                 "width" : definition.width,
                            //                 "width1" : definition.width1,
                            //                 "width2" : definition.width2,
                            //                 "angle" : definition.angle,
                            //                 "oppositeDirection" : definition.oppositeDirection,
                            //                 "tangentPropagation" : definition.tangentPropagation
                            //             });
                            // }
                        }
                        catch
                        {
                            failedCount += 1;
                        }
                    }

                    // if (!isQueryEmpty(context, debugFacesQuery))
                    // addDebugEntities(context, debugFacesQuery, DebugColor.GREEN);

                    // Warning if edges from query remain.
                    if (evaluateQuery(context, initialQuery)->size() > 0 && failedCount > 0)
                    {
                        debug(context, initialQuery, DebugColor.RED);
                    }

                    reportFeatureInfo(context, id, (filletCount - failedCount) ~ " of " ~ filletCount ~ " successful fillet operations created with cycles.");
                }
                // }
            }
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the selection settings that apply to an edge.
 * Flags from every selection step that contains the edge are combined, and the query of the last match is used.
 *
 * @param infoArray {array} : One map per selection step, with the keys query, filletRemaining and keepStatic.
 * @param elementMap {map} : Default map with the same keys, returned when no step contains the edge.
 * @param edge {query} : The edge to look up.
 *
 * @return {{
 *              @field query {query} : Edges of the matching selection step.
 *              @field filletRemaining {boolean} : Also fillet the edges this fillet creates.
 *              @field keepStatic {boolean} : Fillet the whole selection step in one operation.
 * }}
 */
function getQueryInfo(context, infoArray, elementMap, edge)
{
    var toReturn = elementMap;

    // Loops through the selection steps looking for the edge.
    for (var m = 0; m < size(infoArray); m += 1)
    {
        const thisInfo = !isQueryEmpty(context, qIntersection([edge, infoArray[m].query]));

        if (thisInfo)
        {
            if (infoArray[m].filletRemaining)
                toReturn.filletRemaining = infoArray[m].filletRemaining;

            if (infoArray[m].keepStatic)
            {
                toReturn.keepStatic = true;

                // Fail safe to prevent infinite loop.
                toReturn.filletRemaining = false;
            }

            toReturn.query = infoArray[m].query;
        }
    }

    return toReturn;
}


// For re-ordering cycles
// export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map) returns map
// {
//     if (oldDefinition.reOrder != definition.reOrder && definition.reOrder == true)
//     {
//         definition.reOrder = false;
//         definition.cycleShiftCount += 1;
//     }

//     return definition;
// }


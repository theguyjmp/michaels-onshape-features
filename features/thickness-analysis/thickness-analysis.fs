
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1777;
// import(path : "onshape/std/geometry.fs", version : "1777.0");
// Imports the Onshape standard library.
import(path : "onshape/std/common.fs", version : "2144.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Face split projection type enum.
import(path : "12312312345abcabcabcdeff/83a2fdeb51f4c56bc122ab48/ec739638f0a117a475a744af", version : "155a377406ed42a609656207");


// Imports the feature's icon and description image.
icon::import(path : "e66b0a1615744cd1af8c0b36", version : "b335b4ca077e9b3b6a9f05cf");
descriptionImage::import(path : "4f701fa14613db1206d2c091", version : "0dbe5e5ce9cf5c18d16a47cf");

// In order to use the following functions in your own custom feature:
//
// thicknessAnalysisPascoe()
// faceGridPascoe()
// colorGradientPascoe()
//
//
// PLACE THIS IMPORT AT THE BEGINING OF YOUR OWN CUSTOM FEATURE:
//
// import(path : "55e98155dca4ba4e8049a18d/264916e1790d6b19b353dda6/c1fcec00ad4e3a44bd7f5a8c", version : "364ad9f0f694974f4028c05c");

/**
 * Enum for the color gradient of the analysis.
 *
 * @value STANDARD : Standard.
 * @value BLUE_GREEN : Blue to Green.
 * @value GRAYSCALE : Grayscale.
 */
export enum Colors
{
    annotation { "Name" : "Standard" }
    STANDARD,
    annotation { "Name" : "Blue to Green" }
    BLUE_GREEN,
    annotation { "Name" : "Grayscale" }
    GRAYSCALE,
}

/**
 * Enum for the faces that receive the analysis.
 *
 * @value ORIGINAL_FACE : Use original faces.
 * @value NEW_SURFACE : Create new surfaces.
 */
export enum Method
{
    annotation { "Name" : "Use original faces" }
    ORIGINAL_FACE,
    annotation { "Name" : "Create new" }
    NEW_SURFACE
}

/**
 * Enum for the side to analyze.
 *
 * @value SIDE_A : Side A.
 * @value SIDE_B : Side B.
 * @value BOTH_SIDES : Both sides.
 */
export enum Sides
{
    annotation { "Name" : "Side A" }
    SIDE_A,
    annotation { "Name" : "Side B" }
    SIDE_B,
    annotation { "Name" : "Both sides" }
    BOTH_SIDES,
}

/**
 * Enum for the annotation status.
 *
 * @value EDIT : Edit.
 * @value SAVED : Saved.
 */
export enum Annotation_status
{
    annotation { "Name" : "Edit" }
    EDIT,
    annotation { "Name" : "Saved" }
    SAVED
}

/**
 * Enum for the category of a measured distance.
 *
 * @value SMALLEST : The smallest measured distance.
 * @value LARGEST : The largest measured distance.
 * @value BELOW_LIMIT : Below the minimum limit.
 * @value ABOVE_LIMIT : Above the maximum limit.
 * @value NEUTRAL : None of the other categories.
 */
export enum Category
{
    SMALLEST,
    LARGEST,
    BELOW_LIMIT,
    ABOVE_LIMIT,
    NEUTRAL
}

// Three rgb colors for each color gradient.
const ColorsConst =
{
        STANDARD : [[255, 70, 70], [140, 255, 100], [20, 120, 255]],
        BLUE_GREEN : [[1, 107, 169], [125, 244, 150], [255, 255, 150]],
        GRAYSCALE : [[0, 0, 0], [153, 153, 153], [250, 250, 250]],
    };

annotation { "Feature Type Name" : "Thickness analysis",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Analyzes the thickness of the selected faces. Relevant values are stored in the variable table on the right side of your screen.",
        "Description Image" : descriptionImage::BLOB_DATA,
        "Manipulator Change Function" : "manipulatorChange",
        "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const thicknessAnalysis = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Workaround to get the workspace units. Reference kevin_o_toole_1
        // https://forum.onshape.com/discussion/comment/43969#Comment_43969
        annotation { "Name" : "Invisible length", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.units, {
                        (inch) : [-10000, 1.0, 10000],
                        (meter) : 1,
                        (centimeter) : 1,
                        (millimeter) : 1,
                        (foot) : 1,
                        (yard) : 1 } as LengthBoundSpec);

        // This hidden number changes the index of the selected point when it's clicked.
        annotation { "Name" : "Node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isInteger(definition.nodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

        // Method parameters.
        annotation { "Name" : "Method", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.method is Method;

        // Analysis, color and limit parameters.
        annotation { "Group Name" : "Parameters", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Analyze", "UIHint" : UIHint.SHOW_LABEL }
            definition.sides is Sides;

            annotation { "Name" : "Color", "UIHint" : UIHint.SHOW_LABEL }
            definition.color is Colors;

            annotation { "Name" : "Warning if range is exceeded" }
            definition.rangeWarning is boolean;

            if (definition.rangeWarning)
            {
                annotation { "Name" : "Minimum value" }
                definition.minimumValueBool is boolean;

                if (definition.minimumValueBool)
                {
                    annotation { "Name" : "Minimum value" }
                    isLength(definition.minValue, { (inch) : [0, 0, 10000] } as LengthBoundSpec);
                }

                annotation { "Name" : "Maximum value" }
                definition.maximumValueBool is boolean;

                if (definition.maximumValueBool)
                {
                    annotation { "Name" : "Maximim value" }
                    isLength(definition.maxValue, { (inch) : [0, 1, 10000] } as LengthBoundSpec);
                }
            }

            annotation { "Name" : "Show measuring nodes", "Default" : true }
            definition.showMeasuringNodes is boolean;
        }

        // Face parameters.
        annotation { "Name" : "Side A", "Filter" : EntityType.FACE }
        definition.sideA is Query;

        annotation { "Name" : "Side B", "Filter" : EntityType.FACE }
        definition.sideB is Query;

        // Grid parameters.
        annotation { "Name" : "U count" }
        isInteger(definition.uCount, { (unitless) : [0, 10, 10000] } as IntegerBoundSpec);

        annotation { "Name" : "V count" }
        isInteger(definition.vCount, { (unitless) : [0, 10, 10000] } as IntegerBoundSpec);

        annotation { "Name" : "analyze thickness", "Default" : true }
        definition.analyzeThickness is boolean;

        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        if (definition.analyzeThickness)
        {
            // Measures the thickness and colors the faces.
            const analyzeThickness = thicknessAnalysisPascoe(
                id,
                context,
                definition.sideA,
                definition.sideB,
                definition.uCount,
                definition.vCount,
                definition.method == Method.NEW_SURFACE,
                false,
                definition.minimumValueBool,
                definition.minValue,
                definition.maximumValueBool,
                definition.maxValue,
                definition.rangeWarning,
                definition.sides,
                definition.nodeIndex,
                definition.units,
                definition.showMeasuringNodes,
                ColorsConst[toString(definition.color)]);

            // Create variables for min, max, and any distance that exceeds the limits.
            for (var i = 0; i < size(analyzeThickness.faceMap.face); i += 1)
            {
                const category = analyzeThickness.faceMap.category[i];

                if (category != Category.NEUTRAL)
                {
                    setVariable(context, analyzeThickness.faceMap.category[i]->toString() ~ "_" ~ toString(i), analyzeThickness.faceMap.distance[i]);
                }
            }
        }
    });

/**
 * Analyzes the distances between two or more surfaces.
 *
 * @param sideA {query} : A query to be analyzed.
 * @param sideB {query} : A query to be analyzed.
 * @param uCount {number} : Number of curves in the u direction.
 * @param vCount {number} : Number of curves in the v direction.
 * @param createSurfaces {boolean} : Create an offset surface instead of using the original faces.
 * @param splitFaces {boolean} : Split the faces of sideA and sideB.
 * @param minValueBool {boolean} : Use a minimum limit.
 * @param minValue {length} : Minimum value to not exceed.
 * @param maxValueBool {boolean} : Use a maximum limit.
 * @param maxValue {length} : Maximum value to not exceed.
 * @param rangeWarningBool {boolean} : Throw a feature warning if max or min value is exceeded.
 * @param sideToAnalyze {enum} : Choose which side to analyze. Example: Sides.SIDE_A.
 * @param nodeIndex {number} : (Optional) Current selected node.
 * @param units {length} : (Optional) Hidden length parameter for getting document units.
 * @param showMeasuringNodes {boolean} : (Optional) Show or hide measuring nodes. Note these will affect performance.
 * @param colorArray {array} : Color gradient array of three rgb arrays.
 *
 * @return {{
 *              @field smallestDistance {length} : The smallest measured distance.
 *              @field largestDistance {length} : The largest measured distance.
 *              @field faceMap {map} : A map containing face, distance, color, and category.
 * }}
 */
export function thicknessAnalysisPascoe(id, context, sideA, sideB, uCount, vCount, createSurfaces, splitFaces, minValueBool, minValue, maxValueBool, maxValue, rangeWarningBool, sideToAnalyze, nodeIndex, units, showMeasuringNodes, colorArray)
{
    var toReturn = {};
    var faceMap = { "face" : [], "distance" : [], "color" : [], "category" : [] };
    var smallestDistance = 10000 * inch;
    var largestDistance = 0 * inch;
    var message = "";
    var nodeMessage = "";
    var limitExceeded = false;

    // Loops through side A and side B.
    for (var i = 0; i < 2; i += 1)
    {
        var analyzeSide = true;

        if (sideToAnalyze == Sides.SIDE_A)
        {
            analyzeSide = i == 0 ? true : false;
        }
        else if (sideToAnalyze == Sides.SIDE_B)
        {
            analyzeSide = i == 1 ? true : false;
        }

        if (analyzeSide)
        {
            var qThisSide = i == 0 ? sideA : sideB;
            const qOtherSide = i == 0 ? sideB : sideA;

            var face = qThisSide;
            // Copies the faces if new surfaces are requested.
            if (createSurfaces)
            {
                opExtractSurface(context, id + i + "extractFace", {
                            "faces" : qThisSide,
                            "offset" : 0 * inch });

                qThisSide = qCreatedBy(id + i + "extractFace", EntityType.FACE);

                setProperty(context, {
                            "entities" : qCreatedBy(id + i + "extractFace", EntityType.BODY),
                            "propertyType" : PropertyType.NAME,
                            "value" : "Thickness analysis: face " ~ i
                        });
            }

            const evFaces = i == 0 ? evaluateQuery(context, qThisSide) : evaluateQuery(context, qThisSide);
            var faceCount = 0;
            var nodes = {};
            nodes.planes = [];
            nodes.origins = [];
            nodes.normals = [];
            nodes.x = [];

            // Splits each face into a grid and measures every cell.
            for (var k = 0; k < size(evFaces); k += 1)
            {
                const grid = faceGridPascoe(id + i + k, context, evFaces[k], uCount, vCount, true, false);
                const faces = grid.faces;
                const evFaces = evaluateQuery(context, faces);
                
                for (var m = 0; m < size(evFaces); m += 1)
                {
                    // Using @ is faster by going directly to the server.
                    const evD = @evDistance(context, {
                                "side0" : evFaces[m],
                                "side1" : qOtherSide
                            });

                    const distance = evD.distance * meter;

                    // Stores a measuring node at the center of the cell.
                    if (showMeasuringNodes)
                    {
                        const facePlane = evFaceTangentPlane(context, {
                                    "face" : evFaces[m],
                                    "parameter" : vector(0.5, 0.5)
                                });

                        if (nodeIndex == faceCount)
                        {
                            // Get document units.
                            var unitMultiplyer = switch (units) {
                                    (inch) : inch,
                                    (meter) : meter,
                                    (centimeter) : centimeter,
                                    (millimeter) : millimeter,
                                    (foot) : foot,
                                    (yard) : yard,
                                };

                            // Distance array name work around.
                            var unitsString;

                            if (unitMultiplyer == 0.025400000000000002 * meter)
                            {
                                unitsString = "in";
                            }
                            if (unitMultiplyer == 1 * meter)
                            {
                                unitsString = "m";
                            }
                            if (unitMultiplyer == 0.01 * meter)
                            {
                                unitsString = "cm";
                            }
                            if (unitMultiplyer == 0.001 * meter)
                            {
                                unitsString = "mm";
                            }
                            if (unitMultiplyer == 0.3048 * meter)
                            {
                                unitsString = "ft";
                            }
                            if (unitMultiplyer == 0.9144000000000001 * meter)
                            {
                                unitsString = "yd";
                            }
                            
                            nodeMessage = "Selected node: " ~ toString(roundToPrecision(distance / unitMultiplyer, 4)) ~ " " ~ unitsString;
                        }

                        nodes.planes = append(nodes.planes, facePlane);
                        nodes.origins = append(nodes.origins, facePlane.origin);
                        nodes.normals = append(nodes.normals, facePlane.normal);
                        nodes.x = append(nodes.x, facePlane.x);
                    }

                    // Builds the message and flags exceeded limits.
                    if (rangeWarningBool)
                    {
                        if ((minValueBool && distance < minValue) || (maxValueBool && distance > maxValue))
                        {
                            limitExceeded = true;
                            if (!showMeasuringNodes)
                            {
                                message = message == undefined ? "Max or min limits exceeded!" : "Max or min limits exceeded!";
                            }
                            else
                            {
                                message = message == undefined ? "Max or min limits exceeded!" : "Max or min limits exceeded!" ~ "________" ~ nodeMessage;
                            }
                        }
                        else
                        {
                            message = nodeMessage;
                        }
                    }
                    else
                    {
                        message = nodeMessage;
                    }

                    // Records the distance and updates the extremes.
                    faceMap.face = append(faceMap.face, evFaces[m]);
                    faceMap.distance = append(faceMap.distance, distance);
                    smallestDistance = distance < smallestDistance ? distance : smallestDistance;
                    largestDistance = distance > largestDistance ? distance : largestDistance;

                    faceCount += 1;
                }
            }

            // Adds a manipulator point at every measuring node.
            if (showMeasuringNodes)
            {
                const pointManip = pointsManipulator({
                            "points" : nodes.origins,
                            "index" : nodeIndex
                        });

                addManipulators(context, id, {
                            "pointManip" : pointManip,
                        });
            }
        }
    }

    // Reports the message as a warning or as information.
    if (limitExceeded && rangeWarningBool)
    {
        reportFeatureWarning(context, id, message);
    }
    else if (showMeasuringNodes && !isUndefinedOrEmptyString(message))
    {
        reportFeatureInfo(context, id, message);
    }

    // Categorizes and colors every measured face.
    for (var i = 0; i < size(faceMap.face); i += 1)
    {
        // Category check.
        var category = Category.NEUTRAL;
        var rgb;

        if (faceMap.distance[i] == smallestDistance)
        {
            category = Category.SMALLEST;
            debug(context, faceMap.face[i], DebugColor.MAGENTA);
        }
        else if (faceMap.distance[i] == largestDistance)
        {
            category = Category.LARGEST;
            debug(context, faceMap.face[i], DebugColor.CYAN);
        }

        // Faces outside the limits are red below the minimum and blue above the maximum.
        if (minValueBool && faceMap.distance[i] < minValue)
        {
            category = Category.BELOW_LIMIT;
            rgb = color(1, 0, 0);
        }
        else if (maxValueBool && faceMap.distance[i] > maxValue)
        {
            category = Category.ABOVE_LIMIT;
            rgb = color(0, 0, 1);
        }

        faceMap.category = append(faceMap.category, category);

        // Color gradient.
        if (category == Category.NEUTRAL || category == Category.SMALLEST || category == Category.LARGEST)
        {
            const calculateRGB = colorGradientPascoe(
                (faceMap.distance[i] - smallestDistance) / (largestDistance - smallestDistance),
                { "red" : colorArray[0][0], "green" : colorArray[0][1], "blue" : colorArray[0][2] },
                { "red" : colorArray[1][0], "green" : colorArray[1][1], "blue" : colorArray[1][2] },
                { "red" : colorArray[2][0], "green" : colorArray[2][1], "blue" : colorArray[2][2] });

            rgb = color(calculateRGB.red / 255, calculateRGB.green / 255, calculateRGB.blue / 255);
        }

        setProperty(context, {
                    "entities" : faceMap.face[i],
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : rgb
                });
    }

    toReturn.smallestDistance = smallestDistance;
    toReturn.largestDistance = largestDistance;
    toReturn.faceMap = faceMap;

    return toReturn;
}

/**
 * Creates a grid of curves on a given face. Splits the given face, (optional).
 *
 * @param face {query} : A single face to be used.
 * @param uCount {number} : Number of curves in the u direction.
 * @param vCount {number} : Number of curves in the v direction.
 * @param splitFace {boolean} : Split the face into a grid.
 * @param keepCurves {boolean} : Keeps the curves that are generated.
 *
 * @return {{
 *              @field faces {query} : Faces split by the grid curves.
 *              @field qCurves {query} : A query of curves in a grid pattern.
 * }}
 */
export function faceGridPascoe(id, context, face, uCount is number, vCount is number, splitFace is boolean, keepCurves is boolean)
{
    // Tracks the face so the split faces can be returned.
    const trackFace = startTracking(context, face);
    const evFaceEdges = evaluateQuery(context, qAdjacent(face, AdjacencyType.VERTEX, EntityType.EDGE));
    var toReturn = {};
    var toDelete = qNothing();
    var tools = qNothing();
    toReturn.qCurves = qNothing();

    // Creates iso curves in both directions of the face.
    for (var i = 0; i < 2; i += 1)
    {
        var curveNames = [];
        const count = i == 0 ? uCount : vCount;
        const creationType = i == 0 ? FaceCurveCreationType.DIR1_AUTO_SPACED_ISO : FaceCurveCreationType.DIR2_AUTO_SPACED_ISO;

        for (var k = 0; k < count; k += 1)
        {
            curveNames = append(curveNames, "curve" ~ k);
        }

        const curveDefinition = curveOnFaceDefinition(face, creationType, curveNames, count);
        const faceCurveId = id + i + "curvesOnFace" + toString(i);
        opCreateCurvesOnFace(context, faceCurveId, {
                    "curveDefinition" : [curveDefinition]
                });

        const curves = qCreatedBy(faceCurveId, EntityType.EDGE);
        const evCurves = evaluateQuery(context, curves);
        toReturn.qCurves = qUnion([toReturn.qCurves, curves]);

        if (!keepCurves)
        {
            toDelete = qUnion([toDelete, qCreatedBy(faceCurveId, EntityType.BODY)]);
        }

    // Deprecated
        // Now we can split the face directly with a curve.

        // if (splitFace)
        // {
        //     for (var k = 0; k < size(evCurves); k += 1)
        //     {
        //         const localCsys = evEdgeCurvature(context, {
        //                         "edge" : evCurves[k],
        //                         "parameter" : 0
        //                     }).frame;

        //         const startVector = toWorld(localCsys, vector(0, -.01, 0) * inch);
        //         const endVector = toWorld(localCsys, vector(0, .01, 0) * inch);

        //         opFitSpline(context, id + i + k + "fitSpline1", {
        //                     "points" : [
        //                         startVector,
        //                         endVector
        //                     ]
        //                 });

        //         const spline = qCreatedBy(id + i + k + "fitSpline1", EntityType.EDGE);

        //         opSweep(context, id + i + k + "sweepSpline", {
        //                     "profiles" : spline,
        //                     "path" : evCurves[k]
        //                 });

        //         const sweptSurface = qCreatedBy(id + i + k + "sweepSpline", EntityType.FACE);
        //         const sweptBody = qCreatedBy(id + i + k + "sweepSpline", EntityType.BODY);

        //         tools = qUnion([tools, sweptSurface]);
        //         toDelete = qUnion([toDelete, sweptBody, spline]);
        //     }
        // }
    }

    if (splitFace)
    {
        // opSplitFace(context, id + "splitFace", {
        //             "faceTargets" : face,
        //             "faceTools" : tools,
        //             "keepToolSurfaces" : false
        //         });

        // Splits the face with the grid curves.
        opSplitFace(context, id + "splitFace", {
                    "faceTargets" : face,
                    "edgeTools" : toReturn.qCurves,
                    "projectionType" : ProjectionType.NORMAL_TO_TARGET

                });
    }

    // Deletes the curves unless they are kept.
    if (!isQueryEmpty(context, toDelete))
    {
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });
    }

    toReturn.faces = trackFace;

    return toReturn;
}

// Reference: https://stackoverflow.com/questions/30143082/how-to-get-color-value-from-gradient-by-percentage-with-javascript

/**
 * Creates a color map of red, green, and blue based on a fraction from 0 to 1 and the three base colors. Gradient effect will be produced if this is placed in a for loop with fadeFraction values ranging from 0 to 1.
 *
 * @param fadeFraction {number} : A number that can be fractional ranging from 0 to 1.
 * @param rgbColor1 {Color} : An rgb color.
 * @param rgbColor2 {Color} : An rgb color.
 * @param rgbColor3 {Color} : (optional) An rgb color.
 *
 * @return {{
 *              @field red {number} : A number value for Color 0 to 1.
 *              @field green {number} : A number value for Color 0 to 1.
 *              @field blue {number} : A number value for Color 0 to 1.
 * }}
 */
export function colorGradientPascoe(fadeFraction, rgbColor1, rgbColor2, rgbColor3)
{
    var color1 = rgbColor1;
    var color2 = rgbColor2;
    var fade = fadeFraction;

    // Do we have 3 colors for the gradient? Need to adjust the params.
    if (!isUndefinedOrEmptyString(rgbColor3))
    {
        fade = fade * 2;

        // Find which interval to use and adjust the fade percentage.
        if (fade >= 1)
        {
            fade -= 1;
            color1 = rgbColor2;
            color2 = rgbColor3;
        }
    }

    // Interpolates each color channel.
    var diffRed = color2.red - color1.red;
    var diffGreen = color2.green - color1.green;
    var diffBlue = color2.blue - color1.blue;

    var gradient = {
        red : floor(color1.red + (diffRed * fade)),
        green : floor(color1.green + (diffGreen * fade)),
        blue : floor(color1.blue + (diffBlue * fade)),
    };

    return gradient;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Selects the measuring node picked with the point manipulator.
 *
 * @param definition {map} : Feature definition.
 * @param newManipulators {map} : Changed manipulators by manipulator id.
 *
 * @return {map} : Returns the updated definition.
 */
export function manipulatorChange(context is Context, definition is map, newManipulators is map) returns map
{
    if (definition.showMeasuringNodes)
    {
        if (newManipulators["pointManip"] is map)
        {
            definition.nodeIndex = newManipulators["pointManip"].index;
        }

        return definition;
    }
}

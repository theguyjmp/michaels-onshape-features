
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2260;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2260.0");

// Imports CADSharp functions.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// export import(path : "c7c08274a0d273b9a5f5b47d/16aa9873224c4a0cc2412bfd/6b9d1a8ad65ac54fe2125581", version : "b1c9eb4800a01f8a29c6c12a");
// export import(path : "c7c08274a0d273b9a5f5b47d/16aa9873224c4a0cc2412bfd/5859f548d83656e6f7c0d427", version : "5474fc5269dcc948135c4857");
import(path : "c7c08274a0d273b9a5f5b47d/f89b4047602171084b43cd13/af743c73c677355164494e79", version : "41b9668ee979c27b9ac0cb92");
export import(path : "12312312345abcabcabcdeff/8e6d551b2d41cf932b1681f6/ec739638f0a117a475a744af", version : "312fee4ee687399466575a10");

// Imports the font setting icon.
icon::import(path : "8842c738c4b2ed64b2c83a97", version : "2370ac0bd968616284b5a4ef");

/**
 * Enum for how the text combines with existing geometry.
 *
 * @value NEW : Create new bodies.
 * @value ADD : Add to the merge scope.
 * @value SUBTRACT : Subtract from the merge scope.
 * @value INTERSECT : Intersect with the merge scope.
 * @value SPLIT : Split the faces of the merge scope.
 */
export enum BooleanScopeLocal
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT,
    annotation { "Name" : "Intersect" }
    INTERSECT,
    annotation { "Name" : "Split" }
    SPLIT
}

/**
 * Enum for the type of body created.
 *
 * @value SKETCH : Sketch.
 * @value WIRE : Wire.
 * @value SURFACE : Surface.
 * @value SOLID : Solid.
 */
export enum BodyOptions
{
    annotation { "Name" : "Sketch" }
    SKETCH,
    annotation { "Name" : "Wire" }
    WIRE,
    annotation { "Name" : "Surface" }
    SURFACE,
    annotation { "Name" : "Solid" }
    SOLID,
}

/**
 * Enum for the font of the text.
 *
 * @value OpenSans : Open Sans.
 * @value AllertaStencil : Allerta Stencil.
 * @value Arimo : Arimo.
 * @value DroidSansMono : Droid Sans Mono.
 * @value NotoSans : Noto Sans.
 * @value NotoSansCJKjp : Noto Sans CJK Japanese.
 * @value NotoSansCJKkr : Noto Sans CJK Korean.
 * @value NotoSansCJKsc : Noto Sans CJK Simplified Chinese.
 * @value NotoSansCJKtc : Noto Sans CJK Traditional Chinese.
 * @value NotoSerif : Noto Serif.
 * @value RobotoSlab : Roboto Slab.
 * @value Tinos : Tinos.
 */
export enum FontEnumLocal
{
    annotation { "Name" : "OpenSans" }
    OpenSans,
    annotation { "Name" : "AllertaStencil" }
    AllertaStencil,
    annotation { "Name" : "Arimo" }
    Arimo,
    annotation { "Name" : "DroidSansMono" }
    DroidSansMono,
    annotation { "Name" : "NotoSans" }
    NotoSans,
    annotation { "Name" : "NotoSansCJKjp" }
    NotoSansCJKjp,
    annotation { "Name" : "NotoSansCJKkr" }
    NotoSansCJKkr,
    annotation { "Name" : "NotoSansCJKsc" }
    NotoSansCJKsc,
    annotation { "Name" : "NotoSansCJKtc" }
    NotoSansCJKtc,
    annotation { "Name" : "NotoSerif" }
    NotoSerif,
    annotation { "Name" : "RobotoSlab" }
    RobotoSlab,
    annotation { "Name" : "Tinos" }
    Tinos
}

// const FontMap = {
//   "0": undefined,
//   "1": undefined,
//   "2": undefined,
//   "3": undefined,
//   "4": undefined,
//   "5": undefined,
//   "6": undefined,
//   "7": undefined,
//   "8": undefined,
//   "9": undefined,
//   ".": undefined,
//   ",": undefined,
//   ":": undefined,
//   ";": undefined,
//   "‘": undefined,
//   "“": undefined,
//   "/": undefined,
//   "<": undefined,
//   ">": undefined,
//   "!": undefined,
//   "@": undefined,
//   "#": undefined,
//   "$": undefined,
//   "%": undefined,
//   "^": undefined,
//   "&": undefined,
//   "*": undefined,
//   "(": undefined,
//   ")": undefined,
//   "_": undefined,
//   "+": undefined,
//   "-": undefined,
//   "=": undefined,
//   "{": undefined,
//   "}": undefined,
//   "[": undefined,
//   "]": undefined,
//   "A": undefined,
//   "B": undefined,
//   "C": undefined,
//   "D": undefined,
//   "E": undefined,
//   "F": undefined,
//   "G": undefined,
//   "H": undefined,
//   "I": undefined,
//   "J": undefined,
//   "K": undefined,
//   "L": undefined,
//   "M": undefined,
//   "N": undefined,
//   "O": undefined,
//   "P": undefined,
//   "Q": undefined,
//   "R": undefined,
//   "S": undefined,
//   "T": undefined,
//   "U": undefined,
//   "V": undefined,
//   "W": undefined,
//   "X": undefined,
//   "Y": undefined,
//   "Z": undefined,
//   "a": undefined,
//   "b": undefined,
//   "c": undefined,
//   "d": undefined,
//   "e": undefined,
//   "f": undefined,
//   "g": undefined,
//   "h": undefined,
//   "i": undefined,
//   "j": undefined,
//   "k": undefined,
//   "l": undefined,
//   "m": undefined,
//   "n": undefined,
//   "o": undefined,
//   "p": undefined,
//   "q": undefined,
//   "r": undefined,
//   "s": undefined,
//   "t": undefined,
//   "u": undefined,
//   "v": undefined,
//   "w": undefined,
//   "x": undefined,
//   "y": undefined,
//   "z": undefined
// };

/**
 * Adds the main parameters of the text feature.
 *
 * @param definition {map} : The feature definition.
 */
export predicate TextMainPredicatePascoe(definition)
{
    // Boolean and body type parameters.
    annotation { "Name" : "Boolean enum", "Default" : BooleanScopeLocal.NEW, "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE] }
    definition.booleanEnum is BooleanScopeLocal;

    if (definition.booleanEnum == BooleanScopeLocal.NEW)
    {
        annotation { "Name" : "Body type", "Default" : BodyOptions.SOLID, "UIHint" : [UIHint.SHOW_LABEL, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.bodyOption is BodyOptions;
    }

    // Text and placement parameters.
    annotation { "Name" : "Text (abc)", "Default" : "Words" }
    definition.text is string;

    annotation { "Name" : "Face", "Filter" : EntityType.FACE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
    definition.location is Query;

    if (definition.booleanEnum != BooleanScopeLocal.NEW)
    {
        annotation { "Name" : "Merge scope", "Filter" : EntityType.FACE || EntityType.BODY }
        definition.mergeScope is Query;
    }

    // Depth parameters.
    if (definition.booleanEnum != BooleanScopeLocal.SPLIT)
    {
        annotation { "Name" : "Depth", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.depth, LENGTH_BOUNDS);

        annotation { "Name" : "Opposite direction", "UIHint" : [UIHint.OPPOSITE_DIRECTION, UIHint.REMEMBER_PREVIOUS_VALUE] }
        definition.oppositeDirection is boolean;
    }
}

/**
 * Adds the font settings parameters of the text feature.
 *
 * @param definition {map} : The feature definition.
 */
export predicate TextSettingsPredicatePascoe(definition)
{
    annotation { "Group Name" : "Font Settings", "Collapsed By Default" : true }
    {
        // Font parameters.
        annotation { "Name" : "Text height", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.textHeight, LENGTH_BOUNDS);

        annotation { "Name" : "Font", "Icon" : icon::BLOB_DATA, "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.font is FontEnumLocal;

        annotation { "Name" : "Bold", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.bold is boolean;

        annotation { "Name" : "Italic", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.italic is boolean;

        // Mirror parameters.
        annotation { "Name" : "Mirror horizontal", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.mirrorHorizontal is boolean;

        annotation { "Name" : "Mirror verticcal", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.mirrorVertical is boolean;
    }

    // Adds the CADSharp link.
    cadsharpUrlPredicate(definition);
}


/**
 * Creates text on a face, plane or mate connector as a sketch, wires, surfaces or solids,
 * or uses it to add, subtract, intersect or split the merge scope.
 *
 * @param booleanScope {BooleanScopeLocal} : How the text combines with existing geometry.
 * @param bodyOption {BodyOptions} : The body type for new geometry.
 * @param text {string} : The text.
 * @param location {query} : Face or mate connector to place the text on. A Plane also works.
 * @param mergeScope {query} : Bodies or faces to merge with or split.
 * @param depth {ValueWithUnits} : Thickness of the solid.
 * @param oppositeDirection {boolean} : Thicken the other way.
 * @param textHeight {ValueWithUnits} : Height of the text.
 * @param font {FontEnumLocal} : The font.
 * @param bold {boolean} : Bold text.
 * @param italic {boolean} : Italic text.
 * @param mirrorHorizontal {boolean} : Mirror the text horizontally.
 * @param mirrorVertical {boolean} : Mirror the text vertically.
 */
export function TextFunctionPascoe(
    context is Context,
    id is Id,
    booleanScope is BooleanScopeLocal,
    bodyOption is BodyOptions,
    text is string,
    location,
    mergeScope is Query,
    depth is ValueWithUnits,
    oppositeDirection is boolean,
    textHeight is ValueWithUnits,
    font is FontEnumLocal,
    bold is boolean,
    italic is boolean,
    mirrorHorizontal is boolean,
    mirrorVertical is boolean)
{
    // Collects the parameters into a definition map.
    var definition = {};
    definition.booleanEnum = booleanScope;
    definition.bodyOption = bodyOption;
    definition.text = text;
    definition.location = location;
    definition.mergeScope = mergeScope;
    definition.depth = depth;
    definition.oppositeDirection = oppositeDirection;
    definition.textHeight = textHeight;
    definition.font = font;
    definition.bold = bold;
    definition.italic = italic;
    definition.mirrorHorizontal = mirrorHorizontal;
    definition.mirrorVertical = mirrorVertical;

    // Finds the plane of the location.
    var evalPlane = qNothing();

    if (definition.location is Plane)
    {
        evalPlane = definition.location;
    }
    else if (isFace(context, definition))
    {
        evalPlane = evFaceTangentPlane(context, {
                    "face" : definition.location,
                    "parameter" : vector(0.5, 0.5)
                });
    }
    else
    {
        evalPlane = evMateConnector(context, {
                        "mateConnector" : definition.location
                    })->plane();
    }

    // Sketches the text.
    const sketch1 = newSketchOnPlane(context, id + "sketch1", {
                "sketchPlane" : evalPlane
            });

    skText(sketch1, "text1", {
                "text" : definition.text,
                "fontName" : handleFont(definition.font, definition.bold, definition.italic),
                "firstCorner" : vector(0, 0) * inch,
                "secondCorner" : vector(1 * inch, definition.textHeight),
                "mirrorHorizontal" : definition.mirrorHorizontal,
                "mirrorVertical" : definition.mirrorVertical,
            });

    skSolve(sketch1);

    // Queries for cleanup and the sketch geometry.
    var toDelete = qNothing();
    var toBoolean = qNothing();
    var sketchEdges = qCreatedBy(id + "sketch1", EntityType.EDGE);

    // Uses half the longest edge and half the text height to center the text on the plane.
    const longestEdge = evaluateQuery(context, qLargest(sketchEdges))[0];
    const halfLength = evLength(context, {
                    "entities" : longestEdge
                }) / 2;

    const t = transform(evalPlane, plane(planeToWorld3D(evalPlane) * vector(-halfLength, -definition.textHeight / 2, 0 * inch), evalPlane.normal, evalPlane.x));
    const sketchFaces = qSketchRegion(id + "sketch1", true);

    var surface = qNothing();
    var toThicken = qNothing();
    var tools = qNothing();

    // Extracts surfaces from the sketch regions, unless only a sketch is wanted.
    if (!(definition.booleanEnum == BooleanScopeLocal.NEW && definition.bodyOption == BodyOptions.SKETCH))
    {
        opExtractSurface(context, id + "extractFace", {
                    "faces" : sketchFaces,
                    "offset" : 0 * inch });

        surface = qCreatedBy(id + "extractFace", EntityType.BODY);
    }
    else
    {
        const constructionEdges = qConstructionFilter(sketchEdges, ConstructionObject.YES);
        sketchEdges = qSubtraction(sketchEdges, constructionEdges);
        toDelete = qUnion([toDelete, constructionEdges]);
    }

    // Moves the sketch and surfaces into place.
    opTransform(context, id + "transform1", {
                "bodies" : qUnion([surface, qCreatedBy(id + "sketch1", EntityType.BODY)]),
                "transform" : t
            });

    toThicken = qCreatedBy(id + "extractFace", EntityType.FACE);
    tools = qCreatedBy(id + "extractFace", EntityType.BODY);

    // Applies the feature pattern transform.
    const remainingTransform = getRemainderPatternTransform(context, { "references" : tools });
    transformResultIfNecessary(context, id, remainingTransform);

    // Splits the faces of the merge scope with the text outlines.
    if (definition.booleanEnum == BooleanScopeLocal.SPLIT)
    {
        addDebugEntities(context, toThicken, DebugColor.GREEN);
        toDelete = qUnion([toDelete, sketchEdges]);
        toDelete = qUnion([toDelete, tools]);
        var edges = qNothing();
        const evFaces = evaluateQuery(context, toThicken);

        // Loop through all of the faces to get the boundaries of each one.
        for (var i = 0; i < size(evFaces); i += 1)
        {
            edges = qUnion([edges, qLoopEdges(evFaces[i])]);
        }

        opSplitFace(context, id + "splitFace1", {
                    "faceTargets" : definition.mergeScope,
                    "edgeTools" : edges,
                    "projectionType" : ProjectionType.NORMAL_TO_TARGET,
                });
    }
    else
    {
        // Chooses what to delete for each body type.
        const isSolidType = definition.booleanEnum != BooleanScopeLocal.NEW || (definition.booleanEnum == BooleanScopeLocal.NEW && definition.bodyOption == BodyOptions.SOLID);

        if (definition.booleanEnum == BooleanScopeLocal.NEW)
        {
            if (definition.bodyOption == BodyOptions.SKETCH)
            {
                toDelete = qUnion([toDelete, surface]);
            }
            else if (definition.bodyOption == BodyOptions.SURFACE)
            {
                toDelete = qUnion([toDelete, sketchEdges]);

                setProperty(context, {
                            "entities" : surface,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(0, 0, 0)
                        });
            }
            else if (definition.bodyOption == BodyOptions.WIRE)
            {
                toDelete = qUnion([toDelete, sketchEdges]);
                toDelete = qUnion([toDelete, tools]);

                const evEdges = evaluateQuery(context, qConstructionFilter(sketchEdges, ConstructionObject.NO));

                for (var i = 0; i < size(evEdges); i += 1)
                {
                    opExtractWires(context, id + "opExtractWires1" + i, {
                                "edges" : evEdges[i]
                            });
                }
            }
            else
            {
                toDelete = qUnion([toDelete, sketchEdges]);
                toDelete = qUnion([toDelete, tools]);
            }
        }
        else
        {
            toDelete = qUnion([toDelete, sketchEdges]);
            toDelete = qUnion([toDelete, tools]);
        }

        // Works out the thickness on each side.
        const direction = definition.oppositeDirection ? -1 : 1;
        const thickness1 = definition.booleanEnum == BooleanScopeLocal.NEW || definition.booleanEnum == BooleanScopeLocal.ADD || definition.booleanEnum == BooleanScopeLocal.ADD ? definition.depth : 0 * inch;
        const thickness2 = definition.booleanEnum == BooleanScopeLocal.SUBTRACT || definition.booleanEnum == BooleanScopeLocal.INTERSECT ? definition.depth : 0 * inch;

        // Thickens the faces into solids and applies the boolean.
        if (isSolidType)
        {
            opThicken(context, id + "thicken1", {
                        "entities" : toThicken,
                        "thickness1" : definition.oppositeDirection ? thickness2 : thickness1,
                        "thickness2" : definition.oppositeDirection ? thickness1 : thickness2,
                    });

            const thickenned = qCreatedBy(id + "thicken1", EntityType.BODY);

            addDebugEntities(context, thickenned, DebugColor.GREEN);

            if (definition.booleanEnum != BooleanScopeLocal.NEW && definition.booleanEnum != BooleanScopeLocal.SPLIT)
            {
                toDelete = qUnion([toDelete, thickenned]);
            }
            else
            {
                setProperty(context, {
                            "entities" : thickenned,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(0, 0, 0)
                        });
            }

            tools = qUnion([tools, thickenned]);
            tools = qIntersection([tools, qBodyType(tools, BodyType.SOLID)]);

            BooleanFunctionPascoe(context, id, definition.booleanEnum->toString(), tools, definition.mergeScope->qOwnerBody(), false);
        }
    }

    // Deletes the temporary geometry.
    if (!isQueryEmpty(context, toDelete))
    {
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : toDelete
                });
    }
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the font file name, with the extension ".ttf".
 * The weight suffix "-Regular" is replaced with "-Bold", "-Italic" or "-BoldItalic" as selected.
 *
 * @param fontName {FontEnumLocal} : The font.
 * @param bold {boolean} : Bold weight.
 * @param italic {boolean} : Italic style.
 *
 * @return {string} : The font file name.
 */
function handleFont(fontName is FontEnumLocal, bold is boolean, italic is boolean)
{
    var weight = "-Regular";

    if (!bold && !italic)
    {

    }
    else if (bold && !italic)
    {
        weight = "-Bold";
    }
    else if (italic && !bold)
    {
        weight = "-Italic";
    }
    else if (bold && italic)
    {
        weight = "-BoldItalic";
    }

    return fontName ~ weight ~ ".ttf";

}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns whether the selected location is a face.
 *
 * @param definition {map} : The feature definition. Uses location.
 *
 * @return {boolean} : True if the location is a face.
 */
function isFace(context, definition)
{
    var isFace = false;

    try
    {
        isFace = size(evaluateQuery(context, qEntityFilter(definition.location, EntityType.FACE))) > 0;
    }

    return isFace;
}


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Fills the merge scope with the selected face when splitting and no scope is chosen.
 *
 * @param oldDefinition {map} : The previous definition.
 * @param definition {map} : The feature definition.
 * @param isCreating {boolean} : Whether the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has set.
 *
 * @return {map} : The updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    var noScope = evaluateQuery(context, definition.mergeScope)->size() == 0;

    if (noScope && definition.booleanEnum == BooleanScopeLocal.SPLIT)
    {
        if (isFace(context, definition))
        {
            definition.mergeScope = definition.location;
        }
    }

    return definition;
}

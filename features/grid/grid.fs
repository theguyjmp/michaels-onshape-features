//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2025 Pascoe.
//_______________________________________________________________________________________________________________________________________________

FeatureScript 2641;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2641.0");
import(path : "onshape/std/projectiontype.gen.fs", version : "2641.0");
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports an icon.
icon::import(path : "fda26ee8353993161cdbc6c7", version : "e01c8ba37bd1cb7063084782");

/**
 * Enum for the grid color.
 *
 * @value RED : Red.
 * @value ORANGE : Orange.
 * @value GREEN : Green.
 * @value BLUE : Blue.
 * @value BLACK : Black.
 */
export enum GridColor
{
    annotation { "Name" : "Red" }
    RED,
    annotation { "Name" : "Orange" }
    ORANGE,
    annotation { "Name" : "Green" }
    GREEN,
    annotation { "Name" : "Blue" }
    BLUE,
    annotation { "Name" : "Black" }
    BLACK,
}

// RGB values of each grid color.
const COLOR_MAP = {
        GridColor.RED : { "r" : 1, "g" : 0, "b" : 0 },
        GridColor.ORANGE : { "r" : 1, "g" : 0.5, "b" : 0 },
        GridColor.GREEN : { "r" : 0, "g" : 0.8, "b" : 0 },
        GridColor.BLUE : { "r" : 0.25, "g" : 0.8, "b" : 1 },
        GridColor.BLACK : { "r" : 0, "g" : 0, "b" : 0 },
    };

annotation {
        "Feature Type Name" : "Grid",
        "Feature Type Description" : "Creates a grid for sketching.",
        "Icon" : icon::BLOB_DATA,
        "Editing Logic Function" : "myEditLogic"
    }
export const grid = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Appearance and placement parameters.
        annotation { "Name" : "Color", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.REMEMBER_PREVIOUS_VALUE], "Default" : GridColor.BLUE }
        definition.color is GridColor;

        annotation { "Name" : "Location", "Filter" : QueryFilterCompound.ALLOWS_PLANE, "MaxNumberOfPicks" : 1, "UIHint" : UIHint.FOCUS_ON_VISIBLE }
        definition.location is Query;

        // Grid size parameters.
        annotation { "Name" : "Spacing", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isLength(definition.spacing, LENGTH_BOUNDS);

        annotation { "Name" : "Grid count", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isInteger(definition.gridCount, { (unitless) : [0, 10, 1000] } as IntegerBoundSpec);

        annotation { "Name" : "Transparency", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        isReal(definition.transparency, { (unitless) : [0, 1, 1] } as RealBoundSpec);

        annotation { "Name" : "XYZ grids", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.xyzGrids is boolean;

        // Adds the CADSharp link to the dialog.
        cadsharpUrlPredicate(definition);
    }
    {
        // Gets the coordinate system from a planar face or a mate connector.
        var toPattern = qNothing();
        var originCsys;

        if (!isQueryEmpty(context, qEntityFilter(definition.location, EntityType.FACE)))
            originCsys = evFaceTangentPlane(context, {
                            "face" : definition.location,
                            "parameter" : vector(0.5, 0.5)
                        })->coordSystem();
        else
        {
            originCsys = evMateConnector(context, {
                        "mateConnector" : definition.location
                    });
        }

        // Creates the grid lines in both directions and groups them into a composite part.
        const verticalLines = makeGridLines(id + "vertical", context, originCsys, definition.spacing, definition.gridCount, true);
        const horizontalLines = makeGridLines(id + "horizontal", context, originCsys, definition.spacing, definition.gridCount, false);
        const gridEdges = qUnion([verticalLines, horizontalLines]);

        opCreateCompositePart(context, id + "compositePart1", {
                    "bodies" : gridEdges,
                    "closed" : true
                });

        var gridComposite = qCreatedBy(id + "compositePart1", EntityType.BODY);

        // Creates a plane the size of the grid.
        opPlane(context, id + "gridPlane", {
                    "plane" : plane(originCsys),
                    "width" : definition.spacing * definition.gridCount,
                    "height" : definition.spacing * definition.gridCount,
                });

        const gridPlane = qCreatedBy(id + "gridPlane", EntityType.BODY);
        toPattern = qUnion([gridComposite, gridPlane]);

        const p2 = plane(originCsys);
        const p1 = plane(originCsys.origin, originCsys.zAxis);

        // Rotate plane if needed.
        opTransform(context, id + "transform1", {
                    "bodies" : gridPlane,
                    "transform" : transform(p1, p2)
                });

        // Colors and names the grid.
        setProperty(context, {
                    "entities" : gridComposite,
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(COLOR_MAP[definition.color].r, COLOR_MAP[definition.color].g, COLOR_MAP[definition.color].b, definition.transparency)
                });

        setProperty(context, {
                    "entities" : gridComposite,
                    "propertyType" : PropertyType.NAME,
                    "value" : "Grid"
                });

        // Copies the grid onto the other two planes of the coordinate system.
        if (definition.xyzGrids)
        {
            const xy = plane(originCsys);
            const xz = plane(originCsys.origin, -yAxis(originCsys), originCsys.xAxis);
            const yz = plane(originCsys.origin, originCsys.xAxis, yAxis(originCsys));

            opPattern(context, id + "patternAdditionalGrids", {
                        "entities" : toPattern,
                        "transforms" : [transform(xy, xz), transform(xy, yz)],
                        "instanceNames" : ["xz", "yz"]
                    });
        }

    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates one set of parallel grid lines by splitting a single edge and patterning it.
 *
 * @param origin {CoordSystem} : Coordinate system at the center of the grid.
 * @param spacing {length} : Distance between grid lines.
 * @param count {number} : Number of grid cells along each side.
 * @param isVertical {boolean} : True for vertical lines, false for horizontal lines.
 *
 * @return {query} : The grid line bodies.
 */
function makeGridLines(id is Id, context is Context, origin is CoordSystem, spacing is ValueWithUnits, count is number, isVertical is boolean) returns map
{
    const totalLength = count * spacing;
    const halfLength = totalLength / 2;

    // Sets the end points of the first line.
    var points = [
        toWorld(origin, vector(-halfLength, -halfLength, 0 * inch)),
        toWorld(origin, vector(-halfLength, halfLength, 0 * inch))
    ];

    if (!isVertical)
    {
        points = [
                toWorld(origin, vector(-halfLength, halfLength, 0 * inch)),
                toWorld(origin, vector(halfLength, halfLength, 0 * inch))
            ];
    }

    opFitSpline(context, id + "fitSpline1", {
                "points" : points
            });

    // Sets the pattern direction and count.
    const gridEdge = qCreatedBy(id + "fitSpline1", EntityType.BODY);
    const direction = isVertical ? origin.xAxis : -yAxis(origin);
    const edgeCount = count + 1;
    var transforms = [];
    var names = [];

    // Split edge.
    var parameters = [];
    // Collects the positions where the crossing lines meet this edge.
    for (var i = 0; i < edgeCount; i += 1)
    {
        if (i == 0 || i == edgeCount - 1) // Skip the first and the last for down stream stability.
            continue;

        parameters = append(parameters, spacing / totalLength * i);
    }

    // Splits the edge at those positions.
    opSplitEdges(context, id + "splitEdges1", {
                "edges" : gridEdge->qOwnedByBody(EntityType.EDGE),
                "parameters" : [parameters],
            });

    // Patterns the edge at every inner grid position.
    for (var i = 0; i < edgeCount; i += 1)
    {
        if (i == 0 || i == edgeCount - 1) // Skip the first and the last for down stream stability.
            continue;

        transforms = append(transforms, transform(direction * i * spacing));
        names = append(names, "gridLine" ~ i);
    }

    opPattern(context, id + "pattern1", {
                "entities" : gridEdge,
                "transforms" : transforms,
                "instanceNames" : names
            });

    // Pattern last edge directly from the first that way it is always the same no matter the count. This helps down stream stability.
    opPattern(context, id + "patternLast", {
                "entities" : gridEdge,
                "transforms" : [transform(direction * count * spacing)],
                "instanceNames" : ["lastGridEdge"]
            });

    const lastEdge = qCreatedBy(id + "patternLast", EntityType.BODY);
    const patternedBodies = qCreatedBy(id + "pattern1", EntityType.BODY);
    return qUnion([gridEdge, patternedBodies, lastEdge]);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Selects the top plane as the location when the feature is created without one.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Definition after the change.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters set by the user.
 *
 * @return {map} : The updated definition.
 */
export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    if (isCreating && isQueryEmpty(context, definition.location))
    {
        definition.location = qTopPlane(EntityType.FACE);
    }

    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    return definition;
}

FeatureScript 2780;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2780.0");

// Enums {

/**
 * Enum for the shape to draw.
 *
 * @value Circle : Circle.
 * @value Rectangle : Rectangle with optional rounded corners.
 * @value Triangle : Equilateral triangle with optional rounded corners.
 * @value Arrow : Arrow made of a shaft and a head.
 */
export enum Shape { Circle, Rectangle, Triangle, Arrow }

/**
 * Enum for the debug color. The names match the values of DebugColor.
 *
 * @value RED : Red.
 * @value GREEN : Green.
 * @value BLUE : Blue.
 * @value CYAN : Cyan.
 * @value MAGENTA : Magenta.
 * @value YELLOW : Yellow.
 * @value BLACK : Black.
 * @value ORANGE : Orange.
 */
export enum LocalDebugColor { RED, GREEN, BLUE, CYAN, MAGENTA, YELLOW, BLACK, ORANGE }

// Enums }

// Main feature {
annotation { "Feature Type Name" : "Debug Shapes Test", "Feature Type Description" : "" }
export const debugShapesTest = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Option parameters.
        annotation { "Name" : "Keep shapes" }
        definition.keepShapes is boolean;

        // Shape list parameters.
        annotation { "Name" : "Widgets", "Item name" : "Widget" }
        definition.shapes is array;

        for (var widget in definition.shapes)
        {
            annotation { "Name" : "Shape" }
            widget.shape is Shape;

            annotation { "Name" : "Color" }
            widget.color is LocalDebugColor;

            annotation { "Name" : "Locations", "Filter" : BodyType.MATE_CONNECTOR }
            widget.locations is Query;

            // Size parameters for the chosen shape.
            if (widget.shape == Shape.Circle)
            {
                annotation { "Name" : "Radius" }
                isLength(widget.circleRadius, LENGTH_BOUNDS);
            }
            else if (widget.shape == Shape.Rectangle)
            {
                annotation { "Name" : "Width" }
                isLength(widget.width, LENGTH_BOUNDS);
                annotation { "Name" : "Height" }
                isLength(widget.height, LENGTH_BOUNDS);
                annotation { "Name" : "Corner Radius" }
                isLength(widget.rectangleCornerRadius, LENGTH_BOUNDS);
            }
            else if (widget.shape == Shape.Triangle)
            {
                annotation { "Name" : "Radius" }
                isLength(widget.triangleRadius, LENGTH_BOUNDS);
                annotation { "Name" : "Corner Radius" }
                isLength(widget.triangleCornerRadius, LENGTH_BOUNDS);
            }
            else if (widget.shape == Shape.Arrow)
            {
                annotation { "Name" : "Tail Length" }
                isLength(widget.arrowTailLength, LENGTH_BOUNDS);
                annotation { "Name" : "Head Length" }
                isLength(widget.arrowHeadLength, LENGTH_BOUNDS);
                annotation { "Name" : "Width (shaft)" }
                isLength(widget.arrowWidth, LENGTH_BOUNDS);
                annotation { "Name" : "Head Width" }
                isLength(widget.arrowHeadWidth, LENGTH_BOUNDS);
                annotation { "Name" : "Corner Radius" }
                isLength(widget.arrowCornerRadius, LENGTH_BOUNDS);
                annotation { "Name" : "From Tip" }
                widget.fromTip is boolean;
            }
        }
    }
    {
        // Loops through each shape widget.
        for (var i = 0; i < size(definition.shapes); i += 1)
        {
            const sMap = definition.shapes[i];
            const locs = evaluateQuery(context, sMap.locations);

            // Draws the shape on each selected mate connector.
            for (var k = 0; k < size(locs); k += 1)
            {
                const csys = evMateConnector(context, { "mateConnector" : locs[k] });
                // Converts the local color enum to DebugColor by name and builds a unique id.
                const color = DebugColor[toString(sMap.color)];
                const sid = id + unstableIdComponent(i) + k;

                // Calls the drawing function for the chosen shape.
                if (sMap.shape == Shape.Circle)
                    DebugShapeCircle(context, sid, csys, sMap.circleRadius, color, definition.keepShapes);
                else if (sMap.shape == Shape.Rectangle)
                    DebugShapeRectangle(context, sid, csys, sMap.width, sMap.height, sMap.rectangleCornerRadius, color, definition.keepShapes);
                else if (sMap.shape == Shape.Triangle)
                    DebugShapeTriangle(context, sid, csys, sMap.triangleRadius, sMap.triangleCornerRadius, color, definition.keepShapes);
                else if (sMap.shape == Shape.Arrow)
                    DebugShapeArrow(context, sid, csys,
                        sMap.arrowTailLength, sMap.arrowWidth, sMap.arrowHeadLength, sMap.arrowHeadWidth,
                        sMap.arrowCornerRadius, color, definition.keepShapes, sMap.fromTip);
            }
        }
    });

// Main feature }

// Circle {

/**
 * Creates a debug circle on a coordinate system.
 *
 * @param origin {CoordSystem} : Coordinate system to draw on.
 * @param radius {length} : Radius of the circle.
 * @param color {DebugColor} : Color of the debug lines.
 * @param keepShape {boolean} : If false, the sketch is deleted and only the debug lines remain.
 */
export function DebugShapeCircle(context is Context, id is Id,
    origin is CoordSystem, radius is ValueWithUnits,
    color is DebugColor, keepShape is boolean)
{
    // Sketches the circle.
    const s = newSketchOnPlane(context, id + "skCircle", { "sketchPlane" : plane(origin) });
    skCircle(s, "circle", { "center" : vector(0, 0) * inch, "radius" : radius });
    skSolve(s);
    // Highlights the sketch edges and deletes the sketch if it is not kept.
    const edges = qCreatedBy(id + "skCircle", EntityType.EDGE);
    addDebugEntities(context, edges, color);
    if (!keepShape)
        opDeleteBodies(context, id + "delC", { "entities" : qCreatedBy(id + "skCircle") });
}

// Circle }

// Rectangle (inward fillets) {

/**
 * Creates a debug rectangle, centered on a coordinate system, with optional rounded corners.
 *
 * @param origin {CoordSystem} : Coordinate system to draw on.
 * @param width {length} : Width of the rectangle.
 * @param height {length} : Height of the rectangle.
 * @param cornerRadius {length} : Corner radius, limited to half of the shorter side.
 * @param color {DebugColor} : Color of the debug lines.
 * @param keepShape {boolean} : If false, the sketch is deleted and only the debug lines remain.
 */
export function DebugShapeRectangle(context is Context, id is Id,
    origin is CoordSystem, width is ValueWithUnits,
    height is ValueWithUnits, cornerRadius is ValueWithUnits,
    color is DebugColor, keepShape is boolean)
{
    // Calculates the half sizes and limits the corner radius.
    const s = newSketchOnPlane(context, id + "skRect", { "sketchPlane" : plane(origin) });
    const w = width / 2;
    const h = height / 2;
    const r = min(max(cornerRadius, 0 * meter), min(w, h));

    // Draws a plain rectangle when there is no corner radius.
    if (r == 0 * meter)
    {
        skRectangle(s, "rect", { "firstCorner" : vector(-w, -h), "secondCorner" : vector(w, h) });
    }
    else
    {
        // End points of the straight sides.
        const p0 = vector(-w + r, -h);
        const p1 = vector(w - r, -h);
        const p2 = vector(w, -h + r);
        const p3 = vector(w, h - r);
        const p4 = vector(w - r, h);
        const p5 = vector(-w + r, h);
        const p6 = vector(-w, h - r);
        const p7 = vector(-w, -h + r);

        // Mid points of the corner arcs.
        const q = r / sqrt(2);
        const mBR = vector(w - r + q, -h + r - q);
        const mTR = vector(w - r + q,  h - r + q);
        const mTL = vector(-w + r - q, h - r + q);
        const mBL = vector(-w + r - q, -h + r - q);

        // Draws the sides and corner arcs in order around the rectangle.
        skLineSegment(s, "b1", { "start" : p0, "end" : p1 });
        skArc(s, "a1", { "start" : p1, "mid" : mBR, "end" : p2 });

        skLineSegment(s, "b2", { "start" : p2, "end" : p3 });
        skArc(s, "a2", { "start" : p3, "mid" : mTR, "end" : p4 });

        skLineSegment(s, "b3", { "start" : p4, "end" : p5 });
        skArc(s, "a3", { "start" : p5, "mid" : mTL, "end" : p6 });

        skLineSegment(s, "b4", { "start" : p6, "end" : p7 });
        skArc(s, "a4", { "start" : p7, "mid" : mBL, "end" : p0 });
    }

    // Highlights the sketch edges and deletes the sketch if it is not kept.
    skSolve(s);
    const edges = qCreatedBy(id + "skRect", EntityType.EDGE);
    addDebugEntities(context, edges, color);
    if (!keepShape)
        opDeleteBodies(context, id + "delR", { "entities" : qCreatedBy(id + "skRect") });
}

// Rectangle (inward fillets) }

// Triangle (stable inward fillets) {

/**
 * Creates a debug equilateral triangle, centered on a coordinate system, with optional rounded corners.
 *
 * @param origin {CoordSystem} : Coordinate system to draw on.
 * @param radius {length} : Distance from the center to each corner.
 * @param filletR {length} : Corner radius, limited to 0.45 of the side length.
 * @param color {DebugColor} : Color of the debug lines.
 * @param keepShape {boolean} : If false, the sketch is deleted and only the debug lines remain.
 */
export function DebugShapeTriangle(context is Context, id is Id,
    origin is CoordSystem, radius is ValueWithUnits,
    filletR is ValueWithUnits, color is DebugColor, keepShape is boolean)
{
    const s = newSketchOnPlane(context, id + "skTri", { "sketchPlane" : plane(origin) });

    // Places the three corners at 90, 210 and 330 degrees.
    const R = radius;
    const v0 = vector(R * cos(90 * degree),  R * sin(90 * degree));
    const v1 = vector(R * cos(210 * degree), R * sin(210 * degree));
    const v2 = vector(R * cos(330 * degree), R * sin(330 * degree));
    const V = [v0, v1, v2];
    const L = norm(v1 - v0);
    const theta = 60 * degree;
    const r = min(max(filletR, 0 * meter), L * 0.45);

    // Draws three straight sides when there is no corner radius.
    if (r == 0 * meter)
    {
        skLineSegment(s, "e01", { "start" : v0, "end" : v1 });
        skLineSegment(s, "e12", { "start" : v1, "end" : v2 });
        skLineSegment(s, "e20", { "start" : v2, "end" : v0 });
    }
    else
    {
        // Finds the distance from each corner to where the arc starts.
        const d = r / tan(theta / 2);
        var trims = [];
        for (var i = 0; i < 3; i += 1)
        {
            const A = V[i];
            const B = V[(i + 1) % 3];
            const C = V[(i + 2) % 3];
            const tAB = A + normalize(B - A) * d;
            const tAC = A + normalize(C - A) * d;
            trims = append(trims, { "A": A, "B": B, "C": C, "tAB": tAB, "tAC": tAC });
        }

        // Draws the shortened sides.
        skLineSegment(s, "AB", { "start" : trims[0].tAB, "end" : trims[1].tAC });
        skLineSegment(s, "BC", { "start" : trims[1].tAB, "end" : trims[2].tAC });
        skLineSegment(s, "CA", { "start" : trims[2].tAB, "end" : trims[0].tAC });

        // Draws an arc at each corner, centered on the corner bisector.
        const sinHalf = sin(theta / 2);
        for (var i = 0; i < 3; i += 1)
        {
            const A = trims[i].A;
            const start = trims[i].tAC;
            const end = trims[i].tAB;
            const e1 = normalize(trims[i].B - A);
            const e2 = normalize(trims[i].C - A);
            const bis = normalize(e1 + e2);
            const h = r / sinHalf;
            const center = A + bis * h;
            const u = normalize(start - center);
            const v = normalize(end - center);
            const mid = center + normalize(u + v) * r;
            skArc(s, "f" ~ i, { "start" : start, "mid" : mid, "end" : end });
        }
    }

    // Highlights the sketch edges and deletes the sketch if it is not kept.
    skSolve(s);
    const edges = qCreatedBy(id + "skTri", EntityType.EDGE);
    addDebugEntities(context, edges, color);
    if (!keepShape)
        opDeleteBodies(context, id + "delT", { "entities" : qCreatedBy(id + "skTri") });
}

// Triangle (stable inward fillets) }

// Arrow (with tailLength + headLength + fromTip) {

/**
 * Creates a debug arrow that points along the x axis of a coordinate system.
 *
 * @param origin {CoordSystem} : Coordinate system to draw on.
 * @param tailLength {length} : Length of the shaft.
 * @param shaftWidth {length} : Width of the shaft.
 * @param headLength {length} : Length of the head.
 * @param headWidth {length} : Width of the head.
 * @param cornerRadius {length} : Radius of the back corners, limited to half of the shaft width.
 * @param color {DebugColor} : Color of the debug lines.
 * @param keepShape {boolean} : If false, the sketch is deleted and only the debug lines remain.
 * @param fromTip {boolean} : If true, the tip is at the origin. Otherwise the back of the shaft is.
 */
export function DebugShapeArrow(context is Context, id is Id,
    origin is CoordSystem, tailLength is ValueWithUnits, shaftWidth is ValueWithUnits,
    headLength is ValueWithUnits, headWidth is ValueWithUnits, cornerRadius is ValueWithUnits,
    color is DebugColor, keepShape is boolean, fromTip is boolean)
{
    // Moves the origin back by the arrow length so the tip lands on it.
    if (fromTip)
        origin = coordSystem(toWorld(origin, vector(-(tailLength + headLength), 0 * inch, 0 * inch)), origin.xAxis, origin.zAxis);

    const s = newSketchOnPlane(context, id + "skArr", { "sketchPlane" : plane(origin) });

    // Calculates the arrow dimensions.
    const TL = tailLength;
    const HL = headLength;
    const SW = shaftWidth / 2;
    const HW = headWidth / 2;
    const r = min(max(cornerRadius, 0 * meter), SW);

    // Positions along the arrow axis.
    const baseX = 0 * meter;
    const shaftEndX = TL;
    const tipX = TL + HL;

    // Corner points of the outline.
    const backBL = vector(baseX, -SW);
    const backTL = vector(baseX, SW);
    const shaftBR = vector(shaftEndX, -SW); 
    const shaftTR = vector(shaftEndX, SW);
    const headBR = vector(shaftEndX, -HW);
    const headTR = vector(shaftEndX, HW);
    const tip = vector(tipX, 0 * meter);

    // Mid points of the back corner arcs.
    const q = r / sqrt(2);
    const mBL = vector(baseX + r - q, -SW + r - q);
    const mTL = vector(baseX + r - q, SW - r + q);

    // Draws the shaft sides and the head.
    skLineSegment(s, "shaftBottom", { "start" : vector(baseX + r, -SW), "end" : shaftBR });
    skLineSegment(s, "shaftTop", { "start" : shaftTR, "end" : vector(baseX + r, SW) });
    skLineSegment(s, "headBottom", { "start" : shaftBR, "end" : headBR });
    skLineSegment(s, "headFlankB", { "start" : headBR, "end" : tip });
    skLineSegment(s, "headFlankT", { "start" : tip, "end" : headTR });
    skLineSegment(s, "headTop", { "start" : headTR, "end" : shaftTR });

    // Draws the back edge, rounded if there is a corner radius.
    if (r > 0 * meter)
    {
        skArc(s, "aTL", { "start" : vector(baseX + r, SW), "mid" : mTL, "end" : vector(baseX, SW - r) });
        skLineSegment(s, "backSide", { "start" : vector(baseX, SW - r), "end" : vector(baseX, -SW + r) });
        skArc(s, "aBL", { "start" : vector(baseX, -SW + r), "mid" : mBL, "end" : vector(baseX + r, -SW) });
    }
    else
        skLineSegment(s, "backSide", { "start" : backTL, "end" : backBL });

    // Highlights the sketch edges and deletes the sketch if it is not kept.
    skSolve(s);
    const edges = qCreatedBy(id + "skArr", EntityType.EDGE);
    addDebugEntities(context, edges, color);
    if (!keepShape)
        opDeleteBodies(context, id + "delA", { "entities" : qCreatedBy(id + "skArr") });
}

// Arrow (with tailLength + headLength + fromTip) }

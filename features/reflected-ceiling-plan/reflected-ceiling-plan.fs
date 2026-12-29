
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1403;
import(path : "onshape/std/geometry.fs", version : "1403.0");

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports an icon.
Icon::import(path : "b005c6df2aeb5eb3236459bb", version : "c66d057ef333617417066f86");

// Id of the linear manipulator.
const MANIPULATOR_ID = "linear";

annotation { 
    "Feature Type Name" : "Reflected Ceiling Plan", 
    "Manipulator Change Function" : "manipulatorChange", 
    "Icon" : Icon::BLOB_DATA, 
    "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Creates a reflected ceiling plan view of a room. Best used with a boolean configuration for use with drawings. <br>",
    "Editing Logic Function" : "autoSection" }
export const reflectedCeilingPlan = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Plane parameters.
        annotation { "Name" : "Plane or face", "Filter" : GeometryType.PLANE || EntityType.VERTEX, "MaxNumberOfPicks" : 2 }
        definition.rootPlane is Query;

        // Required to create a drop down menu.
        annotation { "Name" : "Section method" }
        definition.sectionMethod is sectionMethod;

        if (definition.sectionMethod == sectionMethod.UPTOVERTEX)
        {
            annotation { "Name" : "Up to vertex", "Filter" : (EntityType.VERTEX), "MaxNumberOfPicks" : 1 }
            definition.limitEntity is Query;
        }

        // Offset parameters.
        annotation { "Name" : "Offset" }
        isLength(definition.offset, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirection is boolean;
        
        cadsharpUrlPredicate(definition);
    }
    {
        // Complex manipulator movement (Part 1)
        // by Jake Rosenfeld - https://forum.onshape.com/discussion/15740/manipulator-offset#latest
        // Thank you Jake!

        // Gets the section plane, moved to the vertex if selected.
        var rootPlane = evPlane(context, {
                "face" : definition.rootPlane
            });

        if (definition.sectionMethod == sectionMethod.UPTOVERTEX)
        {
            const limitPoint = evVertexPoint(context, { "vertex" : definition.limitEntity });
            const originalPlane = evPlane(context, { "face" : definition.rootPlane });
            rootPlane = plane(limitPoint, originalPlane.normal, originalPlane.x);
        }

        // Adds the manipulator and offsets the plane.
        const manipulatorParameters = getManipulatorParameters(rootPlane, definition.offset, definition.oppositeDirection);
        const manipulator = linearManipulator({
                    "base" : manipulatorParameters.base,
                    "direction" : manipulatorParameters.direction,
                    "offset" : manipulatorParameters.offset,
                    "primaryParameterId" : "offset",
                });
        addManipulators(context, id, { (MANIPULATOR_ID) : manipulator });

        const offsetPlane = plane(manipulator.base + (manipulator.offset * manipulator.direction), manipulator.direction);

        // Split Parts.

        // Measures a bounding box of all solid bodies, aligned with the section plane.
        var all = qAllNonMeshSolidBodies();
        const centroid3d = evApproximateCentroid(context, {
                    "entities" : all
                });   
        const centroid2d = project(offsetPlane, centroid3d);
        const localCsys = coordSystem(centroid2d, offsetPlane.x, offsetPlane.normal);
        const centroidPlane = plane(localCsys);
        const bbox = evBox3d(context, {
                    "topology" : all,
                    "tight" : false,
                    "cSys" : localCsys
                });

        const bboxX = bbox.maxCorner[0] - bbox.minCorner[0];
        const bboxY = bbox.maxCorner[1] - bbox.minCorner[1];
        const bboxZ = bbox.maxCorner[2] - bbox.minCorner[2];

        // Creates a box on one side of the plane and subtracts it from the parts.
        const sketchEntities = newSketchOnPlane(context, id + "sketch1", {
                    "sketchPlane" : centroidPlane
                });

        skRectangle(sketchEntities, "rectangle1", {
                    "firstCorner" : vector(bboxX, bboxY),
                    "secondCorner" : vector(-bboxX, -bboxY)
                });

        skSolve(sketchEntities);
        const sketchItems = qCreatedBy(id + "sketch1", EntityType.FACE);
        const sketchToDelete = qCreatedBy(id + "sketch1", EntityType.EDGE);

        opExtrude(context, id + "extrude1", {
                    "entities" : sketchItems,
                    "direction" : -offsetPlane.normal,
                    "endBound" : BoundingType.BLIND,
                    "endDepth" : bboxZ
                });
                
        const removalTool = qCreatedBy(id + "extrude1", EntityType.BODY);
        const targets = qSubtraction(all, removalTool);

        opBoolean(context, id + "boolean1", {
                    "tools" : removalTool,
                    "operationType" : BooleanOperationType.SUBTRACTION,
                    "targets" : targets
                });
                
        // Mirrors the remaining parts.
        // Reference Evan Reese (Ovyl): https://cad.onshape.com/documents/28ce556560feca48059476f9/v/00d5dea652480e57966bd42d/e/00f787e7f231dee4c50285bf
        opPattern(context, id + "pattern", {
                            "entities" : all,
                            "transforms" : [mirrorAcross(centroidPlane)],
                            "instanceNames" : ["1"]
                        });
                
        // Deletes the unmirrored parts and the sketch edges.
        opDeleteBodies(context, id + "deleteBodies1", {
                    "entities" : qUnion([sketchToDelete, qSubtraction(all, qCreatedBy(id + "pattern", EntityType.BODY))])
                });

    });

// Complex manipulator movement (Part 2) {
// by Jake Rosenfeld - https://forum.onshape.com/discussion/15740/manipulator-offset#latest
// Thank you Jake!

// Theoretically you could be more discerning about this by calculating it based off of evBox3d of the selected parts.
const A_VERY_LARGE_DISTANCE = 250 * meter;

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the base, direction and offset of the section manipulator.
 *
 * @param rootPlane {Plane} : Plane the offset is measured from.
 * @param definitionOffset {length} : The offset entered in the feature.
 * @param oppositeDirection {boolean} : Whether the section is flipped.
 *
 * @return {{
 *              @field base {Vector} : Base point of the manipulator.
 *              @field direction {Vector} : Direction of the manipulator.
 *              @field offset {length} : Offset of the manipulator from its base.
 * }}
 */
function getManipulatorParameters(rootPlane is Plane, definitionOffset is ValueWithUnits, oppositeDirection is boolean) returns map
{
    // Manipulator will always face this direction.
    const manipulatorDirection = (oppositeDirection ? -1 : 1) * rootPlane.normal;
    // Make sure manipulator does not flip, by placing the base point very far away.
    const manipulatorBase = rootPlane.origin + (-manipulatorDirection * A_VERY_LARGE_DISTANCE);
    // Flipping `oppositeDirection` should not affect where on-screen the arrow is, but since we are moving
    // the base point all the way to the other side of the world, the offset of the manipulator (in reference
    // to the base point) has to change.  The simplest way to represent this mathematically is probably:
    // const worldSpaceBasePoint = rootPlane.origin + (definitionOffset * rootPlane.normal);
    // const manipulatorOffset = norm(worldSpaceBasePoint - manipulatorBase)
    // But that is fairly slow compared to just using the numbers directly.
    const manipulatorOffset = A_VERY_LARGE_DISTANCE + ((oppositeDirection ? -1 : 1) * definitionOffset);

    return {
            "base" : manipulatorBase,
            "direction" : manipulatorDirection,
            "offset" : manipulatorOffset
        };
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Converts a manipulator offset back into the feature offset.
 *
 * @param manipulatorOffset {length} : Offset of the manipulator from its base.
 * @param oppositeDirection {boolean} : Whether the section is flipped.
 *
 * @return {length} : Returns the feature offset.
 */
function getDefinitionOffsetFromManipulator(manipulatorOffset is ValueWithUnits, oppositeDirection is boolean) returns ValueWithUnits
{
    // Rearrange the equation from above:
    // manipulatorOffset = A_VERY_LARGE_DISTANCE + ((oppositeDirection ? -1 : 1) * definitionOffset);
    // (oppositeDirection ? -1 : 1) * (manipulatorOffset - A_VERY_LARGE_DISTANCE) = definitionOffset;
    return (oppositeDirection ? -1 : 1) * (manipulatorOffset - A_VERY_LARGE_DISTANCE);
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the offset or flips the direction when the manipulator is used.
 *
 * @param definition {map} : The feature definition.
 * @param newManipulators {map} : The changed manipulators.
 *
 * @return {map} : Returns the updated definition.
 */
export function manipulatorChange(context is Context, definition is map, newManipulators is map)
{
    const newOffset = newManipulators[MANIPULATOR_ID].offset;
    if (newOffset < 0 * meter)
    {
        // Some trickery here. If the user clicks on the manipulator, treat that as flipping the oppositeDirection button.
        // This means that if the user ever drags past A_VERY_LARGE_DISTANCE, the manipulator will do something weird.
        definition.oppositeDirection = !definition.oppositeDirection;
    }
    else
    {
        // User has dragged.  Update the offset.
        definition.offset = getDefinitionOffsetFromManipulator(newManipulators[MANIPULATOR_ID].offset, definition.oppositeDirection);
    }
    return definition;
}

// Complex manipulator movement (Part 2) }

// Drop down menu {

/**
 * Enum for how the section plane is placed.
 *
 * @value BLIND : Offset from the selected plane.
 * @value UPTOVERTEX : Offset from a plane through the selected vertex.
 */
export enum sectionMethod
{
    annotation { "Name" : "Blind" }
    BLIND,

    annotation { "Name" : "Up to vertex" }
    UPTOVERTEX
}

// Drop down menu }

// Auto detect section type {

// Reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/577e2aaf45a542f98d9343c7
// Reference: Alex Kempen - https://forum.onshape.com/discussion/comment/71047#Comment_71047

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the section method to up to vertex when a vertex and a face or plane are preselected.
 *
 * @param oldDefinition {map} : Definition before the edit.
 * @param definition {map} : Definition after the edit.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has specified.
 *
 * @return {map} : Returns the updated definition.
 */
export function autoSection(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    
    if (oldDefinition != {}) // Only do anything on preselection.
        return definition;

    if (size(evaluateQuery(context, definition.rootPlane)) == 2)
    {

        const autoVertex = qEntityFilter(definition.rootPlane, EntityType.VERTEX);
        const autoPlaneOrFace = qSubtraction(definition.rootPlane, autoVertex);
        const planeBody = qBodyType(qOwnerBody(definition.rootPlane), BodyType.SOLID);

        if (size(evaluateQuery(context, autoVertex)) == 1 && size(evaluateQuery(context, autoPlaneOrFace)) == 1)
        {
            definition.sectionMethod = sectionMethod.UPTOVERTEX;
            definition.limitEntity = autoVertex;
            definition.rootPlane = autoPlaneOrFace;
        }

    }

    return definition;
}

// Auto detect section type }

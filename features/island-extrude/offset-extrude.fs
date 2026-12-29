
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2695;
// Imports the Onshape standard library and the shared extrude functions.
import(path : "onshape/std/geometry.fs", version : "2695.0");
export import(path : "onshape/std/extrudeCommon.fs", version : "2695.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");
icon::import(path : "ee897d51881fbe2005fcb7d9", version : "442fb32a1851ab7b8f437b7c");

annotation {
        "Feature Type Name" : "Island Extrude",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Extrudes and offset island from the original face.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const islandExtrude = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Required to create a horizontal tab menu.
        annotation { "Name" : "Operation Type", "UIHint" : "HORIZONTAL_ENUM" }
        definition.operationType is OperationType;

        annotation { "Name" : "Face", "Filter" : EntityType.FACE }
        definition.face is Query;

        annotation { "Name" : "End type" }
        definition.endBound is BoundingType;

        annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirection is boolean;

        // End bound parameters.
        extrudeBoundParametersPredicate(definition);

        if (definition.endBound == BoundingType.BLIND || definition.endBound == BoundingType.THROUGH_ALL)
        {
            annotation { "Name" : "Symmetric" }
            definition.symmetric is boolean;
        }

        annotation { "Name" : "Second end position", "UIHint" : UIHint.FIRST_IN_ROW }
        definition.hasSecondDirection is boolean;

        // Second direction parameters.
        annotation { "Group Name" : "Second end position", "Driving Parameter" : "hasSecondDirection", "Collapsed By Default" : false }
        {
            if (definition.hasSecondDirection)
            {
                annotation { "Name" : "End type", "Column Name" : "Second end type" }
                definition.secondDirectionBound is BoundingType;

                annotation { "Name" : "Opposite direction", "Column Name" : "Second opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION, "Default" : true }
                definition.secondDirectionOppositeDirection is boolean;

                extrudeSecondDirectionBoundParametersPredicate(definition);
            }
        }

        // Offset parameters.
        annotation { "Name" : "Offset Width" }
        isLength(definition.offsetWidth, { (inch) : [-1e5, 1, 1e5] } as LengthBoundSpec);

        annotation { "Name" : "Opposite Direction Width", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirectionWidth is boolean;

        cadsharpUrlPredicate(definition);
    }
    {
        // Extrudes every selected face and offsets the sides of the result.
        var evalFaces = evaluateQuery(context, definition.face);
        // var queryAdjacentFaces;
        var qtyFaces = size(evalFaces);
        var queryExtrudedBody;
        var queryOwnerBody;

        for (var i = 0; i < qtyFaces; i += 1)
        {

            var evalPlane = evFaceTangentPlane(context, {
                    "face" : evalFaces[i],
                    "parameter" : vector(0.5, 0.5)
                });

            // Flips the extrude direction when subtracting.
            var extrudeOpposite = definition.oppositeDirection != (definition.operationType == OperationType.SUBTRACT);

            extrude(context, id + i + "extrude", {
                        "entities" : evalFaces[i],
                        "endBound" : definition.endBound,
                        "oppositeDirection" : extrudeOpposite,
                        "depth" : definition.depth,
                        "symmetric" : definition.symmetric,
                        "hasSecondDirection" : definition.hasSecondDirection,
                        "secondDirectionBound" : definition.secondDirectionBound,
                        "secondDirectionOppositeDirection" : definition.secondDirectionOppositeDirection,
                        "secondDirectionDepth" : definition.secondDirectionDepth,
                        "endBoundEntityFace" : definition.endBoundEntityFace,
                        "endBoundEntityBody" : definition.endBoundEntityBody,
                        "endBoundEntityVertex" : definition.endBoundEntityVertex,
                        "hasOffset" : definition.hasOffset,
                        "offsetDistance" : definition.offsetDistance,
                        "offsetOppositeDirection" : definition.offsetOppositeDirection,
                        "secondDirectionBoundEntityFace" : definition.secondDirectionBoundEntityFace,
                        "secondDirectionBoundEntityBody" : definition.secondDirectionBoundEntityBody,
                        "secondDirectionBoundEntityVertex" : definition.secondDirectionBoundEntityVertex,
                        "hasSecondDirectionOffset" : definition.hasSecondDirectionOffset,
                        "secondDirectionOffsetDistance" : definition.secondDirectionOffsetDistance,
                        "secondDirectionOffsetOppositeDirection" : definition.secondDirectionOffsetOppositeDirection
                    });

            // Offsets the side faces next to the first face parallel to the selection.
            var ownerBody = qOwnerBody(evalFaces[i]);
            var extrudedBody = qCreatedBy(id + i + "extrude", EntityType.BODY);
            var extrudedFaces = qCreatedBy(id + i + "extrude", EntityType.FACE);
            var topBottomFace = qParallelPlanes(extrudedFaces, evalPlane);
            var evalTopBottom = evaluateQuery(context, topBottomFace);

            var adjacentFaces = qAdjacent(evalTopBottom[0], AdjacencyType.EDGE, EntityType.FACE);

            opOffsetFace(context, id + i + "offsetFace1", {
                        "moveFaces" : adjacentFaces,
                        "offsetDistance" : definition.oppositeDirectionWidth ? definition.offsetWidth : -definition.offsetWidth
                    });

            // queryAdjacentFaces = qUnion([queryAdjacentFaces, adjacentFaces]);
            queryExtrudedBody = i == 0 ? extrudedBody : qUnion([queryExtrudedBody, extrudedBody]);
            queryOwnerBody = i == 0 ? ownerBody : qUnion([queryOwnerBody, ownerBody]);
        }




        // Combines the extrusions with the original parts based on the operation type.
        if (definition.operationType == OperationType.ADD)
        {
            opBoolean(context, id + "boolean1", {
                        "tools" : qUnion([queryOwnerBody, queryExtrudedBody]),
                        "operationType" : BooleanOperationType.UNION
                    });

        }

        if (definition.operationType == OperationType.SUBTRACT)
        {
            opBoolean(context, id + "boolean1", {
                        "tools" : queryExtrudedBody,
                        "targets" : queryOwnerBody,
                        "operationType" : BooleanOperationType.SUBTRACTION
                    });
        }
                if (definition.operationType == OperationType.INTERSECT)
        {
            opBoolean(context, id + "boolean1", {
                        "tools" : qUnion([queryExtrudedBody, queryOwnerBody]),
                        "targets" : queryOwnerBody,
                        "operationType" : BooleanOperationType.INTERSECTION
                    });
        }


    });


/**
 * Enum for the operation type. Required to create a horizontal tab menu.
 *
 * @value NEW : New.
 * @value ADD : Add.
 * @value SUBTRACT : Subtract.
 * @value INTERSECT : Intersect.
 */
export enum OperationType
{
    annotation { "Name" : "New" }
    NEW,

    annotation { "Name" : "Add" }
    ADD,

    annotation { "Name" : "Subtract" }
    SUBTRACT,

    annotation { "Name" : "Intersect" }
    INTERSECT

}
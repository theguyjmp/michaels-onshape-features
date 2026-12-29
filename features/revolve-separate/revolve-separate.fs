
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1420;
import(path : "onshape/std/geometry.fs", version : "1420.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports the feature icon.
icon::import(path : "48ceb2269116527897b97ff7", version : "f30522ca4c5482da162f210b");

annotation {
        "Feature Type Name" : "Revolve Separate",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Revolves each enclosed face as a separate entity.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const revolveSeparate = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Selection parameters.
        annotation { "Name" : "Faces to Revolve", "Filter" : EntityType.FACE }
        definition.faces is Query;

        annotation { "Name" : "Axis", "Filter" : EntityType.EDGE || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
        definition.axis is Query;

        // Angle parameters.
        annotation { "Name" : "Revolve Angle" }
        isAngle(definition.angle, { (degree) : [-1e5, 360, 1e5] } as AngleBoundSpec);

        annotation { "Name" : "Opposite direction", "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.oppositeDirection is boolean;

        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        var face = evaluateQuery(context, definition.faces);
        var revolvedParts = qNothing();

        // Finds the revolve axis, reversed for the opposite direction.
        var axis = evAxis(context, {
                "axis" : definition.axis
            });

        axis = definition.oppositeDirection ? line(axis.origin, -axis.direction) : axis;

        // Revolves each face on its own so that each makes a separate part.
        for (var i = 0; i < size(face); i += 1)
        {
            opRevolve(context, id + "revolve1" + i, {
                        "entities" : face[i],
                        "axis" : axis,
                        "angleForward" : definition.angle
                    });
            revolvedParts = qUnion([revolvedParts, qCreatedBy(id + "revolve1" + i, EntityType.BODY)]);
        }

        // Colors the new parts white.
        setProperty(context, {
                    "entities" : revolvedParts,
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(1, 1, 1)
                });
    });


//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1389;
import(path : "onshape/std/geometry.fs", version : "1389.0");

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports an icon and supporting functions.
icon::import(path : "28f44b89f3433cd37fc308e1", version : "c996bf49e5ed37c4082fcc50");
export import(path : "c7c08274a0d273b9a5f5b47d/98df4e0add2de4723287b7ae/dac5baeb73168dedecff52b9", version : "44ded57474bda15f5b3c3fbd");

annotation {
        "Feature Type Name" : "Sweep Separate",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Sweeps each enclosed sketch face separately.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const sweepSeparate = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Selection and color parameters.
        annotation { "Name" : "Faces to Sweep", "Filter" : EntityType.FACE }
        definition.faces is Query;

        annotation { "Name" : "Path", "Filter" : EntityType.EDGE }
        definition.path is Query;

        annotation { "Name" : "Random colors", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
        definition.randomColors is boolean;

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
        // Colors applied in order to the swept bodies.
        const colorArray = [
                color(96 / 255, 125 / 255, 139 / 255),
                color(86 / 255, 201 / 255, 248 / 255),
                color(255 / 255, 87 / 255, 34 / 255),
                color(255 / 255, 152 / 255, 0),
                color(255 / 255, 193 / 255, 7 / 255),
                color(255 / 255, 235 / 255, 59 / 255),

                color(205 / 255, 220 / 255, 57 / 255),
                color(139 / 255, 195 / 255, 74 / 255),
                color(76 / 255, 175 / 255, 80 / 255),
                color(0, 150 / 255, 136 / 255),
                color(0, 188 / 255, 212 / 255),
                color(3 / 255, 169 / 255, 244 / 255),

                color(33 / 255, 150 / 255, 243 / 255),
                color(63 / 255, 81 / 255, 181 / 255),
                color(103 / 255, 58 / 255, 183 / 255),
                color(156 / 255, 39 / 255, 176 / 255),
                color(233 / 255, 30 / 255, 99 / 255),
                color(244 / 255, 67 / 255, 54 / 255)
            ];


        // Sweeps only when not suppressed by logic.
        if (!suppressByLogicFunctionPascoe(id, context, definition).bool)
        {
            var face = evaluateQuery(context, definition.faces);
            var colorCount = 0;
            const colorQty = colorArray->size() - 1;
            var sweptBodies = qNothing();

            // Sweeps each face and gives it the next color if selected.
            for (var i = 0; i < size(face); i += 1)
            {
                opSweep(context, id + "sweep1" + i, {
                            "profiles" : face[i],
                            "path" : definition.path
                        });

                const thisBody = qCreatedBy(id + "sweep1" + i, EntityType.BODY);
                sweptBodies = qUnion([sweptBodies, thisBody]);

                if (definition.randomColors)
                {
                    colorCount += 1;
                    colorCount = colorCount > colorQty ? 0 : colorCount;

                    setProperty(context, {
                                "entities" : thisBody,
                                "propertyType" : PropertyType.APPEARANCE,
                                "value" : colorArray[colorCount]
                            });
                }
            }

            // Colors all bodies white when random colors are off.
            if (!definition.randomColors)
            {
                setProperty(context, {
                            "entities" : sweptBodies,
                            "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(1, 1, 1)
                        });
            }
        }

    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the suppression status text.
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
    definition.status = suppressByLogicFunctionPascoe(id, context, definition).status;

    return definition;
}

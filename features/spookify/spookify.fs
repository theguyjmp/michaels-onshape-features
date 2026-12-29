
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1847;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1847.0");

// Imports the scene part studio and an icon.
scene::import(path : "ace70d865985b49ea2ef6ab4", version : "4acb1fcd028d0fbdaa00fb9e");
icon::import(path : "bc3be7038855857edf85ea4b", version : "1a1c5ba468b63a69b91654fc");

const Scene = scene::build;

annotation { "Feature Type Name" : "Spookify", "Icon" : icon::BLOB_DATA }
export const spookify = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Feature parameters.
        annotation { "Name" : "Spookify" }
        definition.spookify is boolean;
    }
    {
        // Warns to turn on perspective view until the box is checked.
        if (!definition.spookify)
        {
            reportFeatureWarning(context, id, "Turn on Perspective view before you spookify!");
        }
        else
        {

            // Finds the center and size of the model.
            const bbox = evBox3d(context, {
                        "topology" : qEverything(EntityType.BODY),
                        "tight" : false
                    });
            const bboxOrigin = box3dCenter(bbox);
            const bbPlane = plane(bboxOrigin, XY_PLANE.normal);
            const size = bbox.maxCorner - bbox.minCorner;
            const maxSize = size[0] >= size[1] ? size[0] : size[1];
            // Inserts the scene, sized and positioned to the model.
            const instantiator = newInstantiator(id + "inst", {});
            var configMap = { "size" : maxSize };

            addInstance(instantiator, Scene,
                { "configuration" : configMap,
                        "transform" : transform(XY_PLANE, bbPlane)
                    });

            instantiate(context, instantiator);
        }

    });

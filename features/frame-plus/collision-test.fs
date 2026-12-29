FeatureScript 2091;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2091.0");

annotation { "Feature Type Name" : "Collision" }
export const collision = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Selection parameters.
        annotation { "Name" : "Tools", "Filter" : EntityType.BODY}
        definition.tools is Query;
        
        annotation { "Name" : "Targets", "Filter" : EntityType.BODY}
        definition.targets is Query;
    }
    {
        // Shows red if the tools and targets collide.
        const collision = evCollision(context, {
                "tools" : definition.tools,
                "targets" : definition.targets
        });
        
        debug(context, collision != [], DebugColor.RED);
    });

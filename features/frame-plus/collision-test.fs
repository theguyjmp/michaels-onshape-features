FeatureScript 2091;
import(path : "onshape/std/common.fs", version : "2091.0");

annotation { "Feature Type Name" : "Collision" }
export const collision = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Tools", "Filter" : EntityType.BODY}
        definition.tools is Query;
        
        annotation { "Name" : "Targets", "Filter" : EntityType.BODY}
        definition.targets is Query;
    }
    {
        const collision = evCollision(context, {
                "tools" : definition.tools,
                "targets" : definition.targets
        });
        
        debug(context, collision != [], DebugColor.RED);
    });

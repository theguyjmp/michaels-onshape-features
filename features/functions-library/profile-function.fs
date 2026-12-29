FeatureScript 1576;
import(path : "onshape/std/geometry.fs", version : "1576.0");

// annotation { "Feature Type Name" : "Profile function" }
// export const profileFunction = defineFeature(function(context is Context, id is Id, definition is map)
//     precondition
//     {

    //     annotation { "Name" : "Same studio profile", "Default" : true }
    //     definition.sameStudioBoolean is boolean;

    //     if (definition.sameStudioBoolean == true)
    //     {
    //         annotation { "Name" : "Profile to sweep", "Filter" : EntityType.FACE }
    //         definition.sameStudioProfile is Query;

    //         //When selecting mate connectors, I prefer having the default option to pick an existing mate connector, then a button to make create a connector. See below:
    //         annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
    //         definition.sameStudioProfileOriginMate is Query;
    //     }
    //     else
    //     {
    //         annotation { "Name" : "Profile to sweep" }
    //         definition.otherStudioProfileDef is PartStudioData;

    //         annotation { "Name" : "Profile Origin", "UIHint" : "HORIZONTAL_ENUM" }
    //         definition.otherStudioOrigin is OTHER_STUDIO_ORIGIN;

    //         if (definition.otherStudioOrigin == OTHER_STUDIO_ORIGIN.PART)
    //         {
    //             annotation { "Name" : "Origin Placement" }
    //             definition.otherOriginPlacement is OTHER_ORIGIN_PLACEMENT;
    //         }

    //         annotation { "Name" : "Offset x" }
    //         isLength(definition.otherStudioOffsetX, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

    //         annotation { "Name" : "Offset y" }
    //         isLength(definition.otherStudioOffsetY, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
    //     }

    //     //Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
    //     //to have the flip arrow on the next row use this: "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }

    //     annotation { "Name" : "Flip primary axis", "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }
    //     definition.oppositeDirectionMateAxis is boolean;

    //     annotation { "Name" : "Reorient secondary axis", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : AxisType.PLUS_X } //The default enum selection is PLUS_X
    //     definition.secondaryAxisType is AxisType;
    // }
    // {
    //     profileFunctionPascoe(id, context,
    //         definition.sameStudioBoolean,
    //         definition.sameStudioProfile,
    //         definition.sameStudioProfileOriginMate,
    //         definition.otherStudioProfileDef,
    //         definition.otherStudioOrigin,
    //         definition.otherOriginPlacement,
    //         definition.otherStudioOffsetX,
    //         definition.otherStudioOffsetY,
    //         definition.oppositeDirectionMateAxis,
    //         definition.secondaryAxisType,
    //         [XY_PLANE, YZ_PLANE, XZ_PLANE]);
    // });

export function profileFunctionPascoe(id is Id, context is Context,
    sameStudioBoolean,
    sameStudioProfile,
    sameStudioProfileOriginMate,
    otherStudioProfileDef,
    otherStudioOrigin,
    otherOriginPlacement,
    otherStudioOffsetX,
    otherStudioOffsetY,
    oppositeDirectionMateAxis,
    secondaryAxisType,
    transformToPlanesArray,
    opID,
    configurationsMap,
    domesticId)
{
    var profiles = {};

    //___________________________________________________________________________________________________________
    //
    //                                         Prepare other studio profiles
    //___________________________________________________________________________________________________________

    var otherStudioProfile;
    var otherStudioProfileOrigin = WORLD_COORD_SYSTEM;

    if (!sameStudioBoolean)
    {
        const instantiator = newInstantiator(id + opID + ("inst"~domesticId), {});
        var queries = [];
        // debug(context, configurationsMap, DebugColor.RED);
        var q = addInstance(instantiator, otherStudioProfileDef, { "configuration" : configurationsMap, "transform" : transform(vector(0, 0, 0) * inch) });
        queries = append(queries, q);
        q = append(queries, q);
        instantiate(context, instantiator);

        otherStudioProfile = qOwnedByBody(q[0], EntityType.FACE);

        if (otherStudioOrigin == OTHER_STUDIO_ORIGIN.PART)
        {
            const evalPlane = evPlane(context, {
                        "face" : otherStudioProfile
                    });
            const localCsys = planeToCSys(evalPlane);
            const profileBox = evBox3d(context, {
                        "topology" : otherStudioProfile,
                        "tight" : true,
                        "cSys" : localCsys
                    });

            var x;
            var y;
            var transformVector;
            
            if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.BOTTOM_LEFT)
            {
                x = profileBox.minCorner[0];
                y = profileBox.minCorner[1];
            }
            else if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.TOP_LEFT)
            {
                x = profileBox.minCorner[0];
                y = profileBox.maxCorner[1];
            }
            else if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.TOP_RIGHT)
            {
                x = profileBox.maxCorner[0];
                y = profileBox.maxCorner[1];
            }
            else if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.BOTTOM_RIGHT)
            {
                x = profileBox.maxCorner[0];
                y = profileBox.minCorner[1];
            }
            
            transformVector = vector(x, y, 0 * inch);
            
            if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.CENTER)
            {
                transformVector = evApproximateCentroid(context, {
                        "entities" : otherStudioProfile
                });
            }

            // Reference Tim: https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92

            var profileOrigin = toWorld(localCsys, transformVector);
            const profileOriginPlane = plane(profileOrigin, evalPlane.normal, evalPlane.x);
            otherStudioProfileOrigin = coordSystem(profileOriginPlane);

        }

        opTransform(context, id + opID + ("transform1"~domesticId), {
                    "bodies" : q[0],
                    "transform" : transform(vector(otherStudioOffsetX, otherStudioOffsetY, 0 * inch))
                });

    }


    //___________________________________________________________________________________________________________
    //
    //                                           Flip & rotate buttons
    //___________________________________________________________________________________________________________

    // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3

    const c2 = sameStudioBoolean ? evMateConnector(context, { "mateConnector" : sameStudioProfileOriginMate }) : otherStudioProfileOrigin;
    var xAxis = c2.xAxis;
    var zAxis = oppositeDirectionMateAxis ? -c2.zAxis : c2.zAxis;

    if (secondaryAxisType == AxisType.PLUS_Y)
    {
        xAxis = cross(zAxis, xAxis);
    }
    else if (secondaryAxisType == AxisType.MINUS_X)
    {
        xAxis = -xAxis;
    }
    else if (secondaryAxisType == AxisType.MINUS_Y)
    {
        xAxis = -cross(zAxis, xAxis);
    }

    const originPlane = plane(c2.origin, zAxis, xAxis);

    //___________________________________________________________________________________________________________
    //
    //                                               Prepare profiles
    //___________________________________________________________________________________________________________

    const profileDefinition = sameStudioBoolean ? sameStudioProfile : otherStudioProfile;
    const evalProfile = evaluateQuery(context, profileDefinition);
    var profileCount = -1;
    var surfaceProfile;
    var surfacesToDelete;

    for (var profiles in evalProfile)
    {
        profileCount = profileCount + 1;
        const profileEdges = qLoopEdges(profiles);

        opFillSurface(context, id + opID + "opFillSurface1" + profileCount, {
                    "edgesG0" : profileEdges,
                });
        const currentProfile = qCreatedBy(id + opID + "opFillSurface1" + profileCount, EntityType.FACE);
        const currentSurface = qCreatedBy(id + opID + "opFillSurface1" + profileCount, EntityType.BODY);

        surfaceProfile = profileCount == 0 ? currentProfile : qUnion([surfaceProfile, currentProfile]);
        surfacesToDelete = profileCount == 0 ? currentSurface : qUnion([surfacesToDelete, currentSurface]);

    }

    var transformMap = [];
    var transformIdMap = [];

    for (var i = 0; i < size(transformToPlanesArray); i += 1)
    {
        transformMap = append(transformMap, transform(originPlane, transformToPlanesArray[i]));
        transformIdMap = append(transformIdMap, "profile1" ~ i);
    }

    opPattern(context, id + opID + "pattern1", {
                "entities" : surfaceProfile,
                "transforms" : transformMap,
                "instanceNames" : transformIdMap
            });



    for (var i = 0; i < size(transformToPlanesArray); i += 1)
    {
        const thisProfile = qPatternInstances(id + opID + "pattern1", "profile1" ~ i, EntityType.FACE);

        profiles = mergeMaps(profiles, { "profile" ~ i : thisProfile });

        surfacesToDelete = qUnion([surfacesToDelete, thisProfile]);
    }
    
    var mapToReturn = {};
    mapToReturn.profiles = profiles;
    mapToReturn.originPlane = originPlane;
    mapToReturn.toDelete = surfacesToDelete;
    
    return mapToReturn;
}

export enum OTHER_STUDIO_ORIGIN
{
    annotation { "Name" : "Part origin" }
    PART,
    annotation { "Name" : "World origin" }
    WORLD,
}

export enum OTHER_ORIGIN_PLACEMENT
{
    annotation { "Name" : "Center" }
    CENTER,
    annotation { "Name" : "Bottom Left" }
    BOTTOM_LEFT,
    annotation { "Name" : "Top Left" }
    TOP_LEFT,
    annotation { "Name" : "Top Right" }
    TOP_RIGHT,
    annotation { "Name" : "Bottom Right" }
    BOTTOM_RIGHT,
}





// Required for flip & rotate buttons
enum AxisType
{
    annotation { "Name" : "+X" }
    PLUS_X,
    annotation { "Name" : "+Y" }
    PLUS_Y,
    annotation { "Name" : "-X" }
    MINUS_X,
    annotation { "Name" : "-Y" }
    MINUS_Y
}




FeatureScript 1576;
// Imports the standard library.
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

/**
 * Creates copies of a profile on each target plane, using a mate connector or part studio origin as the reference.
 * The profile comes from the same part studio or is brought in from another one.
 *
 * @param sameStudioBoolean {boolean} : If true, the profile is selected in this part studio.
 * @param sameStudioProfile {query} : Profile faces in this part studio.
 * @param sameStudioProfileOriginMate {query} : Mate connector used as the origin of the same studio profile.
 * @param otherStudioProfileDef {PartStudioData} : Part studio that holds the profile.
 * @param otherStudioOrigin {OTHER_STUDIO_ORIGIN} : Whether the origin is taken from the part or the world.
 * @param otherOriginPlacement {OTHER_ORIGIN_PLACEMENT} : Point of the part bounding box used as the origin.
 * @param otherStudioOffsetX {length} : Offset of the other studio profile along x.
 * @param otherStudioOffsetY {length} : Offset of the other studio profile along y.
 * @param oppositeDirectionMateAxis {boolean} : If true, flips the z axis of the origin.
 * @param secondaryAxisType {AxisType} : Rotation of the x axis about the z axis.
 * @param transformToPlanesArray {array} : Planes that each receive a copy of the profile.
 * @param opID {number} : Appended to the id to keep the operation ids unique.
 * @param configurationsMap {map} : Configuration of the other part studio.
 * @param domesticId : Appended to the instantiate and transform ids to keep them unique.
 *
 * @return {{
 *              @field profiles {map} : Copied faces, keyed "profile0", "profile1" and so on.
 *              @field originPlane {Plane} : Reference plane the copies were moved from.
 *              @field toDelete {query} : Temporary surfaces and copies to delete later.
 * }}
 */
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
    // Collects the patterned profile of each target plane.
    var profiles = {};

    // Prepare other studio profiles.

    var otherStudioProfile;
    var otherStudioProfileOrigin = WORLD_COORD_SYSTEM;

    // Brings in the profile when it comes from another part studio.
    if (!sameStudioBoolean)
    {
        // Instantiates the other part studio and takes its faces.
        const instantiator = newInstantiator(id + opID + ("inst"~domesticId), {});
        var queries = [];
        // debug(context, configurationsMap, DebugColor.RED);
        var q = addInstance(instantiator, otherStudioProfileDef, { "configuration" : configurationsMap, "transform" : transform(vector(0, 0, 0) * inch) });
        queries = append(queries, q);
        q = append(queries, q);
        instantiate(context, instantiator);

        otherStudioProfile = qOwnedByBody(q[0], EntityType.FACE);

        // Finds the chosen origin point on the profile bounding box.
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
            
            // Picks the box corner that matches the placement.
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
            
            // Uses the centroid instead of a corner for the center placement.
            if (otherOriginPlacement == OTHER_ORIGIN_PLACEMENT.CENTER)
            {
                transformVector = evApproximateCentroid(context, {
                        "entities" : otherStudioProfile
                });
            }

            // Reference Tim: https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92

            // Builds the origin coordinate system at the chosen point.
            var profileOrigin = toWorld(localCsys, transformVector);
            const profileOriginPlane = plane(profileOrigin, evalPlane.normal, evalPlane.x);
            otherStudioProfileOrigin = coordSystem(profileOriginPlane);

        }

        // Applies the offsets to the instantiated part.
        opTransform(context, id + opID + ("transform1"~domesticId), {
                    "bodies" : q[0],
                    "transform" : transform(vector(otherStudioOffsetX, otherStudioOffsetY, 0 * inch))
                });

    }


    // Flip & rotate buttons.

    // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3

    // Takes the origin from the mate connector or the other studio, then applies the flip.
    const c2 = sameStudioBoolean ? evMateConnector(context, { "mateConnector" : sameStudioProfileOriginMate }) : otherStudioProfileOrigin;
    var xAxis = c2.xAxis;
    var zAxis = oppositeDirectionMateAxis ? -c2.zAxis : c2.zAxis;

    // Rotates the x axis to the selected secondary axis.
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

    // Prepare profiles.

    // Fills a surface from the edge loop of each profile face.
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

    // Creates a transform from the origin plane to each target plane.
    var transformMap = [];
    var transformIdMap = [];

    for (var i = 0; i < size(transformToPlanesArray); i += 1)
    {
        transformMap = append(transformMap, transform(originPlane, transformToPlanesArray[i]));
        transformIdMap = append(transformIdMap, "profile1" ~ i);
    }

    // Copies the profile surfaces to every target.
    opPattern(context, id + opID + "pattern1", {
                "entities" : surfaceProfile,
                "transforms" : transformMap,
                "instanceNames" : transformIdMap
            });


    // Stores the faces of each copy and marks them for deletion.
    for (var i = 0; i < size(transformToPlanesArray); i += 1)
    {
        const thisProfile = qPatternInstances(id + opID + "pattern1", "profile1" ~ i, EntityType.FACE);

        profiles = mergeMaps(profiles, { "profile" ~ i : thisProfile });

        surfacesToDelete = qUnion([surfacesToDelete, thisProfile]);
    }
    
    // Returns the copies, origin plane and temporary geometry.
    var mapToReturn = {};
    mapToReturn.profiles = profiles;
    mapToReturn.originPlane = originPlane;
    mapToReturn.toDelete = surfacesToDelete;
    
    return mapToReturn;
}

/**
 * Enum for the origin used by entities from another Part Studio.
 *
 * @value PART : Part origin.
 * @value WORLD : World origin.
 */
export enum OTHER_STUDIO_ORIGIN
{
    annotation { "Name" : "Part origin" }
    PART,
    annotation { "Name" : "World origin" }
    WORLD,
}

/**
 * Enum for where the origin sits on the other studio entities.
 *
 * @value CENTER : Center.
 * @value BOTTOM_LEFT : Bottom left.
 * @value TOP_LEFT : Top left.
 * @value TOP_RIGHT : Top right.
 * @value BOTTOM_RIGHT : Bottom right.
 */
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


/**
 * Enum for the secondary axis direction. Required for the flip and rotate buttons.
 *
 * @value PLUS_X : Positive x.
 * @value PLUS_Y : Positive y.
 * @value MINUS_X : Negative x.
 * @value MINUS_Y : Negative y.
 */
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

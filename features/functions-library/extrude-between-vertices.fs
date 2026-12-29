FeatureScript 1691;
import(path : "onshape/std/geometry.fs", version : "1691.0");

/**
 * Performs an opExtrude of a profile between the depths of two points.
 *
 * @param opId {number} : A value appended to the id to make the extrude id unique.
 * @param profile {query} : Profile to extrude.
 * @param profilePlane {Plane} : Plane of the profile. Depths are measured along its normal.
 * @param vertex1 {Vector} : A 3D point to extrude to, with length units.
 * @param vertex2 {Vector} : A 3D point to extrude to, with length units.
 *
 * @return {query} : The bodies created by the extrude.
 */
export function extrudeBetweenVertices(context is Context, id is Id, opId, profile, profilePlane, vertex1, vertex2)
{
    // Collects the two points and their depths.
    const depths = [vertex1, vertex2];
    var arrangeDepths = [];

    // Measures the depth of each point.
    for (var k = 0; k < 2; k += 1)
    {
        const vertex = depths[k];

        // Takes the z value of the point relative to the profile plane.
        // This captures the positive and negative value as well.
        const depth = worldToPlane3D(profilePlane, vertex)[2];

        arrangeDepths = append(arrangeDepths, depth);

        // Re-orders the depths so that the extrude acts the way the user expects the first time.
        if (k == 1 && depth < arrangeDepths[0])
        {
            arrangeDepths = [depth, arrangeDepths[0]];
        }
    }

    // Extrudes the profile to the measured depths.
    const extrudeId = id + opId + "extrudeFeature";
    opExtrude(context, extrudeId, {
                "entities" : profile,
                "direction" : profilePlane.normal,
                "endBound" : BoundingType.BLIND,
                "endDepth" : arrangeDepths[1],
                "startBound" : BoundingType.BLIND,
                "startDepth" : -arrangeDepths[0]
            });

    // Returns the new bodies.
    const part = qCreatedBy(extrudeId, EntityType.BODY);

    return part;
}

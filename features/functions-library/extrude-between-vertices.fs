FeatureScript 1691;
import(path : "onshape/std/geometry.fs", version : "1691.0");

/**
 * Preforms an opExtrude between two vertices.
 *
 * @param opId {number} : A number to modify the id of the extrude.
 * @param profile {query} : Profile to extrude.
 * @param vertex1 {vertex} : A vertex to extrude to.
 * @param vertex2 {vertex} : A vertex to extrude to.
 *
 * @return {query} : Solid body.
 **/
export function extrudeBetweenVertices(context is Context, id is Id, opId, profile, profilePlane, vertex1, vertex2)
{
    const depths = [vertex1, vertex2];
    var arrangeDepths = [];

    for (var k = 0; k < 2; k += 1)
    {
        const vertex = depths[k];

        // Takes the z value of the vertex based on the toPlane
        // This captures the positive and negative value as well.
        const depth = worldToPlane3D(profilePlane, vertex)[2];

        arrangeDepths = append(arrangeDepths, depth);

        // Re-order depth entities so that it acts the way the user expects the first time.
        if (k == 1 && depth < arrangeDepths[0])
        {
            arrangeDepths = [depth, arrangeDepths[0]];
        }
    }

    // Extrudes the surface the measured depths.
    const extrudeId = id + opId + "extrudeFeature";
    opExtrude(context, extrudeId, {
                "entities" : profile,
                "direction" : profilePlane.normal,
                "endBound" : BoundingType.BLIND,
                "endDepth" : arrangeDepths[1],
                "startBound" : BoundingType.BLIND,
                "startDepth" : -arrangeDepths[0]
            });

    const part = qCreatedBy(extrudeId, EntityType.BODY);

    return part;
}

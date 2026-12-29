FeatureScript 1634;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1634.0");

/**
 * Calculates the offset needed to reach an up to entity from a plane.
 *
 * @param loopCount {number} : Not used.
 * @param upToDef {query} : Entity to measure to. Nothing is measured when empty.
 * @param offsetDef {length} : Offset from the entity.
 * @param fromPlane {Plane} : Plane to measure from.
 * @param fromPlaneNegative {Plane} : Second plane used to find which side the entity is on.
 * @param preset1 {length} : Value added to the result.
 *
 * @return {length} : The negated offset and signed distance plus preset1.
 */
export function upToDistancePascoe(id is Id, context is Context, loopCount, upToDef, offsetDef, fromPlane, fromPlaneNegative, preset1)
{
    var studioVariable = offsetDef;
    var entityDistance = 0 * inch;

    // The distance is negative when the entity is closer to the negative plane.
    if (!isQueryEmpty(context, upToDef))
    {

        const signCompare = evDistance(context, {
                        "side0" : fromPlaneNegative,
                        "side1" : upToDef
                    }).distance;

        entityDistance = evDistance(context, {
                        "side0" : fromPlane,
                        "side1" : upToDef
                    }).distance;

        entityDistance = signCompare < entityDistance ? -entityDistance : entityDistance;
    }

    studioVariable = -offsetDef - entityDistance + preset1;

    return studioVariable;
}
FeatureScript 1618;
// Imports the standard library.
import(path : "onshape/std/geometry.fs", version : "1618.0");

// annotation { "Feature Type Name" : "Derive part function" }
// export const derivePartFunction = defineFeature(function(context is Context, id is Id, definition is map)
//     precondition
//     {
//         annotation { "Name" : "Same studio", "Default" : true }
//         definition.sameStudioBoolean is boolean;

//         if (definition.sameStudioBoolean)
//         {
//             annotation { "Name" : "Same studio part", "Filter" : EntityType.BODY }
//             definition.sameStudioProfile is Query;

//             //When selecting mate connectors, I prefer having the default option to pick an existing mate connector, then a button to make create a connector. See below:
//             annotation { "Name" : "Profile origin mate", "Filter" : BodyType.MATE_CONNECTOR || BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
//             definition.sameStudioProfileOriginMate is Query;
//         }
//         else
//         {
//             annotation { "Name" : "Derive part" }
//             definition.otherStudioProfileDef is PartStudioData;

//             annotation { "Name" : "Offset x" }
//             isLength(definition.otherStudioOffsetX, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

//             annotation { "Name" : "Offset y" }
//             isLength(definition.otherStudioOffsetY, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);

//             annotation { "Name" : "Offset z" }
//             isLength(definition.otherStudioOffsetZ, { (inch) : [-1e5, 0, 1e5] } as LengthBoundSpec);
//         }

//         //Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3
//         //to have the flip arrow on the next row use this: "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }

//         annotation { "Name" : "Flip primary axis", "UIHint" : [UIHint.PRIMARY_AXIS, UIHint.FIRST_IN_ROW] }
//         definition.oppositeDirectionMateAxis is boolean;

//         annotation { "Name" : "Reorient secondary axis", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE, "Default" : AxisType.PLUS_X } //The default enum selection is PLUS_X
//         definition.secondaryAxisType is AxisType;
//     }
//     {
//         deriveFunctionPascoe(id, context,
//             definition.sameStudioBoolean,
//             definition.sameStudioProfile,
//             definition.sameStudioProfileOriginMate,
//              //otherStudioOriginMate
//             definition.otherStudioProfileDef,
//             definition.otherStudioOffsetX,
//             definition.otherStudioOffsetY,
//             definition.otherStudioOffsetZ,
//             definition.oppositeDirectionMateAxis,
//             definition.secondaryAxisType,
//             [XY_PLANE],
//             1);
//     });

/**
 * Copies a part to each of a list of planes, from this Part Studio or derived from another one.
 *
 * @param sameStudioBoolean {boolean} : True patterns a part of this studio, false derives from another studio.
 * @param sameStudioProfile {query} : The part in this studio.
 * @param sameStudioProfileOriginMate {query} : The mate connector used as the origin of that part.
 * @param otherStudioOriginMate {CoordSystem} : The origin used for the derived part.
 * @param otherStudioProfileDef {PartStudioData} : The Part Studio to derive from.
 * @param otherStudioConfigMap {map} : The configuration of the derived studio.
 * @param otherStudioOffsetX {length} : The X offset of the origin.
 * @param otherStudioOffsetY {length} : The Y offset of the origin.
 * @param otherStudioOffsetZ {length} : The Z offset of the origin.
 * @param oppositeDirectionMateAxis {boolean} : True flips the primary axis.
 * @param secondaryAxisType {AxisType} : Turns the secondary axis in steps of 90 degrees.
 * @param transformToPlanesArray {array} : Array of target planes, one copy per plane.
 * @param angle {ValueWithUnits} : An extra rotation about the primary axis.
 * @param opID {number} : Added to the id so the function can be called more than once.
 *
 * @return {query} : The bodies created.
 */
export function deriveFunctionPascoe(id is Id, context is Context,
    sameStudioBoolean,
    sameStudioProfile,
    sameStudioProfileOriginMate,
    otherStudioOriginMate,
    otherStudioProfileDef,
    otherStudioConfigMap,
    otherStudioOffsetX,
    otherStudioOffsetY,
    otherStudioOffsetZ,
    oppositeDirectionMateAxis,
    secondaryAxisType,
    transformToPlanesArray,
    angle,
    opID)
{
    var parts;

    // Flip & rotate buttons.

    // Flip & rotate buttons reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/81869edac6224be29410b2a3

    const c2 = sameStudioBoolean ? evMateConnector(context, { "mateConnector" : sameStudioProfileOriginMate }) : otherStudioOriginMate;
    var zAxis = oppositeDirectionMateAxis ? -c2.zAxis : c2.zAxis;
    var axisAngle = 0 * degree + angle;

    if (secondaryAxisType == AxisType.PLUS_Y)
    {
        axisAngle = angle + 90 * degree;
    }
    else if (secondaryAxisType == AxisType.MINUS_X)
    {
        axisAngle = angle + 180 * degree;
    }
    else if (secondaryAxisType == AxisType.MINUS_Y)
    {
        axisAngle = angle + 270 * degree;
    }

    // Applies the offset and rotation to the origin.
    var originPlane = plane(c2.origin - vector(otherStudioOffsetX, otherStudioOffsetY, otherStudioOffsetZ), zAxis, c2.xAxis);
    
    originPlane = rotationAround(line(originPlane.origin, toWorld(c2, vector(0 * inch, 0 * inch, 1 * inch))), axisAngle) * originPlane;


    // Derives the other studio once per plane, or patterns the part of this studio.
    if (!sameStudioBoolean)
    {
        const instantiator = newInstantiator(id + opID + "inst", {});
        var queries = [];
        
        for (var i = 0; i < size(transformToPlanesArray); i += 1)
        {
            var q = addInstance(instantiator, otherStudioProfileDef, { "configuration" : otherStudioConfigMap, "transform" : transform(originPlane, transformToPlanesArray[i]) });
            queries = append(queries, q);
        }

        instantiate(context, instantiator);
        
        parts = qCreatedBy(id + opID + "inst", EntityType.BODY);
    }
    else
    {
        var transformMap = [];
        var transformIdMap = [];

        for (var i = 0; i < size(transformToPlanesArray); i += 1)
        {
            transformMap = append(transformMap, transform(originPlane, transformToPlanesArray[i]));
            transformIdMap = append(transformIdMap, "profile1" ~ i);
        }

        opPattern(context, id + opID + "pattern1", {
                    "entities" : sameStudioProfile,
                    "transforms" : transformMap,
                    "instanceNames" : transformIdMap
                });
                
        parts = qCreatedBy(id + opID + "pattern1", EntityType.BODY);
    }

    return parts;
}


// Required for flip & rotate buttons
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

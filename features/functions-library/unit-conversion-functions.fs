FeatureScript 2368;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2368.0");

/**
 * Enum for the length unit of the target value.
 *
 * @value MM : mm.
 * @value CM : cm.
 * @value M : m.
 * @value IN : in.
 * @value FT : ft.
 * @value YD : yd.
 */
export enum Units
{
    annotation { "Name" : "mm" }
    MM,
    annotation { "Name" : "cm" }
    CM,
    annotation { "Name" : "m" }
    M,
    annotation { "Name" : "in" }
    IN,
    annotation { "Name" : "ft" }
    FT,
    annotation { "Name" : "yd" }
    YD,
}

const unitCalculations = {
        Units.MM : meter / millimeter,
        Units.CM : meter / centimeter,
        Units.M : meter / meter,
        Units.IN : meter / inch,
        Units.FT : meter / foot,
        Units.YD : meter / yard
    };

const unitStrings = {
        Units.MM : "mm",
        Units.CM : "cm",
        Units.M : "m",
        Units.IN : "in",
        Units.FT : "ft",
        Units.YD : "yd"
    };


/**
 * Converts a value with units to a string in the chosen units, rounded to 3 decimal places.
 *
 * @param definition {map} : Has keys valueWithUnits (the length to convert), units (a Units value) and precision (not used).
 *
 * @return {string} : Returns a string with the converted units.
 */
export function ConvertToUnitsString(definition is map)
{
    var value = definition.valueWithUnits.value;
    value = value * unitCalculations[definition.units];
    value = toString(roundToPrecision(value, 3));
    value = value ~ unitStrings[definition.units];

    return value;
}


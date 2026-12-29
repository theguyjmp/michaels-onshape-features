
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


// Reference: https://cad.onshape.com/documents/77baa8153589a7fc5f289829/v/b58988514272e25b1da139fb/e/181cb871f3008e6b885df46a
// Reference: https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/357eadcd05424ef4a2360e88

FeatureScript 1494;
import(path : "onshape/std/geometry.fs", version : "1494.0");

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports an icon.
icon::import(path : "246a5be2bee832bd3b347b27", version : "4b038289e05d634aa7eba7fb");

/**
 * Enum for whether a variable is created or replaced.
 *
 * @value NEW : New.
 * @value REPLACE : Replace.
 */
export enum Type
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Replace" }
    REPLACE
}

/**
 * Enum for the units of the value.
 *
 * @value LENGTH : Length.
 * @value ANGLE : Angle.
 * @value UNITLESS : Unitless.
 */
export enum Units
{
    annotation { "Name" : "Length" }
    LENGTH,
    annotation { "Name" : "Angle" }
    ANGLE,
    annotation { "Name" : "Unitless" }
    UNITLESS,
}

// Rounding and precision {

/**
 * Enum for the rounding precision of the value.
 *
 * @value TEN_THOUSAND : Round to the nearest 10000.
 * @value ONE_THOUSAND : Round to the nearest 1000.
 * @value ONE_HUNDRED : Round to the nearest 100.
 * @value TEN : Round to the nearest 10.
 * @value ONE : Round to the nearest 1.
 * @value ONE_TENTH : Round to 1 decimal place.
 * @value ONE_HUNDREDTH : Round to 2 decimal places.
 * @value ONE_THOUSANDTH : Round to 3 decimal places.
 * @value ONE_TEN_THOUSANDTH : Round to 4 decimal places.
 */
export enum RoundingPrecision
{
    annotation { "Name" : "10000" }
    TEN_THOUSAND,
    annotation { "Name" : "1000" }
    ONE_THOUSAND,
    annotation { "Name" : "100" }
    ONE_HUNDRED,
    annotation { "Name" : "10" }
    TEN,
    annotation { "Name" : "1" }
    ONE,
    annotation { "Name" : ".1" }
    ONE_TENTH,
    annotation { "Name" : ".01" }
    ONE_HUNDREDTH,
    annotation { "Name" : ".001" }
    ONE_THOUSANDTH,
    annotation { "Name" : ".0001" }
    ONE_TEN_THOUSANDTH
}


annotation { "Feature Type Name" : "Variable+",
        "Feature Name Template" : "###name = #d",
        "UIHint" : "NO_PREVIEW_PROVIDED",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Similar to the standard variable tool, but with different options.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "cadsharpUrlEditLogic"
    }
export const variableAdvanced = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Type, units and name parameters.
        annotation { "Name" : "Type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.typeDef is Type;

        annotation { "Name" : "Units", "UIHint" : "HORIZONTAL_ENUM" }
        definition.units is Units;

        annotation { "Name" : "Name" }
        definition.name is string;

        if (definition.typeDef == Type.REPLACE)
        {
            annotation { "Name" : "(optional) 1st key or array entry: array[x]", "Default" : "undefined" }
            isAnything(definition.firstEntry);

            annotation { "Name" : "(optional) 2nd key or array entry: array[][x]", "Default" : "undefined" }
            isAnything(definition.secondEntry);
        }

        // Value parameters.
        if (definition.units == Units.LENGTH)
        {
            annotation { "Name" : "Value" }
            isLength(definition.value, LENGTH_BOUNDS);
        }
        if (definition.units == Units.ANGLE)
        {
            annotation { "Name" : "Value" }
            isAngle(definition.valueAngle, ANGLE_360_BOUNDS);
        }
        if (definition.units == Units.UNITLESS)
        {
            annotation { "Name" : "Value", "UIHint" : UIHint.INITIAL_FOCUS_ON_EDIT }
            isReal(definition.valueUnitless, { (unitless) : [-1e12, 0, 1e12] } as RealBoundSpec);
        }

        // Rounding and precision parameters.
        annotation { "Name" : "Rounding / Precision", "UIHint" : UIHint.SHOW_LABEL, "Default" : RoundingPrecision.ONE_THOUSANDTH }
        definition.roundingPrecision is RoundingPrecision;

        // Gets the work space units with a workaround. Reference kevin_o_toole_1.
        // https://forum.onshape.com/discussion/comment/43969#Comment_43969

        annotation { "Name" : "Invisible length", "UIHint" : UIHint.ALWAYS_HIDDEN }
        isLength(definition.invisibleLength, { (inch) : [-10000, /* min (inclusive) */
                            1.0, /* default */
                            10000 /* max (inclusive) */],
                        (meter) : 1,
                        (centimeter) : 1,
                        (millimeter) : 1,
                        (foot) : 1,
                        (yard) : 1 } as LengthBoundSpec);

        cadsharpUrlPredicate(definition);
    }
    {
        // Rounds the value to the selected precision.

        // Finds the unit of the work space and removes units from the value.
        const units = definition.invisibleLength;

        var unitMultiplyer = switch (units) {
                (inch) : inch,
                (meter) : meter,
                (centimeter) : centimeter,
                (millimeter) : millimeter,
                (foot) : foot,
                (yard) : yard,
            };

        var unitlessValue;

        if (definition.units == Units.LENGTH)
        {
            unitlessValue = definition.value / unitMultiplyer;
        }
        if (definition.units == Units.ANGLE)
        {
            unitMultiplyer = degree;
            unitlessValue = definition.valueAngle / unitMultiplyer;
        }
        if (definition.units == Units.UNITLESS)
        {
            unitMultiplyer = 1;
            unitlessValue = definition.valueUnitless;
        }

        // Rounds the value and restores its units.
        var precision;
        var value;

        if (definition.roundingPrecision == RoundingPrecision.TEN_THOUSAND)
        {
            value = round(unitlessValue, 10000);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_THOUSAND)
        {
            value = round(unitlessValue, 1000);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_HUNDRED)
        {
            value = round(unitlessValue, 100);
        }
        if (definition.roundingPrecision == RoundingPrecision.TEN)
        {
            value = round(unitlessValue, 10);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE)
        {
            value = round(unitlessValue);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_TENTH)
        {
            value = roundToPrecision(unitlessValue, 1);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_HUNDREDTH)
        {
            value = roundToPrecision(unitlessValue, 2);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_THOUSANDTH)
        {
            value = roundToPrecision(unitlessValue, 3);
        }
        if (definition.roundingPrecision == RoundingPrecision.ONE_TEN_THOUSANDTH)
        {
            value = roundToPrecision(unitlessValue, 4);
        }

        value = value * unitMultiplyer;

        // Writes the value into an entry of the existing variable.
        if (definition.typeDef == Type.REPLACE)
        {
            var toReplace = undefined;

            var originalVar = getVariable(context, definition.name);

            if (!isUndefinedOrEmptyString(definition.firstEntry))
            {
                if (!isUndefinedOrEmptyString(definition.secondEntry))
                {
                    originalVar[definition.firstEntry][definition.secondEntry] = value;
                }
                else
                {
                    originalVar[definition.firstEntry] = value;
                    debug(context, originalVar, DebugColor.RED);
                }
            }

            value = originalVar;
        }

        // Sets the variable and uses its value in the feature name.
        setVariable(context, definition.name, value);
        setFeatureComputedParameter(context, id, { "name" : "d", "value" : value });
    });

// Rounding and precision }

FeatureScript 2856;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2856.0");
// import(path : "c7c08274a0d273b9a5f5b47d/0c66c9b67b03e324551526d8/fc880278c6449b5519550c68", version : "6a0a5fcdc6677284a92c6f11");
// Imports the Base64 string conversion functions.
import(path : "05dd9a708118f9df5ea13d58", version : "cdf290d43b3ac09ac2d2d295");

// Imports the CADSharp logo and documentation link functions.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");


// Imports the feature icon.
icon::import(path : "fa2ef9a0c2470542db119701", version : "2f9be3c21f657f0b509277de");

/**
 * Enum for the direction of the conversion.
 *
 * @value Serialize : Turns a string into numbers.
 * @value Deserialize : Turns numbers back into a string.
 */
export enum SerializeOption
{
    Serialize,
    Deserialize,
}

annotation { "Feature Type Name" : "String serializer", "Feature Type Description" : "Serialize or deserialize strings. Useful for passing string data between assemblies or sub assemblies to the part studio.", "Icon" : icon::BLOB_DATA }
export const stringSerializer = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Output parameters.
        annotation { "Name" : "Output variable name" }
        definition.outputName is string;

        // Conversion input parameters.
        annotation { "Name" : "Option", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.option is SerializeOption;

        if (definition.option == SerializeOption.Serialize)
        {
            annotation { "Name" : "Input (String)" }
            definition.inputString is string;
        }
        else
        {
            annotation { "Name" : "Input (Number)" }
            isReal(definition.inputNumber, { (unitless) : [0, 1.0, 10000000000000000000000000000000000000000000000 /* max (inclusive) */] } as RealBoundSpec);

        }

        // Character limit parameters.
        annotation { "Name" : "Enforce character limit", "Default" : true }
        definition.enforceLimit is boolean;

        annotation { "Group Name" : "Limit", "Driving Parameter" : "enforceLimit", "Collapsed By Default" : false }
        {
            if (definition.enforceLimit)
            {
                annotation { "Name" : "Limit" }
                isInteger(definition.limit, { (unitless) : [0, 8, 10000] } as IntegerBoundSpec);

            }
        }

        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        // Warns when the input string is too long.
        if (definition.enforceLimit)
        {
            const qty = size(splitIntoCharacters(definition.inputString));

            if (qty > definition.limit)
            {
                reportFeatureWarning(context, id, toString(definition.limit) ~ " characters exceeded");
            }
        }

        // Converts the input.
        var output;

        if (definition.option == SerializeOption.Serialize)
        {
            output = stringToBase64Numbers(definition.inputString);
        }
        else
        {
            output = base64NumbersToString(definition.inputNumber);
        }

        // Stores the result in a variable and shows it.
        setVariable(context, definition.outputName, output);
        reportFeatureInfo(context, id, output->toString());
    });

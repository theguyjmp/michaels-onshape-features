FeatureScript 2716;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2716.0");
// Imports the query variable functions.
QV::import(path : "12312312345abcabcabcdeff/afa81c655d65bb0d854a644e/2f3802712bd8620b3f97f4d3", version : "ee929dd8cd86f24173699e19");
// Imports the feature icon.
icon::import(path : "483a7c244949d89fbd705b67", version : "54c353c828edc80f3abf357d");
// export import(path : "c7c08274a0d273b9a5f5b47d/8a40b26f418abfe28b0aafbc/0abb9be049d15f1839c40841", version : "0cced8da0f22793d4960153b");
// Imports CADSharp functions.
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

/**
 * Enum for the type of an input.
 *
 * @value LENGTH : Length.
 * @value NUMBER : Number.
 * @value INTEGER : Integer.
 * @value TEXT : Text.
 * @value CHECKBOX : Checkbox.
 * @value ANY : Any.
 * @value QUERY : Query.
 */
export enum InputType
{
    annotation { "Name" : "Length" }
    LENGTH,
    annotation { "Name" : "Number" }
    NUMBER,
    annotation { "Name" : "Integer" }
    INTEGER,
    annotation { "Name" : "Text" }
    TEXT,
    annotation { "Name" : "Checkbox" }
    CHECKBOX,
    annotation { "Name" : "Any" }
    ANY,
    annotation { "Name" : "Query" }
    QUERY,
}

/**
 * Enum for how a query input is stored.
 *
 * @value QUERY_VARIABLE : As a query variable.
 * @value QUERY_FINDER : As an attribute for the query finder.
 */
export enum QueryOptions
{
    annotation { "Name" : "For query variable" }
    QUERY_VARIABLE,
    annotation { "Name" : "For query finder" }
    QUERY_FINDER,
}

annotation {
        "Feature Type Name" : "Inputs",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Set user inputs. Useful when sharing studios with other users; especially users on mobile devices. <br>",
        "Editing Logic Function" : "myEditLogic" }
export const inputs = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Password parameters.
        annotation { "Name" : "Cached password", "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
        definition.cachedPassword is string;

        annotation { "Name" : "Authenticated", "Default" : true, "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.UNCONFIGURABLE] }
        definition.authenticated is boolean;

        annotation { "Name" : "Edit inputs", "Default" : true }
        definition.editInputs is boolean;

        annotation { "Group Name" : "Credentials", "Driving Parameter" : "editInputs", "Collapsed By Default" : false }
        {
            if (definition.editInputs)
            {
                annotation { "Name" : "Password" }
                definition.password is string;

                if (definition.authenticated)
                {
                    annotation { "Name" : ".", "Default" : "✅ (Authenticated)", "UIHint" : UIHint.READ_ONLY }
                    definition.statusIcon is string;

                    annotation { "Name" : "Lock inputs" }
                    isButton(definition.lockInputs);
                }
            }
        }

        // Input parameters.
        annotation {
                    "Name" : "Inputs",
                    "Item name" : "Input",
                    "Driven query" : "entities",
                    "Item label template" : "#name" }
        definition.inputs is array;
        for (var input in definition.inputs)
        {
            if (definition.editInputs && definition.authenticated)
            {
                annotation { "Name" : "My Query", "Filter" : BodyType.POINT, "MaxNumberOfPicks" : 1, "UIHint" : [UIHint.READ_ONLY, UIHint.ALWAYS_HIDDEN] }
                input.entities is Query;

                annotation { "Name" : "Type" }
                input.inputType is InputType;

                annotation { "Name" : "Name", "Default" : "myVariable" }
                input.name is string;
            }
            else
            {
                annotation { "Name" : ".", "Default" : "", "UIHint" : UIHint.READ_ONLY }
                input.cachedDescription is string;
            }

            // Value parameter for the input type.
            if (input.inputType == InputType.LENGTH)
            {
                annotation { "Name" : "." }
                isLength(input.iLength, { (inch) : [-10000, 0, 10000] } as LengthBoundSpec);
            }
            else if (input.inputType == InputType.NUMBER)
            {
                annotation { "Name" : "." }
                isReal(input.iNumber, { (unitless) : [-10000, 0, 10000] } as RealBoundSpec);
            }
            else if (input.inputType == InputType.INTEGER)
            {
                annotation { "Name" : "." }
                isInteger(input.iInteger, { (unitless) : [-10000, 0, 10000] } as IntegerBoundSpec);
            }
            else if (input.inputType == InputType.TEXT)
            {
                annotation { "Name" : ".", "Default" : "myText" }
                input.iText is string;
            }
            else if (input.inputType == InputType.CHECKBOX)
            {
                annotation { "Name" : "." }
                input.iCheckbox is boolean;
            }
            else if (input.inputType == InputType.ANY)
            {
                annotation { "Name" : ".", "Default" : "" }
                isAnything(input.iAny);
            }
            else if (input.inputType == InputType.QUERY)
            {
                annotation { "Name" : "Query option" }
                input.queryOption is QueryOptions;

                annotation { "Name" : "Entities", "Filter" : (EntityType.BODY || EntityType.FACE || EntityType.EDGE || EntityType.VERTEX) && (BodyType.SOLID || BodyType.SHEET || BodyType.WIRE || BodyType.POINT || BodyType.MATE_CONNECTOR || BodyType.COMPOSITE || ConstructionObject.YES || SketchObject.YES), "UIHint" : [UIHint.SHOW_CREATE_SELECTION, UIHint.PREVENT_CREATING_NEW_MATE_CONNECTORS] }
                input.query is Query;
            }

            if (definition.editInputs && definition.authenticated)
            {
                annotation { "Name" : "Description", "Default" : "" }
                input.description is string;
            }
        }

        // Add input and link parameters.
        if (definition.editInputs && definition.authenticated)
        {
            annotation { "Name" : "Add input" }
            isButton(definition.addInput);
        }

        cadsharpUrlPredicate(definition);
    }
    {
        println("Inputs password is: " ~ definition.cachedPassword);

        const qty = size(definition.inputs);

        // Loops through the inputs.
        for (var i = 0; i < qty; i += 1)
        {
            var input = definition.inputs[i];

            // Reads the value for the input type.
            if (input.inputType == InputType.LENGTH)
            {
                input.value = input.iLength;
            }
            else if (input.inputType == InputType.NUMBER)
            {
                input.value = input.iNumber;
            }
            else if (input.inputType == InputType.INTEGER)
            {
                input.value = input.iInteger;
            }
            else if (input.inputType == InputType.TEXT)
            {

                input.value = input.iText;
            }
            else if (input.inputType == InputType.CHECKBOX)
            {

                input.value = input.iCheckbox;
            }
            else if (input.inputType == InputType.ANY)
            {

                input.value = input.iAny;
            }
            else if (input.inputType == InputType.QUERY)
            {

                input.value = input.query;
            }

            // Stores queries as a query variable or attribute, and other values as variables.
            try
            {
                if (input.inputType == InputType.QUERY)
                {
                    if (input.queryOption == QueryOptions.QUERY_VARIABLE)
                    {
                        QV::setQueryVariable(context, input.name, input.description, input.value);
                    }
                    else if (input.queryOption == QueryOptions.QUERY_FINDER)
                    {
                        setAttribute(context, {
                                    "entities" : input.query,
                                    "name" : input.name,
                                    "attribute" : input.name
                                });

                        setVariable(context, input.name, input.name, input.description);
                    }
                }
                else
                {
                    setVariable(context, input.name, input.value, input.description);
                }
            }
            catch
            {
                reportFeatureWarning(context, id, "Error setting variable: " ~ input.name);
            }
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles the password lock, the add input button and the cached descriptions.
 *
 * @param oldDefinition {map} : The previous definition.
 * @param definition {map} : The feature definition.
 * @param isCreating {boolean} : Whether the feature is being created.
 * @param specifiedParameters {map} : Parameters the user has set.
 * @param clickedButton {string} : The id of the button clicked.
 *
 * @return {map} : The updated definition.
 */
export function myEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map, clickedButton is string) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    // Unlocks the inputs when the password matches.
    if (definition.cachedPassword == definition.password)
    {
        definition.authenticated = true;
    }

    // Stores the password and locks the inputs.
    if (clickedButton == "lockInputs")
    {
        definition.cachedPassword = definition.password;
        println("Password set to: " ~ definition.password);

        definition.password = "";
        definition.authenticated = false;
        definition.editInputs = false;
    }

    // Adds an input that drives the origin point.
    if (clickedButton == "addInput")
    {
        const originPoint = qContainsPoint(qEverything(EntityType.BODY)->qBodyType(BodyType.POINT), WORLD_ORIGIN)->qNthElement(0);
        definition.inputs = append(definition.inputs, { "entities" : originPoint });
    }

    // Prevents adding or removing inputs while locked.
    if (size(definition.inputs) != size(oldDefinition.inputs) && !definition.authenticated)
    {
        definition.inputs = oldDefinition.inputs;
    }

    // Caches the descriptions to show while locked.
    if (definition.authenticated)
    {
        const qty = size(definition.inputs);

        for (var i = 0; i < qty; i += 1)
        {
            var input = definition.inputs[i];

            input.cachedDescription = input.description;

            definition.inputs[i] = input;
        }
    }

    return definition;
}

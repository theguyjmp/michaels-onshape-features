FeatureScript 2155;
import(path : "onshape/std/common.fs", version : "2155.0");

/**
 * Prints a value with indented maps and arrays.
 *
 * @param value {any} : Value to print.
 */
export function prettyPrint(value)
{
    value->prettyPrintInternal("")->println();
}

/**
 * Returns the indented text of a value, formatting maps and arrays recursively.
 *
 * @param value {any} : Value to format.
 * @param indent {string} : Indent of the current level.
 *
 * @return {string} : Returns the formatted text.
 */
function prettyPrintInternal(value, indent is string) returns string
{
    var result = "";
    const nextIndent = indent ~ "  ";
    if (value is map)
    {
        result ~= "{\n";
        var index = 0;
        for (var key, val in value)
        {
            result ~= nextIndent ~ key->prettyPrintInternal(nextIndent) ~ " : " ~ val->prettyPrintInternal(nextIndent) ~ (index < @size(value) - 1 ? "," : "") ~ "\n";
            index += 1;
        }
        result ~= indent ~ "}";
    }
    else if (value is array)
    {
        result ~= "[\n";
        for (var index, val in value)
            result ~= nextIndent ~ val->prettyPrintInternal(nextIndent) ~ (index < @size(value) - 1 ? "," : "") ~ "\n";
        result ~= indent ~ "]";
    }
    else
    {
        result ~= toString(value);
    }
    return result;
}

// Test feature that prints the selected query.
annotation { "Feature Type Name" : "Test Pretty Print" }
export const testPrettyPrint = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "My Query", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1 }
        definition.myQuery is Query;
        
    }
    {
        prettyPrint(definition.myQuery);
    });
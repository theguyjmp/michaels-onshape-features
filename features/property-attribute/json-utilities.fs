FeatureScript 1472;
import(path : "onshape/std/common.fs", version : "1472.0");

// This Json Util script was written by George Anderson.

// Methods for converting an arbitrary map or array to a JSON string.
//
// Also contains optional methods for restoring certain common types after deserializing.
// (e.g. serializing loses type tags, like "Line"/"Color", but you may be able to
// automatically detect these and restore the types.)
//
// 1) toJson(map) or toJson(array) returns a JSON string for nearly arbitrary data.
//    (There are some unserializable things like function pointers)
//
// 2) [Optional] fromJson(string) deserializes using parseJsonWithUnits, and then
//    tries to restore some common types. Alternatively, you can do this yourself,
//    by calling parseJsonWithUnits, and then looking for the types you want to restore.
//    See restore_types() for a reference implementation.

/**
 * Returns the JSON string of an array.
 *
 * @param value {array} : Array to convert.
 *
 * @return {string} : Returns the JSON array text.
 */

export function toJson(value is array) returns string
{
    var result = "[";
    var first = true;
    for (var element in value)
    {
        if (first)
            first = false;
        else
            result ~= ",";
        result ~= toJson(element);
    }
    return result ~ "]";
}

/**
 * Returns the JSON string of a map.
 *
 * @param value {map} : Map to convert.
 *
 * @return {string} : Returns the JSON object text.
 */
export function toJson(value is map) returns string
{
    var result = "{";
    var first = true;
    for (var element in value)
    {
        if (first)
            first = false;
        else
            result ~= ",";
            
        result ~= toJson(element.key) ~ ": " ~ toJson(element.value);
    }
    return result ~ "}";
}



/**
 * Returns any other value as plain text.
 *
 * @param value {any} : Value to convert.
 *
 * @return {string} : Returns the value as text.
 */
function toJson(value) returns string
{
    return "" ~ value;
}

/**
 * Returns a string as quoted JSON text without its type tag.
 *
 * @param value {string} : String to convert.
 *
 * @return {string} : Returns the quoted text.
 */
function toJson(value is string) returns string
{
    return "\"" ~ (value as string) ~ "\""; // Strip off type tag.
}

/**
 * Returns a value with units as quoted text made of the number and its units.
 *
 * @param value {ValueWithUnits} : Value to convert.
 *
 * @return {string} : Returns the quoted text.
 */
function toJson(value is ValueWithUnits) returns string
{
    var result = "\"" ~ value.value;

    for (var unit in value.unit)
    {
        result ~= " " ~ unit.key;
        if (unit.value != 1)
            result ~= "^" ~ unit.value;
    }
    result ~= "\"";
    return result;
}


// Methods for restoring types {

// Note: You can also just use parseJsonWithUnits to get back your data with no type information.

/**
 * Parses a JSON object with units and restores common types.
 *
 * @param s {string} : JSON text.
 *
 * @return {map} : Returns the parsed data with restored types.
 */
export function fromJson(s is string) returns map
{
    try{
        const out is map = parseJsonWithUnits(s); 
        return restore_types(out);
    }catch (e) {
        println("Failed to convert to json '"~s~"'");
        throw e;
    }
}


/**
 * Restores lines and colors in a map, checking every element recursively.
 *
 * @param m {map} : Parsed map.
 *
 * @return {map} : Returns the map with restored types.
 */
function restore_types(m is map) returns map{
    // Add any special sub-types of map here. Note that some types may be indistinguishable.
    // This order might be better to customize per-use case.
    if (m is ValueWithUnits) return m;
    if (canBeLine(m)) return m as Line;
    if (canBeColor(m)) return m as Color;
    
    // Otherwise, assume we should just recurse on each element of the map.
    var out = m;
    for (var elem in m){        
        out[elem.key] = restore_types(elem.value);
    }
    return out;
}

/**
 * Checks that a value is a vector of lengths.
 *
 * @param value {any} : Value to check.
 */
predicate canBeLengthVector(value)
{
    canBeVector(value);
    for (var v in value)
        isLength(v);
}

/**
 * Checks that a value is a vector of plain numbers.
 *
 * @param value {any} : Value to check.
 */
predicate canBeUnitlessVector(value)
{
    canBeVector(value);
    for (var v in value)
        v is number;
}

/**
 * Restores a vector from an array, or restores the types of each element.
 *
 * @param a {array} : Parsed array.
 *
 * @return {array} : Returns the vector or the restored array.
 */
function restore_types(a is array) returns array{
    if (canBeLengthVector(a) || canBeUnitlessVector(a)) {
        return a as Vector;
    } else{
        return mapArray(a, function(elem) {return restore_types(elem);});
    }
}

/**
 * Returns a value that is not a map or array unchanged.
 *
 * @param value {any} : Parsed value.
 *
 * @return {any} : Returns the same value.
 */
function restore_types(value){
    // Catch-all for anything that's not a map or array (e.g. number, string, boolean)
    // Assume that it has its correct type already.
    return value;
}

// Methods for restoring types }

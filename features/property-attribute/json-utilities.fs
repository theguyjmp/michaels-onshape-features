FeatureScript 1472;
import(path : "onshape/std/common.fs", version : "1472.0");

// This Json Util script was written by George Anderson.

/** 
 * Methods for converting an arbitrary map or array to a JSON string
 * 
 * Also contains optional methods for restoring certain common types after deserializing.
 * (e.g. serializing loses type tags, like "Line"/"Color", but you may be able to 
 *  automatically detect these and restore the types.)
 * 
 * 1) toJson(map) or toJson(array) returns a JSON string for nearly arbitrary data.
 *    (There are some unserializable things like function pointers)
 * 
 * 2) [Optional] fromJson(string) deserializes using parseJsonWithUnits, and then 
 *    tries to restore some common types. Alternatively, you can do this yourself,
 *    by calling parseJsonWithUnits, and then looking for the types you want to restore.
 *    See restore_types() for a reference implementation.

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



function toJson(value) returns string
{
    return "" ~ value;
}

function toJson(value is string) returns string
{
    return "\"" ~ (value as string) ~ "\""; // Strip off type tag.
}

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


// -------- Methods for restoring types --------
// Note: You can also just use parseJsonWithUnits to get back your data with no type information.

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

predicate canBeLengthVector(value)
{
    canBeVector(value);
    for (var v in value)
        isLength(v);
}
predicate canBeUnitlessVector(value)
{
    canBeVector(value);
    for (var v in value)
        v is number;
}
function restore_types(a is array) returns array{
    if (canBeLengthVector(a) || canBeUnitlessVector(a)) {
        return a as Vector;
    } else{
        return mapArray(a, function(elem) {return restore_types(elem);});
    }
}

function restore_types(value){
    // Catch-all for anything that's not a map or array (e.g. number, string, boolean)
    // Assume that it has its correct type already.
    return value;
}


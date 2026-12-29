FeatureScript 2856;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2856.0");


// Constants {

const ASCII_TABLE = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";

// Constants }

// Helper Functions {

/**
 * Returns the ASCII code of a character, or 0 if it is not printable ASCII.
 *
 * @param char {string} : One character.
 *
 * @return {number} : Returns the code.
 */
function getByteFromChar(char is string) returns number
{
    var index = indexOf(ASCII_TABLE, char);
    if (index == -1) return 0;
    return index + 32;
}

/**
 * Returns the character for an ASCII code, or "?" outside 32 to 126.
 *
 * @param byte {number} : ASCII code.
 *
 * @return {string} : Returns the character.
 */
function getCharFromByte(byte is number) returns string
{
    if (byte < 32 || byte > 126) return "?";
    var tableIndex = byte - 32;
    var chars = splitIntoCharacters(ASCII_TABLE);
    return chars[tableIndex];
}

/**
 * Converts a number to a string of its whole digits, to avoid "e+10" scientific notation.
 * This is a helper that drops the sign and any fraction.
 *
 * @param val {number} : Number to convert.
 *
 * @return {string} : Returns the digits.
 */
function numberToStrictString(val is number) returns string
{
    if (val == 0) return "0";
    
    var tempVal = abs(val);
    var outStr = "";
    
    // Extract integers from the end.
    while (tempVal >= 1)
    {
        var digit = floor(tempVal % 10);
        outStr = digit ~ outStr;
        tempVal = floor(tempVal / 10);
    }
    
    return outStr;
}

// Helper Functions }

// Exported Functions {

/**
 * Serializes a string into a string of digits, two per base 64 value.
 * Returns a string so the digits can be copied from the console or UI, because a number would show as "1.23e+10".
 *
 * @param inputString {string} : Printable ASCII text.
 *
 * @return {string} : Returns the digits.
 */
export function stringToBase64Numbers(inputString is string) returns string
{
    var output = "";
    var chars = splitIntoCharacters(inputString);
    var len = size(chars);
    var i = 0;

    // Encodes three characters at a time into four values.
    for (i = 0; i < len; i += 3)
    {
        var byte1 = getByteFromChar(chars[i]);
        var byte2 = (i + 1 < len) ? getByteFromChar(chars[i + 1]) : 0;
        var byte3 = (i + 2 < len) ? getByteFromChar(chars[i + 2]) : 0;

        // Packs the three bytes and splits them into 6 bit values.
        var buffer = (byte1 * 65536) + (byte2 * 256) + byte3;

        var enc1 = floor(buffer / 262144) % 64;
        var enc2 = floor(buffer / 4096) % 64;
        var enc3 = floor(buffer / 64) % 64;
        var enc4 = buffer % 64;

        // Marks missing characters with 64 as padding.
        if (i + 1 >= len) { enc3 = 64; enc4 = 64; }
        else if (i + 2 >= len) { enc4 = 64; }

        // Writes each value as two digits.
        var s1 = (enc1 < 10) ? ("0" ~ enc1) : (enc1 ~ "");
        var s2 = (enc2 < 10) ? ("0" ~ enc2) : (enc2 ~ "");
        var s3 = (enc3 < 10) ? ("0" ~ enc3) : (enc3 ~ "");
        var s4 = (enc4 < 10) ? ("0" ~ enc4) : (enc4 ~ "");

        output = output ~ s1 ~ s2 ~ s3 ~ s4;
    }
    
    return output;
}

/**
 * Deserializes a number made of serialized digits back into its text.
 * Uses numberToStrictString to read the digits.
 *
 * @param inputNumber {number} : The serialized digits as a number.
 *
 * @return {string} : Returns the decoded text.
 */
export function base64NumbersToString(inputNumber is number) returns string
{
    // 1. Convert number to string without scientific notation.
    var inputString = numberToStrictString(inputNumber);
    
    // 2. Restore leading zeros (because the 'number' type deletes them)
    var remainder = length(inputString) % 8;
    if (remainder != 0)
    {
        var missing = 8 - remainder;
        for (var k = 0; k < missing; k += 1)
        {
            inputString = "0" ~ inputString;
        }
    }

    // 3. Decode.
    var outputString = "";
    var chars = splitIntoCharacters(inputString);
    var len = size(chars);
    
    for (var i = 0; i < len; i += 8)
    {
        // Reads four two digit values.
        var s1 = (i + 1 < len) ? (chars[i] ~ chars[i+1]) : "64";
        var s2 = (i + 3 < len) ? (chars[i+2] ~ chars[i+3]) : "64";
        var s3 = (i + 5 < len) ? (chars[i+4] ~ chars[i+5]) : "64";
        var s4 = (i + 7 < len) ? (chars[i+6] ~ chars[i+7]) : "64";

        var n1 = stringToNumber(s1);
        var n2 = stringToNumber(s2);
        var n3 = stringToNumber(s3);
        var n4 = stringToNumber(s4);

        // Treats padding as zero and rebuilds the three bytes.
        var b1 = (n1 == 64) ? 0 : n1;
        var b2 = (n2 == 64) ? 0 : n2;
        var b3 = (n3 == 64) ? 0 : n3;
        var b4 = (n4 == 64) ? 0 : n4;

        var buffer = (b1 * 262144) + (b2 * 4096) + (b3 * 64) + b4;

        var charCode1 = floor(buffer / 65536) % 256;
        var charCode2 = floor(buffer / 256) % 256;
        var charCode3 = buffer % 256;

        // Skips characters that were padding.
        outputString = outputString ~ getCharFromByte(charCode1);
        if (n3 != 64) outputString = outputString ~ getCharFromByte(charCode2);
        if (n4 != 64) outputString = outputString ~ getCharFromByte(charCode3);
    }

    return outputString;
}

// Exported Functions }

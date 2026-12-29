FeatureScript 2399;
import(path : "onshape/std/common.fs", version : "2399.0");

/**
 * Converts hexadecimal values to RGB.
 *
 * @param hexadecimal {string} : A hexadecimal value.
 *
 *@returns {{
 * @field red {number} : Red.
 * @field green {number} : Green.
 * @field blue {number} : Blue.
 * }}
 */
export function hexToRGB(hex)
{
    // Remove the '#' symbol if present
    // var hex = hexColor.replace("#", "");

    // Split the hex color string into an array of characters.
    var hexArray = splitIntoCharacters(hex);

    // Ensure that the array has 6 characters (RRGGBB)
    if (size(hexArray) != 6)
    {
        // Handle invalid input here.
        return; // Default to black or another appropriate value.
    }

    // Define a map to convert hex characters to decimal values.
    var hexMap = {
        '0' : 0, '1' : 1, '2' : 2, '3' : 3, '4' : 4, '5' : 5, '6' : 6, '7' : 7,
        '8' : 8, '9' : 9, 'A' : 10, 'B' : 11, 'C' : 12, 'D' : 13, 'E' : 14, 'F' : 15,
        'a' : 10, 'b' : 11, 'c' : 12, 'd' : 13, 'e' : 14, 'f' : 15
    };

    var toReturn = {};

    // Convert each character to its corresponding decimal value.
    toReturn.red = 16 * hexMap[hexArray] + hexMap[hexArray];
    toReturn.green = 16 * hexMap[hexArray] + hexMap[hexArray];
    toReturn.blue = 16 * hexMap[hexArray] + hexMap[hexArray];

    toReturn.red /= 255;
    toReturn.green /= 255;
    toReturn.blue /= 255;

    return toReturn;
}

export function hexToColor(hex is string, alpha is number)
{
    const c = hexToRGB(hex);

    return color(c.red, c.green, c.blue, alpha);
}

/**
 * Converts RGB integer values (0 to 255) to a hexadecimal string.
 *
 * @param r {number} : Red channel (0 to 255).
 * @param g {number} : Green channel (0 to 255).
 * @param b {number} : Blue channel (0 to 255).
 *
 * @returns {string} : The 6-character hexadecimal color string.
 */
export function rgbToHex(r is number, g is number, b is number) returns string
{
    var hexChars = ["0","1","2","3","4","5","6","7","8","9","A","B","C","D","E","F"];

    var r1 = hexChars[floor(r / 16)];
    var r2 = hexChars[r % 16];
    var g1 = hexChars[floor(g / 16)];
    var g2 = hexChars[g % 16];
    var b1 = hexChars[floor(b / 16)];
    var b2 = hexChars[b % 16];

    return r1 ~ r2 ~ g1 ~ g2 ~ b1 ~ b2;
}
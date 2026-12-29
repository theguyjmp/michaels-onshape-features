FeatureScript 2399;
import(path : "onshape/std/common.fs", version : "2399.0");

/**
 * Converts a hexadecimal color string to RGB values scaled from 0 to 1.
 * Returns nothing if the string is not 6 characters long.
 *
 * @param hex {string} : A 6 character hexadecimal color (RRGGBB), without the "#" symbol.
 *
 * @return {{
 *              @field red {number} : Red channel (0 to 1).
 *              @field green {number} : Green channel (0 to 1).
 *              @field blue {number} : Blue channel (0 to 1).
 * }}
 */
export function hexToRGB(hex)
{
    // Removes the '#' symbol if present.
    // var hex = hexColor.replace("#", "");

    // Splits the hex color string into an array of characters.
    var hexArray = splitIntoCharacters(hex);

    // Ensures that the array has 6 characters (RRGGBB).
    if (size(hexArray) != 6)
    {
        // Handles invalid input here.
        return; // Returns nothing for an invalid length.
    }

    // Defines a map to convert hex characters to decimal values.
    var hexMap = {
        '0' : 0, '1' : 1, '2' : 2, '3' : 3, '4' : 4, '5' : 5, '6' : 6, '7' : 7,
        '8' : 8, '9' : 9, 'A' : 10, 'B' : 11, 'C' : 12, 'D' : 13, 'E' : 14, 'F' : 15,
        'a' : 10, 'b' : 11, 'c' : 12, 'd' : 13, 'e' : 14, 'f' : 15
    };

    var toReturn = {};

    // Converts each character to its corresponding decimal value.
    toReturn.red = 16 * hexMap[hexArray] + hexMap[hexArray];
    toReturn.green = 16 * hexMap[hexArray] + hexMap[hexArray];
    toReturn.blue = 16 * hexMap[hexArray] + hexMap[hexArray];

    // Scales each channel from 0-255 to 0-1.
    toReturn.red /= 255;
    toReturn.green /= 255;
    toReturn.blue /= 255;

    return toReturn;
}

/**
 * Creates an Onshape color from a hexadecimal color string.
 *
 * @param hex {string} : A 6 character hexadecimal color (RRGGBB), without the "#" symbol.
 * @param alpha {number} : Opacity of the color (0 to 1).
 *
 * @return {Color} : Returns the color with the given opacity.
 */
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
 * @return {string} : The 6-character hexadecimal color string.
 */
export function rgbToHex(r is number, g is number, b is number) returns string
{
    // Lists the hexadecimal digits in order of value.
    var hexChars = ["0","1","2","3","4","5","6","7","8","9","A","B","C","D","E","F"];

    // Splits each channel into its high and low hexadecimal digit.
    var r1 = hexChars[floor(r / 16)];
    var r2 = hexChars[r % 16];
    var g1 = hexChars[floor(g / 16)];
    var g2 = hexChars[g % 16];
    var b1 = hexChars[floor(b / 16)];
    var b2 = hexChars[b % 16];

    // Joins the six digits into one string.
    return r1 ~ r2 ~ g1 ~ g2 ~ b1 ~ b2;
}
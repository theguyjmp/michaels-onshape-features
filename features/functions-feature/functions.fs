FeatureScript 3008;
import(path : "onshape/std/common.fs", version : "3008.0");

icon::import(path : "bfd7dfdb7dbeb169bae962cc", version : "57fec2a53f31bf7c3527a834");

/**
 * FUNCTIONS
 * =========
 * A calculator feature. Pick a category, pick a function, fill in the inputs, and the result is
 * stored in a Part Studio variable that any downstream sketch or feature can reference with `#name`.
 *
 * Everything here is a pure value function: numbers and words in, numbers, words, lists or maps out.
 * Nothing in this feature takes or returns a Query, and nothing creates geometry.
 *
 * Sources:
 *   - Onshape standard library (math.fs, units.fs, string.fs, containers.fs, vector.fs, matrix.fs)
 *   - Michael Pascoe's Functions / hexToRGB / DecimalToFractions / Unit-Conversion feature studios
 *   - George Anderson's JSON utilities, Billy and Anton's pretty printer
 *   - Standard mechanical, sheet metal and machining formulas
 */

// ===========================================================================================
//  BOUNDS
// ===========================================================================================

export const ANY_REAL_BOUNDS =
{
            (unitless) : [-1e12, 0, 1e12]
        } as RealBoundSpec;

export const ANY_INTEGER_BOUNDS =
{
            (unitless) : [-1e9, 0, 1e9]
        } as IntegerBoundSpec;

export const NONNEGATIVE_INTEGER_BOUNDS =
{
            (unitless) : [0, 1, 1e9]
        } as IntegerBoundSpec;

export const UNIT_INTERVAL_BOUNDS =
{
            (unitless) : [0, 0.5, 1]
        } as RealBoundSpec;

export const ANY_LENGTH_BOUNDS =
{
            (meter) : [-1e5, 0, 1e5],
            (centimeter) : 0,
            (millimeter) : 0,
            (inch) : 0,
            (foot) : 0,
            (yard) : 0
        } as LengthBoundSpec;

export const POSITIVE_LENGTH_BOUNDS =
{
            (meter) : [1e-9, 0.025, 1e5],
            (centimeter) : 2.5,
            (millimeter) : 25,
            (inch) : 1,
            (foot) : 1,
            (yard) : 1
        } as LengthBoundSpec;

// ===========================================================================================
//  CHARACTER TABLES  (FeatureScript has no character code builtins)
// ===========================================================================================

const ASCII_TABLE = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";
const ASCII_CHARS = splitIntoCharacters(ASCII_TABLE);

const LOWER_STRING = "abcdefghijklmnopqrstuvwxyz";
const UPPER_STRING = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const LOWER_CHARS = splitIntoCharacters(LOWER_STRING);
const UPPER_CHARS = splitIntoCharacters(UPPER_STRING);

const DIGIT_STRING = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const DIGIT_CHARS = splitIntoCharacters(DIGIT_STRING);

const REGEX_SPECIALS = "\\^$.|?*+()[]{}";

/** Character to ASCII code (32 to 126). Returns 0 when the character is outside printable ASCII. */
export function charToCode(character is string) returns number
{
    const index = indexOf(ASCII_TABLE, character);
    return index == -1 ? 0 : index + 32;
}

/** ASCII code (32 to 126) to character. */
export function codeToChar(code is number) returns string
{
    const index = round(code) - 32;
    if (index < 0 || index >= size(ASCII_CHARS))
        return "?";
    return ASCII_CHARS[index];
}

export function toUpperCase(text is string) returns string
{
    var result = "";
    for (var character in splitIntoCharacters(text))
    {
        const index = indexOf(LOWER_STRING, character);
        result = result ~ (index == -1 ? character : UPPER_CHARS[index]);
    }
    return result;
}

export function toLowerCase(text is string) returns string
{
    var result = "";
    for (var character in splitIntoCharacters(text))
    {
        const index = indexOf(UPPER_STRING, character);
        result = result ~ (index == -1 ? character : LOWER_CHARS[index]);
    }
    return result;
}

export function toTitleCase(text is string) returns string
{
    var result = "";
    var atWordStart = true;
    for (var character in splitIntoCharacters(text))
    {
        if (character == " " || character == "-" || character == "_")
        {
            atWordStart = true;
            result = result ~ character;
        }
        else
        {
            result = result ~ (atWordStart ? toUpperCase(character) : toLowerCase(character));
            atWordStart = false;
        }
    }
    return result;
}

/** Escapes regular expression metacharacters so a string can be matched literally. */
export function escapeRegex(text is string) returns string
{
    var result = "";
    for (var character in splitIntoCharacters(text))
    {
        if (indexOf(REGEX_SPECIALS, character) != -1)
            result = result ~ "\\";
        result = result ~ character;
    }
    return result;
}

/** Escapes dollar and backslash in a replacement string so they are inserted literally. */
export function escapeReplacement(text is string) returns string
{
    var result = "";
    for (var character in splitIntoCharacters(text))
    {
        if (character == "$" || character == "\\")
            result = result ~ "\\";
        result = result ~ character;
    }
    return result;
}

export function reverseString(text is string) returns string
{
    var result = "";
    for (var character in splitIntoCharacters(text))
        result = character ~ result;
    return result;
}

export function trimString(text is string) returns string
{
    return replace(replace(text, "^[ \t\n\r]+", ""), "[ \t\n\r]+$", "");
}

export function trimStart(text is string) returns string
{
    return replace(text, "^[ \t\n\r]+", "");
}

export function trimEnd(text is string) returns string
{
    return replace(text, "[ \t\n\r]+$", "");
}

export function padStart(text is string, totalLength is number, padCharacter is string) returns string
{
    const pad = padCharacter == "" ? " " : splitIntoCharacters(padCharacter)[0];
    var result = text;
    while (length(result) < totalLength)
        result = pad ~ result;
    return result;
}

export function padEnd(text is string, totalLength is number, padCharacter is string) returns string
{
    const pad = padCharacter == "" ? " " : splitIntoCharacters(padCharacter)[0];
    var result = text;
    while (length(result) < totalLength)
        result = result ~ pad;
    return result;
}

export function replaceLiteral(text is string, find is string, replacement is string) returns string
{
    if (find == "")
        return text;
    return replace(text, escapeRegex(find), escapeReplacement(replacement));
}

export function countOccurrences(text is string, find is string) returns number
{
    if (find == "")
        return 0;
    var count = 0;
    var searchFrom = 0;
    while (true)
    {
        const index = indexOf(text, find, searchFrom);
        if (index == -1)
            break;
        count += 1;
        searchFrom = index + length(find);
    }
    return count;
}

export function lastIndexOfString(text is string, find is string) returns number
{
    if (find == "")
        return -1;
    var best = -1;
    var searchFrom = 0;
    while (true)
    {
        const index = indexOf(text, find, searchFrom);
        if (index == -1)
            break;
        best = index;
        searchFrom = index + 1;
    }
    return best;
}

/** Splits on a literal separator (not a regular expression). */
export function splitLiteral(text is string, separator is string) returns array
{
    if (separator == "")
        return splitIntoCharacters(text);
    return splitByRegexp(text, escapeRegex(separator));
}

/** Formats a number with a fixed number of decimal places. */
export function formatNumber(value is number, decimals is number) returns string
{
    const digits = round(max(0, min(12, decimals)));
    if (digits == 0)
        return toString(round(value));

    const isNegative = value < 0;
    const magnitude = abs(value);
    const scale = 10 ^ digits;
    const scaled = round(magnitude * scale);
    const wholePart = floor(scaled / scale);
    const fractionPart = round(scaled - wholePart * scale);

    var fractionText = toString(fractionPart);
    while (length(fractionText) < digits)
        fractionText = "0" ~ fractionText;

    return (isNegative ? "-" : "") ~ toString(wholePart) ~ "." ~ fractionText;
}

/** Left pads an integer with zeros. `zeroPad(7, 3)` is "007". */
export function zeroPad(value is number, width is number) returns string
{
    const isNegative = value < 0;
    var digits = toString(round(abs(value)));
    while (length(digits) < round(width))
        digits = "0" ~ digits;
    return (isNegative ? "-" : "") ~ digits;
}

// ===========================================================================================
//  NUMBER THEORY AND ELEMENTARY HELPERS
// ===========================================================================================

export function signOf(value) returns number
{
    if (value > 0 * value)
        return 1;
    if (value < 0 * value)
        return -1;
    return 0;
}

export function truncateToward0(value is number) returns number
{
    return value < 0 ? ceil(value) : floor(value);
}

export function fractionalPart(value is number) returns number
{
    return value - truncateToward0(value);
}

export function cubeRoot(value is number) returns number
{
    if (value < 0)
        return -((-value) ^ (1 / 3));
    return value ^ (1 / 3);
}

export function logBase(value is number, base is number) returns number
{
    return log(value) / log(base);
}

export function factorial(count is number) returns number
{
    const n = round(count);
    if (n < 0)
        throw regenError("Factorial needs a value of 0 or more.");
    if (n > 170)
        throw regenError("Factorial overflows above 170.");
    var result = 1;
    for (var i = 2; i <= n; i += 1)
        result *= i;
    return result;
}

export function combinations(total is number, chosen is number) returns number
{
    const n = round(total);
    const k = round(chosen);
    if (k < 0 || k > n)
        return 0;
    var result = 1;
    for (var i = 1; i <= k; i += 1)
        result = result * (n - k + i) / i;
    return round(result);
}

export function permutations(total is number, chosen is number) returns number
{
    const n = round(total);
    const k = round(chosen);
    if (k < 0 || k > n)
        return 0;
    var result = 1;
    for (var i = 0; i < k; i += 1)
        result *= (n - i);
    return result;
}

export function greatestCommonDivisor(first is number, second is number) returns number
{
    var a = abs(round(first));
    var b = abs(round(second));
    while (b > 0)
    {
        const remainder = a % b;
        a = b;
        b = remainder;
    }
    return a;
}

export function leastCommonMultiple(first is number, second is number) returns number
{
    const divisor = greatestCommonDivisor(first, second);
    if (divisor == 0)
        return 0;
    return abs(round(first) * round(second)) / divisor;
}

export function isPrimeNumber(value is number) returns boolean
{
    const n = round(value);
    if (n < 2)
        return false;
    if (n < 4)
        return true;
    if (n % 2 == 0)
        return false;
    var divisor = 3;
    while (divisor * divisor <= n)
    {
        if (n % divisor == 0)
            return false;
        divisor += 2;
    }
    return true;
}

export function primeFactorsOf(value is number) returns array
{
    var n = abs(round(value));
    var factors = [];
    var divisor = 2;
    while (divisor * divisor <= n)
    {
        while (n % divisor == 0)
        {
            factors = append(factors, divisor);
            n = n / divisor;
        }
        divisor += (divisor == 2) ? 1 : 2;
    }
    if (n > 1)
        factors = append(factors, n);
    return factors;
}

export function fibonacciNumber(index is number) returns number
{
    const n = round(index);
    if (n <= 0)
        return 0;
    var previous = 0;
    var current = 1;
    for (var i = 1; i < n; i += 1)
    {
        const next = previous + current;
        previous = current;
        current = next;
    }
    return current;
}

export function interpolate(from, to, fraction is number)
{
    return from + (to - from) * fraction;
}

export function inverseInterpolate(from, to, value)
{
    if (to == from)
        return 0;
    return (value - from) / (to - from);
}

export function remapRange(value, fromLow, fromHigh, toLow, toHigh)
{
    return interpolate(toLow, toHigh, inverseInterpolate(fromLow, fromHigh, value));
}

/** Normalizes an angle into [0, 360). */
export function normalizeAngle360(angle is ValueWithUnits) returns ValueWithUnits
{
    const turns = angle / (360 * degree);
    return (turns - floor(turns)) * 360 * degree;
}

/** Normalizes an angle into (-180, 180]. */
export function normalizeAngle180(angle is ValueWithUnits) returns ValueWithUnits
{
    var result = normalizeAngle360(angle);
    if (result > 180 * degree)
        result -= 360 * degree;
    return result;
}

// ===========================================================================================
//  NUMBER TO WORDS, ROMAN NUMERALS, ORDINALS
// ===========================================================================================

const ONES_WORDS = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen",
        "eighteen", "nineteen"];
const TENS_WORDS = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
const SCALE_WORDS = ["", " thousand", " million", " billion", " trillion"];

function threeDigitsToWords(value is number) returns string
{
    var result = "";
    const hundreds = floor(value / 100);
    const remainder = value % 100;
    if (hundreds > 0)
        result = ONES_WORDS[hundreds] ~ " hundred";
    if (remainder > 0)
    {
        if (result != "")
            result = result ~ " ";
        if (remainder < 20)
            result = result ~ ONES_WORDS[remainder];
        else
        {
            result = result ~ TENS_WORDS[floor(remainder / 10)];
            if (remainder % 10 != 0)
                result = result ~ "-" ~ ONES_WORDS[remainder % 10];
        }
    }
    return result;
}

export function numberToWords(value is number) returns string
{
    var n = round(value);
    if (n == 0)
        return "zero";
    const prefix = n < 0 ? "negative " : "";
    n = abs(n);
    if (n >= 1e15)
        return prefix ~ toString(n);

    var groups = [];
    while (n > 0)
    {
        groups = append(groups, n % 1000);
        n = floor(n / 1000);
    }

    var result = "";
    for (var i = size(groups) - 1; i >= 0; i -= 1)
    {
        if (groups[i] == 0)
            continue;
        if (result != "")
            result = result ~ " ";
        result = result ~ threeDigitsToWords(groups[i]) ~ SCALE_WORDS[i];
    }
    return prefix ~ result;
}

const ROMAN_VALUES = [1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1];
const ROMAN_SYMBOLS = ["M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"];

export function toRomanNumeral(value is number) returns string
{
    var n = round(value);
    if (n <= 0 || n > 3999)
        throw regenError("Roman numerals cover 1 through 3999.");
    var result = "";
    for (var i = 0; i < size(ROMAN_VALUES); i += 1)
    {
        while (n >= ROMAN_VALUES[i])
        {
            result = result ~ ROMAN_SYMBOLS[i];
            n -= ROMAN_VALUES[i];
        }
    }
    return result;
}

export function fromRomanNumeral(text is string) returns number
{
    const singles = { "I" : 1, "V" : 5, "X" : 10, "L" : 50, "C" : 100, "D" : 500, "M" : 1000 };
    const characters = splitIntoCharacters(toUpperCase(trimString(text)));
    var total = 0;
    for (var i = 0; i < size(characters); i += 1)
    {
        const value = singles[characters[i]];
        if (value == undefined)
            throw regenError("Not a Roman numeral: " ~ text);
        const nextValue = (i + 1 < size(characters)) ? singles[characters[i + 1]] : undefined;
        if (nextValue != undefined && nextValue > value)
            total -= value;
        else
            total += value;
    }
    return total;
}

export function toOrdinal(value is number) returns string
{
    const n = round(value);
    const lastTwo = abs(n) % 100;
    const lastOne = abs(n) % 10;
    var suffix = "th";
    if (lastTwo < 11 || lastTwo > 13)
    {
        if (lastOne == 1)
            suffix = "st";
        else if (lastOne == 2)
            suffix = "nd";
        else if (lastOne == 3)
            suffix = "rd";
    }
    return toString(n) ~ suffix;
}

// ===========================================================================================
//  NUMBER BASES AND BITWISE
// ===========================================================================================

export function numberToBase(value is number, base is number) returns string
{
    const radix = round(base);
    if (radix < 2 || radix > 36)
        throw regenError("Base must be between 2 and 36.");
    var n = abs(round(value));
    if (n == 0)
        return "0";
    var digits = "";
    while (n > 0)
    {
        digits = DIGIT_CHARS[n % radix] ~ digits;
        n = floor(n / radix);
    }
    return (value < 0 ? "-" : "") ~ digits;
}

export function baseToNumber(text is string, base is number) returns number
{
    const radix = round(base);
    if (radix < 2 || radix > 36)
        throw regenError("Base must be between 2 and 36.");
    var body = trimString(text);
    var isNegative = false;
    if (startsWith(body, "-"))
    {
        isNegative = true;
        body = substring(body, 1);
    }
    body = toUpperCase(body);
    if (startsWith(body, "0X") || startsWith(body, "0B"))
        body = substring(body, 2);
    if (startsWith(body, "#"))
        body = substring(body, 1);

    var total = 0;
    for (var character in splitIntoCharacters(body))
    {
        const digit = indexOf(DIGIT_STRING, character);
        if (digit == -1 || digit >= radix)
            throw regenError("'" ~ character ~ "' is not a valid digit in base " ~ toString(radix) ~ ".");
        total = total * radix + digit;
    }
    return isNegative ? -total : total;
}

function toBitArray(value is number, bitCount is number) returns array
{
    var n = abs(round(value));
    var bits = [];
    for (var i = 0; i < bitCount; i += 1)
    {
        bits = append(bits, n % 2);
        n = floor(n / 2);
    }
    return bits;
}

function fromBitArray(bits is array) returns number
{
    var total = 0;
    for (var i = size(bits) - 1; i >= 0; i -= 1)
        total = total * 2 + bits[i];
    return total;
}

const BIT_WIDTH = 32;

export function bitwiseAnd(first is number, second is number) returns number
{
    const a = toBitArray(first, BIT_WIDTH);
    const b = toBitArray(second, BIT_WIDTH);
    var out = [];
    for (var i = 0; i < BIT_WIDTH; i += 1)
        out = append(out, (a[i] == 1 && b[i] == 1) ? 1 : 0);
    return fromBitArray(out);
}

export function bitwiseOr(first is number, second is number) returns number
{
    const a = toBitArray(first, BIT_WIDTH);
    const b = toBitArray(second, BIT_WIDTH);
    var out = [];
    for (var i = 0; i < BIT_WIDTH; i += 1)
        out = append(out, (a[i] == 1 || b[i] == 1) ? 1 : 0);
    return fromBitArray(out);
}

export function bitwiseXor(first is number, second is number) returns number
{
    const a = toBitArray(first, BIT_WIDTH);
    const b = toBitArray(second, BIT_WIDTH);
    var out = [];
    for (var i = 0; i < BIT_WIDTH; i += 1)
        out = append(out, (a[i] != b[i]) ? 1 : 0);
    return fromBitArray(out);
}

export function bitwiseNot(value is number, bitCount is number) returns number
{
    const width = round(max(1, min(BIT_WIDTH, bitCount)));
    const a = toBitArray(value, width);
    var out = [];
    for (var i = 0; i < width; i += 1)
        out = append(out, a[i] == 1 ? 0 : 1);
    return fromBitArray(out);
}

export function shiftLeft(value is number, places is number) returns number
{
    return round(abs(round(value)) * (2 ^ round(places)));
}

export function shiftRight(value is number, places is number) returns number
{
    return floor(abs(round(value)) / (2 ^ round(places)));
}

// ===========================================================================================
//  EXTRA BOUNDS USED BY THE DIALOG
// ===========================================================================================

export const AREA_VALUE_BOUNDS =
{
            (unitless) : [1e-9, 1, 1e12]
        } as RealBoundSpec;

export const VOLUME_VALUE_BOUNDS =
{
            (unitless) : [1e-9, 1, 1e12]
        } as RealBoundSpec;

export const THREAD_PERCENT_BOUNDS =
{
            (unitless) : [1, 75, 100]
        } as RealBoundSpec;

export const CHANNEL_BOUNDS =
{
            (unitless) : [0, 0, 255]
        } as RealBoundSpec;

export const HUE_BOUNDS =
{
            (unitless) : [0, 0, 360]
        } as RealBoundSpec;

export const K_OR_SPRINGBACK_BOUNDS =
{
            (unitless) : [0, 0.44, 2]
        } as RealBoundSpec;

export const POLYGON_SIDE_BOUNDS =
{
            (unitless) : [3, 6, 10000]
        } as IntegerBoundSpec;

export const DEDENDUM_BOUNDS =
{
            (unitless) : [1, 1.25, 3]
        } as RealBoundSpec;

export const CLEARANCE_BOUNDS =
{
            (unitless) : [1, 1.12, 3]
        } as RealBoundSpec;

export const PRESSURE_ANGLE_BOUNDS =
{
            (degree) : [1, 20, 45],
            (radian) : 0.3490658503988659
        } as AngleBoundSpec;

// ===========================================================================================
//  LIST AND STATISTICS HELPERS
// ===========================================================================================

/**
 * Pulls the plain values out of an array parameter. The item field is named after the parameter it
 * belongs to (`valueLst`, `value2Mtx`, ...) so read whatever single field the item carries.
 */
export function numberList(items is array) returns array
{
    var values = [];
    for (var item in items)
    {
        for (var entry in item)
            values = append(values, entry.value);
    }
    return values;
}

/** Pulls the plain strings out of an array parameter, whatever its item field is called. */
export function textList(items is array) returns array
{
    var values = [];
    for (var item in items)
    {
        for (var entry in item)
            values = append(values, entry.value);
    }
    return values;
}

function requireValues(values is array)
{
    if (size(values) == 0)
        throw regenError("Add at least one value to the list.");
}

export function sortAscending(values is array) returns array
{
    return sort(values, function(a, b)
        {
            return a < b ? -1 : (a > b ? 1 : 0);
        });
}

export function sortDescending(values is array) returns array
{
    return reverse(sortAscending(values));
}

export function productOf(values is array)
{
    requireValues(values);
    var result = values[0];
    for (var i = 1; i < size(values); i += 1)
        result *= values[i];
    return result;
}

export function medianOf(values is array)
{
    requireValues(values);
    const sorted = sortAscending(values);
    const count = size(sorted);
    if (count % 2 == 1)
        return sorted[floor(count / 2)];
    return (sorted[count / 2 - 1] + sorted[count / 2]) / 2;
}

export function modeOf(values is array)
{
    requireValues(values);
    var bestValue = values[0];
    var bestCount = 0;
    for (var candidate in values)
    {
        var count = 0;
        for (var other in values)
        {
            if (other == candidate)
                count += 1;
        }
        if (count > bestCount)
        {
            bestCount = count;
            bestValue = candidate;
        }
    }
    return bestValue;
}

export function varianceOf(values is array, isSample is boolean)
{
    requireValues(values);
    const count = size(values);
    if (isSample && count < 2)
        throw regenError("Sample variance needs at least two values.");
    const mean = sum(values) / count;
    var total = (values[0] - values[0]) * (values[0] - values[0]);
    for (var value in values)
        total += (value - mean) * (value - mean);
    return total / (isSample ? count - 1 : count);
}

export function standardDeviationOf(values is array, isSample is boolean)
{
    return sqrt(varianceOf(values, isSample));
}

export function rootMeanSquareOf(values is array)
{
    requireValues(values);
    var total = values[0] * values[0] * 0;
    for (var value in values)
        total += value * value;
    return sqrt(total / size(values));
}

export function geometricMeanOf(values is array) returns number
{
    requireValues(values);
    var total = 0;
    for (var value in values)
    {
        if (value <= 0)
            throw regenError("Geometric mean needs values greater than zero.");
        total += log(value);
    }
    return exp(total / size(values));
}

export function harmonicMeanOf(values is array) returns number
{
    requireValues(values);
    var total = 0;
    for (var value in values)
    {
        if (value == 0)
            throw regenError("Harmonic mean cannot include zero.");
        total += 1 / value;
    }
    return size(values) / total;
}

/** Linear interpolated percentile, where `percent` runs 0 to 100. */
export function percentileOf(values is array, percent is number)
{
    requireValues(values);
    const sorted = sortAscending(values);
    const count = size(sorted);
    if (count == 1)
        return sorted[0];
    const position = clamp(percent, 0, 100) / 100 * (count - 1);
    const lowerIndex = floor(position);
    const upperIndex = ceil(position);
    if (lowerIndex == upperIndex)
        return sorted[lowerIndex];
    return interpolate(sorted[lowerIndex], sorted[upperIndex], position - lowerIndex);
}

export function cumulativeSumOf(values is array) returns array
{
    requireValues(values);
    var running = values[0] * 0;
    var out = [];
    for (var value in values)
    {
        running += value;
        out = append(out, running);
    }
    return out;
}

export function differencesOf(values is array) returns array
{
    var out = [];
    for (var i = 1; i < size(values); i += 1)
        out = append(out, values[i] - values[i - 1]);
    return out;
}

export function normalizeList(values is array) returns array
{
    requireValues(values);
    const lowest = min(values);
    const highest = max(values);
    if (highest == lowest)
        return makeArray(size(values), 0);
    var out = [];
    for (var value in values)
        out = append(out, (value - lowest) / (highest - lowest));
    return out;
}

export function scaleList(values is array, factor is number) returns array
{
    var out = [];
    for (var value in values)
        out = append(out, value * factor);
    return out;
}

export function offsetList(values is array, amount) returns array
{
    var out = [];
    for (var value in values)
        out = append(out, value + amount);
    return out;
}

export function roundList(values is array, decimals is number) returns array
{
    var out = [];
    for (var value in values)
        out = append(out, roundToPrecision(value, round(decimals)));
    return out;
}

export function clampList(values is array, lowest, highest) returns array
{
    var out = [];
    for (var value in values)
        out = append(out, clamp(value, lowest, highest));
    return out;
}

export function weightedAverage(values is array, weights is array)
{
    requireValues(values);
    if (size(values) != size(weights))
        throw regenError("Values and weights must be the same length.");
    var weightTotal = 0;
    var total = values[0] * 0;
    for (var i = 0; i < size(values); i += 1)
    {
        total += values[i] * weights[i];
        weightTotal += weights[i];
    }
    if (weightTotal == 0)
        throw regenError("Weights add up to zero.");
    return total / weightTotal;
}

export function dotProductOfLists(first is array, second is array)
{
    if (size(first) != size(second))
        throw regenError("Both lists must be the same length.");
    if (size(first) == 0)
        return 0;
    var total = first[0] * second[0] * 0;
    for (var i = 0; i < size(first); i += 1)
        total += first[i] * second[i];
    return total;
}

export function linspace(from is number, to is number, count is number) returns array
{
    const n = round(count);
    if (n < 1)
        throw regenError("Count must be 1 or more.");
    if (n == 1)
        return [from];
    var out = [];
    for (var i = 0; i < n; i += 1)
        out = append(out, from + (to - from) * i / (n - 1));
    return out;
}

export function rangeByStep(from is number, to is number, step is number) returns array
{
    if (step == 0)
        throw regenError("Step cannot be zero.");
    var out = [];
    if (step > 0)
    {
        for (var value = from; value <= to + step * 1e-9; value += step)
            out = append(out, value);
    }
    else
    {
        for (var value = from; value >= to + step * 1e-9; value += step)
            out = append(out, value);
    }
    return out;
}

export function repeatList(values is array, times is number) returns array
{
    var out = [];
    for (var i = 0; i < round(times); i += 1)
        out = concatenateArrays([out, values]);
    return out;
}

export function listToText(values is array, separator is string, decimals is number) returns string
{
    var parts = [];
    for (var value in values)
        parts = append(parts, value is number ? formatNumber(value, decimals) : toString(value));
    return join(parts, separator);
}

// ===========================================================================================
//  MATRIX HELPERS  (row major flat lists so they fit in a feature dialog)
// ===========================================================================================

function toRows(values is array, columns is number) returns array
{
    const columnCount = round(columns);
    if (columnCount < 1)
        throw regenError("Column count must be 1 or more.");
    if (size(values) % columnCount != 0)
        throw regenError("The value count is not a multiple of the column count.");
    var rows = [];
    for (var i = 0; i < size(values); i += columnCount)
        rows = append(rows, subArray(values, i, i + columnCount));
    return rows;
}

export function matrixDeterminant(values is array, columns is number) returns number
{
    const rows = toRows(values, columns);
    if (size(rows) != round(columns))
        throw regenError("Determinant needs a square matrix.");
    return determinant(matrix(rows));
}

export function matrixInverse(values is array, columns is number) returns array
{
    const rows = toRows(values, columns);
    if (size(rows) != round(columns))
        throw regenError("Inverse needs a square matrix.");
    const inverted = inverse(matrix(rows));
    var out = [];
    for (var r = 0; r < round(columns); r += 1)
    {
        for (var c = 0; c < round(columns); c += 1)
            out = append(out, inverted[r][c]);
    }
    return out;
}

export function matrixTranspose(values is array, columns is number) returns array
{
    const rows = toRows(values, columns);
    const rowCount = size(rows);
    const columnCount = round(columns);
    var out = [];
    for (var c = 0; c < columnCount; c += 1)
    {
        for (var r = 0; r < rowCount; r += 1)
            out = append(out, rows[r][c]);
    }
    return out;
}

export function matrixMultiply(first is array, firstColumns is number, second is array, secondColumns is number) returns array
{
    const a = toRows(first, firstColumns);
    const b = toRows(second, secondColumns);
    if (round(firstColumns) != size(b))
        throw regenError("Columns of A must equal rows of B.");
    const product = matrix(a) * matrix(b);
    var out = [];
    for (var r = 0; r < size(a); r += 1)
    {
        for (var c = 0; c < round(secondColumns); c += 1)
            out = append(out, product[r][c]);
    }
    return out;
}

/** Solves `A x = b` for x. `values` is A in row major order, `rightHandSide` is b. */
export function solveLinearSystem(values is array, rightHandSide is array) returns array
{
    const unknowns = size(rightHandSide);
    const rows = toRows(values, unknowns);
    if (size(rows) != unknowns)
        throw regenError("Matrix A must be square and match the length of b.");
    const solution = inverse(matrix(rows)) * vector(rightHandSide);
    var out = [];
    for (var i = 0; i < unknowns; i += 1)
        out = append(out, solution[i]);
    return out;
}

// ===========================================================================================
//  VECTOR HELPERS
// ===========================================================================================

export function toPlainArray(input) returns array
{
    var out = [];
    for (var component in input)
        out = append(out, component);
    return out;
}

export function rotateVectorAboutAxis(toRotate is Vector, axis is Vector, angle is ValueWithUnits) returns Vector
{
    const unitAxis = normalize(axis);
    return toRotate * cos(angle) + cross(unitAxis, toRotate) * sin(angle) + unitAxis * dot(unitAxis, toRotate) * (1 - cos(angle));
}

// ===========================================================================================
//  DETERMINISTIC RANDOM AND HASHING
// ===========================================================================================

const RANDOM_MODULUS = 2147483647;

function seedState(seed is number) returns number
{
    var state = abs(round(seed)) % RANDOM_MODULUS;
    if (state == 0)
        state = 1;
    return state;
}

function nextRandomState(state is number) returns number
{
    return (16807 * state) % RANDOM_MODULUS;
}

/** `count` deterministic pseudo random numbers in [0, 1) from a seed (Park-Miller). */
export function randomSequence(seed is number, count is number) returns array
{
    var state = seedState(seed);
    var out = [];
    for (var i = 0; i < round(count); i += 1)
    {
        state = nextRandomState(state);
        out = append(out, (state - 1) / (RANDOM_MODULUS - 1));
    }
    return out;
}

export function randomReal(seed is number, lowest is number, highest is number) returns number
{
    return interpolate(lowest, highest, randomSequence(seed, 1)[0]);
}

export function randomInteger(seed is number, lowest is number, highest is number) returns number
{
    const low = round(lowest);
    const high = round(highest);
    if (high < low)
        throw regenError("The high end must not be below the low end.");
    return low + floor(randomSequence(seed, 1)[0] * (high - low + 1));
}

export function shuffleList(values is array, seed is number) returns array
{
    var out = values;
    var state = seedState(seed);
    for (var i = size(out) - 1; i > 0; i -= 1)
    {
        state = nextRandomState(state);
        const j = floor((state - 1) / (RANDOM_MODULUS - 1) * (i + 1));
        const held = out[i];
        out[i] = out[j];
        out[j] = held;
    }
    return out;
}

/** Stable djb2 style hash of a string, returned as a non negative number. */
export function hashString(text is string) returns number
{
    var hash = 5381;
    for (var character in splitIntoCharacters(text))
        hash = (hash * 33 + charToCode(character)) % RANDOM_MODULUS;
    return hash;
}

// ===========================================================================================
//  JSON, PRETTY PRINT AND BASE 64 STYLE SERIALIZATION
// ===========================================================================================

function jsonScalar(value) returns string
{
    return "" ~ value;
}

function jsonScalar(value is string) returns string
{
    return "\"" ~ (value as string) ~ "\"";
}

function jsonScalar(value is ValueWithUnits) returns string
{
    var result = "\"" ~ value.value;
    for (var unit in value.unit)
    {
        result = result ~ " " ~ unit.key;
        if (unit.value != 1)
            result = result ~ "^" ~ unit.value;
    }
    return result ~ "\"";
}

export function toJsonText(value) returns string
{
    if (value is array)
    {
        var result = "[";
        var isFirst = true;
        for (var element in value)
        {
            result = result ~ (isFirst ? "" : ",") ~ toJsonText(element);
            isFirst = false;
        }
        return result ~ "]";
    }
    if (value is map)
    {
        var result = "{";
        var isFirst = true;
        for (var entry in value)
        {
            result = result ~ (isFirst ? "" : ",") ~ toJsonText(entry.key) ~ ":" ~ toJsonText(entry.value);
            isFirst = false;
        }
        return result ~ "}";
    }
    return jsonScalar(value);
}

export function prettyPrintText(value, indent is string) returns string
{
    var result = "";
    const nextIndent = indent ~ "  ";
    if (value is map)
    {
        result = "{\n";
        var index = 0;
        const count = size(value);
        for (var entry in value)
        {
            result = result ~ nextIndent ~ prettyPrintText(entry.key, nextIndent) ~ " : " ~
                prettyPrintText(entry.value, nextIndent) ~ (index < count - 1 ? "," : "") ~ "\n";
            index += 1;
        }
        result = result ~ indent ~ "}";
    }
    else if (value is array)
    {
        result = "[\n";
        const count = size(value);
        for (var index, element in value)
            result = result ~ nextIndent ~ prettyPrintText(element, nextIndent) ~ (index < count - 1 ? "," : "") ~ "\n";
        result = result ~ indent ~ "]";
    }
    else
    {
        result = toString(value);
    }
    return result;
}

function byteFromChar(character is string) returns number
{
    const index = indexOf(ASCII_TABLE, character);
    if (index == -1)
        return 0;
    return index + 32;
}

function charFromByte(byteValue is number) returns string
{
    if (byteValue < 32 || byteValue > 126)
        return "?";
    return ASCII_CHARS[byteValue - 32];
}

/** Encodes text as a continuous string of two digit numbers (Michael Pascoe's string serializer). */
export function textToDigitCode(text is string) returns string
{
    var output = "";
    const characters = splitIntoCharacters(text);
    const count = size(characters);

    for (var i = 0; i < count; i += 3)
    {
        const byte1 = byteFromChar(characters[i]);
        const byte2 = (i + 1 < count) ? byteFromChar(characters[i + 1]) : 0;
        const byte3 = (i + 2 < count) ? byteFromChar(characters[i + 2]) : 0;

        const buffer = (byte1 * 65536) + (byte2 * 256) + byte3;

        var enc1 = floor(buffer / 262144) % 64;
        var enc2 = floor(buffer / 4096) % 64;
        var enc3 = floor(buffer / 64) % 64;
        var enc4 = buffer % 64;

        if (i + 1 >= count)
        {
            enc3 = 64;
            enc4 = 64;
        }
        else if (i + 2 >= count)
        {
            enc4 = 64;
        }

        output = output ~ zeroPad(enc1, 2) ~ zeroPad(enc2, 2) ~ zeroPad(enc3, 2) ~ zeroPad(enc4, 2);
    }
    return output;
}

/** Decodes the two digit number string produced by `textToDigitCode`. */
export function digitCodeToText(code is string) returns string
{
    var output = "";
    const characters = splitIntoCharacters(code);
    const count = size(characters);

    for (var i = 0; i < count; i += 8)
    {
        const s1 = (i + 1 < count) ? (characters[i] ~ characters[i + 1]) : "64";
        const s2 = (i + 3 < count) ? (characters[i + 2] ~ characters[i + 3]) : "64";
        const s3 = (i + 5 < count) ? (characters[i + 4] ~ characters[i + 5]) : "64";
        const s4 = (i + 7 < count) ? (characters[i + 6] ~ characters[i + 7]) : "64";

        const n1 = stringToNumber(s1);
        const n2 = stringToNumber(s2);
        const n3 = stringToNumber(s3);
        const n4 = stringToNumber(s4);

        const buffer = ((n1 == 64 ? 0 : n1) * 262144) + ((n2 == 64 ? 0 : n2) * 4096) +
            ((n3 == 64 ? 0 : n3) * 64) + (n4 == 64 ? 0 : n4);

        output = output ~ charFromByte(floor(buffer / 65536) % 256);
        if (n3 != 64)
            output = output ~ charFromByte(floor(buffer / 256) % 256);
        if (n4 != 64)
            output = output ~ charFromByte(buffer % 256);
    }
    return output;
}

// ===========================================================================================
//  COLOR
// ===========================================================================================

const HEX_DIGITS = "0123456789ABCDEF";
const HEX_CHARS = splitIntoCharacters(HEX_DIGITS);

/** Red, green and blue in 0 to 255 to a six character hex string. */
export function rgbToHex(red is number, green is number, blue is number) returns string
{
    const r = round(clamp(red, 0, 255));
    const g = round(clamp(green, 0, 255));
    const b = round(clamp(blue, 0, 255));
    return HEX_CHARS[floor(r / 16)] ~ HEX_CHARS[r % 16] ~
        HEX_CHARS[floor(g / 16)] ~ HEX_CHARS[g % 16] ~
        HEX_CHARS[floor(b / 16)] ~ HEX_CHARS[b % 16];
}

/** Hex string (with or without a leading #) to `{ "red", "green", "blue" }` in 0 to 255. */
export function hexToRgb(hex is string) returns map
{
    var body = toUpperCase(trimString(hex));
    if (startsWith(body, "#"))
        body = substring(body, 1);
    if (startsWith(body, "0X"))
        body = substring(body, 2);

    var characters = splitIntoCharacters(body);
    if (size(characters) == 3)
        characters = [characters[0], characters[0], characters[1], characters[1], characters[2], characters[2]];
    if (size(characters) != 6)
        throw regenError("A hex color needs 3 or 6 hex digits, for example FF8800.");

    var channels = [];
    for (var i = 0; i < 6; i += 2)
    {
        const high = indexOf(HEX_DIGITS, characters[i]);
        const low = indexOf(HEX_DIGITS, characters[i + 1]);
        if (high == -1 || low == -1)
            throw regenError("'" ~ body ~ "' is not a hex color.");
        channels = append(channels, high * 16 + low);
    }
    return { "red" : channels[0], "green" : channels[1], "blue" : channels[2] };
}

/** Hue 0 to 360, saturation and value 0 to 1, to `{ "red", "green", "blue" }` in 0 to 255. */
export function hsvToRgb(hue is number, saturation is number, value is number) returns map
{
    const h = (hue % 360 + 360) % 360;
    const s = clamp(saturation, 0, 1);
    const v = clamp(value, 0, 1);

    const chroma = v * s;
    const sector = h / 60;
    const secondary = chroma * (1 - abs((sector % 2) - 1));
    const offset = v - chroma;

    var rgb = [0, 0, 0];
    if (sector < 1)
        rgb = [chroma, secondary, 0];
    else if (sector < 2)
        rgb = [secondary, chroma, 0];
    else if (sector < 3)
        rgb = [0, chroma, secondary];
    else if (sector < 4)
        rgb = [0, secondary, chroma];
    else if (sector < 5)
        rgb = [secondary, 0, chroma];
    else
        rgb = [chroma, 0, secondary];

    return {
            "red" : round((rgb[0] + offset) * 255),
            "green" : round((rgb[1] + offset) * 255),
            "blue" : round((rgb[2] + offset) * 255)
        };
}

/** Red, green and blue in 0 to 255 to `{ "hue", "saturation", "value" }`. */
export function rgbToHsv(red is number, green is number, blue is number) returns map
{
    const r = clamp(red, 0, 255) / 255;
    const g = clamp(green, 0, 255) / 255;
    const b = clamp(blue, 0, 255) / 255;

    const highest = max([r, g, b]);
    const lowest = min([r, g, b]);
    const chroma = highest - lowest;

    var hue = 0;
    if (chroma > 0)
    {
        if (highest == r)
            hue = 60 * (((g - b) / chroma) % 6);
        else if (highest == g)
            hue = 60 * ((b - r) / chroma + 2);
        else
            hue = 60 * ((r - g) / chroma + 4);
    }
    if (hue < 0)
        hue += 360;

    return {
            "hue" : hue,
            "saturation" : highest == 0 ? 0 : chroma / highest,
            "value" : highest
        };
}

/** Hue 0 to 360, saturation and lightness 0 to 1, to `{ "red", "green", "blue" }` in 0 to 255. */
export function hslToRgb(hue is number, saturation is number, lightness is number) returns map
{
    const s = clamp(saturation, 0, 1);
    const l = clamp(lightness, 0, 1);
    const value = l + s * min(l, 1 - l);
    const newSaturation = value == 0 ? 0 : 2 * (1 - l / value);
    return hsvToRgb(hue, newSaturation, value);
}

/** Red, green and blue in 0 to 255 to `{ "hue", "saturation", "lightness" }`. */
export function rgbToHsl(red is number, green is number, blue is number) returns map
{
    const r = clamp(red, 0, 255) / 255;
    const g = clamp(green, 0, 255) / 255;
    const b = clamp(blue, 0, 255) / 255;

    const highest = max([r, g, b]);
    const lowest = min([r, g, b]);
    const chroma = highest - lowest;
    const lightness = (highest + lowest) / 2;

    var hue = 0;
    if (chroma > 0)
    {
        if (highest == r)
            hue = 60 * (((g - b) / chroma) % 6);
        else if (highest == g)
            hue = 60 * ((b - r) / chroma + 2);
        else
            hue = 60 * ((r - g) / chroma + 4);
    }
    if (hue < 0)
        hue += 360;

    const saturation = (lightness == 0 || lightness == 1) ? 0 : chroma / (1 - abs(2 * lightness - 1));
    return { "hue" : hue, "saturation" : saturation, "lightness" : lightness };
}

/** Blends two hex colors. `fraction` 0 returns the first color, 1 returns the second. */
export function blendHexColors(firstHex is string, secondHex is string, fraction is number) returns string
{
    const a = hexToRgb(firstHex);
    const b = hexToRgb(secondHex);
    const f = clamp(fraction, 0, 1);
    return rgbToHex(interpolate(a.red, b.red, f), interpolate(a.green, b.green, f), interpolate(a.blue, b.blue, f));
}

/** Three stop gradient in hex. `fraction` 0 is the first color, 0.5 the middle, 1 the last. */
export function hexGradient(firstHex is string, middleHex is string, lastHex is string, fraction is number) returns string
{
    const f = clamp(fraction, 0, 1);
    if (f <= 0.5)
        return blendHexColors(firstHex, middleHex, f * 2);
    return blendHexColors(middleHex, lastHex, (f - 0.5) * 2);
}

/** Relative luminance of a hex color, 0 (black) to 1 (white), per WCAG. */
export function hexLuminance(hex is string) returns number
{
    const rgb = hexToRgb(hex);
    var channels = [];
    for (var raw in [rgb.red, rgb.green, rgb.blue])
    {
        const normalized = raw / 255;
        channels = append(channels, normalized <= 0.03928 ? normalized / 12.92 : ((normalized + 0.055) / 1.055) ^ 2.4);
    }
    return 0.2126 * channels[0] + 0.7152 * channels[1] + 0.0722 * channels[2];
}

/** WCAG contrast ratio between two hex colors, 1 to 21. */
export function hexContrastRatio(firstHex is string, secondHex is string) returns number
{
    const first = hexLuminance(firstHex) + 0.05;
    const second = hexLuminance(secondHex) + 0.05;
    return max(first, second) / min(first, second);
}

// ===========================================================================================
//  UNITS, FRACTIONS AND FORMATTING
// ===========================================================================================

export enum LengthUnit
{
    annotation { "Name" : "mm" }
    MILLIMETER,
    annotation { "Name" : "cm" }
    CENTIMETER,
    annotation { "Name" : "m" }
    METER,
    annotation { "Name" : "in" }
    INCH,
    annotation { "Name" : "ft" }
    FOOT,
    annotation { "Name" : "yd" }
    YARD
}

export const LENGTH_UNIT_VALUE = {
        LengthUnit.MILLIMETER : millimeter,
        LengthUnit.CENTIMETER : centimeter,
        LengthUnit.METER : meter,
        LengthUnit.INCH : inch,
        LengthUnit.FOOT : foot,
        LengthUnit.YARD : yard
    };

export const LENGTH_UNIT_TEXT = {
        LengthUnit.MILLIMETER : "mm",
        LengthUnit.CENTIMETER : "cm",
        LengthUnit.METER : "m",
        LengthUnit.INCH : "in",
        LengthUnit.FOOT : "ft",
        LengthUnit.YARD : "yd"
    };

export enum UnitFamily
{
    annotation { "Name" : "Length" }
    LENGTH,
    annotation { "Name" : "Area" }
    AREA,
    annotation { "Name" : "Volume" }
    VOLUME,
    annotation { "Name" : "Mass" }
    MASS,
    annotation { "Name" : "Force" }
    FORCE,
    annotation { "Name" : "Pressure" }
    PRESSURE,
    annotation { "Name" : "Torque" }
    TORQUE,
    annotation { "Name" : "Energy" }
    ENERGY,
    annotation { "Name" : "Power" }
    POWER,
    annotation { "Name" : "Speed" }
    SPEED,
    annotation { "Name" : "Density" }
    DENSITY,
    annotation { "Name" : "Angle" }
    ANGLE,
    annotation { "Name" : "Temperature" }
    TEMPERATURE
}

/**
 * Conversion factors to the family base unit. Temperature is handled separately because it has
 * offsets as well as scale.
 */
export const UNIT_FACTORS = {
        UnitFamily.LENGTH : {
            "mm" : 0.001, "cm" : 0.01, "m" : 1, "km" : 1000,
            "in" : 0.0254, "ft" : 0.3048, "yd" : 0.9144, "mi" : 1609.344, "thou" : 0.0000254
        },
        UnitFamily.AREA : {
            "mm^2" : 1e-6, "cm^2" : 1e-4, "m^2" : 1, "in^2" : 0.00064516,
            "ft^2" : 0.09290304, "yd^2" : 0.83612736, "acre" : 4046.8564224, "hectare" : 10000
        },
        UnitFamily.VOLUME : {
            "mm^3" : 1e-9, "cm^3" : 1e-6, "m^3" : 1, "liter" : 0.001, "ml" : 1e-6,
            "in^3" : 1.6387064e-5, "ft^3" : 0.028316846592, "gal (US)" : 0.003785411784,
            "gal (UK)" : 0.00454609, "qt (US)" : 0.000946352946, "fl oz (US)" : 2.95735295625e-5
        },
        UnitFamily.MASS : {
            "g" : 0.001, "kg" : 1, "tonne" : 1000, "oz" : 0.028349523125,
            "lb" : 0.45359237, "ton (US)" : 907.18474, "slug" : 14.5939029372
        },
        UnitFamily.FORCE : {
            "N" : 1, "kN" : 1000, "lbf" : 4.4482216152605, "kgf" : 9.80665, "dyne" : 1e-5, "ozf" : 0.27801385
        },
        UnitFamily.PRESSURE : {
            "Pa" : 1, "kPa" : 1000, "MPa" : 1e6, "GPa" : 1e9, "bar" : 1e5,
            "psi" : 6894.757293168361, "ksi" : 6894757.293168361, "atm" : 101325, "torr" : 133.322368421
        },
        UnitFamily.TORQUE : {
            "N*m" : 1, "N*mm" : 0.001, "kN*m" : 1000,
            "in*lbf" : 0.1129848290276167, "ft*lbf" : 1.3558179483314004, "in*ozf" : 0.00706155183333
        },
        UnitFamily.ENERGY : {
            "J" : 1, "kJ" : 1000, "Wh" : 3600, "kWh" : 3.6e6,
            "cal" : 4.184, "kcal" : 4184, "BTU" : 1055.05585262, "ft*lbf" : 1.3558179483314004
        },
        UnitFamily.POWER : {
            "W" : 1, "kW" : 1000, "hp" : 745.6998715822702, "hp (metric)" : 735.49875,
            "BTU/hr" : 0.29307107017, "ft*lbf/s" : 1.3558179483314004
        },
        UnitFamily.SPEED : {
            "m/s" : 1, "mm/s" : 0.001, "km/h" : 0.27777777777778, "ft/s" : 0.3048,
            "ft/min" : 0.00508, "in/s" : 0.0254, "in/min" : 0.000423333333333, "mph" : 0.44704, "knot" : 0.51444444444
        },
        UnitFamily.DENSITY : {
            "kg/m^3" : 1, "g/cm^3" : 1000, "kg/l" : 1000,
            "lb/in^3" : 27679.904710203, "lb/ft^3" : 16.018463373960142
        },
        UnitFamily.ANGLE : {
            "deg" : 1, "rad" : 57.29577951308232, "grad" : 0.9, "turn" : 360,
            "arcmin" : 0.016666666666667, "arcsec" : 0.00027777777777778
        },
        UnitFamily.TEMPERATURE : {
            "C" : 1, "F" : 1, "K" : 1, "R" : 1
        }
    };

function temperatureToCelsius(value is number, unitName is string) returns number
{
    if (unitName == "C")
        return value;
    if (unitName == "F")
        return (value - 32) * 5 / 9;
    if (unitName == "K")
        return value - 273.15;
    if (unitName == "R")
        return (value - 491.67) * 5 / 9;
    throw regenError("Unknown temperature unit '" ~ unitName ~ "'.");
}

function celsiusToTemperature(value is number, unitName is string) returns number
{
    if (unitName == "C")
        return value;
    if (unitName == "F")
        return value * 9 / 5 + 32;
    if (unitName == "K")
        return value + 273.15;
    if (unitName == "R")
        return (value + 273.15) * 9 / 5;
    throw regenError("Unknown temperature unit '" ~ unitName ~ "'.");
}

/** Converts a plain number between two units of the same family. */
export function convertUnits(value is number, family is UnitFamily, fromUnit is string, toUnit is string) returns number
{
    const table = UNIT_FACTORS[family];
    const from = trimString(fromUnit);
    const to = trimString(toUnit);

    if (family == UnitFamily.TEMPERATURE)
        return celsiusToTemperature(temperatureToCelsius(value, toUpperCase(from)), toUpperCase(to));

    const fromFactor = table[from];
    const toFactor = table[to];
    if (fromFactor == undefined)
        throw regenError("Unknown unit '" ~ from ~ "'. Options: " ~ join(keys(table), ", "));
    if (toFactor == undefined)
        throw regenError("Unknown unit '" ~ to ~ "'. Options: " ~ join(keys(table), ", "));
    return value * fromFactor / toFactor;
}

export enum RoundingDirection
{
    annotation { "Name" : "Nearest" }
    NEAREST,
    annotation { "Name" : "Up" }
    UP,
    annotation { "Name" : "Down" }
    DOWN
}

export function applyRounding(value, increment, direction is RoundingDirection)
{
    if (increment <= increment * 0)
        return value;
    if (direction == RoundingDirection.UP)
        return ceil(value / increment) * increment;
    if (direction == RoundingDirection.DOWN)
        return floor(value / increment) * increment;
    return round(value / increment) * increment;
}

/**
 * Formats a length as inches and a reduced fraction, for example `3 5/16`.
 * Adapted from Michael Pascoe's Decimal to fraction feature.
 */
export function lengthToFractionalInches(value is ValueWithUnits, increment is ValueWithUnits, direction is RoundingDirection) returns string
{
    const rounded = applyRounding(value, increment, direction);
    const isNegative = rounded < 0 * meter;
    const magnitude = abs(rounded);

    var wholeNumber = floor((magnitude + 1e-11 * meter) / inch);
    var remainder = magnitude / inch - wholeNumber;
    var denominator = 1;

    for (var i = 0; i < 10; i += 1)
    {
        if (abs(remainder - round(remainder)) < 1e-9)
            break;
        remainder *= 2;
        denominator *= 2;
    }

    var numerator = round(remainder);
    if (numerator >= denominator && denominator > 1)
    {
        wholeNumber += floor(numerator / denominator);
        numerator = numerator % denominator;
    }

    const sign = isNegative ? "-" : "";
    if (numerator == 0 || denominator == 1)
        return sign ~ toString(round(wholeNumber));

    const divisor = greatestCommonDivisor(numerator, denominator);
    const fractionText = toString(round(numerator / divisor)) ~ "/" ~ toString(round(denominator / divisor));

    if (wholeNumber == 0)
        return sign ~ fractionText;
    return sign ~ toString(round(wholeNumber)) ~ " " ~ fractionText;
}

/** Parses `1 3/8`, `3/8`, `1.375` or `1-3/8` as inches and returns a length. */
export function fractionalInchesToLength(text is string) returns ValueWithUnits
{
    var body = trimString(replaceLiteral(replaceLiteral(text, "\"", ""), "in", ""));

    var isNegative = false;
    if (startsWith(body, "-"))
    {
        isNegative = true;
        body = trimString(substring(body, 1));
    }

    // A hyphen between the whole number and the fraction, as in 1-3/8, is just a separator.
    body = trimString(replaceLiteral(body, "-", " "));
    if (body == "")
        throw regenError("Nothing to parse.");

    var total = 0;
    for (var piece in splitByRegexp(body, "[ ]+"))
    {
        if (piece == "")
            continue;
        const slash = indexOf(piece, "/");
        if (slash == -1)
            total += stringToNumber(piece);
        else
        {
            const numerator = stringToNumber(substring(piece, 0, slash));
            const denominator = stringToNumber(substring(piece, slash + 1));
            if (denominator == 0)
                throw regenError("Fraction with a zero denominator.");
            total += numerator / denominator;
        }
    }
    return (isNegative ? -total : total) * inch;
}

/** Formats a length as feet, inches and a fraction, for example `5' 3 1/2"`. */
export function lengthToFeetInches(value is ValueWithUnits, increment is ValueWithUnits, direction is RoundingDirection) returns string
{
    const rounded = applyRounding(value, increment, direction);
    const sign = rounded < 0 * meter ? "-" : "";
    const magnitude = abs(rounded);
    const feetPart = floor((magnitude + 1e-11 * meter) / foot);
    const inchesPart = magnitude - feetPart * foot;
    const inchesText = lengthToFractionalInches(inchesPart, increment, RoundingDirection.NEAREST);

    if (feetPart == 0)
        return sign ~ inchesText ~ "\"";
    return sign ~ toString(round(feetPart)) ~ "' " ~ inchesText ~ "\"";
}

/** Parses `5' 3 1/2"` and returns a length. */
export function feetInchesToLength(text is string) returns ValueWithUnits
{
    var body = trimString(text);
    var isNegative = false;
    if (startsWith(body, "-"))
    {
        isNegative = true;
        body = trimString(substring(body, 1));
    }

    var total = 0 * inch;
    const footMark = indexOf(body, "'");
    if (footMark != -1)
    {
        total += stringToNumber(trimString(substring(body, 0, footMark))) * foot;
        body = trimString(substring(body, footMark + 1));
    }
    body = trimString(replaceLiteral(body, "\"", ""));
    if (body != "")
        total += fractionalInchesToLength(body);

    return isNegative ? -total : total;
}

/** Formats a length in the chosen unit with a unit suffix, for example `25.40 mm`. */
export function lengthToText(value is ValueWithUnits, unit is LengthUnit, decimals is number, withSuffix is boolean) returns string
{
    const numeric = value / LENGTH_UNIT_VALUE[unit];
    const text = formatNumber(numeric, decimals);
    return withSuffix ? (text ~ " " ~ LENGTH_UNIT_TEXT[unit]) : text;
}

// ===========================================================================================
//  CATEGORY
// ===========================================================================================

export enum FunctionCategory
{
    annotation { "Name" : "Math" }
    MATH,
    annotation { "Name" : "Trigonometry" }
    TRIGONOMETRY,
    annotation { "Name" : "Geometry" }
    GEOMETRY,
    annotation { "Name" : "Vectors and points" }
    VECTOR,
    annotation { "Name" : "Lists and statistics" }
    LIST,
    annotation { "Name" : "Matrix" }
    MATRIX,
    annotation { "Name" : "Text" }
    TEXT,
    annotation { "Name" : "Units and formatting" }
    UNITS,
    annotation { "Name" : "Mechanical" }
    MECHANICAL,
    annotation { "Name" : "Sheet metal" }
    SHEET_METAL,
    annotation { "Name" : "Machining" }
    MACHINING,
    annotation { "Name" : "Color" }
    COLOR,
    annotation { "Name" : "Logic" }
    LOGIC,
    annotation { "Name" : "Random and encoding" }
    RANDOM
}

// ===========================================================================================
//  MATH
// ===========================================================================================

export enum MathFunction
{
    annotation { "Name" : "Absolute value" }
    ABSOLUTE_VALUE,
    annotation { "Name" : "Negate" }
    NEGATE,
    annotation { "Name" : "Sign" }
    SIGN,
    annotation { "Name" : "Square root" }
    SQUARE_ROOT,
    annotation { "Name" : "Cube root" }
    CUBE_ROOT,
    annotation { "Name" : "Square" }
    SQUARE,
    annotation { "Name" : "Cube" }
    CUBE,
    annotation { "Name" : "Reciprocal" }
    RECIPROCAL,
    annotation { "Name" : "e to the x" }
    EXPONENTIAL,
    annotation { "Name" : "2 to the x" }
    EXPONENTIAL_2,
    annotation { "Name" : "10 to the x" }
    EXPONENTIAL_10,
    annotation { "Name" : "Natural log" }
    NATURAL_LOG,
    annotation { "Name" : "Log base 10" }
    LOG_10,
    annotation { "Name" : "Log base 2" }
    LOG_2,
    annotation { "Name" : "Log to any base" }
    LOG_BASE,
    annotation { "Name" : "Hyperbolic sine" }
    SINH,
    annotation { "Name" : "Hyperbolic cosine" }
    COSH,
    annotation { "Name" : "Hyperbolic tangent" }
    TANH,
    annotation { "Name" : "Inverse hyperbolic sine" }
    ASINH,
    annotation { "Name" : "Inverse hyperbolic cosine" }
    ACOSH,
    annotation { "Name" : "Inverse hyperbolic tangent" }
    ATANH,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT,
    annotation { "Name" : "Multiply" }
    MULTIPLY,
    annotation { "Name" : "Divide" }
    DIVIDE,
    annotation { "Name" : "Remainder" }
    MODULO,
    annotation { "Name" : "Integer divide" }
    INTEGER_DIVIDE,
    annotation { "Name" : "Power" }
    POWER,
    annotation { "Name" : "Nth root" }
    NTH_ROOT,
    annotation { "Name" : "Hypotenuse" }
    HYPOTENUSE,
    annotation { "Name" : "Minimum of two" }
    MINIMUM,
    annotation { "Name" : "Maximum of two" }
    MAXIMUM,
    annotation { "Name" : "Average of two" }
    AVERAGE_OF_TWO,
    annotation { "Name" : "Absolute difference" }
    ABSOLUTE_DIFFERENCE,
    annotation { "Name" : "Percent of" }
    PERCENT_OF,
    annotation { "Name" : "Percent ratio" }
    PERCENT_RATIO,
    annotation { "Name" : "Percent change" }
    PERCENT_CHANGE,
    annotation { "Name" : "Greatest common divisor" }
    GREATEST_COMMON_DIVISOR,
    annotation { "Name" : "Least common multiple" }
    LEAST_COMMON_MULTIPLE,
    annotation { "Name" : "Combinations n choose k" }
    COMBINATIONS,
    annotation { "Name" : "Permutations n pick k" }
    PERMUTATIONS,
    annotation { "Name" : "Floor" }
    FLOOR,
    annotation { "Name" : "Ceiling" }
    CEILING,
    annotation { "Name" : "Round" }
    ROUND_VALUE,
    annotation { "Name" : "Truncate" }
    TRUNCATE,
    annotation { "Name" : "Fractional part" }
    FRACTIONAL_PART,
    annotation { "Name" : "Round to decimals" }
    ROUND_TO_DECIMALS,
    annotation { "Name" : "Round to multiple" }
    ROUND_TO_MULTIPLE,
    annotation { "Name" : "Round down to multiple" }
    FLOOR_TO_MULTIPLE,
    annotation { "Name" : "Round up to multiple" }
    CEIL_TO_MULTIPLE,
    annotation { "Name" : "Clamp" }
    CLAMP_VALUE,
    annotation { "Name" : "Interpolate" }
    INTERPOLATE,
    annotation { "Name" : "Inverse interpolate" }
    INVERSE_INTERPOLATE,
    annotation { "Name" : "Remap range" }
    REMAP,
    annotation { "Name" : "Factorial" }
    FACTORIAL,
    annotation { "Name" : "Fibonacci" }
    FIBONACCI,
    annotation { "Name" : "Prime factors" }
    PRIME_FACTORS,
    annotation { "Name" : "Pi" }
    PI_CONSTANT,
    annotation { "Name" : "Tau (2 pi)" }
    TAU_CONSTANT,
    annotation { "Name" : "e" }
    EULERS_NUMBER,
    annotation { "Name" : "Golden ratio" }
    GOLDEN_RATIO,
    annotation { "Name" : "Square root of 2" }
    ROOT_2,
    annotation { "Name" : "Square root of 3" }
    ROOT_3
}

export const MATH_IMPLEMENTATION = {
        MathFunction.ABSOLUTE_VALUE : function(d)
        {
            return abs(d.x);
        },
        MathFunction.NEGATE : function(d)
        {
            return -d.x;
        },
        MathFunction.SIGN : function(d)
        {
            return signOf(d.x);
        },
        MathFunction.SQUARE_ROOT : function(d)
        {
            return sqrt(d.x);
        },
        MathFunction.CUBE_ROOT : function(d)
        {
            return cubeRoot(d.x);
        },
        MathFunction.SQUARE : function(d)
        {
            return d.x * d.x;
        },
        MathFunction.CUBE : function(d)
        {
            return d.x * d.x * d.x;
        },
        MathFunction.RECIPROCAL : function(d)
        {
            return 1 / d.x;
        },
        MathFunction.EXPONENTIAL : function(d)
        {
            return exp(d.x);
        },
        MathFunction.EXPONENTIAL_2 : function(d)
        {
            return exp2(d.x);
        },
        MathFunction.EXPONENTIAL_10 : function(d)
        {
            return 10 ^ d.x;
        },
        MathFunction.NATURAL_LOG : function(d)
        {
            return log(d.x);
        },
        MathFunction.LOG_10 : function(d)
        {
            return log10(d.x);
        },
        MathFunction.LOG_2 : function(d)
        {
            return logBase(d.x, 2);
        },
        MathFunction.LOG_BASE : function(d)
        {
            return logBase(d.x, d.y);
        },
        MathFunction.SINH : function(d)
        {
            return sinh(d.x);
        },
        MathFunction.COSH : function(d)
        {
            return cosh(d.x);
        },
        MathFunction.TANH : function(d)
        {
            return tanh(d.x);
        },
        MathFunction.ASINH : function(d)
        {
            return asinh(d.x);
        },
        MathFunction.ACOSH : function(d)
        {
            return acosh(d.x);
        },
        MathFunction.ATANH : function(d)
        {
            return atanh(d.x);
        },
        MathFunction.ADD : function(d)
        {
            return d.x + d.y;
        },
        MathFunction.SUBTRACT : function(d)
        {
            return d.x - d.y;
        },
        MathFunction.MULTIPLY : function(d)
        {
            return d.x * d.y;
        },
        MathFunction.DIVIDE : function(d)
        {
            return d.x / d.y;
        },
        MathFunction.MODULO : function(d)
        {
            return d.x % d.y;
        },
        MathFunction.INTEGER_DIVIDE : function(d)
        {
            return floor(d.x / d.y);
        },
        MathFunction.POWER : function(d)
        {
            return d.x ^ d.y;
        },
        MathFunction.NTH_ROOT : function(d)
        {
            return d.y == 3 ? cubeRoot(d.x) : d.x ^ (1 / d.y);
        },
        MathFunction.HYPOTENUSE : function(d)
        {
            return hypot(d.x, d.y);
        },
        MathFunction.MINIMUM : function(d)
        {
            return min(d.x, d.y);
        },
        MathFunction.MAXIMUM : function(d)
        {
            return max(d.x, d.y);
        },
        MathFunction.AVERAGE_OF_TWO : function(d)
        {
            return (d.x + d.y) / 2;
        },
        MathFunction.ABSOLUTE_DIFFERENCE : function(d)
        {
            return abs(d.x - d.y);
        },
        MathFunction.PERCENT_OF : function(d)
        {
            return d.x / 100 * d.y;
        },
        MathFunction.PERCENT_RATIO : function(d)
        {
            return d.x / d.y * 100;
        },
        MathFunction.PERCENT_CHANGE : function(d)
        {
            return (d.y - d.x) / d.x * 100;
        },
        MathFunction.GREATEST_COMMON_DIVISOR : function(d)
        {
            return greatestCommonDivisor(d.x, d.y);
        },
        MathFunction.LEAST_COMMON_MULTIPLE : function(d)
        {
            return leastCommonMultiple(d.x, d.y);
        },
        MathFunction.COMBINATIONS : function(d)
        {
            return combinations(d.x, d.y);
        },
        MathFunction.PERMUTATIONS : function(d)
        {
            return permutations(d.x, d.y);
        },
        MathFunction.FLOOR : function(d)
        {
            return floor(d.x);
        },
        MathFunction.CEILING : function(d)
        {
            return ceil(d.x);
        },
        MathFunction.ROUND_VALUE : function(d)
        {
            return round(d.x);
        },
        MathFunction.TRUNCATE : function(d)
        {
            return truncateToward0(d.x);
        },
        MathFunction.FRACTIONAL_PART : function(d)
        {
            return fractionalPart(d.x);
        },
        MathFunction.ROUND_TO_DECIMALS : function(d)
        {
            return roundToPrecision(d.x, d.n);
        },
        MathFunction.ROUND_TO_MULTIPLE : function(d)
        {
            return round(d.x, d.y);
        },
        MathFunction.FLOOR_TO_MULTIPLE : function(d)
        {
            return floor(d.x, d.y);
        },
        MathFunction.CEIL_TO_MULTIPLE : function(d)
        {
            return ceil(d.x, d.y);
        },
        MathFunction.CLAMP_VALUE : function(d)
        {
            return clamp(d.x, d.y, d.z);
        },
        MathFunction.INTERPOLATE : function(d)
        {
            return interpolate(d.x, d.y, d.z);
        },
        MathFunction.INVERSE_INTERPOLATE : function(d)
        {
            return inverseInterpolate(d.x, d.y, d.z);
        },
        MathFunction.REMAP : function(d)
        {
            return remapRange(d.x, d.y, d.z, d.w, d.v);
        },
        MathFunction.FACTORIAL : function(d)
        {
            return factorial(d.n);
        },
        MathFunction.FIBONACCI : function(d)
        {
            return fibonacciNumber(d.n);
        },
        MathFunction.PRIME_FACTORS : function(d)
        {
            return primeFactorsOf(d.n);
        },
        MathFunction.PI_CONSTANT : function(d)
        {
            return PI;
        },
        MathFunction.TAU_CONSTANT : function(d)
        {
            return 2 * PI;
        },
        MathFunction.EULERS_NUMBER : function(d)
        {
            return exp(1);
        },
        MathFunction.GOLDEN_RATIO : function(d)
        {
            return (1 + sqrt(5)) / 2;
        },
        MathFunction.ROOT_2 : function(d)
        {
            return sqrt(2);
        },
        MathFunction.ROOT_3 : function(d)
        {
            return sqrt(3);
        }
    };

/** Which input slots each math function needs. */
export const MATH_SLOTS = {
        MathFunction.ABSOLUTE_VALUE : ["x"],
        MathFunction.NEGATE : ["x"],
        MathFunction.SIGN : ["x"],
        MathFunction.SQUARE_ROOT : ["x"],
        MathFunction.CUBE_ROOT : ["x"],
        MathFunction.SQUARE : ["x"],
        MathFunction.CUBE : ["x"],
        MathFunction.RECIPROCAL : ["x"],
        MathFunction.EXPONENTIAL : ["x"],
        MathFunction.EXPONENTIAL_2 : ["x"],
        MathFunction.EXPONENTIAL_10 : ["x"],
        MathFunction.NATURAL_LOG : ["x"],
        MathFunction.LOG_10 : ["x"],
        MathFunction.LOG_2 : ["x"],
        MathFunction.LOG_BASE : ["x", "y"],
        MathFunction.SINH : ["x"],
        MathFunction.COSH : ["x"],
        MathFunction.TANH : ["x"],
        MathFunction.ASINH : ["x"],
        MathFunction.ACOSH : ["x"],
        MathFunction.ATANH : ["x"],
        MathFunction.ADD : ["x", "y"],
        MathFunction.SUBTRACT : ["x", "y"],
        MathFunction.MULTIPLY : ["x", "y"],
        MathFunction.DIVIDE : ["x", "y"],
        MathFunction.MODULO : ["x", "y"],
        MathFunction.INTEGER_DIVIDE : ["x", "y"],
        MathFunction.POWER : ["x", "y"],
        MathFunction.NTH_ROOT : ["x", "y"],
        MathFunction.HYPOTENUSE : ["x", "y"],
        MathFunction.MINIMUM : ["x", "y"],
        MathFunction.MAXIMUM : ["x", "y"],
        MathFunction.AVERAGE_OF_TWO : ["x", "y"],
        MathFunction.ABSOLUTE_DIFFERENCE : ["x", "y"],
        MathFunction.PERCENT_OF : ["x", "y"],
        MathFunction.PERCENT_RATIO : ["x", "y"],
        MathFunction.PERCENT_CHANGE : ["x", "y"],
        MathFunction.GREATEST_COMMON_DIVISOR : ["x", "y"],
        MathFunction.LEAST_COMMON_MULTIPLE : ["x", "y"],
        MathFunction.COMBINATIONS : ["x", "y"],
        MathFunction.PERMUTATIONS : ["x", "y"],
        MathFunction.FLOOR : ["x"],
        MathFunction.CEILING : ["x"],
        MathFunction.ROUND_VALUE : ["x"],
        MathFunction.TRUNCATE : ["x"],
        MathFunction.FRACTIONAL_PART : ["x"],
        MathFunction.ROUND_TO_DECIMALS : ["x", "n"],
        MathFunction.ROUND_TO_MULTIPLE : ["x", "y"],
        MathFunction.FLOOR_TO_MULTIPLE : ["x", "y"],
        MathFunction.CEIL_TO_MULTIPLE : ["x", "y"],
        MathFunction.CLAMP_VALUE : ["x", "y", "z"],
        MathFunction.INTERPOLATE : ["x", "y", "z"],
        MathFunction.INVERSE_INTERPOLATE : ["x", "y", "z"],
        MathFunction.REMAP : ["x", "y", "z", "w", "v"],
        MathFunction.FACTORIAL : ["n"],
        MathFunction.FIBONACCI : ["n"],
        MathFunction.PRIME_FACTORS : ["n"],
        MathFunction.PI_CONSTANT : [],
        MathFunction.TAU_CONSTANT : [],
        MathFunction.EULERS_NUMBER : [],
        MathFunction.GOLDEN_RATIO : [],
        MathFunction.ROOT_2 : [],
        MathFunction.ROOT_3 : []
    };

// ===========================================================================================
//  TRIGONOMETRY
// ===========================================================================================

export enum TrigFunction
{
    annotation { "Name" : "Sine" }
    SINE,
    annotation { "Name" : "Cosine" }
    COSINE,
    annotation { "Name" : "Tangent" }
    TANGENT,
    annotation { "Name" : "Cosecant" }
    COSECANT,
    annotation { "Name" : "Secant" }
    SECANT,
    annotation { "Name" : "Cotangent" }
    COTANGENT,
    annotation { "Name" : "Arc sine" }
    ARC_SINE,
    annotation { "Name" : "Arc cosine" }
    ARC_COSINE,
    annotation { "Name" : "Arc tangent" }
    ARC_TANGENT,
    annotation { "Name" : "Arc tangent of y over x" }
    ARC_TANGENT_2,
    annotation { "Name" : "Degrees to radians" }
    DEGREES_TO_RADIANS,
    annotation { "Name" : "Radians to degrees" }
    RADIANS_TO_DEGREES,
    annotation { "Name" : "Angle to number of degrees" }
    ANGLE_TO_DEGREES,
    annotation { "Name" : "Angle to number of radians" }
    ANGLE_TO_RADIANS,
    annotation { "Name" : "Normalize angle to 0 to 360" }
    NORMALIZE_360,
    annotation { "Name" : "Normalize angle to -180 to 180" }
    NORMALIZE_180,
    annotation { "Name" : "Complement angle" }
    COMPLEMENT,
    annotation { "Name" : "Supplement angle" }
    SUPPLEMENT,
    annotation { "Name" : "Right triangle hypotenuse from legs" }
    RIGHT_HYPOTENUSE,
    annotation { "Name" : "Right triangle leg from hypotenuse and leg" }
    RIGHT_LEG,
    annotation { "Name" : "Right triangle angle from opposite and adjacent" }
    RIGHT_ANGLE_FROM_LEGS,
    annotation { "Name" : "Right triangle opposite from hypotenuse and angle" }
    RIGHT_OPPOSITE,
    annotation { "Name" : "Right triangle adjacent from hypotenuse and angle" }
    RIGHT_ADJACENT,
    annotation { "Name" : "Law of cosines, third side" }
    LAW_OF_COSINES_SIDE,
    annotation { "Name" : "Law of cosines, angle from three sides" }
    LAW_OF_COSINES_ANGLE,
    annotation { "Name" : "Law of sines, side" }
    LAW_OF_SINES_SIDE,
    annotation { "Name" : "Law of sines, angle" }
    LAW_OF_SINES_ANGLE,
    annotation { "Name" : "Triangle area from two sides and the angle between" }
    TRIANGLE_AREA_SAS,
    annotation { "Name" : "Slope (rise over run) to angle" }
    SLOPE_TO_ANGLE,
    annotation { "Name" : "Angle to slope (rise over run)" }
    ANGLE_TO_SLOPE,
    annotation { "Name" : "Angle to percent grade" }
    ANGLE_TO_GRADE,
    annotation { "Name" : "Percent grade to angle" }
    GRADE_TO_ANGLE,
    annotation { "Name" : "Is angle between" }
    IS_ANGLE_BETWEEN
}

export const TRIG_IMPLEMENTATION = {
        TrigFunction.SINE : function(d)
        {
            return sin(d.theta);
        },
        TrigFunction.COSINE : function(d)
        {
            return cos(d.theta);
        },
        TrigFunction.TANGENT : function(d)
        {
            return tan(d.theta);
        },
        TrigFunction.COSECANT : function(d)
        {
            return 1 / sin(d.theta);
        },
        TrigFunction.SECANT : function(d)
        {
            return 1 / cos(d.theta);
        },
        TrigFunction.COTANGENT : function(d)
        {
            return 1 / tan(d.theta);
        },
        TrigFunction.ARC_SINE : function(d)
        {
            return asin(d.x);
        },
        TrigFunction.ARC_COSINE : function(d)
        {
            return acos(d.x);
        },
        TrigFunction.ARC_TANGENT : function(d)
        {
            return atan(d.x);
        },
        TrigFunction.ARC_TANGENT_2 : function(d)
        {
            return atan2(d.x, d.y);
        },
        TrigFunction.DEGREES_TO_RADIANS : function(d)
        {
            return d.x * PI / 180;
        },
        TrigFunction.RADIANS_TO_DEGREES : function(d)
        {
            return d.x * 180 / PI;
        },
        TrigFunction.ANGLE_TO_DEGREES : function(d)
        {
            return d.theta / degree;
        },
        TrigFunction.ANGLE_TO_RADIANS : function(d)
        {
            return d.theta / radian;
        },
        TrigFunction.NORMALIZE_360 : function(d)
        {
            return normalizeAngle360(d.theta);
        },
        TrigFunction.NORMALIZE_180 : function(d)
        {
            return normalizeAngle180(d.theta);
        },
        TrigFunction.COMPLEMENT : function(d)
        {
            return 90 * degree - d.theta;
        },
        TrigFunction.SUPPLEMENT : function(d)
        {
            return 180 * degree - d.theta;
        },
        TrigFunction.RIGHT_HYPOTENUSE : function(d)
        {
            return hypot(d.a, d.b);
        },
        TrigFunction.RIGHT_LEG : function(d)
        {
            return sqrt(d.a * d.a - d.b * d.b);
        },
        TrigFunction.RIGHT_ANGLE_FROM_LEGS : function(d)
        {
            return atan2(d.a, d.b);
        },
        TrigFunction.RIGHT_OPPOSITE : function(d)
        {
            return d.a * sin(d.theta);
        },
        TrigFunction.RIGHT_ADJACENT : function(d)
        {
            return d.a * cos(d.theta);
        },
        TrigFunction.LAW_OF_COSINES_SIDE : function(d)
        {
            return sqrt(d.a * d.a + d.b * d.b - 2 * d.a * d.b * cos(d.theta));
        },
        TrigFunction.LAW_OF_COSINES_ANGLE : function(d)
        {
            return acos(clamp((d.a * d.a + d.b * d.b - d.c * d.c) / (2 * d.a * d.b), -1, 1));
        },
        TrigFunction.LAW_OF_SINES_SIDE : function(d)
        {
            return d.a * sin(d.phi) / sin(d.theta);
        },
        TrigFunction.LAW_OF_SINES_ANGLE : function(d)
        {
            return asin(clamp(d.b * sin(d.theta) / d.a, -1, 1));
        },
        TrigFunction.TRIANGLE_AREA_SAS : function(d)
        {
            return 0.5 * d.a * d.b * sin(d.theta);
        },
        TrigFunction.SLOPE_TO_ANGLE : function(d)
        {
            return atan2(d.x, d.y);
        },
        TrigFunction.ANGLE_TO_SLOPE : function(d)
        {
            return tan(d.theta);
        },
        TrigFunction.ANGLE_TO_GRADE : function(d)
        {
            return tan(d.theta) * 100;
        },
        TrigFunction.GRADE_TO_ANGLE : function(d)
        {
            return atan(d.x / 100);
        },
        TrigFunction.IS_ANGLE_BETWEEN : function(d)
        {
            return isAngleBetween(d.theta, d.phi, d.psi);
        }
    };

export const TRIG_SLOTS = {
        TrigFunction.SINE : ["theta"],
        TrigFunction.COSINE : ["theta"],
        TrigFunction.TANGENT : ["theta"],
        TrigFunction.COSECANT : ["theta"],
        TrigFunction.SECANT : ["theta"],
        TrigFunction.COTANGENT : ["theta"],
        TrigFunction.ARC_SINE : ["x"],
        TrigFunction.ARC_COSINE : ["x"],
        TrigFunction.ARC_TANGENT : ["x"],
        TrigFunction.ARC_TANGENT_2 : ["x", "y"],
        TrigFunction.DEGREES_TO_RADIANS : ["x"],
        TrigFunction.RADIANS_TO_DEGREES : ["x"],
        TrigFunction.ANGLE_TO_DEGREES : ["theta"],
        TrigFunction.ANGLE_TO_RADIANS : ["theta"],
        TrigFunction.NORMALIZE_360 : ["theta"],
        TrigFunction.NORMALIZE_180 : ["theta"],
        TrigFunction.COMPLEMENT : ["theta"],
        TrigFunction.SUPPLEMENT : ["theta"],
        TrigFunction.RIGHT_HYPOTENUSE : ["a", "b"],
        TrigFunction.RIGHT_LEG : ["a", "b"],
        TrigFunction.RIGHT_ANGLE_FROM_LEGS : ["a", "b"],
        TrigFunction.RIGHT_OPPOSITE : ["a", "theta"],
        TrigFunction.RIGHT_ADJACENT : ["a", "theta"],
        TrigFunction.LAW_OF_COSINES_SIDE : ["a", "b", "theta"],
        TrigFunction.LAW_OF_COSINES_ANGLE : ["a", "b", "c"],
        TrigFunction.LAW_OF_SINES_SIDE : ["a", "theta", "phi"],
        TrigFunction.LAW_OF_SINES_ANGLE : ["a", "b", "theta"],
        TrigFunction.TRIANGLE_AREA_SAS : ["a", "b", "theta"],
        TrigFunction.SLOPE_TO_ANGLE : ["x", "y"],
        TrigFunction.ANGLE_TO_SLOPE : ["theta"],
        TrigFunction.ANGLE_TO_GRADE : ["theta"],
        TrigFunction.GRADE_TO_ANGLE : ["x"],
        TrigFunction.IS_ANGLE_BETWEEN : ["theta", "phi", "psi"]
    };

// ===========================================================================================
//  GEOMETRY
// ===========================================================================================

export enum GeometryFunction
{
    annotation { "Name" : "Circle area from radius" }
    CIRCLE_AREA,
    annotation { "Name" : "Circle area from diameter" }
    CIRCLE_AREA_FROM_DIAMETER,
    annotation { "Name" : "Circle circumference from radius" }
    CIRCLE_CIRCUMFERENCE,
    annotation { "Name" : "Circle radius from area" }
    CIRCLE_RADIUS_FROM_AREA,
    annotation { "Name" : "Circle diameter from circumference" }
    CIRCLE_DIAMETER_FROM_CIRCUMFERENCE,
    annotation { "Name" : "Arc length from radius and angle" }
    ARC_LENGTH,
    annotation { "Name" : "Chord from radius and angle" }
    ARC_CHORD,
    annotation { "Name" : "Sagitta from radius and angle" }
    ARC_SAGITTA,
    annotation { "Name" : "Arc radius from chord and sagitta" }
    ARC_RADIUS_FROM_CHORD_SAGITTA,
    annotation { "Name" : "Arc angle from chord and radius" }
    ARC_ANGLE_FROM_CHORD_RADIUS,
    annotation { "Name" : "Sector area" }
    SECTOR_AREA,
    annotation { "Name" : "Segment area" }
    SEGMENT_AREA,
    annotation { "Name" : "Annulus area" }
    ANNULUS_AREA,
    annotation { "Name" : "Ellipse area" }
    ELLIPSE_AREA,
    annotation { "Name" : "Ellipse perimeter" }
    ELLIPSE_PERIMETER,
    annotation { "Name" : "Rectangle area" }
    RECTANGLE_AREA,
    annotation { "Name" : "Rectangle perimeter" }
    RECTANGLE_PERIMETER,
    annotation { "Name" : "Rectangle diagonal" }
    RECTANGLE_DIAGONAL,
    annotation { "Name" : "Square side from area" }
    SQUARE_SIDE_FROM_AREA,
    annotation { "Name" : "Square diagonal from side" }
    SQUARE_DIAGONAL,
    annotation { "Name" : "Triangle area from base and height" }
    TRIANGLE_AREA_BASE_HEIGHT,
    annotation { "Name" : "Triangle area from three sides" }
    TRIANGLE_AREA_HERON,
    annotation { "Name" : "Triangle perimeter" }
    TRIANGLE_PERIMETER,
    annotation { "Name" : "Triangle inradius" }
    TRIANGLE_INRADIUS,
    annotation { "Name" : "Triangle circumradius" }
    TRIANGLE_CIRCUMRADIUS,
    annotation { "Name" : "Equilateral triangle area" }
    EQUILATERAL_TRIANGLE_AREA,
    annotation { "Name" : "Trapezoid area" }
    TRAPEZOID_AREA,
    annotation { "Name" : "Regular polygon area" }
    POLYGON_AREA,
    annotation { "Name" : "Regular polygon perimeter" }
    POLYGON_PERIMETER,
    annotation { "Name" : "Regular polygon side from circumradius" }
    POLYGON_SIDE_FROM_CIRCUMRADIUS,
    annotation { "Name" : "Regular polygon circumradius from side" }
    POLYGON_CIRCUMRADIUS_FROM_SIDE,
    annotation { "Name" : "Regular polygon apothem from circumradius" }
    POLYGON_APOTHEM,
    annotation { "Name" : "Regular polygon circumradius from apothem" }
    POLYGON_CIRCUMRADIUS_FROM_APOTHEM,
    annotation { "Name" : "Regular polygon interior angle" }
    POLYGON_INTERIOR_ANGLE,
    annotation { "Name" : "Regular polygon exterior angle" }
    POLYGON_EXTERIOR_ANGLE,
    annotation { "Name" : "Hexagon across corners from across flats" }
    HEX_ACROSS_CORNERS,
    annotation { "Name" : "Hexagon across flats from across corners" }
    HEX_ACROSS_FLATS,
    annotation { "Name" : "Sphere volume" }
    SPHERE_VOLUME,
    annotation { "Name" : "Sphere surface area" }
    SPHERE_SURFACE_AREA,
    annotation { "Name" : "Sphere radius from volume" }
    SPHERE_RADIUS_FROM_VOLUME,
    annotation { "Name" : "Spherical cap volume" }
    SPHERE_CAP_VOLUME,
    annotation { "Name" : "Cylinder volume" }
    CYLINDER_VOLUME,
    annotation { "Name" : "Cylinder total surface area" }
    CYLINDER_SURFACE_AREA,
    annotation { "Name" : "Cylinder lateral area" }
    CYLINDER_LATERAL_AREA,
    annotation { "Name" : "Cone volume" }
    CONE_VOLUME,
    annotation { "Name" : "Cone slant height" }
    CONE_SLANT_HEIGHT,
    annotation { "Name" : "Cone lateral area" }
    CONE_LATERAL_AREA,
    annotation { "Name" : "Cone half angle" }
    CONE_HALF_ANGLE,
    annotation { "Name" : "Frustum volume" }
    FRUSTUM_VOLUME,
    annotation { "Name" : "Frustum slant height" }
    FRUSTUM_SLANT_HEIGHT,
    annotation { "Name" : "Pyramid volume" }
    PYRAMID_VOLUME,
    annotation { "Name" : "Box volume" }
    BOX_VOLUME,
    annotation { "Name" : "Box surface area" }
    BOX_SURFACE_AREA,
    annotation { "Name" : "Box diagonal" }
    BOX_DIAGONAL,
    annotation { "Name" : "Torus volume" }
    TORUS_VOLUME,
    annotation { "Name" : "Torus surface area" }
    TORUS_SURFACE_AREA,
    annotation { "Name" : "Tube volume" }
    TUBE_VOLUME,
    annotation { "Name" : "Tube wall cross section area" }
    TUBE_WALL_AREA,
    annotation { "Name" : "Helix length" }
    HELIX_LENGTH,
    annotation { "Name" : "Helix lead angle" }
    HELIX_LEAD_ANGLE,
    annotation { "Name" : "Spiral length" }
    SPIRAL_LENGTH,
    annotation { "Name" : "Taper angle from ratio 1 in x" }
    TAPER_ANGLE_FROM_RATIO,
    annotation { "Name" : "Taper ratio 1 in x from angle" }
    TAPER_RATIO_FROM_ANGLE,
    annotation { "Name" : "Draft offset from depth and angle" }
    DRAFT_OFFSET,
    annotation { "Name" : "Point on circle" }
    POINT_ON_CIRCLE,
    annotation { "Name" : "Bolt circle position" }
    BOLT_CIRCLE_POSITION
}

export const GEOMETRY_IMPLEMENTATION = {
        GeometryFunction.CIRCLE_AREA : function(d)
        {
            return PI * d.a * d.a;
        },
        GeometryFunction.CIRCLE_AREA_FROM_DIAMETER : function(d)
        {
            return PI * d.a * d.a / 4;
        },
        GeometryFunction.CIRCLE_CIRCUMFERENCE : function(d)
        {
            return 2 * PI * d.a;
        },
        GeometryFunction.CIRCLE_RADIUS_FROM_AREA : function(d)
        {
            return sqrt(d.areaA / PI);
        },
        GeometryFunction.CIRCLE_DIAMETER_FROM_CIRCUMFERENCE : function(d)
        {
            return d.a / PI;
        },
        GeometryFunction.ARC_LENGTH : function(d)
        {
            return d.a * (d.theta / radian);
        },
        GeometryFunction.ARC_CHORD : function(d)
        {
            return 2 * d.a * sin(d.theta / 2);
        },
        GeometryFunction.ARC_SAGITTA : function(d)
        {
            return d.a * (1 - cos(d.theta / 2));
        },
        GeometryFunction.ARC_RADIUS_FROM_CHORD_SAGITTA : function(d)
        {
            return (d.a * d.a / 4 + d.b * d.b) / (2 * d.b);
        },
        GeometryFunction.ARC_ANGLE_FROM_CHORD_RADIUS : function(d)
        {
            return 2 * asin(clamp(d.a / (2 * d.b), -1, 1));
        },
        GeometryFunction.SECTOR_AREA : function(d)
        {
            return 0.5 * d.a * d.a * (d.theta / radian);
        },
        GeometryFunction.SEGMENT_AREA : function(d)
        {
            return 0.5 * d.a * d.a * ((d.theta / radian) - sin(d.theta));
        },
        GeometryFunction.ANNULUS_AREA : function(d)
        {
            return PI * (d.a * d.a - d.b * d.b);
        },
        GeometryFunction.ELLIPSE_AREA : function(d)
        {
            return PI * d.a * d.b;
        },
        GeometryFunction.ELLIPSE_PERIMETER : function(d)
        {
            const h = ((d.a - d.b) / (d.a + d.b)) ^ 2;
            return PI * (d.a + d.b) * (1 + 3 * h / (10 + sqrt(4 - 3 * h)));
        },
        GeometryFunction.RECTANGLE_AREA : function(d)
        {
            return d.a * d.b;
        },
        GeometryFunction.RECTANGLE_PERIMETER : function(d)
        {
            return 2 * (d.a + d.b);
        },
        GeometryFunction.RECTANGLE_DIAGONAL : function(d)
        {
            return hypot(d.a, d.b);
        },
        GeometryFunction.SQUARE_SIDE_FROM_AREA : function(d)
        {
            return sqrt(d.areaA);
        },
        GeometryFunction.SQUARE_DIAGONAL : function(d)
        {
            return d.a * sqrt(2);
        },
        GeometryFunction.TRIANGLE_AREA_BASE_HEIGHT : function(d)
        {
            return 0.5 * d.a * d.b;
        },
        GeometryFunction.TRIANGLE_AREA_HERON : function(d)
        {
            const s = (d.a + d.b + d.c) / 2;
            const product = s * (s - d.a) * (s - d.b) * (s - d.c);
            if (product < 0 * product)
                throw regenError("Those three sides cannot form a triangle.");
            return sqrt(product);
        },
        GeometryFunction.TRIANGLE_PERIMETER : function(d)
        {
            return d.a + d.b + d.c;
        },
        GeometryFunction.TRIANGLE_INRADIUS : function(d)
        {
            const s = (d.a + d.b + d.c) / 2;
            return sqrt((s - d.a) * (s - d.b) * (s - d.c) / s);
        },
        GeometryFunction.TRIANGLE_CIRCUMRADIUS : function(d)
        {
            const s = (d.a + d.b + d.c) / 2;
            const product = s * (s - d.a) * (s - d.b) * (s - d.c);
            if (product <= 0 * product)
                throw regenError("Those three sides cannot form a triangle.");
            return d.a * d.b * d.c / (4 * sqrt(product));
        },
        GeometryFunction.EQUILATERAL_TRIANGLE_AREA : function(d)
        {
            return sqrt(3) / 4 * d.a * d.a;
        },
        GeometryFunction.TRAPEZOID_AREA : function(d)
        {
            return 0.5 * (d.a + d.b) * d.c;
        },
        GeometryFunction.POLYGON_AREA : function(d)
        {
            return 0.5 * d.n * d.a * d.a * sin(2 * PI / d.n * radian);
        },
        GeometryFunction.POLYGON_PERIMETER : function(d)
        {
            return d.n * d.a;
        },
        GeometryFunction.POLYGON_SIDE_FROM_CIRCUMRADIUS : function(d)
        {
            return 2 * d.a * sin(PI / d.n * radian);
        },
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_SIDE : function(d)
        {
            return d.a / (2 * sin(PI / d.n * radian));
        },
        GeometryFunction.POLYGON_APOTHEM : function(d)
        {
            return d.a * cos(PI / d.n * radian);
        },
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_APOTHEM : function(d)
        {
            return d.a / cos(PI / d.n * radian);
        },
        GeometryFunction.POLYGON_INTERIOR_ANGLE : function(d)
        {
            return (d.n - 2) * 180 / d.n * degree;
        },
        GeometryFunction.POLYGON_EXTERIOR_ANGLE : function(d)
        {
            return 360 / d.n * degree;
        },
        GeometryFunction.HEX_ACROSS_CORNERS : function(d)
        {
            return d.a * 2 / sqrt(3);
        },
        GeometryFunction.HEX_ACROSS_FLATS : function(d)
        {
            return d.a * sqrt(3) / 2;
        },
        GeometryFunction.SPHERE_VOLUME : function(d)
        {
            return 4 / 3 * PI * d.a * d.a * d.a;
        },
        GeometryFunction.SPHERE_SURFACE_AREA : function(d)
        {
            return 4 * PI * d.a * d.a;
        },
        GeometryFunction.SPHERE_RADIUS_FROM_VOLUME : function(d)
        {
            return cubeRoot(d.volumeA / cubicMeter * 3 / (4 * PI)) * meter;
        },
        GeometryFunction.SPHERE_CAP_VOLUME : function(d)
        {
            return PI * d.b * d.b * (3 * d.a - d.b) / 3;
        },
        GeometryFunction.CYLINDER_VOLUME : function(d)
        {
            return PI * d.a * d.a * d.b;
        },
        GeometryFunction.CYLINDER_SURFACE_AREA : function(d)
        {
            return 2 * PI * d.a * (d.a + d.b);
        },
        GeometryFunction.CYLINDER_LATERAL_AREA : function(d)
        {
            return 2 * PI * d.a * d.b;
        },
        GeometryFunction.CONE_VOLUME : function(d)
        {
            return PI * d.a * d.a * d.b / 3;
        },
        GeometryFunction.CONE_SLANT_HEIGHT : function(d)
        {
            return hypot(d.a, d.b);
        },
        GeometryFunction.CONE_LATERAL_AREA : function(d)
        {
            return PI * d.a * hypot(d.a, d.b);
        },
        GeometryFunction.CONE_HALF_ANGLE : function(d)
        {
            return atan2(d.a, d.b);
        },
        GeometryFunction.FRUSTUM_VOLUME : function(d)
        {
            return PI * d.c / 3 * (d.a * d.a + d.a * d.b + d.b * d.b);
        },
        GeometryFunction.FRUSTUM_SLANT_HEIGHT : function(d)
        {
            return hypot(d.a - d.b, d.c);
        },
        GeometryFunction.PYRAMID_VOLUME : function(d)
        {
            return d.a * d.b * d.c / 3;
        },
        GeometryFunction.BOX_VOLUME : function(d)
        {
            return d.a * d.b * d.c;
        },
        GeometryFunction.BOX_SURFACE_AREA : function(d)
        {
            return 2 * (d.a * d.b + d.b * d.c + d.a * d.c);
        },
        GeometryFunction.BOX_DIAGONAL : function(d)
        {
            return sqrt(d.a * d.a + d.b * d.b + d.c * d.c);
        },
        GeometryFunction.TORUS_VOLUME : function(d)
        {
            return 2 * PI * PI * d.a * d.b * d.b;
        },
        GeometryFunction.TORUS_SURFACE_AREA : function(d)
        {
            return 4 * PI * PI * d.a * d.b;
        },
        GeometryFunction.TUBE_VOLUME : function(d)
        {
            return PI / 4 * (d.a * d.a - d.b * d.b) * d.c;
        },
        GeometryFunction.TUBE_WALL_AREA : function(d)
        {
            return PI / 4 * (d.a * d.a - d.b * d.b);
        },
        GeometryFunction.HELIX_LENGTH : function(d)
        {
            return d.x * hypot(2 * PI * d.a, d.b);
        },
        GeometryFunction.HELIX_LEAD_ANGLE : function(d)
        {
            return atan2(d.b, 2 * PI * d.a);
        },
        GeometryFunction.SPIRAL_LENGTH : function(d)
        {
            const totalAngle = 2 * PI * d.x;
            const growth = d.b / (2 * PI);
            const startAngle = d.a / growth;
            const endAngle = startAngle + totalAngle;
            const term = function(angleValue)
                {
                    return growth / 2 * (angleValue * sqrt(1 + angleValue * angleValue) + log(angleValue + sqrt(1 + angleValue * angleValue)));
                };
            return term(endAngle) - term(startAngle);
        },
        GeometryFunction.TAPER_ANGLE_FROM_RATIO : function(d)
        {
            return atan(1 / d.x);
        },
        GeometryFunction.TAPER_RATIO_FROM_ANGLE : function(d)
        {
            return 1 / tan(d.theta);
        },
        GeometryFunction.DRAFT_OFFSET : function(d)
        {
            return d.a * tan(d.theta);
        },
        GeometryFunction.POINT_ON_CIRCLE : function(d)
        {
            return [d.a * cos(d.theta), d.a * sin(d.theta)];
        },
        GeometryFunction.BOLT_CIRCLE_POSITION : function(d)
        {
            const stepAngle = 360 / d.n * degree;
            const angleAt = d.theta + d.m * stepAngle;
            return [d.a / 2 * cos(angleAt), d.a / 2 * sin(angleAt)];
        }
    };

export const GEOMETRY_SLOTS = {
        GeometryFunction.CIRCLE_AREA : ["a"],
        GeometryFunction.CIRCLE_AREA_FROM_DIAMETER : ["a"],
        GeometryFunction.CIRCLE_CIRCUMFERENCE : ["a"],
        GeometryFunction.CIRCLE_RADIUS_FROM_AREA : ["areaA"],
        GeometryFunction.CIRCLE_DIAMETER_FROM_CIRCUMFERENCE : ["a"],
        GeometryFunction.ARC_LENGTH : ["a", "theta"],
        GeometryFunction.ARC_CHORD : ["a", "theta"],
        GeometryFunction.ARC_SAGITTA : ["a", "theta"],
        GeometryFunction.ARC_RADIUS_FROM_CHORD_SAGITTA : ["a", "b"],
        GeometryFunction.ARC_ANGLE_FROM_CHORD_RADIUS : ["a", "b"],
        GeometryFunction.SECTOR_AREA : ["a", "theta"],
        GeometryFunction.SEGMENT_AREA : ["a", "theta"],
        GeometryFunction.ANNULUS_AREA : ["a", "b"],
        GeometryFunction.ELLIPSE_AREA : ["a", "b"],
        GeometryFunction.ELLIPSE_PERIMETER : ["a", "b"],
        GeometryFunction.RECTANGLE_AREA : ["a", "b"],
        GeometryFunction.RECTANGLE_PERIMETER : ["a", "b"],
        GeometryFunction.RECTANGLE_DIAGONAL : ["a", "b"],
        GeometryFunction.SQUARE_SIDE_FROM_AREA : ["areaA"],
        GeometryFunction.SQUARE_DIAGONAL : ["a"],
        GeometryFunction.TRIANGLE_AREA_BASE_HEIGHT : ["a", "b"],
        GeometryFunction.TRIANGLE_AREA_HERON : ["a", "b", "c"],
        GeometryFunction.TRIANGLE_PERIMETER : ["a", "b", "c"],
        GeometryFunction.TRIANGLE_INRADIUS : ["a", "b", "c"],
        GeometryFunction.TRIANGLE_CIRCUMRADIUS : ["a", "b", "c"],
        GeometryFunction.EQUILATERAL_TRIANGLE_AREA : ["a"],
        GeometryFunction.TRAPEZOID_AREA : ["a", "b", "c"],
        GeometryFunction.POLYGON_AREA : ["n", "a"],
        GeometryFunction.POLYGON_PERIMETER : ["n", "a"],
        GeometryFunction.POLYGON_SIDE_FROM_CIRCUMRADIUS : ["n", "a"],
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_SIDE : ["n", "a"],
        GeometryFunction.POLYGON_APOTHEM : ["n", "a"],
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_APOTHEM : ["n", "a"],
        GeometryFunction.POLYGON_INTERIOR_ANGLE : ["n"],
        GeometryFunction.POLYGON_EXTERIOR_ANGLE : ["n"],
        GeometryFunction.HEX_ACROSS_CORNERS : ["a"],
        GeometryFunction.HEX_ACROSS_FLATS : ["a"],
        GeometryFunction.SPHERE_VOLUME : ["a"],
        GeometryFunction.SPHERE_SURFACE_AREA : ["a"],
        GeometryFunction.SPHERE_RADIUS_FROM_VOLUME : ["volumeA"],
        GeometryFunction.SPHERE_CAP_VOLUME : ["a", "b"],
        GeometryFunction.CYLINDER_VOLUME : ["a", "b"],
        GeometryFunction.CYLINDER_SURFACE_AREA : ["a", "b"],
        GeometryFunction.CYLINDER_LATERAL_AREA : ["a", "b"],
        GeometryFunction.CONE_VOLUME : ["a", "b"],
        GeometryFunction.CONE_SLANT_HEIGHT : ["a", "b"],
        GeometryFunction.CONE_LATERAL_AREA : ["a", "b"],
        GeometryFunction.CONE_HALF_ANGLE : ["a", "b"],
        GeometryFunction.FRUSTUM_VOLUME : ["a", "b", "c"],
        GeometryFunction.FRUSTUM_SLANT_HEIGHT : ["a", "b", "c"],
        GeometryFunction.PYRAMID_VOLUME : ["a", "b", "c"],
        GeometryFunction.BOX_VOLUME : ["a", "b", "c"],
        GeometryFunction.BOX_SURFACE_AREA : ["a", "b", "c"],
        GeometryFunction.BOX_DIAGONAL : ["a", "b", "c"],
        GeometryFunction.TORUS_VOLUME : ["a", "b"],
        GeometryFunction.TORUS_SURFACE_AREA : ["a", "b"],
        GeometryFunction.TUBE_VOLUME : ["a", "b", "c"],
        GeometryFunction.TUBE_WALL_AREA : ["a", "b"],
        GeometryFunction.HELIX_LENGTH : ["a", "b", "x"],
        GeometryFunction.HELIX_LEAD_ANGLE : ["a", "b"],
        GeometryFunction.SPIRAL_LENGTH : ["a", "b", "x"],
        GeometryFunction.TAPER_ANGLE_FROM_RATIO : ["x"],
        GeometryFunction.TAPER_RATIO_FROM_ANGLE : ["theta"],
        GeometryFunction.DRAFT_OFFSET : ["a", "theta"],
        GeometryFunction.POINT_ON_CIRCLE : ["a", "theta"],
        GeometryFunction.BOLT_CIRCLE_POSITION : ["a", "n", "m", "theta"]
    };

// ===========================================================================================
//  VECTORS AND POINTS
// ===========================================================================================

export enum VectorFunction
{
    annotation { "Name" : "Make a vector" }
    MAKE_VECTOR,
    annotation { "Name" : "Magnitude" }
    MAGNITUDE,
    annotation { "Name" : "Squared magnitude" }
    SQUARED_MAGNITUDE,
    annotation { "Name" : "Unit vector" }
    NORMALIZE_VECTOR,
    annotation { "Name" : "Dot product" }
    DOT_PRODUCT,
    annotation { "Name" : "Cross product" }
    CROSS_PRODUCT,
    annotation { "Name" : "Angle between vectors" }
    ANGLE_BETWEEN,
    annotation { "Name" : "Add vectors" }
    ADD_VECTORS,
    annotation { "Name" : "Subtract vectors" }
    SUBTRACT_VECTORS,
    annotation { "Name" : "Scale a vector" }
    SCALE_VECTOR,
    annotation { "Name" : "Project onto" }
    PROJECT_ONTO,
    annotation { "Name" : "Component perpendicular to" }
    PERPENDICULAR_COMPONENT,
    annotation { "Name" : "Any perpendicular vector" }
    PERPENDICULAR_VECTOR,
    annotation { "Name" : "Scalar triple product" }
    SCALAR_TRIPLE_PRODUCT,
    annotation { "Name" : "Are parallel" }
    ARE_PARALLEL,
    annotation { "Name" : "Are perpendicular" }
    ARE_PERPENDICULAR,
    annotation { "Name" : "Distance between points" }
    DISTANCE_BETWEEN,
    annotation { "Name" : "Midpoint" }
    MIDPOINT,
    annotation { "Name" : "Interpolate between points" }
    INTERPOLATE_POINTS,
    annotation { "Name" : "Rotate about an axis" }
    ROTATE_ABOUT_AXIS,
    annotation { "Name" : "Reflect across a plane" }
    REFLECT_ACROSS_PLANE,
    annotation { "Name" : "Triangle area from two edge vectors" }
    TRIANGLE_AREA_FROM_VECTORS,
    annotation { "Name" : "Cartesian to spherical" }
    CARTESIAN_TO_SPHERICAL,
    annotation { "Name" : "Spherical to cartesian" }
    SPHERICAL_TO_CARTESIAN,
    annotation { "Name" : "Cartesian to cylindrical" }
    CARTESIAN_TO_CYLINDRICAL,
    annotation { "Name" : "Cylindrical to cartesian" }
    CYLINDRICAL_TO_CARTESIAN,
    annotation { "Name" : "Cartesian to polar (2D)" }
    CARTESIAN_TO_POLAR,
    annotation { "Name" : "Polar to cartesian (2D)" }
    POLAR_TO_CARTESIAN,
    annotation { "Name" : "Vector to text" }
    VECTOR_TO_TEXT
}

function firstVector(d is map) returns Vector
{
    return vector(d.vx, d.vy, d.vz);
}

function secondVector(d is map) returns Vector
{
    return vector(d.ux, d.uy, d.uz);
}

function thirdVector(d is map) returns Vector
{
    return vector(d.wx, d.wy, d.wz);
}

export const VECTOR_IMPLEMENTATION = {
        VectorFunction.MAKE_VECTOR : function(d)
        {
            return [d.vx, d.vy, d.vz];
        },
        VectorFunction.MAGNITUDE : function(d)
        {
            return norm(firstVector(d));
        },
        VectorFunction.SQUARED_MAGNITUDE : function(d)
        {
            return squaredNorm(firstVector(d));
        },
        VectorFunction.NORMALIZE_VECTOR : function(d)
        {
            return toPlainArray(normalize(firstVector(d)));
        },
        VectorFunction.DOT_PRODUCT : function(d)
        {
            return dot(firstVector(d), secondVector(d));
        },
        VectorFunction.CROSS_PRODUCT : function(d)
        {
            return toPlainArray(cross(firstVector(d), secondVector(d)));
        },
        VectorFunction.ANGLE_BETWEEN : function(d)
        {
            return angleBetween(firstVector(d), secondVector(d));
        },
        VectorFunction.ADD_VECTORS : function(d)
        {
            return toPlainArray(firstVector(d) + secondVector(d));
        },
        VectorFunction.SUBTRACT_VECTORS : function(d)
        {
            return toPlainArray(firstVector(d) - secondVector(d));
        },
        VectorFunction.SCALE_VECTOR : function(d)
        {
            return toPlainArray(firstVector(d) * d.x);
        },
        VectorFunction.PROJECT_ONTO : function(d)
        {
            return toPlainArray(project(secondVector(d), firstVector(d)));
        },
        VectorFunction.PERPENDICULAR_COMPONENT : function(d)
        {
            return toPlainArray(firstVector(d) - project(secondVector(d), firstVector(d)));
        },
        VectorFunction.PERPENDICULAR_VECTOR : function(d)
        {
            return toPlainArray(perpendicularVector(firstVector(d)));
        },
        VectorFunction.SCALAR_TRIPLE_PRODUCT : function(d)
        {
            return scalarTripleProduct(firstVector(d), secondVector(d), thirdVector(d));
        },
        VectorFunction.ARE_PARALLEL : function(d)
        {
            return parallelVectors(firstVector(d), secondVector(d));
        },
        VectorFunction.ARE_PERPENDICULAR : function(d)
        {
            return perpendicularVectors(firstVector(d), secondVector(d));
        },
        VectorFunction.DISTANCE_BETWEEN : function(d)
        {
            return norm(secondVector(d) - firstVector(d));
        },
        VectorFunction.MIDPOINT : function(d)
        {
            return toPlainArray((firstVector(d) + secondVector(d)) / 2);
        },
        VectorFunction.INTERPOLATE_POINTS : function(d)
        {
            return toPlainArray(firstVector(d) + (secondVector(d) - firstVector(d)) * d.x);
        },
        VectorFunction.ROTATE_ABOUT_AXIS : function(d)
        {
            return toPlainArray(rotateVectorAboutAxis(firstVector(d), secondVector(d), d.theta));
        },
        VectorFunction.REFLECT_ACROSS_PLANE : function(d)
        {
            const normal = normalize(secondVector(d));
            const source = firstVector(d);
            return toPlainArray(source - normal * (2 * dot(source, normal)));
        },
        VectorFunction.TRIANGLE_AREA_FROM_VECTORS : function(d)
        {
            return norm(cross(firstVector(d), secondVector(d))) / 2;
        },
        VectorFunction.CARTESIAN_TO_SPHERICAL : function(d)
        {
            const radius = norm(firstVector(d));
            return {
                    "radius" : radius,
                    "polar" : radius == 0 ? 0 * degree : acos(clamp(d.vz / radius, -1, 1)),
                    "azimuth" : atan2(d.vy, d.vx)
                };
        },
        VectorFunction.SPHERICAL_TO_CARTESIAN : function(d)
        {
            return [
                    d.x * sin(d.theta) * cos(d.phi),
                    d.x * sin(d.theta) * sin(d.phi),
                    d.x * cos(d.theta)
                ];
        },
        VectorFunction.CARTESIAN_TO_CYLINDRICAL : function(d)
        {
            return {
                    "radius" : hypot(d.vx, d.vy),
                    "azimuth" : atan2(d.vy, d.vx),
                    "height" : d.vz
                };
        },
        VectorFunction.CYLINDRICAL_TO_CARTESIAN : function(d)
        {
            return [d.x * cos(d.theta), d.x * sin(d.theta), d.y];
        },
        VectorFunction.CARTESIAN_TO_POLAR : function(d)
        {
            return { "radius" : hypot(d.vx, d.vy), "angle" : atan2(d.vy, d.vx) };
        },
        VectorFunction.POLAR_TO_CARTESIAN : function(d)
        {
            return [d.x * cos(d.theta), d.x * sin(d.theta)];
        },
        VectorFunction.VECTOR_TO_TEXT : function(d)
        {
            return toString(firstVector(d));
        }
    };

export const VECTOR_SLOTS = {
        VectorFunction.MAKE_VECTOR : ["vector1"],
        VectorFunction.MAGNITUDE : ["vector1"],
        VectorFunction.SQUARED_MAGNITUDE : ["vector1"],
        VectorFunction.NORMALIZE_VECTOR : ["vector1"],
        VectorFunction.DOT_PRODUCT : ["vector1", "vector2"],
        VectorFunction.CROSS_PRODUCT : ["vector1", "vector2"],
        VectorFunction.ANGLE_BETWEEN : ["vector1", "vector2"],
        VectorFunction.ADD_VECTORS : ["vector1", "vector2"],
        VectorFunction.SUBTRACT_VECTORS : ["vector1", "vector2"],
        VectorFunction.SCALE_VECTOR : ["vector1", "x"],
        VectorFunction.PROJECT_ONTO : ["vector1", "vector2"],
        VectorFunction.PERPENDICULAR_COMPONENT : ["vector1", "vector2"],
        VectorFunction.PERPENDICULAR_VECTOR : ["vector1"],
        VectorFunction.SCALAR_TRIPLE_PRODUCT : ["vector1", "vector2", "vector3"],
        VectorFunction.ARE_PARALLEL : ["vector1", "vector2"],
        VectorFunction.ARE_PERPENDICULAR : ["vector1", "vector2"],
        VectorFunction.DISTANCE_BETWEEN : ["vector1", "vector2"],
        VectorFunction.MIDPOINT : ["vector1", "vector2"],
        VectorFunction.INTERPOLATE_POINTS : ["vector1", "vector2", "x"],
        VectorFunction.ROTATE_ABOUT_AXIS : ["vector1", "vector2", "theta"],
        VectorFunction.REFLECT_ACROSS_PLANE : ["vector1", "vector2"],
        VectorFunction.TRIANGLE_AREA_FROM_VECTORS : ["vector1", "vector2"],
        VectorFunction.CARTESIAN_TO_SPHERICAL : ["vector1"],
        VectorFunction.SPHERICAL_TO_CARTESIAN : ["x", "theta", "phi"],
        VectorFunction.CARTESIAN_TO_CYLINDRICAL : ["vector1"],
        VectorFunction.CYLINDRICAL_TO_CARTESIAN : ["x", "theta", "y"],
        VectorFunction.CARTESIAN_TO_POLAR : ["vector1"],
        VectorFunction.POLAR_TO_CARTESIAN : ["x", "theta"],
        VectorFunction.VECTOR_TO_TEXT : ["vector1"]
    };

// ===========================================================================================
//  LISTS AND STATISTICS
// ===========================================================================================

export enum ListFunction
{
    annotation { "Name" : "Count" }
    COUNT,
    annotation { "Name" : "Sum" }
    SUM_OF,
    annotation { "Name" : "Product" }
    PRODUCT_OF,
    annotation { "Name" : "Mean" }
    MEAN,
    annotation { "Name" : "Median" }
    MEDIAN,
    annotation { "Name" : "Mode" }
    MODE,
    annotation { "Name" : "Minimum" }
    MINIMUM_OF,
    annotation { "Name" : "Maximum" }
    MAXIMUM_OF,
    annotation { "Name" : "Range (max minus min)" }
    RANGE_SPAN,
    annotation { "Name" : "Index of minimum" }
    ARG_MINIMUM,
    annotation { "Name" : "Index of maximum" }
    ARG_MAXIMUM,
    annotation { "Name" : "Sample variance" }
    VARIANCE_SAMPLE,
    annotation { "Name" : "Population variance" }
    VARIANCE_POPULATION,
    annotation { "Name" : "Sample standard deviation" }
    STDEV_SAMPLE,
    annotation { "Name" : "Population standard deviation" }
    STDEV_POPULATION,
    annotation { "Name" : "Root mean square" }
    ROOT_MEAN_SQUARE,
    annotation { "Name" : "Geometric mean" }
    GEOMETRIC_MEAN,
    annotation { "Name" : "Harmonic mean" }
    HARMONIC_MEAN,
    annotation { "Name" : "Percentile" }
    PERCENTILE,
    annotation { "Name" : "Sort ascending" }
    SORT_ASCENDING,
    annotation { "Name" : "Sort descending" }
    SORT_DESCENDING,
    annotation { "Name" : "Reverse" }
    REVERSE_LIST,
    annotation { "Name" : "Remove duplicates" }
    DEDUPLICATE_LIST,
    annotation { "Name" : "Running total" }
    CUMULATIVE_SUM,
    annotation { "Name" : "Differences between neighbours" }
    DIFFERENCES,
    annotation { "Name" : "Normalize to 0 to 1" }
    NORMALIZE_LIST,
    annotation { "Name" : "Multiply every value" }
    SCALE_LIST,
    annotation { "Name" : "Add to every value" }
    OFFSET_LIST,
    annotation { "Name" : "Round every value" }
    ROUND_LIST,
    annotation { "Name" : "Clamp every value" }
    CLAMP_LIST,
    annotation { "Name" : "Element at index" }
    ELEMENT_AT,
    annotation { "Name" : "First element" }
    FIRST_ELEMENT,
    annotation { "Name" : "Last element" }
    LAST_ELEMENT,
    annotation { "Name" : "Sub list" }
    SUB_LIST,
    annotation { "Name" : "Rotate list" }
    ROTATE_LIST,
    annotation { "Name" : "Contains value" }
    CONTAINS_VALUE,
    annotation { "Name" : "Index of value" }
    INDEX_OF_VALUE,
    annotation { "Name" : "Join into text" }
    JOIN_TO_TEXT,
    annotation { "Name" : "Evenly spaced values" }
    LINSPACE,
    annotation { "Name" : "Values by step" }
    RANGE_BY_STEP,
    annotation { "Name" : "Repeat list" }
    REPEAT_LIST,
    annotation { "Name" : "Join two lists" }
    CONCATENATE_LISTS,
    annotation { "Name" : "Dot product of two lists" }
    DOT_LISTS,
    annotation { "Name" : "Weighted average" }
    WEIGHTED_AVERAGE,
    annotation { "Name" : "Shuffle" }
    SHUFFLE_LIST
}

export const LIST_IMPLEMENTATION = {
        ListFunction.COUNT : function(d)
        {
            return size(numberList(d.numbers));
        },
        ListFunction.SUM_OF : function(d)
        {
            return sum(numberList(d.numbers));
        },
        ListFunction.PRODUCT_OF : function(d)
        {
            return productOf(numberList(d.numbers));
        },
        ListFunction.MEAN : function(d)
        {
            return average(numberList(d.numbers));
        },
        ListFunction.MEDIAN : function(d)
        {
            return medianOf(numberList(d.numbers));
        },
        ListFunction.MODE : function(d)
        {
            return modeOf(numberList(d.numbers));
        },
        ListFunction.MINIMUM_OF : function(d)
        {
            return min(numberList(d.numbers));
        },
        ListFunction.MAXIMUM_OF : function(d)
        {
            return max(numberList(d.numbers));
        },
        ListFunction.RANGE_SPAN : function(d)
        {
            return max(numberList(d.numbers)) - min(numberList(d.numbers));
        },
        ListFunction.ARG_MINIMUM : function(d)
        {
            return argMin(numberList(d.numbers));
        },
        ListFunction.ARG_MAXIMUM : function(d)
        {
            return argMax(numberList(d.numbers));
        },
        ListFunction.VARIANCE_SAMPLE : function(d)
        {
            return varianceOf(numberList(d.numbers), true);
        },
        ListFunction.VARIANCE_POPULATION : function(d)
        {
            return varianceOf(numberList(d.numbers), false);
        },
        ListFunction.STDEV_SAMPLE : function(d)
        {
            return standardDeviationOf(numberList(d.numbers), true);
        },
        ListFunction.STDEV_POPULATION : function(d)
        {
            return standardDeviationOf(numberList(d.numbers), false);
        },
        ListFunction.ROOT_MEAN_SQUARE : function(d)
        {
            return rootMeanSquareOf(numberList(d.numbers));
        },
        ListFunction.GEOMETRIC_MEAN : function(d)
        {
            return geometricMeanOf(numberList(d.numbers));
        },
        ListFunction.HARMONIC_MEAN : function(d)
        {
            return harmonicMeanOf(numberList(d.numbers));
        },
        ListFunction.PERCENTILE : function(d)
        {
            return percentileOf(numberList(d.numbers), d.x);
        },
        ListFunction.SORT_ASCENDING : function(d)
        {
            return sortAscending(numberList(d.numbers));
        },
        ListFunction.SORT_DESCENDING : function(d)
        {
            return sortDescending(numberList(d.numbers));
        },
        ListFunction.REVERSE_LIST : function(d)
        {
            return reverse(numberList(d.numbers));
        },
        ListFunction.DEDUPLICATE_LIST : function(d)
        {
            return deduplicate(numberList(d.numbers));
        },
        ListFunction.CUMULATIVE_SUM : function(d)
        {
            return cumulativeSumOf(numberList(d.numbers));
        },
        ListFunction.DIFFERENCES : function(d)
        {
            return differencesOf(numberList(d.numbers));
        },
        ListFunction.NORMALIZE_LIST : function(d)
        {
            return normalizeList(numberList(d.numbers));
        },
        ListFunction.SCALE_LIST : function(d)
        {
            return scaleList(numberList(d.numbers), d.x);
        },
        ListFunction.OFFSET_LIST : function(d)
        {
            return offsetList(numberList(d.numbers), d.x);
        },
        ListFunction.ROUND_LIST : function(d)
        {
            return roundList(numberList(d.numbers), d.n);
        },
        ListFunction.CLAMP_LIST : function(d)
        {
            return clampList(numberList(d.numbers), d.x, d.y);
        },
        ListFunction.ELEMENT_AT : function(d)
        {
            return numberList(d.numbers)[d.n];
        },
        ListFunction.FIRST_ELEMENT : function(d)
        {
            return numberList(d.numbers)[0];
        },
        ListFunction.LAST_ELEMENT : function(d)
        {
            return last(numberList(d.numbers));
        },
        ListFunction.SUB_LIST : function(d)
        {
            return subArray(numberList(d.numbers), d.n, d.m);
        },
        ListFunction.ROTATE_LIST : function(d)
        {
            return rotateArray(numberList(d.numbers), d.n);
        },
        ListFunction.CONTAINS_VALUE : function(d)
        {
            return isIn(d.x, numberList(d.numbers));
        },
        ListFunction.INDEX_OF_VALUE : function(d)
        {
            return indexOf(numberList(d.numbers), d.x);
        },
        ListFunction.JOIN_TO_TEXT : function(d)
        {
            return listToText(numberList(d.numbers), d.s, d.n);
        },
        ListFunction.LINSPACE : function(d)
        {
            return linspace(d.x, d.y, d.n);
        },
        ListFunction.RANGE_BY_STEP : function(d)
        {
            return rangeByStep(d.x, d.y, d.z);
        },
        ListFunction.REPEAT_LIST : function(d)
        {
            return repeatList(numberList(d.numbers), d.n);
        },
        ListFunction.CONCATENATE_LISTS : function(d)
        {
            return concatenateArrays([numberList(d.numbers), numberList(d.numbers2)]);
        },
        ListFunction.DOT_LISTS : function(d)
        {
            return dotProductOfLists(numberList(d.numbers), numberList(d.numbers2));
        },
        ListFunction.WEIGHTED_AVERAGE : function(d)
        {
            return weightedAverage(numberList(d.numbers), numberList(d.numbers2));
        },
        ListFunction.SHUFFLE_LIST : function(d)
        {
            return shuffleList(numberList(d.numbers), d.n);
        }
    };

export const LIST_SLOTS = {
        ListFunction.COUNT : ["numbers"],
        ListFunction.SUM_OF : ["numbers"],
        ListFunction.PRODUCT_OF : ["numbers"],
        ListFunction.MEAN : ["numbers"],
        ListFunction.MEDIAN : ["numbers"],
        ListFunction.MODE : ["numbers"],
        ListFunction.MINIMUM_OF : ["numbers"],
        ListFunction.MAXIMUM_OF : ["numbers"],
        ListFunction.RANGE_SPAN : ["numbers"],
        ListFunction.ARG_MINIMUM : ["numbers"],
        ListFunction.ARG_MAXIMUM : ["numbers"],
        ListFunction.VARIANCE_SAMPLE : ["numbers"],
        ListFunction.VARIANCE_POPULATION : ["numbers"],
        ListFunction.STDEV_SAMPLE : ["numbers"],
        ListFunction.STDEV_POPULATION : ["numbers"],
        ListFunction.ROOT_MEAN_SQUARE : ["numbers"],
        ListFunction.GEOMETRIC_MEAN : ["numbers"],
        ListFunction.HARMONIC_MEAN : ["numbers"],
        ListFunction.PERCENTILE : ["numbers", "x"],
        ListFunction.SORT_ASCENDING : ["numbers"],
        ListFunction.SORT_DESCENDING : ["numbers"],
        ListFunction.REVERSE_LIST : ["numbers"],
        ListFunction.DEDUPLICATE_LIST : ["numbers"],
        ListFunction.CUMULATIVE_SUM : ["numbers"],
        ListFunction.DIFFERENCES : ["numbers"],
        ListFunction.NORMALIZE_LIST : ["numbers"],
        ListFunction.SCALE_LIST : ["numbers", "x"],
        ListFunction.OFFSET_LIST : ["numbers", "x"],
        ListFunction.ROUND_LIST : ["numbers", "n"],
        ListFunction.CLAMP_LIST : ["numbers", "x", "y"],
        ListFunction.ELEMENT_AT : ["numbers", "n"],
        ListFunction.FIRST_ELEMENT : ["numbers"],
        ListFunction.LAST_ELEMENT : ["numbers"],
        ListFunction.SUB_LIST : ["numbers", "n", "m"],
        ListFunction.ROTATE_LIST : ["numbers", "n"],
        ListFunction.CONTAINS_VALUE : ["numbers", "x"],
        ListFunction.INDEX_OF_VALUE : ["numbers", "x"],
        ListFunction.JOIN_TO_TEXT : ["numbers", "s", "n"],
        ListFunction.LINSPACE : ["x", "y", "n"],
        ListFunction.RANGE_BY_STEP : ["x", "y", "z"],
        ListFunction.REPEAT_LIST : ["numbers", "n"],
        ListFunction.CONCATENATE_LISTS : ["numbers", "numbers2"],
        ListFunction.DOT_LISTS : ["numbers", "numbers2"],
        ListFunction.WEIGHTED_AVERAGE : ["numbers", "numbers2"],
        ListFunction.SHUFFLE_LIST : ["numbers", "n"]
    };

// ===========================================================================================
//  MATRIX
// ===========================================================================================

export enum MatrixFunction
{
    annotation { "Name" : "Determinant" }
    DETERMINANT_OF,
    annotation { "Name" : "Inverse" }
    INVERSE_OF,
    annotation { "Name" : "Transpose" }
    TRANSPOSE_OF,
    annotation { "Name" : "Multiply two matrices" }
    MULTIPLY_MATRICES,
    annotation { "Name" : "Solve A x = b" }
    SOLVE_SYSTEM,
    annotation { "Name" : "Identity matrix" }
    IDENTITY,
    annotation { "Name" : "Frobenius norm" }
    MATRIX_NORM,
    annotation { "Name" : "Row and column count" }
    MATRIX_SIZE
}

export const MATRIX_IMPLEMENTATION = {
        MatrixFunction.DETERMINANT_OF : function(d)
        {
            return matrixDeterminant(numberList(d.numbers), d.n);
        },
        MatrixFunction.INVERSE_OF : function(d)
        {
            return matrixInverse(numberList(d.numbers), d.n);
        },
        MatrixFunction.TRANSPOSE_OF : function(d)
        {
            return matrixTranspose(numberList(d.numbers), d.n);
        },
        MatrixFunction.MULTIPLY_MATRICES : function(d)
        {
            return matrixMultiply(numberList(d.numbers), d.n, numberList(d.numbers2), d.m);
        },
        MatrixFunction.SOLVE_SYSTEM : function(d)
        {
            return solveLinearSystem(numberList(d.numbers), numberList(d.numbers2));
        },
        MatrixFunction.IDENTITY : function(d)
        {
            var out = [];
            for (var r = 0; r < d.n; r += 1)
            {
                for (var c = 0; c < d.n; c += 1)
                    out = append(out, r == c ? 1 : 0);
            }
            return out;
        },
        MatrixFunction.MATRIX_NORM : function(d)
        {
            var total = 0;
            for (var value in numberList(d.numbers))
                total += value * value;
            return sqrt(total);
        },
        MatrixFunction.MATRIX_SIZE : function(d)
        {
            const count = size(numberList(d.numbers));
            if (d.n < 1 || count % d.n != 0)
                throw regenError("The value count is not a multiple of the column count.");
            return [count / d.n, d.n];
        }
    };

export const MATRIX_SLOTS = {
        MatrixFunction.DETERMINANT_OF : ["numbers", "n"],
        MatrixFunction.INVERSE_OF : ["numbers", "n"],
        MatrixFunction.TRANSPOSE_OF : ["numbers", "n"],
        MatrixFunction.MULTIPLY_MATRICES : ["numbers", "n", "numbers2", "m"],
        MatrixFunction.SOLVE_SYSTEM : ["numbers", "numbers2"],
        MatrixFunction.IDENTITY : ["n"],
        MatrixFunction.MATRIX_NORM : ["numbers"],
        MatrixFunction.MATRIX_SIZE : ["numbers", "n"]
    };

// ===========================================================================================
//  TEXT
// ===========================================================================================

export enum TextFunction
{
    annotation { "Name" : "Character count" }
    TEXT_LENGTH,
    annotation { "Name" : "Join two pieces of text" }
    CONCATENATE,
    annotation { "Name" : "Join three pieces of text" }
    CONCATENATE_THREE,
    annotation { "Name" : "Substring" }
    SUBSTRING_OF,
    annotation { "Name" : "Left characters" }
    LEFT_OF,
    annotation { "Name" : "Right characters" }
    RIGHT_OF,
    annotation { "Name" : "Character at index" }
    CHARACTER_AT,
    annotation { "Name" : "Index of" }
    INDEX_OF_TEXT,
    annotation { "Name" : "Last index of" }
    LAST_INDEX_OF_TEXT,
    annotation { "Name" : "Contains" }
    CONTAINS_TEXT,
    annotation { "Name" : "Starts with" }
    STARTS_WITH_TEXT,
    annotation { "Name" : "Ends with" }
    ENDS_WITH_TEXT,
    annotation { "Name" : "Replace text" }
    REPLACE_TEXT,
    annotation { "Name" : "Replace by regular expression" }
    REPLACE_REGEX,
    annotation { "Name" : "Upper case" }
    UPPER_CASE,
    annotation { "Name" : "Lower case" }
    LOWER_CASE,
    annotation { "Name" : "Title case" }
    TITLE_CASE,
    annotation { "Name" : "Trim spaces" }
    TRIM_TEXT,
    annotation { "Name" : "Trim leading spaces" }
    TRIM_START_TEXT,
    annotation { "Name" : "Trim trailing spaces" }
    TRIM_END_TEXT,
    annotation { "Name" : "Pad the front" }
    PAD_START_TEXT,
    annotation { "Name" : "Pad the end" }
    PAD_END_TEXT,
    annotation { "Name" : "Repeat text" }
    REPEAT_TEXT,
    annotation { "Name" : "Reverse text" }
    REVERSE_TEXT,
    annotation { "Name" : "Split on a separator" }
    SPLIT_TEXT,
    annotation { "Name" : "Split by regular expression" }
    SPLIT_REGEX,
    annotation { "Name" : "Split into characters" }
    SPLIT_CHARACTERS,
    annotation { "Name" : "Join a list of words" }
    JOIN_WORDS,
    annotation { "Name" : "Count occurrences" }
    COUNT_OCCURRENCES,
    annotation { "Name" : "Is empty" }
    IS_EMPTY,
    annotation { "Name" : "Text to number" }
    TEXT_TO_NUMBER,
    annotation { "Name" : "Number to text" }
    NUMBER_TO_TEXT,
    annotation { "Name" : "Number to text with decimals" }
    NUMBER_TO_TEXT_DECIMALS,
    annotation { "Name" : "Zero padded number" }
    ZERO_PADDED_NUMBER,
    annotation { "Name" : "Matches regular expression" }
    MATCHES_REGEX,
    annotation { "Name" : "Regular expression captures" }
    REGEX_CAPTURES,
    annotation { "Name" : "Parse JSON" }
    PARSE_JSON_TEXT,
    annotation { "Name" : "Pretty print JSON" }
    PRETTY_PRINT_JSON,
    annotation { "Name" : "ASCII code of a character" }
    ASCII_CODE,
    annotation { "Name" : "Character from ASCII code" }
    CHARACTER_FROM_CODE,
    annotation { "Name" : "Number spelled out in words" }
    NUMBER_IN_WORDS,
    annotation { "Name" : "Number to Roman numerals" }
    TO_ROMAN,
    annotation { "Name" : "Roman numerals to number" }
    FROM_ROMAN,
    annotation { "Name" : "Ordinal (1st, 2nd, 3rd)" }
    ORDINAL,
    annotation { "Name" : "Safe name (letters, digits, underscore)" }
    SAFE_NAME,
    annotation { "Name" : "Hash of text" }
    HASH_OF_TEXT,
    annotation { "Name" : "Encode text as digits" }
    ENCODE_TEXT,
    annotation { "Name" : "Decode digits to text" }
    DECODE_TEXT
}

export const TEXT_IMPLEMENTATION = {
        TextFunction.TEXT_LENGTH : function(d)
        {
            return length(d.s);
        },
        TextFunction.CONCATENATE : function(d)
        {
            return d.s ~ d.t;
        },
        TextFunction.CONCATENATE_THREE : function(d)
        {
            return d.s ~ d.t ~ d.u;
        },
        TextFunction.SUBSTRING_OF : function(d)
        {
            return substring(d.s, d.n, min(d.m, length(d.s)));
        },
        TextFunction.LEFT_OF : function(d)
        {
            return substring(d.s, 0, min(d.n, length(d.s)));
        },
        TextFunction.RIGHT_OF : function(d)
        {
            return substring(d.s, max(0, length(d.s) - d.n));
        },
        TextFunction.CHARACTER_AT : function(d)
        {
            return splitIntoCharacters(d.s)[d.n];
        },
        TextFunction.INDEX_OF_TEXT : function(d)
        {
            return indexOf(d.s, d.t);
        },
        TextFunction.LAST_INDEX_OF_TEXT : function(d)
        {
            return lastIndexOfString(d.s, d.t);
        },
        TextFunction.CONTAINS_TEXT : function(d)
        {
            return indexOf(d.s, d.t) != -1;
        },
        TextFunction.STARTS_WITH_TEXT : function(d)
        {
            return startsWith(d.s, d.t);
        },
        TextFunction.ENDS_WITH_TEXT : function(d)
        {
            return endsWith(d.s, d.t);
        },
        TextFunction.REPLACE_TEXT : function(d)
        {
            return replaceLiteral(d.s, d.t, d.u);
        },
        TextFunction.REPLACE_REGEX : function(d)
        {
            return replace(d.s, d.t, d.u);
        },
        TextFunction.UPPER_CASE : function(d)
        {
            return toUpperCase(d.s);
        },
        TextFunction.LOWER_CASE : function(d)
        {
            return toLowerCase(d.s);
        },
        TextFunction.TITLE_CASE : function(d)
        {
            return toTitleCase(d.s);
        },
        TextFunction.TRIM_TEXT : function(d)
        {
            return trimString(d.s);
        },
        TextFunction.TRIM_START_TEXT : function(d)
        {
            return trimStart(d.s);
        },
        TextFunction.TRIM_END_TEXT : function(d)
        {
            return trimEnd(d.s);
        },
        TextFunction.PAD_START_TEXT : function(d)
        {
            return padStart(d.s, d.n, d.t);
        },
        TextFunction.PAD_END_TEXT : function(d)
        {
            return padEnd(d.s, d.n, d.t);
        },
        TextFunction.REPEAT_TEXT : function(d)
        {
            return repeatString(d.s, d.n);
        },
        TextFunction.REVERSE_TEXT : function(d)
        {
            return reverseString(d.s);
        },
        TextFunction.SPLIT_TEXT : function(d)
        {
            return splitLiteral(d.s, d.t);
        },
        TextFunction.SPLIT_REGEX : function(d)
        {
            return splitByRegexp(d.s, d.t);
        },
        TextFunction.SPLIT_CHARACTERS : function(d)
        {
            return splitIntoCharacters(d.s);
        },
        TextFunction.JOIN_WORDS : function(d)
        {
            return join(textList(d.words), d.s);
        },
        TextFunction.COUNT_OCCURRENCES : function(d)
        {
            return countOccurrences(d.s, d.t);
        },
        TextFunction.IS_EMPTY : function(d)
        {
            return trimString(d.s) == "";
        },
        TextFunction.TEXT_TO_NUMBER : function(d)
        {
            return stringToNumber(trimString(d.s));
        },
        TextFunction.NUMBER_TO_TEXT : function(d)
        {
            return toString(d.x);
        },
        TextFunction.NUMBER_TO_TEXT_DECIMALS : function(d)
        {
            return formatNumber(d.x, d.n);
        },
        TextFunction.ZERO_PADDED_NUMBER : function(d)
        {
            return zeroPad(d.x, d.n);
        },
        TextFunction.MATCHES_REGEX : function(d)
        {
            return match(d.s, d.t).hasMatch;
        },
        TextFunction.REGEX_CAPTURES : function(d)
        {
            const found = match(d.s, d.t);
            if (!found.hasMatch)
                return [];
            return found.captures;
        },
        TextFunction.PARSE_JSON_TEXT : function(d)
        {
            return parseJson(d.s);
        },
        TextFunction.PRETTY_PRINT_JSON : function(d)
        {
            return prettyPrintText(parseJson(d.s), "");
        },
        TextFunction.ASCII_CODE : function(d)
        {
            return charToCode(splitIntoCharacters(d.s)[0]);
        },
        TextFunction.CHARACTER_FROM_CODE : function(d)
        {
            return codeToChar(d.n);
        },
        TextFunction.NUMBER_IN_WORDS : function(d)
        {
            return numberToWords(d.n);
        },
        TextFunction.TO_ROMAN : function(d)
        {
            return toRomanNumeral(d.n);
        },
        TextFunction.FROM_ROMAN : function(d)
        {
            return fromRomanNumeral(d.s);
        },
        TextFunction.ORDINAL : function(d)
        {
            return toOrdinal(d.n);
        },
        TextFunction.SAFE_NAME : function(d)
        {
            return replace(trimString(d.s), "[^A-Za-z0-9_]+", "_");
        },
        TextFunction.HASH_OF_TEXT : function(d)
        {
            return hashString(d.s);
        },
        TextFunction.ENCODE_TEXT : function(d)
        {
            return textToDigitCode(d.s);
        },
        TextFunction.DECODE_TEXT : function(d)
        {
            return digitCodeToText(d.s);
        }
    };

export const TEXT_SLOTS = {
        TextFunction.TEXT_LENGTH : ["s"],
        TextFunction.CONCATENATE : ["s", "t"],
        TextFunction.CONCATENATE_THREE : ["s", "t", "u"],
        TextFunction.SUBSTRING_OF : ["s", "n", "m"],
        TextFunction.LEFT_OF : ["s", "n"],
        TextFunction.RIGHT_OF : ["s", "n"],
        TextFunction.CHARACTER_AT : ["s", "n"],
        TextFunction.INDEX_OF_TEXT : ["s", "t"],
        TextFunction.LAST_INDEX_OF_TEXT : ["s", "t"],
        TextFunction.CONTAINS_TEXT : ["s", "t"],
        TextFunction.STARTS_WITH_TEXT : ["s", "t"],
        TextFunction.ENDS_WITH_TEXT : ["s", "t"],
        TextFunction.REPLACE_TEXT : ["s", "t", "u"],
        TextFunction.REPLACE_REGEX : ["s", "t", "u"],
        TextFunction.UPPER_CASE : ["s"],
        TextFunction.LOWER_CASE : ["s"],
        TextFunction.TITLE_CASE : ["s"],
        TextFunction.TRIM_TEXT : ["s"],
        TextFunction.TRIM_START_TEXT : ["s"],
        TextFunction.TRIM_END_TEXT : ["s"],
        TextFunction.PAD_START_TEXT : ["s", "n", "t"],
        TextFunction.PAD_END_TEXT : ["s", "n", "t"],
        TextFunction.REPEAT_TEXT : ["s", "n"],
        TextFunction.REVERSE_TEXT : ["s"],
        TextFunction.SPLIT_TEXT : ["s", "t"],
        TextFunction.SPLIT_REGEX : ["s", "t"],
        TextFunction.SPLIT_CHARACTERS : ["s"],
        TextFunction.JOIN_WORDS : ["words", "s"],
        TextFunction.COUNT_OCCURRENCES : ["s", "t"],
        TextFunction.IS_EMPTY : ["s"],
        TextFunction.TEXT_TO_NUMBER : ["s"],
        TextFunction.NUMBER_TO_TEXT : ["x"],
        TextFunction.NUMBER_TO_TEXT_DECIMALS : ["x", "n"],
        TextFunction.ZERO_PADDED_NUMBER : ["x", "n"],
        TextFunction.MATCHES_REGEX : ["s", "t"],
        TextFunction.REGEX_CAPTURES : ["s", "t"],
        TextFunction.PARSE_JSON_TEXT : ["s"],
        TextFunction.PRETTY_PRINT_JSON : ["s"],
        TextFunction.ASCII_CODE : ["s"],
        TextFunction.CHARACTER_FROM_CODE : ["n"],
        TextFunction.NUMBER_IN_WORDS : ["n"],
        TextFunction.TO_ROMAN : ["n"],
        TextFunction.FROM_ROMAN : ["s"],
        TextFunction.ORDINAL : ["n"],
        TextFunction.SAFE_NAME : ["s"],
        TextFunction.HASH_OF_TEXT : ["s"],
        TextFunction.ENCODE_TEXT : ["s"],
        TextFunction.DECODE_TEXT : ["s"]
    };

// ===========================================================================================
//  UNITS AND FORMATTING
// ===========================================================================================

export enum UnitsFunction
{
    annotation { "Name" : "Convert between units" }
    CONVERT,
    annotation { "Name" : "List the unit names for a family" }
    UNIT_NAMES,
    annotation { "Name" : "Length to a plain number" }
    LENGTH_TO_NUMBER,
    annotation { "Name" : "Plain number to a length" }
    NUMBER_TO_LENGTH,
    annotation { "Name" : "Strip units (value in meters, radians, kilograms)" }
    STRIP_UNITS,
    annotation { "Name" : "Length to text" }
    LENGTH_TO_TEXT,
    annotation { "Name" : "Length to fractional inches" }
    LENGTH_TO_FRACTION,
    annotation { "Name" : "Fractional inches to length" }
    FRACTION_TO_LENGTH,
    annotation { "Name" : "Length to feet and inches" }
    LENGTH_TO_FEET_INCHES,
    annotation { "Name" : "Feet and inches to length" }
    FEET_INCHES_TO_LENGTH,
    annotation { "Name" : "Round a length to a multiple" }
    ROUND_LENGTH,
    annotation { "Name" : "Add two lengths" }
    ADD_LENGTHS,
    annotation { "Name" : "Subtract two lengths" }
    SUBTRACT_LENGTHS,
    annotation { "Name" : "Ratio of two lengths" }
    RATIO_OF_LENGTHS,
    annotation { "Name" : "Scale a length" }
    SCALE_LENGTH,
    annotation { "Name" : "Area to a plain number of square units" }
    AREA_TO_NUMBER,
    annotation { "Name" : "Volume to a plain number of cubic units" }
    VOLUME_TO_NUMBER
}

export const UNITS_IMPLEMENTATION = {
        UnitsFunction.CONVERT : function(d)
        {
            return convertUnits(d.x, d.unitFamily, d.s, d.t);
        },
        UnitsFunction.UNIT_NAMES : function(d)
        {
            return keys(UNIT_FACTORS[d.unitFamily]);
        },
        UnitsFunction.LENGTH_TO_NUMBER : function(d)
        {
            return d.a / LENGTH_UNIT_VALUE[d.lengthUnit];
        },
        UnitsFunction.NUMBER_TO_LENGTH : function(d)
        {
            return d.x * LENGTH_UNIT_VALUE[d.lengthUnit];
        },
        UnitsFunction.STRIP_UNITS : function(d)
        {
            return stripUnits(d.a);
        },
        UnitsFunction.LENGTH_TO_TEXT : function(d)
        {
            return lengthToText(d.a, d.lengthUnit, d.n, d.flag);
        },
        UnitsFunction.LENGTH_TO_FRACTION : function(d)
        {
            return lengthToFractionalInches(d.a, d.b, d.roundingDirection);
        },
        UnitsFunction.FRACTION_TO_LENGTH : function(d)
        {
            return fractionalInchesToLength(d.s);
        },
        UnitsFunction.LENGTH_TO_FEET_INCHES : function(d)
        {
            return lengthToFeetInches(d.a, d.b, d.roundingDirection);
        },
        UnitsFunction.FEET_INCHES_TO_LENGTH : function(d)
        {
            return feetInchesToLength(d.s);
        },
        UnitsFunction.ROUND_LENGTH : function(d)
        {
            return applyRounding(d.a, d.b, d.roundingDirection);
        },
        UnitsFunction.ADD_LENGTHS : function(d)
        {
            return d.a + d.b;
        },
        UnitsFunction.SUBTRACT_LENGTHS : function(d)
        {
            return d.a - d.b;
        },
        UnitsFunction.RATIO_OF_LENGTHS : function(d)
        {
            return d.a / d.b;
        },
        UnitsFunction.SCALE_LENGTH : function(d)
        {
            return d.a * d.x;
        },
        UnitsFunction.AREA_TO_NUMBER : function(d)
        {
            const unitLength = LENGTH_UNIT_VALUE[d.lengthUnit];
            return d.areaA / (unitLength * unitLength);
        },
        UnitsFunction.VOLUME_TO_NUMBER : function(d)
        {
            const unitLength = LENGTH_UNIT_VALUE[d.lengthUnit];
            return d.volumeA / (unitLength * unitLength * unitLength);
        }
    };

export const UNITS_SLOTS = {
        UnitsFunction.CONVERT : ["x", "unitFamily", "s", "t"],
        UnitsFunction.UNIT_NAMES : ["unitFamily"],
        UnitsFunction.LENGTH_TO_NUMBER : ["a", "lengthUnit"],
        UnitsFunction.NUMBER_TO_LENGTH : ["x", "lengthUnit"],
        UnitsFunction.STRIP_UNITS : ["a"],
        UnitsFunction.LENGTH_TO_TEXT : ["a", "lengthUnit", "n", "flag"],
        UnitsFunction.LENGTH_TO_FRACTION : ["a", "b", "roundingDirection"],
        UnitsFunction.FRACTION_TO_LENGTH : ["s"],
        UnitsFunction.LENGTH_TO_FEET_INCHES : ["a", "b", "roundingDirection"],
        UnitsFunction.FEET_INCHES_TO_LENGTH : ["s"],
        UnitsFunction.ROUND_LENGTH : ["a", "b", "roundingDirection"],
        UnitsFunction.ADD_LENGTHS : ["a", "b"],
        UnitsFunction.SUBTRACT_LENGTHS : ["a", "b"],
        UnitsFunction.RATIO_OF_LENGTHS : ["a", "b"],
        UnitsFunction.SCALE_LENGTH : ["a", "x"],
        UnitsFunction.AREA_TO_NUMBER : ["areaA", "lengthUnit"],
        UnitsFunction.VOLUME_TO_NUMBER : ["volumeA", "lengthUnit"]
    };

// ===========================================================================================
//  MECHANICAL
// ===========================================================================================

export enum MechanicalFunction
{
    annotation { "Name" : "Gear pitch diameter from module" }
    GEAR_PITCH_DIAMETER_MODULE,
    annotation { "Name" : "Gear pitch diameter from diametral pitch" }
    GEAR_PITCH_DIAMETER_DP,
    annotation { "Name" : "Gear outside diameter" }
    GEAR_OUTSIDE_DIAMETER,
    annotation { "Name" : "Gear root diameter" }
    GEAR_ROOT_DIAMETER,
    annotation { "Name" : "Gear base diameter" }
    GEAR_BASE_DIAMETER,
    annotation { "Name" : "Gear addendum" }
    GEAR_ADDENDUM,
    annotation { "Name" : "Gear dedendum" }
    GEAR_DEDENDUM,
    annotation { "Name" : "Gear circular pitch" }
    GEAR_CIRCULAR_PITCH,
    annotation { "Name" : "Gear tooth thickness at pitch line" }
    GEAR_TOOTH_THICKNESS,
    annotation { "Name" : "Gear pair centre distance" }
    GEAR_CENTER_DISTANCE,
    annotation { "Name" : "Gear ratio" }
    GEAR_RATIO,
    annotation { "Name" : "Module from diametral pitch" }
    MODULE_FROM_DP,
    annotation { "Name" : "Diametral pitch from module" }
    DP_FROM_MODULE,
    annotation { "Name" : "Open belt length" }
    BELT_LENGTH,
    annotation { "Name" : "Pulley ratio" }
    PULLEY_RATIO,
    annotation { "Name" : "Driven pulley speed" }
    PULLEY_SPEED,
    annotation { "Name" : "Roller chain length in pitches" }
    CHAIN_LENGTH,
    annotation { "Name" : "Lead screw travel from turns" }
    LEAD_SCREW_TRAVEL,
    annotation { "Name" : "Lead screw turns from travel" }
    LEAD_SCREW_TURNS,
    annotation { "Name" : "Compression spring rate (N/mm)" }
    SPRING_RATE,
    annotation { "Name" : "Second moment of area, rectangle" }
    INERTIA_RECTANGLE,
    annotation { "Name" : "Second moment of area, hollow rectangle" }
    INERTIA_HOLLOW_RECTANGLE,
    annotation { "Name" : "Second moment of area, circle" }
    INERTIA_CIRCLE,
    annotation { "Name" : "Second moment of area, tube" }
    INERTIA_TUBE,
    annotation { "Name" : "Polar moment of area, circle" }
    POLAR_MOMENT_CIRCLE,
    annotation { "Name" : "Section modulus, rectangle" }
    SECTION_MODULUS_RECTANGLE,
    annotation { "Name" : "Radius of gyration, rectangle" }
    RADIUS_OF_GYRATION_RECTANGLE,
    annotation { "Name" : "Mass from volume and density" }
    MASS_FROM_VOLUME,
    annotation { "Name" : "Density from mass and volume (kg/m^3)" }
    DENSITY_FROM_MASS,
    annotation { "Name" : "Force from pressure and area (N)" }
    FORCE_FROM_PRESSURE,
    annotation { "Name" : "Pressure from force and area (Pa)" }
    PRESSURE_FROM_FORCE,
    annotation { "Name" : "Torque from force and radius (N*m)" }
    TORQUE_FROM_FORCE,
    annotation { "Name" : "Bolt tightening torque (N*m)" }
    BOLT_TORQUE,
    annotation { "Name" : "Bolt tensile stress area" }
    BOLT_STRESS_AREA,
    annotation { "Name" : "Tap drill diameter" }
    TAP_DRILL_DIAMETER,
    annotation { "Name" : "Thread minor diameter" }
    THREAD_MINOR_DIAMETER,
    annotation { "Name" : "Thread pitch diameter" }
    THREAD_PITCH_DIAMETER,
    annotation { "Name" : "Thread pitch from threads per inch" }
    PITCH_FROM_TPI,
    annotation { "Name" : "Threads per inch from pitch" }
    TPI_FROM_PITCH,
    annotation { "Name" : "Clearance hole diameter" }
    CLEARANCE_HOLE,
    annotation { "Name" : "Power from torque and rpm (W)" }
    POWER_FROM_TORQUE,
    annotation { "Name" : "Torque from power and rpm (N*m)" }
    TORQUE_FROM_POWER,
    annotation { "Name" : "Rim speed from rpm (m/s)" }
    RIM_SPEED
}

export const MECHANICAL_IMPLEMENTATION = {
        MechanicalFunction.GEAR_PITCH_DIAMETER_MODULE : function(d)
        {
            return d.a * d.n;
        },
        MechanicalFunction.GEAR_PITCH_DIAMETER_DP : function(d)
        {
            return d.n / d.x * inch;
        },
        MechanicalFunction.GEAR_OUTSIDE_DIAMETER : function(d)
        {
            return d.a * (d.n + 2);
        },
        MechanicalFunction.GEAR_ROOT_DIAMETER : function(d)
        {
            return d.a * (d.n - 2 * d.x);
        },
        MechanicalFunction.GEAR_BASE_DIAMETER : function(d)
        {
            return d.a * d.n * cos(d.theta);
        },
        MechanicalFunction.GEAR_ADDENDUM : function(d)
        {
            return d.a;
        },
        MechanicalFunction.GEAR_DEDENDUM : function(d)
        {
            return d.a * d.x;
        },
        MechanicalFunction.GEAR_CIRCULAR_PITCH : function(d)
        {
            return PI * d.a;
        },
        MechanicalFunction.GEAR_TOOTH_THICKNESS : function(d)
        {
            return PI * d.a / 2;
        },
        MechanicalFunction.GEAR_CENTER_DISTANCE : function(d)
        {
            return d.a * (d.n + d.m) / 2;
        },
        MechanicalFunction.GEAR_RATIO : function(d)
        {
            return d.m / d.n;
        },
        MechanicalFunction.MODULE_FROM_DP : function(d)
        {
            return inch / d.x;
        },
        MechanicalFunction.DP_FROM_MODULE : function(d)
        {
            return inch / d.a;
        },
        MechanicalFunction.BELT_LENGTH : function(d)
        {
            const difference = d.b - d.a;
            return 2 * d.c + PI / 2 * (d.a + d.b) + difference * difference / (4 * d.c);
        },
        MechanicalFunction.PULLEY_RATIO : function(d)
        {
            return d.b / d.a;
        },
        MechanicalFunction.PULLEY_SPEED : function(d)
        {
            return d.x * d.a / d.b;
        },
        MechanicalFunction.CHAIN_LENGTH : function(d)
        {
            const pitches = d.c / d.a;
            const difference = d.m - d.n;
            return 2 * pitches + (d.n + d.m) / 2 + difference * difference / (4 * PI * PI * pitches);
        },
        MechanicalFunction.LEAD_SCREW_TRAVEL : function(d)
        {
            return d.a * d.x;
        },
        MechanicalFunction.LEAD_SCREW_TURNS : function(d)
        {
            return d.b / d.a;
        },
        MechanicalFunction.SPRING_RATE : function(d)
        {
            const wire = d.a / millimeter;
            const coil = d.b / millimeter;
            const shearModulus = d.x * 1000;
            return shearModulus * (wire ^ 4) / (8 * (coil ^ 3) * d.n);
        },
        MechanicalFunction.INERTIA_RECTANGLE : function(d)
        {
            return d.a * (d.b ^ 3) / 12;
        },
        MechanicalFunction.INERTIA_HOLLOW_RECTANGLE : function(d)
        {
            const innerWidth = d.a - 2 * d.c;
            const innerHeight = d.b - 2 * d.c;
            return (d.a * (d.b ^ 3) - innerWidth * (innerHeight ^ 3)) / 12;
        },
        MechanicalFunction.INERTIA_CIRCLE : function(d)
        {
            return PI * (d.a ^ 4) / 64;
        },
        MechanicalFunction.INERTIA_TUBE : function(d)
        {
            return PI * ((d.a ^ 4) - (d.b ^ 4)) / 64;
        },
        MechanicalFunction.POLAR_MOMENT_CIRCLE : function(d)
        {
            return PI * (d.a ^ 4) / 32;
        },
        MechanicalFunction.SECTION_MODULUS_RECTANGLE : function(d)
        {
            return d.a * (d.b ^ 2) / 6;
        },
        MechanicalFunction.RADIUS_OF_GYRATION_RECTANGLE : function(d)
        {
            return d.b / sqrt(12);
        },
        MechanicalFunction.MASS_FROM_VOLUME : function(d)
        {
            return d.volumeA / cubicMeter * d.x * kilogram;
        },
        MechanicalFunction.DENSITY_FROM_MASS : function(d)
        {
            return d.x / (d.volumeA / cubicMeter);
        },
        MechanicalFunction.FORCE_FROM_PRESSURE : function(d)
        {
            return d.x * (d.areaA / squareMeter);
        },
        MechanicalFunction.PRESSURE_FROM_FORCE : function(d)
        {
            return d.x / (d.areaA / squareMeter);
        },
        MechanicalFunction.TORQUE_FROM_FORCE : function(d)
        {
            return d.x * (d.a / meter);
        },
        MechanicalFunction.BOLT_TORQUE : function(d)
        {
            return d.x * (d.a / meter) * d.y;
        },
        MechanicalFunction.BOLT_STRESS_AREA : function(d)
        {
            const effective = d.a - 0.9382 * d.b;
            return PI / 4 * effective * effective;
        },
        MechanicalFunction.TAP_DRILL_DIAMETER : function(d)
        {
            return d.a - d.x / 100 * 1.0825 * d.b;
        },
        MechanicalFunction.THREAD_MINOR_DIAMETER : function(d)
        {
            return d.a - 1.0825 * d.b;
        },
        MechanicalFunction.THREAD_PITCH_DIAMETER : function(d)
        {
            return d.a - 0.6495 * d.b;
        },
        MechanicalFunction.PITCH_FROM_TPI : function(d)
        {
            return inch / d.x;
        },
        MechanicalFunction.TPI_FROM_PITCH : function(d)
        {
            return inch / d.a;
        },
        MechanicalFunction.CLEARANCE_HOLE : function(d)
        {
            return d.a * d.x;
        },
        MechanicalFunction.POWER_FROM_TORQUE : function(d)
        {
            return d.x * d.y * 2 * PI / 60;
        },
        MechanicalFunction.TORQUE_FROM_POWER : function(d)
        {
            return d.x * 60 / (2 * PI * d.y);
        },
        MechanicalFunction.RIM_SPEED : function(d)
        {
            return PI * (d.a / meter) * d.x / 60;
        }
    };

export const MECHANICAL_SLOTS = {
        MechanicalFunction.GEAR_PITCH_DIAMETER_MODULE : ["a", "n"],
        MechanicalFunction.GEAR_PITCH_DIAMETER_DP : ["x", "n"],
        MechanicalFunction.GEAR_OUTSIDE_DIAMETER : ["a", "n"],
        MechanicalFunction.GEAR_ROOT_DIAMETER : ["a", "n", "x"],
        MechanicalFunction.GEAR_BASE_DIAMETER : ["a", "n", "theta"],
        MechanicalFunction.GEAR_ADDENDUM : ["a"],
        MechanicalFunction.GEAR_DEDENDUM : ["a", "x"],
        MechanicalFunction.GEAR_CIRCULAR_PITCH : ["a"],
        MechanicalFunction.GEAR_TOOTH_THICKNESS : ["a"],
        MechanicalFunction.GEAR_CENTER_DISTANCE : ["a", "n", "m"],
        MechanicalFunction.GEAR_RATIO : ["n", "m"],
        MechanicalFunction.MODULE_FROM_DP : ["x"],
        MechanicalFunction.DP_FROM_MODULE : ["a"],
        MechanicalFunction.BELT_LENGTH : ["a", "b", "c"],
        MechanicalFunction.PULLEY_RATIO : ["a", "b"],
        MechanicalFunction.PULLEY_SPEED : ["x", "a", "b"],
        MechanicalFunction.CHAIN_LENGTH : ["n", "m", "a", "c"],
        MechanicalFunction.LEAD_SCREW_TRAVEL : ["a", "x"],
        MechanicalFunction.LEAD_SCREW_TURNS : ["a", "b"],
        MechanicalFunction.SPRING_RATE : ["a", "b", "n", "x"],
        MechanicalFunction.INERTIA_RECTANGLE : ["a", "b"],
        MechanicalFunction.INERTIA_HOLLOW_RECTANGLE : ["a", "b", "c"],
        MechanicalFunction.INERTIA_CIRCLE : ["a"],
        MechanicalFunction.INERTIA_TUBE : ["a", "b"],
        MechanicalFunction.POLAR_MOMENT_CIRCLE : ["a"],
        MechanicalFunction.SECTION_MODULUS_RECTANGLE : ["a", "b"],
        MechanicalFunction.RADIUS_OF_GYRATION_RECTANGLE : ["b"],
        MechanicalFunction.MASS_FROM_VOLUME : ["volumeA", "x"],
        MechanicalFunction.DENSITY_FROM_MASS : ["x", "volumeA"],
        MechanicalFunction.FORCE_FROM_PRESSURE : ["x", "areaA"],
        MechanicalFunction.PRESSURE_FROM_FORCE : ["x", "areaA"],
        MechanicalFunction.TORQUE_FROM_FORCE : ["x", "a"],
        MechanicalFunction.BOLT_TORQUE : ["x", "a", "y"],
        MechanicalFunction.BOLT_STRESS_AREA : ["a", "b"],
        MechanicalFunction.TAP_DRILL_DIAMETER : ["a", "b", "x"],
        MechanicalFunction.THREAD_MINOR_DIAMETER : ["a", "b"],
        MechanicalFunction.THREAD_PITCH_DIAMETER : ["a", "b"],
        MechanicalFunction.PITCH_FROM_TPI : ["x"],
        MechanicalFunction.TPI_FROM_PITCH : ["a"],
        MechanicalFunction.CLEARANCE_HOLE : ["a", "x"],
        MechanicalFunction.POWER_FROM_TORQUE : ["x", "y"],
        MechanicalFunction.TORQUE_FROM_POWER : ["x", "y"],
        MechanicalFunction.RIM_SPEED : ["a", "x"]
    };

// ===========================================================================================
//  SHEET METAL
// ===========================================================================================

export enum SheetMetalFunction
{
    annotation { "Name" : "Bend allowance" }
    BEND_ALLOWANCE,
    annotation { "Name" : "Bend deduction" }
    BEND_DEDUCTION,
    annotation { "Name" : "Outside setback" }
    OUTSIDE_SETBACK,
    annotation { "Name" : "Flat length of two flanges" }
    FLAT_LENGTH,
    annotation { "Name" : "K factor from bend allowance" }
    K_FROM_BEND_ALLOWANCE,
    annotation { "Name" : "K factor from bend deduction" }
    K_FROM_BEND_DEDUCTION,
    annotation { "Name" : "Neutral axis radius" }
    NEUTRAL_AXIS_RADIUS,
    annotation { "Name" : "Bend line to mould line" }
    BEND_LINE_TO_MOULD_LINE,
    annotation { "Name" : "Minimum flange (2.5t + r)" }
    MINIMUM_FLANGE,
    annotation { "Name" : "Bend relief width (1.5t)" }
    BEND_RELIEF_WIDTH,
    annotation { "Name" : "Springback compensated angle" }
    SPRINGBACK_ANGLE,
    annotation { "Name" : "Air bend V die opening (8t)" }
    V_DIE_OPENING,
    annotation { "Name" : "Air bend inside radius from die opening" }
    AIR_BEND_RADIUS,
    annotation { "Name" : "Minimum hole to bend distance" }
    HOLE_TO_BEND
}

/**
 * Sheet metal slot meanings:
 *   c = material thickness, b = inside bend radius, theta = bend angle, x = K factor,
 *   a = flange 1 (outside), e = flange 2 (outside), f = known bend allowance or deduction,
 *   g = V die opening.
 */
export const SHEET_METAL_IMPLEMENTATION = {
        SheetMetalFunction.BEND_ALLOWANCE : function(d)
        {
            return (d.theta / radian) * (d.b + d.x * d.c);
        },
        SheetMetalFunction.BEND_DEDUCTION : function(d)
        {
            const setback = (d.b + d.c) * tan(d.theta / 2);
            return 2 * setback - (d.theta / radian) * (d.b + d.x * d.c);
        },
        SheetMetalFunction.OUTSIDE_SETBACK : function(d)
        {
            return (d.b + d.c) * tan(d.theta / 2);
        },
        SheetMetalFunction.FLAT_LENGTH : function(d)
        {
            const setback = (d.b + d.c) * tan(d.theta / 2);
            const allowance = (d.theta / radian) * (d.b + d.x * d.c);
            return d.a + d.e - (2 * setback - allowance);
        },
        SheetMetalFunction.K_FROM_BEND_ALLOWANCE : function(d)
        {
            return ((d.f / (d.theta / radian)) - d.b) / d.c;
        },
        SheetMetalFunction.K_FROM_BEND_DEDUCTION : function(d)
        {
            const setback = (d.b + d.c) * tan(d.theta / 2);
            const allowance = 2 * setback - d.f;
            return ((allowance / (d.theta / radian)) - d.b) / d.c;
        },
        SheetMetalFunction.NEUTRAL_AXIS_RADIUS : function(d)
        {
            return d.b + d.x * d.c;
        },
        SheetMetalFunction.BEND_LINE_TO_MOULD_LINE : function(d)
        {
            return (d.b + d.c) * tan(d.theta / 2);
        },
        SheetMetalFunction.MINIMUM_FLANGE : function(d)
        {
            return 2.5 * d.c + d.b;
        },
        SheetMetalFunction.BEND_RELIEF_WIDTH : function(d)
        {
            return 1.5 * d.c;
        },
        SheetMetalFunction.SPRINGBACK_ANGLE : function(d)
        {
            return d.theta / d.x;
        },
        SheetMetalFunction.V_DIE_OPENING : function(d)
        {
            return 8 * d.c;
        },
        SheetMetalFunction.AIR_BEND_RADIUS : function(d)
        {
            return 0.156 * d.g;
        },
        SheetMetalFunction.HOLE_TO_BEND : function(d)
        {
            return 2 * d.c + d.b;
        }
    };

export const SHEET_METAL_SLOTS = {
        SheetMetalFunction.BEND_ALLOWANCE : ["c", "b", "theta", "x"],
        SheetMetalFunction.BEND_DEDUCTION : ["c", "b", "theta", "x"],
        SheetMetalFunction.OUTSIDE_SETBACK : ["c", "b", "theta"],
        SheetMetalFunction.FLAT_LENGTH : ["a", "e", "c", "b", "theta", "x"],
        SheetMetalFunction.K_FROM_BEND_ALLOWANCE : ["f", "c", "b", "theta"],
        SheetMetalFunction.K_FROM_BEND_DEDUCTION : ["f", "c", "b", "theta"],
        SheetMetalFunction.NEUTRAL_AXIS_RADIUS : ["c", "b", "x"],
        SheetMetalFunction.BEND_LINE_TO_MOULD_LINE : ["c", "b", "theta"],
        SheetMetalFunction.MINIMUM_FLANGE : ["c", "b"],
        SheetMetalFunction.BEND_RELIEF_WIDTH : ["c"],
        SheetMetalFunction.SPRINGBACK_ANGLE : ["theta", "x"],
        SheetMetalFunction.V_DIE_OPENING : ["c"],
        SheetMetalFunction.AIR_BEND_RADIUS : ["g"],
        SheetMetalFunction.HOLE_TO_BEND : ["c", "b"]
    };

// ===========================================================================================
//  MACHINING
// ===========================================================================================

export enum MachiningFunction
{
    annotation { "Name" : "Spindle rpm from surface speed (m/min)" }
    RPM_FROM_SURFACE_SPEED,
    annotation { "Name" : "Spindle rpm from surface speed (sfm)" }
    RPM_FROM_SFM,
    annotation { "Name" : "Surface speed from rpm (m/min)" }
    SURFACE_SPEED_FROM_RPM,
    annotation { "Name" : "Surface speed from rpm (sfm)" }
    SFM_FROM_RPM,
    annotation { "Name" : "Feed rate (mm/min)" }
    FEED_RATE,
    annotation { "Name" : "Chip load per tooth" }
    CHIP_LOAD,
    annotation { "Name" : "Material removal rate (cm^3/min)" }
    MATERIAL_REMOVAL_RATE,
    annotation { "Name" : "Radial chip thinning factor" }
    CHIP_THINNING_FACTOR,
    annotation { "Name" : "Circular interpolation feed (mm/min)" }
    CIRCULAR_FEED,
    annotation { "Name" : "Drill point length" }
    DRILL_POINT_LENGTH,
    annotation { "Name" : "Drill cycle time (minutes)" }
    DRILL_CYCLE_TIME,
    annotation { "Name" : "Tapping feed rate (mm/min)" }
    TAPPING_FEED,
    annotation { "Name" : "Ball nose scallop height" }
    SCALLOP_HEIGHT,
    annotation { "Name" : "Stepover for a scallop height" }
    STEPOVER_FOR_SCALLOP,
    annotation { "Name" : "Effective diameter of a ball nose at depth" }
    BALL_EFFECTIVE_DIAMETER
}

/**
 * Machining slot meanings:
 *   a = tool or work diameter, b = chip load per tooth or thread pitch,
 *   c = depth of cut or drill depth, e = width of cut, radial depth or stepover,
 *   f = scallop height, g = hole or pocket diameter, n = number of flutes,
 *   x = spindle speed in rpm, y = surface speed, z = feed rate in mm/min,
 *   theta = drill point angle.
 */
export const MACHINING_IMPLEMENTATION = {
        MachiningFunction.RPM_FROM_SURFACE_SPEED : function(d)
        {
            return d.y / (PI * (d.a / meter));
        },
        MachiningFunction.RPM_FROM_SFM : function(d)
        {
            return d.y / (PI * (d.a / foot));
        },
        MachiningFunction.SURFACE_SPEED_FROM_RPM : function(d)
        {
            return PI * (d.a / meter) * d.x;
        },
        MachiningFunction.SFM_FROM_RPM : function(d)
        {
            return PI * (d.a / foot) * d.x;
        },
        MachiningFunction.FEED_RATE : function(d)
        {
            return d.x * d.n * (d.b / millimeter);
        },
        MachiningFunction.CHIP_LOAD : function(d)
        {
            return d.z / (d.x * d.n) * millimeter;
        },
        MachiningFunction.MATERIAL_REMOVAL_RATE : function(d)
        {
            return (d.e / millimeter) * (d.c / millimeter) * d.z / 1000;
        },
        MachiningFunction.CHIP_THINNING_FACTOR : function(d)
        {
            if (d.e >= d.a / 2)
                return 1;
            return d.a / (2 * sqrt(d.a * d.e - d.e * d.e));
        },
        MachiningFunction.CIRCULAR_FEED : function(d)
        {
            return d.z * (d.g - d.a) / d.g;
        },
        MachiningFunction.DRILL_POINT_LENGTH : function(d)
        {
            return d.a / 2 / tan(d.theta / 2);
        },
        MachiningFunction.DRILL_CYCLE_TIME : function(d)
        {
            return (d.c / millimeter) / d.z;
        },
        MachiningFunction.TAPPING_FEED : function(d)
        {
            return d.x * (d.b / millimeter);
        },
        MachiningFunction.SCALLOP_HEIGHT : function(d)
        {
            const toolRadius = d.a / 2;
            const half = d.e / 2;
            if (half >= toolRadius)
                return toolRadius;
            return toolRadius - sqrt(toolRadius * toolRadius - half * half);
        },
        MachiningFunction.STEPOVER_FOR_SCALLOP : function(d)
        {
            const toolRadius = d.a / 2;
            const remaining = toolRadius - d.f;
            if (remaining <= 0 * meter)
                return d.a;
            return 2 * sqrt(toolRadius * toolRadius - remaining * remaining);
        },
        MachiningFunction.BALL_EFFECTIVE_DIAMETER : function(d)
        {
            const toolRadius = d.a / 2;
            const depth = min(d.c, toolRadius);
            return 2 * sqrt(2 * toolRadius * depth - depth * depth);
        }
    };

export const MACHINING_SLOTS = {
        MachiningFunction.RPM_FROM_SURFACE_SPEED : ["y", "a"],
        MachiningFunction.RPM_FROM_SFM : ["y", "a"],
        MachiningFunction.SURFACE_SPEED_FROM_RPM : ["x", "a"],
        MachiningFunction.SFM_FROM_RPM : ["x", "a"],
        MachiningFunction.FEED_RATE : ["x", "n", "b"],
        MachiningFunction.CHIP_LOAD : ["z", "x", "n"],
        MachiningFunction.MATERIAL_REMOVAL_RATE : ["e", "c", "z"],
        MachiningFunction.CHIP_THINNING_FACTOR : ["a", "e"],
        MachiningFunction.CIRCULAR_FEED : ["z", "a", "g"],
        MachiningFunction.DRILL_POINT_LENGTH : ["a", "theta"],
        MachiningFunction.DRILL_CYCLE_TIME : ["c", "z"],
        MachiningFunction.TAPPING_FEED : ["x", "b"],
        MachiningFunction.SCALLOP_HEIGHT : ["a", "e"],
        MachiningFunction.STEPOVER_FOR_SCALLOP : ["a", "f"],
        MachiningFunction.BALL_EFFECTIVE_DIAMETER : ["a", "c"]
    };

// ===========================================================================================
//  COLOR
// ===========================================================================================

export enum ColorFunction
{
    annotation { "Name" : "RGB to hex" }
    RGB_TO_HEX,
    annotation { "Name" : "Hex to RGB" }
    HEX_TO_RGB,
    annotation { "Name" : "Hex to RGB text" }
    HEX_TO_RGB_TEXT,
    annotation { "Name" : "Hex to 0 to 1 RGB (for the color function)" }
    HEX_TO_UNIT_RGB,
    annotation { "Name" : "HSV to RGB" }
    HSV_TO_RGB,
    annotation { "Name" : "HSV to hex" }
    HSV_TO_HEX,
    annotation { "Name" : "RGB to HSV" }
    RGB_TO_HSV,
    annotation { "Name" : "HSL to RGB" }
    HSL_TO_RGB,
    annotation { "Name" : "HSL to hex" }
    HSL_TO_HEX,
    annotation { "Name" : "RGB to HSL" }
    RGB_TO_HSL,
    annotation { "Name" : "Blend two hex colors" }
    BLEND_HEX,
    annotation { "Name" : "Three stop hex gradient" }
    GRADIENT_HEX,
    annotation { "Name" : "Lighten a hex color" }
    LIGHTEN_HEX,
    annotation { "Name" : "Darken a hex color" }
    DARKEN_HEX,
    annotation { "Name" : "Invert a hex color" }
    INVERT_HEX,
    annotation { "Name" : "Grayscale a hex color" }
    GRAYSCALE_HEX,
    annotation { "Name" : "Relative luminance" }
    LUMINANCE,
    annotation { "Name" : "Contrast ratio between two hex colors" }
    CONTRAST_RATIO,
    annotation { "Name" : "Readable text color for a background" }
    BEST_TEXT_COLOR
}

export const COLOR_IMPLEMENTATION = {
        ColorFunction.RGB_TO_HEX : function(d)
        {
            return rgbToHex(d.x, d.y, d.z);
        },
        ColorFunction.HEX_TO_RGB : function(d)
        {
            return hexToRgb(d.s);
        },
        ColorFunction.HEX_TO_RGB_TEXT : function(d)
        {
            const rgb = hexToRgb(d.s);
            return toString(rgb.red) ~ ", " ~ toString(rgb.green) ~ ", " ~ toString(rgb.blue);
        },
        ColorFunction.HEX_TO_UNIT_RGB : function(d)
        {
            const rgb = hexToRgb(d.s);
            return [rgb.red / 255, rgb.green / 255, rgb.blue / 255];
        },
        ColorFunction.HSV_TO_RGB : function(d)
        {
            return hsvToRgb(d.x, d.y, d.z);
        },
        ColorFunction.HSV_TO_HEX : function(d)
        {
            const rgb = hsvToRgb(d.x, d.y, d.z);
            return rgbToHex(rgb.red, rgb.green, rgb.blue);
        },
        ColorFunction.RGB_TO_HSV : function(d)
        {
            return rgbToHsv(d.x, d.y, d.z);
        },
        ColorFunction.HSL_TO_RGB : function(d)
        {
            return hslToRgb(d.x, d.y, d.z);
        },
        ColorFunction.HSL_TO_HEX : function(d)
        {
            const rgb = hslToRgb(d.x, d.y, d.z);
            return rgbToHex(rgb.red, rgb.green, rgb.blue);
        },
        ColorFunction.RGB_TO_HSL : function(d)
        {
            return rgbToHsl(d.x, d.y, d.z);
        },
        ColorFunction.BLEND_HEX : function(d)
        {
            return blendHexColors(d.s, d.t, d.x);
        },
        ColorFunction.GRADIENT_HEX : function(d)
        {
            return hexGradient(d.s, d.t, d.u, d.x);
        },
        ColorFunction.LIGHTEN_HEX : function(d)
        {
            return blendHexColors(d.s, "FFFFFF", d.x);
        },
        ColorFunction.DARKEN_HEX : function(d)
        {
            return blendHexColors(d.s, "000000", d.x);
        },
        ColorFunction.INVERT_HEX : function(d)
        {
            const rgb = hexToRgb(d.s);
            return rgbToHex(255 - rgb.red, 255 - rgb.green, 255 - rgb.blue);
        },
        ColorFunction.GRAYSCALE_HEX : function(d)
        {
            const rgb = hexToRgb(d.s);
            const gray = round(0.299 * rgb.red + 0.587 * rgb.green + 0.114 * rgb.blue);
            return rgbToHex(gray, gray, gray);
        },
        ColorFunction.LUMINANCE : function(d)
        {
            return hexLuminance(d.s);
        },
        ColorFunction.CONTRAST_RATIO : function(d)
        {
            return hexContrastRatio(d.s, d.t);
        },
        ColorFunction.BEST_TEXT_COLOR : function(d)
        {
            return hexLuminance(d.s) > 0.179 ? "000000" : "FFFFFF";
        }
    };

export const COLOR_SLOTS = {
        ColorFunction.RGB_TO_HEX : ["x", "y", "z"],
        ColorFunction.HEX_TO_RGB : ["s"],
        ColorFunction.HEX_TO_RGB_TEXT : ["s"],
        ColorFunction.HEX_TO_UNIT_RGB : ["s"],
        ColorFunction.HSV_TO_RGB : ["x", "y", "z"],
        ColorFunction.HSV_TO_HEX : ["x", "y", "z"],
        ColorFunction.RGB_TO_HSV : ["x", "y", "z"],
        ColorFunction.HSL_TO_RGB : ["x", "y", "z"],
        ColorFunction.HSL_TO_HEX : ["x", "y", "z"],
        ColorFunction.RGB_TO_HSL : ["x", "y", "z"],
        ColorFunction.BLEND_HEX : ["s", "t", "x"],
        ColorFunction.GRADIENT_HEX : ["s", "t", "u", "x"],
        ColorFunction.LIGHTEN_HEX : ["s", "x"],
        ColorFunction.DARKEN_HEX : ["s", "x"],
        ColorFunction.INVERT_HEX : ["s"],
        ColorFunction.GRAYSCALE_HEX : ["s"],
        ColorFunction.LUMINANCE : ["s"],
        ColorFunction.CONTRAST_RATIO : ["s", "t"],
        ColorFunction.BEST_TEXT_COLOR : ["s"]
    };

// ===========================================================================================
//  LOGIC
// ===========================================================================================

export enum LogicFunction
{
    annotation { "Name" : "If then else, number" }
    IF_NUMBER,
    annotation { "Name" : "If then else, text" }
    IF_TEXT,
    annotation { "Name" : "And" }
    AND,
    annotation { "Name" : "Or" }
    OR,
    annotation { "Name" : "Not" }
    NOT,
    annotation { "Name" : "Exclusive or" }
    XOR,
    annotation { "Name" : "Equal to" }
    EQUAL_TO,
    annotation { "Name" : "Not equal to" }
    NOT_EQUAL_TO,
    annotation { "Name" : "Greater than" }
    GREATER_THAN,
    annotation { "Name" : "Greater than or equal to" }
    GREATER_OR_EQUAL,
    annotation { "Name" : "Less than" }
    LESS_THAN,
    annotation { "Name" : "Less than or equal to" }
    LESS_OR_EQUAL,
    annotation { "Name" : "Between" }
    BETWEEN,
    annotation { "Name" : "Approximately equal" }
    APPROXIMATELY_EQUAL,
    annotation { "Name" : "Compare (-1, 0, 1)" }
    COMPARE,
    annotation { "Name" : "Is even" }
    IS_EVEN,
    annotation { "Name" : "Is odd" }
    IS_ODD,
    annotation { "Name" : "Is prime" }
    IS_PRIME,
    annotation { "Name" : "Is a whole number" }
    IS_WHOLE,
    annotation { "Name" : "Is positive" }
    IS_POSITIVE,
    annotation { "Name" : "Is negative" }
    IS_NEGATIVE,
    annotation { "Name" : "Is zero" }
    IS_ZERO,
    annotation { "Name" : "Text is equal" }
    TEXT_EQUAL,
    annotation { "Name" : "Text is equal ignoring case" }
    TEXT_EQUAL_IGNORE_CASE,
    annotation { "Name" : "True or false as text" }
    BOOLEAN_TO_TEXT,
    annotation { "Name" : "True or false as 1 or 0" }
    BOOLEAN_TO_NUMBER
}

export const LOGIC_IMPLEMENTATION = {
        LogicFunction.IF_NUMBER : function(d)
        {
            return d.flag ? d.x : d.y;
        },
        LogicFunction.IF_TEXT : function(d)
        {
            return d.flag ? d.s : d.t;
        },
        LogicFunction.AND : function(d)
        {
            return d.flag && d.flag2;
        },
        LogicFunction.OR : function(d)
        {
            return d.flag || d.flag2;
        },
        LogicFunction.NOT : function(d)
        {
            return !d.flag;
        },
        LogicFunction.XOR : function(d)
        {
            return d.flag != d.flag2;
        },
        LogicFunction.EQUAL_TO : function(d)
        {
            return d.x == d.y;
        },
        LogicFunction.NOT_EQUAL_TO : function(d)
        {
            return d.x != d.y;
        },
        LogicFunction.GREATER_THAN : function(d)
        {
            return d.x > d.y;
        },
        LogicFunction.GREATER_OR_EQUAL : function(d)
        {
            return d.x >= d.y;
        },
        LogicFunction.LESS_THAN : function(d)
        {
            return d.x < d.y;
        },
        LogicFunction.LESS_OR_EQUAL : function(d)
        {
            return d.x <= d.y;
        },
        LogicFunction.BETWEEN : function(d)
        {
            return d.x >= d.y && d.x <= d.z;
        },
        LogicFunction.APPROXIMATELY_EQUAL : function(d)
        {
            return tolerantEquals(d.x, d.y, d.z);
        },
        LogicFunction.COMPARE : function(d)
        {
            return d.x < d.y ? -1 : (d.x > d.y ? 1 : 0);
        },
        LogicFunction.IS_EVEN : function(d)
        {
            return d.n % 2 == 0;
        },
        LogicFunction.IS_ODD : function(d)
        {
            return d.n % 2 != 0;
        },
        LogicFunction.IS_PRIME : function(d)
        {
            return isPrimeNumber(d.n);
        },
        LogicFunction.IS_WHOLE : function(d)
        {
            return abs(d.x - round(d.x)) < 1e-12;
        },
        LogicFunction.IS_POSITIVE : function(d)
        {
            return d.x > 0;
        },
        LogicFunction.IS_NEGATIVE : function(d)
        {
            return d.x < 0;
        },
        LogicFunction.IS_ZERO : function(d)
        {
            return d.x == 0;
        },
        LogicFunction.TEXT_EQUAL : function(d)
        {
            return d.s == d.t;
        },
        LogicFunction.TEXT_EQUAL_IGNORE_CASE : function(d)
        {
            return toLowerCase(d.s) == toLowerCase(d.t);
        },
        LogicFunction.BOOLEAN_TO_TEXT : function(d)
        {
            return d.flag ? "true" : "false";
        },
        LogicFunction.BOOLEAN_TO_NUMBER : function(d)
        {
            return d.flag ? 1 : 0;
        }
    };

export const LOGIC_SLOTS = {
        LogicFunction.IF_NUMBER : ["flag", "x", "y"],
        LogicFunction.IF_TEXT : ["flag", "s", "t"],
        LogicFunction.AND : ["flag", "flag2"],
        LogicFunction.OR : ["flag", "flag2"],
        LogicFunction.NOT : ["flag"],
        LogicFunction.XOR : ["flag", "flag2"],
        LogicFunction.EQUAL_TO : ["x", "y"],
        LogicFunction.NOT_EQUAL_TO : ["x", "y"],
        LogicFunction.GREATER_THAN : ["x", "y"],
        LogicFunction.GREATER_OR_EQUAL : ["x", "y"],
        LogicFunction.LESS_THAN : ["x", "y"],
        LogicFunction.LESS_OR_EQUAL : ["x", "y"],
        LogicFunction.BETWEEN : ["x", "y", "z"],
        LogicFunction.APPROXIMATELY_EQUAL : ["x", "y", "z"],
        LogicFunction.COMPARE : ["x", "y"],
        LogicFunction.IS_EVEN : ["n"],
        LogicFunction.IS_ODD : ["n"],
        LogicFunction.IS_PRIME : ["n"],
        LogicFunction.IS_WHOLE : ["x"],
        LogicFunction.IS_POSITIVE : ["x"],
        LogicFunction.IS_NEGATIVE : ["x"],
        LogicFunction.IS_ZERO : ["x"],
        LogicFunction.TEXT_EQUAL : ["s", "t"],
        LogicFunction.TEXT_EQUAL_IGNORE_CASE : ["s", "t"],
        LogicFunction.BOOLEAN_TO_TEXT : ["flag"],
        LogicFunction.BOOLEAN_TO_NUMBER : ["flag"]
    };

// ===========================================================================================
//  RANDOM AND ENCODING
// ===========================================================================================

export enum RandomFunction
{
    annotation { "Name" : "Random number in a range" }
    RANDOM_NUMBER,
    annotation { "Name" : "Random whole number in a range" }
    RANDOM_INTEGER,
    annotation { "Name" : "List of random numbers" }
    RANDOM_LIST,
    annotation { "Name" : "Number to hexadecimal" }
    TO_HEX,
    annotation { "Name" : "Hexadecimal to number" }
    FROM_HEX,
    annotation { "Name" : "Number to binary" }
    TO_BINARY,
    annotation { "Name" : "Binary to number" }
    FROM_BINARY,
    annotation { "Name" : "Number to any base" }
    TO_BASE,
    annotation { "Name" : "Any base to number" }
    FROM_BASE,
    annotation { "Name" : "Bitwise and" }
    BITWISE_AND,
    annotation { "Name" : "Bitwise or" }
    BITWISE_OR,
    annotation { "Name" : "Bitwise exclusive or" }
    BITWISE_XOR,
    annotation { "Name" : "Bitwise not" }
    BITWISE_NOT,
    annotation { "Name" : "Shift left" }
    SHIFT_LEFT,
    annotation { "Name" : "Shift right" }
    SHIFT_RIGHT
}

export const RANDOM_IMPLEMENTATION = {
        RandomFunction.RANDOM_NUMBER : function(d)
        {
            return randomReal(d.n, d.x, d.y);
        },
        RandomFunction.RANDOM_INTEGER : function(d)
        {
            return randomInteger(d.n, d.x, d.y);
        },
        RandomFunction.RANDOM_LIST : function(d)
        {
            var out = [];
            for (var fraction in randomSequence(d.n, d.m))
                out = append(out, interpolate(d.x, d.y, fraction));
            return out;
        },
        RandomFunction.TO_HEX : function(d)
        {
            return numberToBase(d.n, 16);
        },
        RandomFunction.FROM_HEX : function(d)
        {
            return baseToNumber(d.s, 16);
        },
        RandomFunction.TO_BINARY : function(d)
        {
            return numberToBase(d.n, 2);
        },
        RandomFunction.FROM_BINARY : function(d)
        {
            return baseToNumber(d.s, 2);
        },
        RandomFunction.TO_BASE : function(d)
        {
            return numberToBase(d.n, d.m);
        },
        RandomFunction.FROM_BASE : function(d)
        {
            return baseToNumber(d.s, d.n);
        },
        RandomFunction.BITWISE_AND : function(d)
        {
            return bitwiseAnd(d.n, d.m);
        },
        RandomFunction.BITWISE_OR : function(d)
        {
            return bitwiseOr(d.n, d.m);
        },
        RandomFunction.BITWISE_XOR : function(d)
        {
            return bitwiseXor(d.n, d.m);
        },
        RandomFunction.BITWISE_NOT : function(d)
        {
            return bitwiseNot(d.n, d.m);
        },
        RandomFunction.SHIFT_LEFT : function(d)
        {
            return shiftLeft(d.n, d.m);
        },
        RandomFunction.SHIFT_RIGHT : function(d)
        {
            return shiftRight(d.n, d.m);
        }
    };

export const RANDOM_SLOTS = {
        RandomFunction.RANDOM_NUMBER : ["n", "x", "y"],
        RandomFunction.RANDOM_INTEGER : ["n", "x", "y"],
        RandomFunction.RANDOM_LIST : ["n", "m", "x", "y"],
        RandomFunction.TO_HEX : ["n"],
        RandomFunction.FROM_HEX : ["s"],
        RandomFunction.TO_BINARY : ["n"],
        RandomFunction.FROM_BINARY : ["s"],
        RandomFunction.TO_BASE : ["n", "m"],
        RandomFunction.FROM_BASE : ["s", "n"],
        RandomFunction.BITWISE_AND : ["n", "m"],
        RandomFunction.BITWISE_OR : ["n", "m"],
        RandomFunction.BITWISE_XOR : ["n", "m"],
        RandomFunction.BITWISE_NOT : ["n", "m"],
        RandomFunction.SHIFT_LEFT : ["n", "m"],
        RandomFunction.SHIFT_RIGHT : ["n", "m"]
    };

// ===========================================================================================
//  PARAMETER SUFFIXES
// ===========================================================================================
//  FeatureScript will not accept the same parameter id declared twice in one precondition, so
//  every group of functions that shares a labelled input gets its own suffix and its inputs
//  are declared as definition["slot" ~ suffix]. These maps say which suffix a function uses.

export const MATH_SUFFIX = {
        MathFunction.ABSOLUTE_VALUE : "Mth",
        MathFunction.NEGATE : "Mth",
        MathFunction.SIGN : "Mth",
        MathFunction.SQUARE_ROOT : "Mth",
        MathFunction.CUBE_ROOT : "Mth",
        MathFunction.SQUARE : "Mth",
        MathFunction.CUBE : "Mth",
        MathFunction.RECIPROCAL : "Mth",
        MathFunction.EXPONENTIAL : "Mth",
        MathFunction.EXPONENTIAL_2 : "Mth",
        MathFunction.EXPONENTIAL_10 : "Mth",
        MathFunction.NATURAL_LOG : "Mth",
        MathFunction.LOG_10 : "Mth",
        MathFunction.LOG_2 : "Mth",
        MathFunction.LOG_BASE : "Mth",
        MathFunction.SINH : "Mth",
        MathFunction.COSH : "Mth",
        MathFunction.TANH : "Mth",
        MathFunction.ASINH : "Mth",
        MathFunction.ACOSH : "Mth",
        MathFunction.ATANH : "Mth",
        MathFunction.ADD : "Mth",
        MathFunction.SUBTRACT : "Mth",
        MathFunction.MULTIPLY : "Mth",
        MathFunction.DIVIDE : "Mth",
        MathFunction.MODULO : "Mth",
        MathFunction.INTEGER_DIVIDE : "Mth",
        MathFunction.POWER : "Mth",
        MathFunction.NTH_ROOT : "Mth",
        MathFunction.HYPOTENUSE : "Mth",
        MathFunction.MINIMUM : "Mth",
        MathFunction.MAXIMUM : "Mth",
        MathFunction.AVERAGE_OF_TWO : "Mth",
        MathFunction.ABSOLUTE_DIFFERENCE : "Mth",
        MathFunction.PERCENT_OF : "Mth",
        MathFunction.PERCENT_RATIO : "Mth",
        MathFunction.PERCENT_CHANGE : "Mth",
        MathFunction.GREATEST_COMMON_DIVISOR : "Mth",
        MathFunction.LEAST_COMMON_MULTIPLE : "Mth",
        MathFunction.COMBINATIONS : "Mth",
        MathFunction.PERMUTATIONS : "Mth",
        MathFunction.FLOOR : "Mth",
        MathFunction.CEILING : "Mth",
        MathFunction.ROUND_VALUE : "Mth",
        MathFunction.TRUNCATE : "Mth",
        MathFunction.FRACTIONAL_PART : "Mth",
        MathFunction.ROUND_TO_DECIMALS : "Mth",
        MathFunction.ROUND_TO_MULTIPLE : "Mth",
        MathFunction.FLOOR_TO_MULTIPLE : "Mth",
        MathFunction.CEIL_TO_MULTIPLE : "Mth",
        MathFunction.CLAMP_VALUE : "Mth",
        MathFunction.INTERPOLATE : "Mth",
        MathFunction.INVERSE_INTERPOLATE : "Mth",
        MathFunction.REMAP : "Mth",
        MathFunction.FACTORIAL : "Mth",
        MathFunction.FIBONACCI : "Mth",
        MathFunction.PRIME_FACTORS : "Mth",
        MathFunction.PI_CONSTANT : "Mth",
        MathFunction.TAU_CONSTANT : "Mth",
        MathFunction.EULERS_NUMBER : "Mth",
        MathFunction.GOLDEN_RATIO : "Mth",
        MathFunction.ROOT_2 : "Mth",
        MathFunction.ROOT_3 : "Mth"
    };

export const TRIG_SUFFIX = {
        TrigFunction.SINE : "Trg",
        TrigFunction.COSINE : "Trg",
        TrigFunction.TANGENT : "Trg",
        TrigFunction.COSECANT : "Trg",
        TrigFunction.SECANT : "Trg",
        TrigFunction.COTANGENT : "Trg",
        TrigFunction.ARC_SINE : "Trg",
        TrigFunction.ARC_COSINE : "Trg",
        TrigFunction.ARC_TANGENT : "Trg",
        TrigFunction.ARC_TANGENT_2 : "Trg",
        TrigFunction.DEGREES_TO_RADIANS : "Trg",
        TrigFunction.RADIANS_TO_DEGREES : "Trg",
        TrigFunction.ANGLE_TO_DEGREES : "Trg",
        TrigFunction.ANGLE_TO_RADIANS : "Trg",
        TrigFunction.NORMALIZE_360 : "Trg",
        TrigFunction.NORMALIZE_180 : "Trg",
        TrigFunction.COMPLEMENT : "Trg",
        TrigFunction.SUPPLEMENT : "Trg",
        TrigFunction.RIGHT_HYPOTENUSE : "Trg",
        TrigFunction.RIGHT_LEG : "Trg",
        TrigFunction.RIGHT_ANGLE_FROM_LEGS : "Trg",
        TrigFunction.RIGHT_OPPOSITE : "Trg",
        TrigFunction.RIGHT_ADJACENT : "Trg",
        TrigFunction.LAW_OF_COSINES_SIDE : "Trg",
        TrigFunction.LAW_OF_COSINES_ANGLE : "Trg",
        TrigFunction.LAW_OF_SINES_SIDE : "Trg",
        TrigFunction.LAW_OF_SINES_ANGLE : "Trg",
        TrigFunction.TRIANGLE_AREA_SAS : "Trg",
        TrigFunction.SLOPE_TO_ANGLE : "Trg",
        TrigFunction.ANGLE_TO_SLOPE : "Trg",
        TrigFunction.ANGLE_TO_GRADE : "Trg",
        TrigFunction.GRADE_TO_ANGLE : "Trg",
        TrigFunction.IS_ANGLE_BETWEEN : "Trg"
    };

export const GEOMETRY_SUFFIX = {
        GeometryFunction.CIRCLE_AREA : "Geo01",
        GeometryFunction.CIRCLE_AREA_FROM_DIAMETER : "Geo02",
        GeometryFunction.CIRCLE_CIRCUMFERENCE : "Geo01",
        GeometryFunction.CIRCLE_RADIUS_FROM_AREA : "Geo04",
        GeometryFunction.CIRCLE_DIAMETER_FROM_CIRCUMFERENCE : "Geo03",
        GeometryFunction.ARC_LENGTH : "Geo06",
        GeometryFunction.ARC_CHORD : "Geo06",
        GeometryFunction.ARC_SAGITTA : "Geo06",
        GeometryFunction.ARC_RADIUS_FROM_CHORD_SAGITTA : "Geo07",
        GeometryFunction.ARC_ANGLE_FROM_CHORD_RADIUS : "Geo08",
        GeometryFunction.SECTOR_AREA : "Geo06",
        GeometryFunction.SEGMENT_AREA : "Geo06",
        GeometryFunction.ANNULUS_AREA : "Geo09",
        GeometryFunction.ELLIPSE_AREA : "Geo10",
        GeometryFunction.ELLIPSE_PERIMETER : "Geo10",
        GeometryFunction.RECTANGLE_AREA : "Geo11",
        GeometryFunction.RECTANGLE_PERIMETER : "Geo11",
        GeometryFunction.RECTANGLE_DIAGONAL : "Geo11",
        GeometryFunction.SQUARE_SIDE_FROM_AREA : "Geo04",
        GeometryFunction.SQUARE_DIAGONAL : "Geo12",
        GeometryFunction.TRIANGLE_AREA_BASE_HEIGHT : "Geo13",
        GeometryFunction.TRIANGLE_AREA_HERON : "Geo14",
        GeometryFunction.TRIANGLE_PERIMETER : "Geo14",
        GeometryFunction.TRIANGLE_INRADIUS : "Geo14",
        GeometryFunction.TRIANGLE_CIRCUMRADIUS : "Geo14",
        GeometryFunction.EQUILATERAL_TRIANGLE_AREA : "Geo12",
        GeometryFunction.TRAPEZOID_AREA : "Geo15",
        GeometryFunction.POLYGON_AREA : "Geo16",
        GeometryFunction.POLYGON_PERIMETER : "Geo17",
        GeometryFunction.POLYGON_SIDE_FROM_CIRCUMRADIUS : "Geo16",
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_SIDE : "Geo17",
        GeometryFunction.POLYGON_APOTHEM : "Geo16",
        GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_APOTHEM : "Geo18",
        GeometryFunction.POLYGON_INTERIOR_ANGLE : "Geo19",
        GeometryFunction.POLYGON_EXTERIOR_ANGLE : "Geo19",
        GeometryFunction.HEX_ACROSS_CORNERS : "Geo20",
        GeometryFunction.HEX_ACROSS_FLATS : "Geo21",
        GeometryFunction.SPHERE_VOLUME : "Geo01",
        GeometryFunction.SPHERE_SURFACE_AREA : "Geo01",
        GeometryFunction.SPHERE_RADIUS_FROM_VOLUME : "Geo05",
        GeometryFunction.SPHERE_CAP_VOLUME : "Geo22",
        GeometryFunction.CYLINDER_VOLUME : "Geo23",
        GeometryFunction.CYLINDER_SURFACE_AREA : "Geo23",
        GeometryFunction.CYLINDER_LATERAL_AREA : "Geo23",
        GeometryFunction.CONE_VOLUME : "Geo23",
        GeometryFunction.CONE_SLANT_HEIGHT : "Geo23",
        GeometryFunction.CONE_LATERAL_AREA : "Geo23",
        GeometryFunction.CONE_HALF_ANGLE : "Geo23",
        GeometryFunction.FRUSTUM_VOLUME : "Geo24",
        GeometryFunction.FRUSTUM_SLANT_HEIGHT : "Geo24",
        GeometryFunction.PYRAMID_VOLUME : "Geo25",
        GeometryFunction.BOX_VOLUME : "Geo26",
        GeometryFunction.BOX_SURFACE_AREA : "Geo26",
        GeometryFunction.BOX_DIAGONAL : "Geo26",
        GeometryFunction.TORUS_VOLUME : "Geo27",
        GeometryFunction.TORUS_SURFACE_AREA : "Geo27",
        GeometryFunction.TUBE_VOLUME : "Geo28",
        GeometryFunction.TUBE_WALL_AREA : "Geo29",
        GeometryFunction.HELIX_LENGTH : "Geo30",
        GeometryFunction.HELIX_LEAD_ANGLE : "Geo31",
        GeometryFunction.SPIRAL_LENGTH : "Geo32",
        GeometryFunction.TAPER_ANGLE_FROM_RATIO : "Geo33",
        GeometryFunction.TAPER_RATIO_FROM_ANGLE : "Geo34",
        GeometryFunction.DRAFT_OFFSET : "Geo35",
        GeometryFunction.POINT_ON_CIRCLE : "Geo06",
        GeometryFunction.BOLT_CIRCLE_POSITION : "Geo36"
    };

export const VECTOR_SUFFIX = {
        VectorFunction.MAKE_VECTOR : "Vec",
        VectorFunction.MAGNITUDE : "Vec",
        VectorFunction.SQUARED_MAGNITUDE : "Vec",
        VectorFunction.NORMALIZE_VECTOR : "Vec",
        VectorFunction.DOT_PRODUCT : "Vec",
        VectorFunction.CROSS_PRODUCT : "Vec",
        VectorFunction.ANGLE_BETWEEN : "Vec",
        VectorFunction.ADD_VECTORS : "Vec",
        VectorFunction.SUBTRACT_VECTORS : "Vec",
        VectorFunction.SCALE_VECTOR : "Vec",
        VectorFunction.PROJECT_ONTO : "Vec",
        VectorFunction.PERPENDICULAR_COMPONENT : "Vec",
        VectorFunction.PERPENDICULAR_VECTOR : "Vec",
        VectorFunction.SCALAR_TRIPLE_PRODUCT : "Vec",
        VectorFunction.ARE_PARALLEL : "Vec",
        VectorFunction.ARE_PERPENDICULAR : "Vec",
        VectorFunction.DISTANCE_BETWEEN : "Vec",
        VectorFunction.MIDPOINT : "Vec",
        VectorFunction.INTERPOLATE_POINTS : "Vec",
        VectorFunction.ROTATE_ABOUT_AXIS : "Vec",
        VectorFunction.REFLECT_ACROSS_PLANE : "Vec",
        VectorFunction.TRIANGLE_AREA_FROM_VECTORS : "Vec",
        VectorFunction.CARTESIAN_TO_SPHERICAL : "Vec",
        VectorFunction.SPHERICAL_TO_CARTESIAN : "Vec",
        VectorFunction.CARTESIAN_TO_CYLINDRICAL : "Vec",
        VectorFunction.CYLINDRICAL_TO_CARTESIAN : "Vec",
        VectorFunction.CARTESIAN_TO_POLAR : "Vec",
        VectorFunction.POLAR_TO_CARTESIAN : "Vec",
        VectorFunction.VECTOR_TO_TEXT : "Vec"
    };

export const LIST_SUFFIX = {
        ListFunction.COUNT : "Lst",
        ListFunction.SUM_OF : "Lst",
        ListFunction.PRODUCT_OF : "Lst",
        ListFunction.MEAN : "Lst",
        ListFunction.MEDIAN : "Lst",
        ListFunction.MODE : "Lst",
        ListFunction.MINIMUM_OF : "Lst",
        ListFunction.MAXIMUM_OF : "Lst",
        ListFunction.RANGE_SPAN : "Lst",
        ListFunction.ARG_MINIMUM : "Lst",
        ListFunction.ARG_MAXIMUM : "Lst",
        ListFunction.VARIANCE_SAMPLE : "Lst",
        ListFunction.VARIANCE_POPULATION : "Lst",
        ListFunction.STDEV_SAMPLE : "Lst",
        ListFunction.STDEV_POPULATION : "Lst",
        ListFunction.ROOT_MEAN_SQUARE : "Lst",
        ListFunction.GEOMETRIC_MEAN : "Lst",
        ListFunction.HARMONIC_MEAN : "Lst",
        ListFunction.PERCENTILE : "Lst",
        ListFunction.SORT_ASCENDING : "Lst",
        ListFunction.SORT_DESCENDING : "Lst",
        ListFunction.REVERSE_LIST : "Lst",
        ListFunction.DEDUPLICATE_LIST : "Lst",
        ListFunction.CUMULATIVE_SUM : "Lst",
        ListFunction.DIFFERENCES : "Lst",
        ListFunction.NORMALIZE_LIST : "Lst",
        ListFunction.SCALE_LIST : "Lst",
        ListFunction.OFFSET_LIST : "Lst",
        ListFunction.ROUND_LIST : "Lst",
        ListFunction.CLAMP_LIST : "Lst",
        ListFunction.ELEMENT_AT : "Lst",
        ListFunction.FIRST_ELEMENT : "Lst",
        ListFunction.LAST_ELEMENT : "Lst",
        ListFunction.SUB_LIST : "Lst",
        ListFunction.ROTATE_LIST : "Lst",
        ListFunction.CONTAINS_VALUE : "Lst",
        ListFunction.INDEX_OF_VALUE : "Lst",
        ListFunction.JOIN_TO_TEXT : "Lst",
        ListFunction.LINSPACE : "Lst",
        ListFunction.RANGE_BY_STEP : "Lst",
        ListFunction.REPEAT_LIST : "Lst",
        ListFunction.CONCATENATE_LISTS : "Lst",
        ListFunction.DOT_LISTS : "Lst",
        ListFunction.WEIGHTED_AVERAGE : "Lst",
        ListFunction.SHUFFLE_LIST : "Lst"
    };

export const MATRIX_SUFFIX = {
        MatrixFunction.DETERMINANT_OF : "Mtx",
        MatrixFunction.INVERSE_OF : "Mtx",
        MatrixFunction.TRANSPOSE_OF : "Mtx",
        MatrixFunction.MULTIPLY_MATRICES : "Mtx",
        MatrixFunction.SOLVE_SYSTEM : "Mtx",
        MatrixFunction.IDENTITY : "Mtx",
        MatrixFunction.MATRIX_NORM : "Mtx",
        MatrixFunction.MATRIX_SIZE : "Mtx"
    };

export const TEXT_SUFFIX = {
        TextFunction.TEXT_LENGTH : "Txt05",
        TextFunction.CONCATENATE : "Txt05",
        TextFunction.CONCATENATE_THREE : "Txt05",
        TextFunction.SUBSTRING_OF : "Txt05",
        TextFunction.LEFT_OF : "Txt05",
        TextFunction.RIGHT_OF : "Txt05",
        TextFunction.CHARACTER_AT : "Txt05",
        TextFunction.INDEX_OF_TEXT : "Txt05",
        TextFunction.LAST_INDEX_OF_TEXT : "Txt05",
        TextFunction.CONTAINS_TEXT : "Txt05",
        TextFunction.STARTS_WITH_TEXT : "Txt05",
        TextFunction.ENDS_WITH_TEXT : "Txt05",
        TextFunction.REPLACE_TEXT : "Txt01",
        TextFunction.REPLACE_REGEX : "Txt01",
        TextFunction.UPPER_CASE : "Txt05",
        TextFunction.LOWER_CASE : "Txt05",
        TextFunction.TITLE_CASE : "Txt05",
        TextFunction.TRIM_TEXT : "Txt05",
        TextFunction.TRIM_START_TEXT : "Txt05",
        TextFunction.TRIM_END_TEXT : "Txt05",
        TextFunction.PAD_START_TEXT : "Txt03",
        TextFunction.PAD_END_TEXT : "Txt03",
        TextFunction.REPEAT_TEXT : "Txt05",
        TextFunction.REVERSE_TEXT : "Txt05",
        TextFunction.SPLIT_TEXT : "Txt02",
        TextFunction.SPLIT_REGEX : "Txt02",
        TextFunction.SPLIT_CHARACTERS : "Txt05",
        TextFunction.JOIN_WORDS : "Txt04",
        TextFunction.COUNT_OCCURRENCES : "Txt05",
        TextFunction.IS_EMPTY : "Txt05",
        TextFunction.TEXT_TO_NUMBER : "Txt05",
        TextFunction.NUMBER_TO_TEXT : "Txt05",
        TextFunction.NUMBER_TO_TEXT_DECIMALS : "Txt05",
        TextFunction.ZERO_PADDED_NUMBER : "Txt05",
        TextFunction.MATCHES_REGEX : "Txt05",
        TextFunction.REGEX_CAPTURES : "Txt05",
        TextFunction.PARSE_JSON_TEXT : "Txt05",
        TextFunction.PRETTY_PRINT_JSON : "Txt05",
        TextFunction.ASCII_CODE : "Txt05",
        TextFunction.CHARACTER_FROM_CODE : "Txt05",
        TextFunction.NUMBER_IN_WORDS : "Txt05",
        TextFunction.TO_ROMAN : "Txt05",
        TextFunction.FROM_ROMAN : "Txt05",
        TextFunction.ORDINAL : "Txt05",
        TextFunction.SAFE_NAME : "Txt05",
        TextFunction.HASH_OF_TEXT : "Txt05",
        TextFunction.ENCODE_TEXT : "Txt05",
        TextFunction.DECODE_TEXT : "Txt05"
    };

export const UNITS_SUFFIX = {
        UnitsFunction.CONVERT : "Unt01",
        UnitsFunction.UNIT_NAMES : "Unt02",
        UnitsFunction.LENGTH_TO_NUMBER : "Unt04",
        UnitsFunction.NUMBER_TO_LENGTH : "Unt04",
        UnitsFunction.STRIP_UNITS : "Unt04",
        UnitsFunction.LENGTH_TO_TEXT : "Unt04",
        UnitsFunction.LENGTH_TO_FRACTION : "Unt04",
        UnitsFunction.FRACTION_TO_LENGTH : "Unt03",
        UnitsFunction.LENGTH_TO_FEET_INCHES : "Unt04",
        UnitsFunction.FEET_INCHES_TO_LENGTH : "Unt03",
        UnitsFunction.ROUND_LENGTH : "Unt04",
        UnitsFunction.ADD_LENGTHS : "Unt04",
        UnitsFunction.SUBTRACT_LENGTHS : "Unt04",
        UnitsFunction.RATIO_OF_LENGTHS : "Unt04",
        UnitsFunction.SCALE_LENGTH : "Unt04",
        UnitsFunction.AREA_TO_NUMBER : "Unt04",
        UnitsFunction.VOLUME_TO_NUMBER : "Unt04"
    };

export const MECHANICAL_SUFFIX = {
        MechanicalFunction.GEAR_PITCH_DIAMETER_MODULE : "Mec01",
        MechanicalFunction.GEAR_PITCH_DIAMETER_DP : "Mec08",
        MechanicalFunction.GEAR_OUTSIDE_DIAMETER : "Mec01",
        MechanicalFunction.GEAR_ROOT_DIAMETER : "Mec02",
        MechanicalFunction.GEAR_BASE_DIAMETER : "Mec03",
        MechanicalFunction.GEAR_ADDENDUM : "Mec04",
        MechanicalFunction.GEAR_DEDENDUM : "Mec05",
        MechanicalFunction.GEAR_CIRCULAR_PITCH : "Mec04",
        MechanicalFunction.GEAR_TOOTH_THICKNESS : "Mec04",
        MechanicalFunction.GEAR_CENTER_DISTANCE : "Mec06",
        MechanicalFunction.GEAR_RATIO : "Mec07",
        MechanicalFunction.MODULE_FROM_DP : "Mec09",
        MechanicalFunction.DP_FROM_MODULE : "Mec04",
        MechanicalFunction.BELT_LENGTH : "Mec10",
        MechanicalFunction.PULLEY_RATIO : "Mec11",
        MechanicalFunction.PULLEY_SPEED : "Mec12",
        MechanicalFunction.CHAIN_LENGTH : "Mec13",
        MechanicalFunction.LEAD_SCREW_TRAVEL : "Mec14",
        MechanicalFunction.LEAD_SCREW_TURNS : "Mec15",
        MechanicalFunction.SPRING_RATE : "Mec16",
        MechanicalFunction.INERTIA_RECTANGLE : "Mec17",
        MechanicalFunction.INERTIA_HOLLOW_RECTANGLE : "Mec18",
        MechanicalFunction.INERTIA_CIRCLE : "Mec19",
        MechanicalFunction.INERTIA_TUBE : "Mec20",
        MechanicalFunction.POLAR_MOMENT_CIRCLE : "Mec19",
        MechanicalFunction.SECTION_MODULUS_RECTANGLE : "Mec17",
        MechanicalFunction.RADIUS_OF_GYRATION_RECTANGLE : "Mec21",
        MechanicalFunction.MASS_FROM_VOLUME : "Mec22",
        MechanicalFunction.DENSITY_FROM_MASS : "Mec23",
        MechanicalFunction.FORCE_FROM_PRESSURE : "Mec24",
        MechanicalFunction.PRESSURE_FROM_FORCE : "Mec25",
        MechanicalFunction.TORQUE_FROM_FORCE : "Mec26",
        MechanicalFunction.BOLT_TORQUE : "Mec27",
        MechanicalFunction.BOLT_STRESS_AREA : "Mec28",
        MechanicalFunction.TAP_DRILL_DIAMETER : "Mec29",
        MechanicalFunction.THREAD_MINOR_DIAMETER : "Mec28",
        MechanicalFunction.THREAD_PITCH_DIAMETER : "Mec28",
        MechanicalFunction.PITCH_FROM_TPI : "Mec30",
        MechanicalFunction.TPI_FROM_PITCH : "Mec31",
        MechanicalFunction.CLEARANCE_HOLE : "Mec32",
        MechanicalFunction.POWER_FROM_TORQUE : "Mec33",
        MechanicalFunction.TORQUE_FROM_POWER : "Mec34",
        MechanicalFunction.RIM_SPEED : "Mec35"
    };

export const SHEET_METAL_SUFFIX = {
        SheetMetalFunction.BEND_ALLOWANCE : "Shm",
        SheetMetalFunction.BEND_DEDUCTION : "Shm",
        SheetMetalFunction.OUTSIDE_SETBACK : "Shm",
        SheetMetalFunction.FLAT_LENGTH : "Shm",
        SheetMetalFunction.K_FROM_BEND_ALLOWANCE : "Shm",
        SheetMetalFunction.K_FROM_BEND_DEDUCTION : "Shm",
        SheetMetalFunction.NEUTRAL_AXIS_RADIUS : "Shm",
        SheetMetalFunction.BEND_LINE_TO_MOULD_LINE : "Shm",
        SheetMetalFunction.MINIMUM_FLANGE : "Shm",
        SheetMetalFunction.BEND_RELIEF_WIDTH : "Shm",
        SheetMetalFunction.SPRINGBACK_ANGLE : "Shm",
        SheetMetalFunction.V_DIE_OPENING : "Shm",
        SheetMetalFunction.AIR_BEND_RADIUS : "Shm",
        SheetMetalFunction.HOLE_TO_BEND : "Shm"
    };

export const MACHINING_SUFFIX = {
        MachiningFunction.RPM_FROM_SURFACE_SPEED : "Mac",
        MachiningFunction.RPM_FROM_SFM : "Mac",
        MachiningFunction.SURFACE_SPEED_FROM_RPM : "Mac",
        MachiningFunction.SFM_FROM_RPM : "Mac",
        MachiningFunction.FEED_RATE : "Mac",
        MachiningFunction.CHIP_LOAD : "Mac",
        MachiningFunction.MATERIAL_REMOVAL_RATE : "Mac",
        MachiningFunction.CHIP_THINNING_FACTOR : "Mac",
        MachiningFunction.CIRCULAR_FEED : "Mac",
        MachiningFunction.DRILL_POINT_LENGTH : "Mac",
        MachiningFunction.DRILL_CYCLE_TIME : "Mac",
        MachiningFunction.TAPPING_FEED : "Mac",
        MachiningFunction.SCALLOP_HEIGHT : "Mac",
        MachiningFunction.STEPOVER_FOR_SCALLOP : "Mac",
        MachiningFunction.BALL_EFFECTIVE_DIAMETER : "Mac"
    };

export const COLOR_SUFFIX = {
        ColorFunction.RGB_TO_HEX : "Clr01",
        ColorFunction.HEX_TO_RGB : "Clr08",
        ColorFunction.HEX_TO_RGB_TEXT : "Clr08",
        ColorFunction.HEX_TO_UNIT_RGB : "Clr08",
        ColorFunction.HSV_TO_RGB : "Clr02",
        ColorFunction.HSV_TO_HEX : "Clr02",
        ColorFunction.RGB_TO_HSV : "Clr01",
        ColorFunction.HSL_TO_RGB : "Clr03",
        ColorFunction.HSL_TO_HEX : "Clr03",
        ColorFunction.RGB_TO_HSL : "Clr01",
        ColorFunction.BLEND_HEX : "Clr05",
        ColorFunction.GRADIENT_HEX : "Clr04",
        ColorFunction.LIGHTEN_HEX : "Clr07",
        ColorFunction.DARKEN_HEX : "Clr07",
        ColorFunction.INVERT_HEX : "Clr08",
        ColorFunction.GRAYSCALE_HEX : "Clr08",
        ColorFunction.LUMINANCE : "Clr08",
        ColorFunction.CONTRAST_RATIO : "Clr06",
        ColorFunction.BEST_TEXT_COLOR : "Clr08"
    };

export const LOGIC_SUFFIX = {
        LogicFunction.IF_NUMBER : "Lgc",
        LogicFunction.IF_TEXT : "Lgc",
        LogicFunction.AND : "Lgc",
        LogicFunction.OR : "Lgc",
        LogicFunction.NOT : "Lgc",
        LogicFunction.XOR : "Lgc",
        LogicFunction.EQUAL_TO : "Lgc",
        LogicFunction.NOT_EQUAL_TO : "Lgc",
        LogicFunction.GREATER_THAN : "Lgc",
        LogicFunction.GREATER_OR_EQUAL : "Lgc",
        LogicFunction.LESS_THAN : "Lgc",
        LogicFunction.LESS_OR_EQUAL : "Lgc",
        LogicFunction.BETWEEN : "Lgc",
        LogicFunction.APPROXIMATELY_EQUAL : "Lgc",
        LogicFunction.COMPARE : "Lgc",
        LogicFunction.IS_EVEN : "Lgc",
        LogicFunction.IS_ODD : "Lgc",
        LogicFunction.IS_PRIME : "Lgc",
        LogicFunction.IS_WHOLE : "Lgc",
        LogicFunction.IS_POSITIVE : "Lgc",
        LogicFunction.IS_NEGATIVE : "Lgc",
        LogicFunction.IS_ZERO : "Lgc",
        LogicFunction.TEXT_EQUAL : "Lgc",
        LogicFunction.TEXT_EQUAL_IGNORE_CASE : "Lgc",
        LogicFunction.BOOLEAN_TO_TEXT : "Lgc",
        LogicFunction.BOOLEAN_TO_NUMBER : "Lgc"
    };

export const RANDOM_SUFFIX = {
        RandomFunction.RANDOM_NUMBER : "Rnd",
        RandomFunction.RANDOM_INTEGER : "Rnd",
        RandomFunction.RANDOM_LIST : "Rnd",
        RandomFunction.TO_HEX : "Rnd",
        RandomFunction.FROM_HEX : "Rnd",
        RandomFunction.TO_BINARY : "Rnd",
        RandomFunction.FROM_BINARY : "Rnd",
        RandomFunction.TO_BASE : "Rnd",
        RandomFunction.FROM_BASE : "Rnd",
        RandomFunction.BITWISE_AND : "Rnd",
        RandomFunction.BITWISE_OR : "Rnd",
        RandomFunction.BITWISE_XOR : "Rnd",
        RandomFunction.BITWISE_NOT : "Rnd",
        RandomFunction.SHIFT_LEFT : "Rnd",
        RandomFunction.SHIFT_RIGHT : "Rnd"
    };

// ===========================================================================================
//  DISPATCH
// ===========================================================================================

function selectedImplementation(definition is map) returns function
{
    const category = definition.category;

    if (category == FunctionCategory.MATH)
        return MATH_IMPLEMENTATION[definition.mathFunction];
    if (category == FunctionCategory.TRIGONOMETRY)
        return TRIG_IMPLEMENTATION[definition.trigFunction];
    if (category == FunctionCategory.GEOMETRY)
        return GEOMETRY_IMPLEMENTATION[definition.geometryFunction];
    if (category == FunctionCategory.VECTOR)
        return VECTOR_IMPLEMENTATION[definition.vectorFunction];
    if (category == FunctionCategory.LIST)
        return LIST_IMPLEMENTATION[definition.listFunction];
    if (category == FunctionCategory.MATRIX)
        return MATRIX_IMPLEMENTATION[definition.matrixFunction];
    if (category == FunctionCategory.TEXT)
        return TEXT_IMPLEMENTATION[definition.textFunction];
    if (category == FunctionCategory.UNITS)
        return UNITS_IMPLEMENTATION[definition.unitsFunction];
    if (category == FunctionCategory.MECHANICAL)
        return MECHANICAL_IMPLEMENTATION[definition.mechanicalFunction];
    if (category == FunctionCategory.SHEET_METAL)
        return SHEET_METAL_IMPLEMENTATION[definition.sheetMetalFunction];
    if (category == FunctionCategory.MACHINING)
        return MACHINING_IMPLEMENTATION[definition.machiningFunction];
    if (category == FunctionCategory.COLOR)
        return COLOR_IMPLEMENTATION[definition.colorFunction];
    if (category == FunctionCategory.LOGIC)
        return LOGIC_IMPLEMENTATION[definition.logicFunction];
    if (category == FunctionCategory.RANDOM)
        return RANDOM_IMPLEMENTATION[definition.randomFunction];

    throw regenError("Pick a category.");
}

/**
 * The implementations read plain slot names (`d.a`, `d.x`, ...). The dialog stores those inputs under
 * suffixed ids so no parameter id is ever declared twice, so unpack them here.
 */
function argumentsFor(definition is map, slots is array, suffix is string) returns map
{
    var out = {};
    for (var slot in slots)
    {
        if (slot == "vector1")
        {
            out.vx = definition["vx" ~ suffix];
            out.vy = definition["vy" ~ suffix];
            out.vz = definition["vz" ~ suffix];
        }
        else if (slot == "areaA")
        {
            const areaUnitLength = LENGTH_UNIT_VALUE[definition["areaUnit" ~ suffix]];
            out.areaA = definition["areaValue" ~ suffix] * areaUnitLength * areaUnitLength;
        }
        else if (slot == "volumeA")
        {
            const volumeUnitLength = LENGTH_UNIT_VALUE[definition["volumeUnit" ~ suffix]];
            out.volumeA = definition["volumeValue" ~ suffix] * volumeUnitLength * volumeUnitLength * volumeUnitLength;
        }
        else if (slot == "vector2")
        {
            out.ux = definition["ux" ~ suffix];
            out.uy = definition["uy" ~ suffix];
            out.uz = definition["uz" ~ suffix];
        }
        else if (slot == "vector3")
        {
            out.wx = definition["wx" ~ suffix];
            out.wy = definition["wy" ~ suffix];
            out.wz = definition["wz" ~ suffix];
        }
        else
        {
            out[slot] = definition[slot ~ suffix];
        }
    }
    return out;
}

function selectedArguments(definition is map) returns map
{
    const category = definition.category;

    if (category == FunctionCategory.MATH)
        return argumentsFor(definition, MATH_SLOTS[definition.mathFunction], MATH_SUFFIX[definition.mathFunction]);
    if (category == FunctionCategory.TRIGONOMETRY)
        return argumentsFor(definition, TRIG_SLOTS[definition.trigFunction], TRIG_SUFFIX[definition.trigFunction]);
    if (category == FunctionCategory.GEOMETRY)
        return argumentsFor(definition, GEOMETRY_SLOTS[definition.geometryFunction], GEOMETRY_SUFFIX[definition.geometryFunction]);
    if (category == FunctionCategory.VECTOR)
        return argumentsFor(definition, VECTOR_SLOTS[definition.vectorFunction], VECTOR_SUFFIX[definition.vectorFunction]);
    if (category == FunctionCategory.LIST)
        return argumentsFor(definition, LIST_SLOTS[definition.listFunction], LIST_SUFFIX[definition.listFunction]);
    if (category == FunctionCategory.MATRIX)
        return argumentsFor(definition, MATRIX_SLOTS[definition.matrixFunction], MATRIX_SUFFIX[definition.matrixFunction]);
    if (category == FunctionCategory.TEXT)
        return argumentsFor(definition, TEXT_SLOTS[definition.textFunction], TEXT_SUFFIX[definition.textFunction]);
    if (category == FunctionCategory.UNITS)
        return argumentsFor(definition, UNITS_SLOTS[definition.unitsFunction], UNITS_SUFFIX[definition.unitsFunction]);
    if (category == FunctionCategory.MECHANICAL)
        return argumentsFor(definition, MECHANICAL_SLOTS[definition.mechanicalFunction], MECHANICAL_SUFFIX[definition.mechanicalFunction]);
    if (category == FunctionCategory.SHEET_METAL)
        return argumentsFor(definition, SHEET_METAL_SLOTS[definition.sheetMetalFunction], SHEET_METAL_SUFFIX[definition.sheetMetalFunction]);
    if (category == FunctionCategory.MACHINING)
        return argumentsFor(definition, MACHINING_SLOTS[definition.machiningFunction], MACHINING_SUFFIX[definition.machiningFunction]);
    if (category == FunctionCategory.COLOR)
        return argumentsFor(definition, COLOR_SLOTS[definition.colorFunction], COLOR_SUFFIX[definition.colorFunction]);
    if (category == FunctionCategory.LOGIC)
        return argumentsFor(definition, LOGIC_SLOTS[definition.logicFunction], LOGIC_SUFFIX[definition.logicFunction]);
    if (category == FunctionCategory.RANDOM)
        return argumentsFor(definition, RANDOM_SLOTS[definition.randomFunction], RANDOM_SUFFIX[definition.randomFunction]);

    throw regenError("Pick a category.");
}

// ===========================================================================================
//  SLOT PREDICATES
// ===========================================================================================
//  Onshape analyses a precondition by reading its `if` conditions literally: each one has to be
//  a comparison with a parameter id on one side. So every "does this function use slot X"
//  test below is written out as an explicit chain of enum comparisons.
//  Functions that get their own labelled branch in a `*Inputs` predicate are left OUT of the
//  generic slot lists here, otherwise the analyser sees the same parameter declared twice.

predicate listUsesM(definition)
{
    definition.listFunction == ListFunction.SUB_LIST;
}

predicate listUsesN(definition)
{
    definition.listFunction == ListFunction.ROUND_LIST ||
        definition.listFunction == ListFunction.ELEMENT_AT ||
        definition.listFunction == ListFunction.SUB_LIST ||
        definition.listFunction == ListFunction.ROTATE_LIST ||
        definition.listFunction == ListFunction.JOIN_TO_TEXT ||
        definition.listFunction == ListFunction.LINSPACE ||
        definition.listFunction == ListFunction.REPEAT_LIST ||
        definition.listFunction == ListFunction.SHUFFLE_LIST;
}

predicate listUsesNumbers(definition)
{
    definition.listFunction == ListFunction.COUNT ||
        definition.listFunction == ListFunction.SUM_OF ||
        definition.listFunction == ListFunction.PRODUCT_OF ||
        definition.listFunction == ListFunction.MEAN ||
        definition.listFunction == ListFunction.MEDIAN ||
        definition.listFunction == ListFunction.MODE ||
        definition.listFunction == ListFunction.MINIMUM_OF ||
        definition.listFunction == ListFunction.MAXIMUM_OF ||
        definition.listFunction == ListFunction.RANGE_SPAN ||
        definition.listFunction == ListFunction.ARG_MINIMUM ||
        definition.listFunction == ListFunction.ARG_MAXIMUM ||
        definition.listFunction == ListFunction.VARIANCE_SAMPLE ||
        definition.listFunction == ListFunction.VARIANCE_POPULATION ||
        definition.listFunction == ListFunction.STDEV_SAMPLE ||
        definition.listFunction == ListFunction.STDEV_POPULATION ||
        definition.listFunction == ListFunction.ROOT_MEAN_SQUARE ||
        definition.listFunction == ListFunction.GEOMETRIC_MEAN ||
        definition.listFunction == ListFunction.HARMONIC_MEAN ||
        definition.listFunction == ListFunction.PERCENTILE ||
        definition.listFunction == ListFunction.SORT_ASCENDING ||
        definition.listFunction == ListFunction.SORT_DESCENDING ||
        definition.listFunction == ListFunction.REVERSE_LIST ||
        definition.listFunction == ListFunction.DEDUPLICATE_LIST ||
        definition.listFunction == ListFunction.CUMULATIVE_SUM ||
        definition.listFunction == ListFunction.DIFFERENCES ||
        definition.listFunction == ListFunction.NORMALIZE_LIST ||
        definition.listFunction == ListFunction.SCALE_LIST ||
        definition.listFunction == ListFunction.OFFSET_LIST ||
        definition.listFunction == ListFunction.ROUND_LIST ||
        definition.listFunction == ListFunction.CLAMP_LIST ||
        definition.listFunction == ListFunction.ELEMENT_AT ||
        definition.listFunction == ListFunction.FIRST_ELEMENT ||
        definition.listFunction == ListFunction.LAST_ELEMENT ||
        definition.listFunction == ListFunction.SUB_LIST ||
        definition.listFunction == ListFunction.ROTATE_LIST ||
        definition.listFunction == ListFunction.CONTAINS_VALUE ||
        definition.listFunction == ListFunction.INDEX_OF_VALUE ||
        definition.listFunction == ListFunction.JOIN_TO_TEXT ||
        definition.listFunction == ListFunction.REPEAT_LIST ||
        definition.listFunction == ListFunction.CONCATENATE_LISTS ||
        definition.listFunction == ListFunction.DOT_LISTS ||
        definition.listFunction == ListFunction.WEIGHTED_AVERAGE ||
        definition.listFunction == ListFunction.SHUFFLE_LIST;
}

predicate listUsesNumbers2(definition)
{
    definition.listFunction == ListFunction.CONCATENATE_LISTS ||
        definition.listFunction == ListFunction.DOT_LISTS ||
        definition.listFunction == ListFunction.WEIGHTED_AVERAGE;
}

predicate listUsesS(definition)
{
    definition.listFunction == ListFunction.JOIN_TO_TEXT;
}

predicate listUsesX(definition)
{
    definition.listFunction == ListFunction.PERCENTILE ||
        definition.listFunction == ListFunction.SCALE_LIST ||
        definition.listFunction == ListFunction.OFFSET_LIST ||
        definition.listFunction == ListFunction.CLAMP_LIST ||
        definition.listFunction == ListFunction.CONTAINS_VALUE ||
        definition.listFunction == ListFunction.INDEX_OF_VALUE ||
        definition.listFunction == ListFunction.LINSPACE ||
        definition.listFunction == ListFunction.RANGE_BY_STEP;
}

predicate listUsesY(definition)
{
    definition.listFunction == ListFunction.CLAMP_LIST ||
        definition.listFunction == ListFunction.LINSPACE ||
        definition.listFunction == ListFunction.RANGE_BY_STEP;
}

predicate listUsesZ(definition)
{
    definition.listFunction == ListFunction.RANGE_BY_STEP;
}

predicate logicUsesFlag(definition)
{
    definition.logicFunction == LogicFunction.IF_NUMBER ||
        definition.logicFunction == LogicFunction.IF_TEXT ||
        definition.logicFunction == LogicFunction.AND ||
        definition.logicFunction == LogicFunction.OR ||
        definition.logicFunction == LogicFunction.NOT ||
        definition.logicFunction == LogicFunction.XOR ||
        definition.logicFunction == LogicFunction.BOOLEAN_TO_TEXT ||
        definition.logicFunction == LogicFunction.BOOLEAN_TO_NUMBER;
}

predicate logicUsesFlag2(definition)
{
    definition.logicFunction == LogicFunction.AND ||
        definition.logicFunction == LogicFunction.OR ||
        definition.logicFunction == LogicFunction.XOR;
}

predicate logicUsesN(definition)
{
    definition.logicFunction == LogicFunction.IS_EVEN ||
        definition.logicFunction == LogicFunction.IS_ODD ||
        definition.logicFunction == LogicFunction.IS_PRIME;
}

predicate logicUsesS(definition)
{
    definition.logicFunction == LogicFunction.IF_TEXT ||
        definition.logicFunction == LogicFunction.TEXT_EQUAL ||
        definition.logicFunction == LogicFunction.TEXT_EQUAL_IGNORE_CASE;
}

predicate logicUsesT(definition)
{
    definition.logicFunction == LogicFunction.IF_TEXT ||
        definition.logicFunction == LogicFunction.TEXT_EQUAL ||
        definition.logicFunction == LogicFunction.TEXT_EQUAL_IGNORE_CASE;
}

predicate logicUsesX(definition)
{
    definition.logicFunction == LogicFunction.IF_NUMBER ||
        definition.logicFunction == LogicFunction.EQUAL_TO ||
        definition.logicFunction == LogicFunction.NOT_EQUAL_TO ||
        definition.logicFunction == LogicFunction.GREATER_THAN ||
        definition.logicFunction == LogicFunction.GREATER_OR_EQUAL ||
        definition.logicFunction == LogicFunction.LESS_THAN ||
        definition.logicFunction == LogicFunction.LESS_OR_EQUAL ||
        definition.logicFunction == LogicFunction.BETWEEN ||
        definition.logicFunction == LogicFunction.APPROXIMATELY_EQUAL ||
        definition.logicFunction == LogicFunction.COMPARE ||
        definition.logicFunction == LogicFunction.IS_WHOLE ||
        definition.logicFunction == LogicFunction.IS_POSITIVE ||
        definition.logicFunction == LogicFunction.IS_NEGATIVE ||
        definition.logicFunction == LogicFunction.IS_ZERO;
}

predicate logicUsesY(definition)
{
    definition.logicFunction == LogicFunction.IF_NUMBER ||
        definition.logicFunction == LogicFunction.EQUAL_TO ||
        definition.logicFunction == LogicFunction.NOT_EQUAL_TO ||
        definition.logicFunction == LogicFunction.GREATER_THAN ||
        definition.logicFunction == LogicFunction.GREATER_OR_EQUAL ||
        definition.logicFunction == LogicFunction.LESS_THAN ||
        definition.logicFunction == LogicFunction.LESS_OR_EQUAL ||
        definition.logicFunction == LogicFunction.BETWEEN ||
        definition.logicFunction == LogicFunction.APPROXIMATELY_EQUAL ||
        definition.logicFunction == LogicFunction.COMPARE;
}

predicate logicUsesZ(definition)
{
    definition.logicFunction == LogicFunction.BETWEEN ||
        definition.logicFunction == LogicFunction.APPROXIMATELY_EQUAL;
}

predicate machiningUsesA(definition)
{
    definition.machiningFunction == MachiningFunction.RPM_FROM_SURFACE_SPEED ||
        definition.machiningFunction == MachiningFunction.RPM_FROM_SFM ||
        definition.machiningFunction == MachiningFunction.SURFACE_SPEED_FROM_RPM ||
        definition.machiningFunction == MachiningFunction.SFM_FROM_RPM ||
        definition.machiningFunction == MachiningFunction.CHIP_THINNING_FACTOR ||
        definition.machiningFunction == MachiningFunction.CIRCULAR_FEED ||
        definition.machiningFunction == MachiningFunction.DRILL_POINT_LENGTH ||
        definition.machiningFunction == MachiningFunction.SCALLOP_HEIGHT ||
        definition.machiningFunction == MachiningFunction.STEPOVER_FOR_SCALLOP ||
        definition.machiningFunction == MachiningFunction.BALL_EFFECTIVE_DIAMETER;
}

predicate machiningUsesB(definition)
{
    definition.machiningFunction == MachiningFunction.FEED_RATE ||
        definition.machiningFunction == MachiningFunction.TAPPING_FEED;
}

predicate machiningUsesC(definition)
{
    definition.machiningFunction == MachiningFunction.MATERIAL_REMOVAL_RATE ||
        definition.machiningFunction == MachiningFunction.DRILL_CYCLE_TIME ||
        definition.machiningFunction == MachiningFunction.BALL_EFFECTIVE_DIAMETER;
}

predicate machiningUsesE(definition)
{
    definition.machiningFunction == MachiningFunction.MATERIAL_REMOVAL_RATE ||
        definition.machiningFunction == MachiningFunction.CHIP_THINNING_FACTOR ||
        definition.machiningFunction == MachiningFunction.SCALLOP_HEIGHT;
}

predicate machiningUsesF(definition)
{
    definition.machiningFunction == MachiningFunction.STEPOVER_FOR_SCALLOP;
}

predicate machiningUsesG(definition)
{
    definition.machiningFunction == MachiningFunction.CIRCULAR_FEED;
}

predicate machiningUsesN(definition)
{
    definition.machiningFunction == MachiningFunction.FEED_RATE ||
        definition.machiningFunction == MachiningFunction.CHIP_LOAD;
}

predicate machiningUsesTheta(definition)
{
    definition.machiningFunction == MachiningFunction.DRILL_POINT_LENGTH;
}

predicate machiningUsesX(definition)
{
    definition.machiningFunction == MachiningFunction.SURFACE_SPEED_FROM_RPM ||
        definition.machiningFunction == MachiningFunction.SFM_FROM_RPM ||
        definition.machiningFunction == MachiningFunction.FEED_RATE ||
        definition.machiningFunction == MachiningFunction.CHIP_LOAD ||
        definition.machiningFunction == MachiningFunction.TAPPING_FEED;
}

predicate machiningUsesY(definition)
{
    definition.machiningFunction == MachiningFunction.RPM_FROM_SURFACE_SPEED ||
        definition.machiningFunction == MachiningFunction.RPM_FROM_SFM;
}

predicate machiningUsesZ(definition)
{
    definition.machiningFunction == MachiningFunction.CHIP_LOAD ||
        definition.machiningFunction == MachiningFunction.MATERIAL_REMOVAL_RATE ||
        definition.machiningFunction == MachiningFunction.CIRCULAR_FEED ||
        definition.machiningFunction == MachiningFunction.DRILL_CYCLE_TIME;
}

predicate mathUsesN(definition)
{
    definition.mathFunction == MathFunction.ROUND_TO_DECIMALS ||
        definition.mathFunction == MathFunction.FACTORIAL ||
        definition.mathFunction == MathFunction.FIBONACCI ||
        definition.mathFunction == MathFunction.PRIME_FACTORS;
}

predicate mathUsesV(definition)
{
    definition.mathFunction == MathFunction.REMAP;
}

predicate mathUsesW(definition)
{
    definition.mathFunction == MathFunction.REMAP;
}

predicate mathUsesX(definition)
{
    definition.mathFunction == MathFunction.ABSOLUTE_VALUE ||
        definition.mathFunction == MathFunction.NEGATE ||
        definition.mathFunction == MathFunction.SIGN ||
        definition.mathFunction == MathFunction.SQUARE_ROOT ||
        definition.mathFunction == MathFunction.CUBE_ROOT ||
        definition.mathFunction == MathFunction.SQUARE ||
        definition.mathFunction == MathFunction.CUBE ||
        definition.mathFunction == MathFunction.RECIPROCAL ||
        definition.mathFunction == MathFunction.EXPONENTIAL ||
        definition.mathFunction == MathFunction.EXPONENTIAL_2 ||
        definition.mathFunction == MathFunction.EXPONENTIAL_10 ||
        definition.mathFunction == MathFunction.NATURAL_LOG ||
        definition.mathFunction == MathFunction.LOG_10 ||
        definition.mathFunction == MathFunction.LOG_2 ||
        definition.mathFunction == MathFunction.LOG_BASE ||
        definition.mathFunction == MathFunction.SINH ||
        definition.mathFunction == MathFunction.COSH ||
        definition.mathFunction == MathFunction.TANH ||
        definition.mathFunction == MathFunction.ASINH ||
        definition.mathFunction == MathFunction.ACOSH ||
        definition.mathFunction == MathFunction.ATANH ||
        definition.mathFunction == MathFunction.ADD ||
        definition.mathFunction == MathFunction.SUBTRACT ||
        definition.mathFunction == MathFunction.MULTIPLY ||
        definition.mathFunction == MathFunction.DIVIDE ||
        definition.mathFunction == MathFunction.MODULO ||
        definition.mathFunction == MathFunction.INTEGER_DIVIDE ||
        definition.mathFunction == MathFunction.POWER ||
        definition.mathFunction == MathFunction.NTH_ROOT ||
        definition.mathFunction == MathFunction.HYPOTENUSE ||
        definition.mathFunction == MathFunction.MINIMUM ||
        definition.mathFunction == MathFunction.MAXIMUM ||
        definition.mathFunction == MathFunction.AVERAGE_OF_TWO ||
        definition.mathFunction == MathFunction.ABSOLUTE_DIFFERENCE ||
        definition.mathFunction == MathFunction.PERCENT_OF ||
        definition.mathFunction == MathFunction.PERCENT_RATIO ||
        definition.mathFunction == MathFunction.PERCENT_CHANGE ||
        definition.mathFunction == MathFunction.GREATEST_COMMON_DIVISOR ||
        definition.mathFunction == MathFunction.LEAST_COMMON_MULTIPLE ||
        definition.mathFunction == MathFunction.COMBINATIONS ||
        definition.mathFunction == MathFunction.PERMUTATIONS ||
        definition.mathFunction == MathFunction.FLOOR ||
        definition.mathFunction == MathFunction.CEILING ||
        definition.mathFunction == MathFunction.ROUND_VALUE ||
        definition.mathFunction == MathFunction.TRUNCATE ||
        definition.mathFunction == MathFunction.FRACTIONAL_PART ||
        definition.mathFunction == MathFunction.ROUND_TO_DECIMALS ||
        definition.mathFunction == MathFunction.ROUND_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.FLOOR_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.CEIL_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.CLAMP_VALUE ||
        definition.mathFunction == MathFunction.INTERPOLATE ||
        definition.mathFunction == MathFunction.INVERSE_INTERPOLATE ||
        definition.mathFunction == MathFunction.REMAP;
}

predicate mathUsesY(definition)
{
    definition.mathFunction == MathFunction.LOG_BASE ||
        definition.mathFunction == MathFunction.ADD ||
        definition.mathFunction == MathFunction.SUBTRACT ||
        definition.mathFunction == MathFunction.MULTIPLY ||
        definition.mathFunction == MathFunction.DIVIDE ||
        definition.mathFunction == MathFunction.MODULO ||
        definition.mathFunction == MathFunction.INTEGER_DIVIDE ||
        definition.mathFunction == MathFunction.POWER ||
        definition.mathFunction == MathFunction.NTH_ROOT ||
        definition.mathFunction == MathFunction.HYPOTENUSE ||
        definition.mathFunction == MathFunction.MINIMUM ||
        definition.mathFunction == MathFunction.MAXIMUM ||
        definition.mathFunction == MathFunction.AVERAGE_OF_TWO ||
        definition.mathFunction == MathFunction.ABSOLUTE_DIFFERENCE ||
        definition.mathFunction == MathFunction.PERCENT_OF ||
        definition.mathFunction == MathFunction.PERCENT_RATIO ||
        definition.mathFunction == MathFunction.PERCENT_CHANGE ||
        definition.mathFunction == MathFunction.GREATEST_COMMON_DIVISOR ||
        definition.mathFunction == MathFunction.LEAST_COMMON_MULTIPLE ||
        definition.mathFunction == MathFunction.COMBINATIONS ||
        definition.mathFunction == MathFunction.PERMUTATIONS ||
        definition.mathFunction == MathFunction.ROUND_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.FLOOR_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.CEIL_TO_MULTIPLE ||
        definition.mathFunction == MathFunction.CLAMP_VALUE ||
        definition.mathFunction == MathFunction.INTERPOLATE ||
        definition.mathFunction == MathFunction.INVERSE_INTERPOLATE ||
        definition.mathFunction == MathFunction.REMAP;
}

predicate mathUsesZ(definition)
{
    definition.mathFunction == MathFunction.CLAMP_VALUE ||
        definition.mathFunction == MathFunction.INTERPOLATE ||
        definition.mathFunction == MathFunction.INVERSE_INTERPOLATE ||
        definition.mathFunction == MathFunction.REMAP;
}

predicate matrixUsesM(definition)
{
    definition.matrixFunction == MatrixFunction.MULTIPLY_MATRICES;
}

predicate matrixUsesN(definition)
{
    definition.matrixFunction == MatrixFunction.DETERMINANT_OF ||
        definition.matrixFunction == MatrixFunction.INVERSE_OF ||
        definition.matrixFunction == MatrixFunction.TRANSPOSE_OF ||
        definition.matrixFunction == MatrixFunction.MULTIPLY_MATRICES ||
        definition.matrixFunction == MatrixFunction.IDENTITY ||
        definition.matrixFunction == MatrixFunction.MATRIX_SIZE;
}

predicate matrixUsesNumbers(definition)
{
    definition.matrixFunction == MatrixFunction.DETERMINANT_OF ||
        definition.matrixFunction == MatrixFunction.INVERSE_OF ||
        definition.matrixFunction == MatrixFunction.TRANSPOSE_OF ||
        definition.matrixFunction == MatrixFunction.MULTIPLY_MATRICES ||
        definition.matrixFunction == MatrixFunction.SOLVE_SYSTEM ||
        definition.matrixFunction == MatrixFunction.MATRIX_NORM ||
        definition.matrixFunction == MatrixFunction.MATRIX_SIZE;
}

predicate matrixUsesNumbers2(definition)
{
    definition.matrixFunction == MatrixFunction.MULTIPLY_MATRICES ||
        definition.matrixFunction == MatrixFunction.SOLVE_SYSTEM;
}

predicate randomUsesM(definition)
{
    definition.randomFunction == RandomFunction.RANDOM_LIST ||
        definition.randomFunction == RandomFunction.TO_BASE ||
        definition.randomFunction == RandomFunction.BITWISE_AND ||
        definition.randomFunction == RandomFunction.BITWISE_OR ||
        definition.randomFunction == RandomFunction.BITWISE_XOR ||
        definition.randomFunction == RandomFunction.BITWISE_NOT ||
        definition.randomFunction == RandomFunction.SHIFT_LEFT ||
        definition.randomFunction == RandomFunction.SHIFT_RIGHT;
}

predicate randomUsesN(definition)
{
    definition.randomFunction == RandomFunction.RANDOM_NUMBER ||
        definition.randomFunction == RandomFunction.RANDOM_INTEGER ||
        definition.randomFunction == RandomFunction.RANDOM_LIST ||
        definition.randomFunction == RandomFunction.TO_HEX ||
        definition.randomFunction == RandomFunction.TO_BINARY ||
        definition.randomFunction == RandomFunction.TO_BASE ||
        definition.randomFunction == RandomFunction.FROM_BASE ||
        definition.randomFunction == RandomFunction.BITWISE_AND ||
        definition.randomFunction == RandomFunction.BITWISE_OR ||
        definition.randomFunction == RandomFunction.BITWISE_XOR ||
        definition.randomFunction == RandomFunction.BITWISE_NOT ||
        definition.randomFunction == RandomFunction.SHIFT_LEFT ||
        definition.randomFunction == RandomFunction.SHIFT_RIGHT;
}

predicate randomUsesS(definition)
{
    definition.randomFunction == RandomFunction.FROM_HEX ||
        definition.randomFunction == RandomFunction.FROM_BINARY ||
        definition.randomFunction == RandomFunction.FROM_BASE;
}

predicate randomUsesX(definition)
{
    definition.randomFunction == RandomFunction.RANDOM_NUMBER ||
        definition.randomFunction == RandomFunction.RANDOM_INTEGER ||
        definition.randomFunction == RandomFunction.RANDOM_LIST;
}

predicate randomUsesY(definition)
{
    definition.randomFunction == RandomFunction.RANDOM_NUMBER ||
        definition.randomFunction == RandomFunction.RANDOM_INTEGER ||
        definition.randomFunction == RandomFunction.RANDOM_LIST;
}

predicate sheetMetalUsesA(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH;
}

predicate sheetMetalUsesB(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.OUTSIDE_SETBACK ||
        definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.NEUTRAL_AXIS_RADIUS ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_LINE_TO_MOULD_LINE ||
        definition.sheetMetalFunction == SheetMetalFunction.MINIMUM_FLANGE ||
        definition.sheetMetalFunction == SheetMetalFunction.HOLE_TO_BEND;
}

predicate sheetMetalUsesC(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.OUTSIDE_SETBACK ||
        definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.NEUTRAL_AXIS_RADIUS ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_LINE_TO_MOULD_LINE ||
        definition.sheetMetalFunction == SheetMetalFunction.MINIMUM_FLANGE ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_RELIEF_WIDTH ||
        definition.sheetMetalFunction == SheetMetalFunction.V_DIE_OPENING ||
        definition.sheetMetalFunction == SheetMetalFunction.HOLE_TO_BEND;
}

predicate sheetMetalUsesE(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH;
}

predicate sheetMetalUsesF(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_DEDUCTION;
}

predicate sheetMetalUsesG(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.AIR_BEND_RADIUS;
}

predicate sheetMetalUsesTheta(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.OUTSIDE_SETBACK ||
        definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.K_FROM_BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_LINE_TO_MOULD_LINE ||
        definition.sheetMetalFunction == SheetMetalFunction.SPRINGBACK_ANGLE;
}

predicate sheetMetalUsesX(definition)
{
    definition.sheetMetalFunction == SheetMetalFunction.BEND_ALLOWANCE ||
        definition.sheetMetalFunction == SheetMetalFunction.BEND_DEDUCTION ||
        definition.sheetMetalFunction == SheetMetalFunction.FLAT_LENGTH ||
        definition.sheetMetalFunction == SheetMetalFunction.NEUTRAL_AXIS_RADIUS ||
        definition.sheetMetalFunction == SheetMetalFunction.SPRINGBACK_ANGLE;
}

predicate textUsesM(definition)
{
    definition.textFunction == TextFunction.SUBSTRING_OF;
}

predicate textUsesN(definition)
{
    definition.textFunction == TextFunction.SUBSTRING_OF ||
        definition.textFunction == TextFunction.LEFT_OF ||
        definition.textFunction == TextFunction.RIGHT_OF ||
        definition.textFunction == TextFunction.CHARACTER_AT ||
        definition.textFunction == TextFunction.REPEAT_TEXT ||
        definition.textFunction == TextFunction.NUMBER_TO_TEXT_DECIMALS ||
        definition.textFunction == TextFunction.ZERO_PADDED_NUMBER ||
        definition.textFunction == TextFunction.CHARACTER_FROM_CODE ||
        definition.textFunction == TextFunction.NUMBER_IN_WORDS ||
        definition.textFunction == TextFunction.TO_ROMAN ||
        definition.textFunction == TextFunction.ORDINAL;
}

predicate textUsesS(definition)
{
    definition.textFunction == TextFunction.TEXT_LENGTH ||
        definition.textFunction == TextFunction.CONCATENATE ||
        definition.textFunction == TextFunction.CONCATENATE_THREE ||
        definition.textFunction == TextFunction.SUBSTRING_OF ||
        definition.textFunction == TextFunction.LEFT_OF ||
        definition.textFunction == TextFunction.RIGHT_OF ||
        definition.textFunction == TextFunction.CHARACTER_AT ||
        definition.textFunction == TextFunction.INDEX_OF_TEXT ||
        definition.textFunction == TextFunction.LAST_INDEX_OF_TEXT ||
        definition.textFunction == TextFunction.CONTAINS_TEXT ||
        definition.textFunction == TextFunction.STARTS_WITH_TEXT ||
        definition.textFunction == TextFunction.ENDS_WITH_TEXT ||
        definition.textFunction == TextFunction.UPPER_CASE ||
        definition.textFunction == TextFunction.LOWER_CASE ||
        definition.textFunction == TextFunction.TITLE_CASE ||
        definition.textFunction == TextFunction.TRIM_TEXT ||
        definition.textFunction == TextFunction.TRIM_START_TEXT ||
        definition.textFunction == TextFunction.TRIM_END_TEXT ||
        definition.textFunction == TextFunction.REPEAT_TEXT ||
        definition.textFunction == TextFunction.REVERSE_TEXT ||
        definition.textFunction == TextFunction.SPLIT_CHARACTERS ||
        definition.textFunction == TextFunction.COUNT_OCCURRENCES ||
        definition.textFunction == TextFunction.IS_EMPTY ||
        definition.textFunction == TextFunction.TEXT_TO_NUMBER ||
        definition.textFunction == TextFunction.MATCHES_REGEX ||
        definition.textFunction == TextFunction.REGEX_CAPTURES ||
        definition.textFunction == TextFunction.PARSE_JSON_TEXT ||
        definition.textFunction == TextFunction.PRETTY_PRINT_JSON ||
        definition.textFunction == TextFunction.ASCII_CODE ||
        definition.textFunction == TextFunction.FROM_ROMAN ||
        definition.textFunction == TextFunction.SAFE_NAME ||
        definition.textFunction == TextFunction.HASH_OF_TEXT ||
        definition.textFunction == TextFunction.ENCODE_TEXT ||
        definition.textFunction == TextFunction.DECODE_TEXT;
}

predicate textUsesT(definition)
{
    definition.textFunction == TextFunction.CONCATENATE ||
        definition.textFunction == TextFunction.CONCATENATE_THREE ||
        definition.textFunction == TextFunction.INDEX_OF_TEXT ||
        definition.textFunction == TextFunction.LAST_INDEX_OF_TEXT ||
        definition.textFunction == TextFunction.CONTAINS_TEXT ||
        definition.textFunction == TextFunction.STARTS_WITH_TEXT ||
        definition.textFunction == TextFunction.ENDS_WITH_TEXT ||
        definition.textFunction == TextFunction.COUNT_OCCURRENCES ||
        definition.textFunction == TextFunction.MATCHES_REGEX ||
        definition.textFunction == TextFunction.REGEX_CAPTURES;
}

predicate textUsesU(definition)
{
    definition.textFunction == TextFunction.CONCATENATE_THREE;
}

predicate textUsesX(definition)
{
    definition.textFunction == TextFunction.NUMBER_TO_TEXT ||
        definition.textFunction == TextFunction.NUMBER_TO_TEXT_DECIMALS ||
        definition.textFunction == TextFunction.ZERO_PADDED_NUMBER;
}

predicate trigUsesA(definition)
{
    definition.trigFunction == TrigFunction.RIGHT_HYPOTENUSE ||
        definition.trigFunction == TrigFunction.RIGHT_LEG ||
        definition.trigFunction == TrigFunction.RIGHT_ANGLE_FROM_LEGS ||
        definition.trigFunction == TrigFunction.RIGHT_OPPOSITE ||
        definition.trigFunction == TrigFunction.RIGHT_ADJACENT ||
        definition.trigFunction == TrigFunction.LAW_OF_COSINES_SIDE ||
        definition.trigFunction == TrigFunction.LAW_OF_COSINES_ANGLE ||
        definition.trigFunction == TrigFunction.LAW_OF_SINES_SIDE ||
        definition.trigFunction == TrigFunction.LAW_OF_SINES_ANGLE ||
        definition.trigFunction == TrigFunction.TRIANGLE_AREA_SAS;
}

predicate trigUsesB(definition)
{
    definition.trigFunction == TrigFunction.RIGHT_HYPOTENUSE ||
        definition.trigFunction == TrigFunction.RIGHT_LEG ||
        definition.trigFunction == TrigFunction.RIGHT_ANGLE_FROM_LEGS ||
        definition.trigFunction == TrigFunction.LAW_OF_COSINES_SIDE ||
        definition.trigFunction == TrigFunction.LAW_OF_COSINES_ANGLE ||
        definition.trigFunction == TrigFunction.LAW_OF_SINES_ANGLE ||
        definition.trigFunction == TrigFunction.TRIANGLE_AREA_SAS;
}

predicate trigUsesC(definition)
{
    definition.trigFunction == TrigFunction.LAW_OF_COSINES_ANGLE;
}

predicate trigUsesPhi(definition)
{
    definition.trigFunction == TrigFunction.LAW_OF_SINES_SIDE ||
        definition.trigFunction == TrigFunction.IS_ANGLE_BETWEEN;
}

predicate trigUsesPsi(definition)
{
    definition.trigFunction == TrigFunction.IS_ANGLE_BETWEEN;
}

predicate trigUsesTheta(definition)
{
    definition.trigFunction == TrigFunction.SINE ||
        definition.trigFunction == TrigFunction.COSINE ||
        definition.trigFunction == TrigFunction.TANGENT ||
        definition.trigFunction == TrigFunction.COSECANT ||
        definition.trigFunction == TrigFunction.SECANT ||
        definition.trigFunction == TrigFunction.COTANGENT ||
        definition.trigFunction == TrigFunction.ANGLE_TO_DEGREES ||
        definition.trigFunction == TrigFunction.ANGLE_TO_RADIANS ||
        definition.trigFunction == TrigFunction.NORMALIZE_360 ||
        definition.trigFunction == TrigFunction.NORMALIZE_180 ||
        definition.trigFunction == TrigFunction.COMPLEMENT ||
        definition.trigFunction == TrigFunction.SUPPLEMENT ||
        definition.trigFunction == TrigFunction.RIGHT_OPPOSITE ||
        definition.trigFunction == TrigFunction.RIGHT_ADJACENT ||
        definition.trigFunction == TrigFunction.LAW_OF_COSINES_SIDE ||
        definition.trigFunction == TrigFunction.LAW_OF_SINES_SIDE ||
        definition.trigFunction == TrigFunction.LAW_OF_SINES_ANGLE ||
        definition.trigFunction == TrigFunction.TRIANGLE_AREA_SAS ||
        definition.trigFunction == TrigFunction.ANGLE_TO_SLOPE ||
        definition.trigFunction == TrigFunction.ANGLE_TO_GRADE ||
        definition.trigFunction == TrigFunction.IS_ANGLE_BETWEEN;
}

predicate trigUsesX(definition)
{
    definition.trigFunction == TrigFunction.ARC_SINE ||
        definition.trigFunction == TrigFunction.ARC_COSINE ||
        definition.trigFunction == TrigFunction.ARC_TANGENT ||
        definition.trigFunction == TrigFunction.ARC_TANGENT_2 ||
        definition.trigFunction == TrigFunction.DEGREES_TO_RADIANS ||
        definition.trigFunction == TrigFunction.RADIANS_TO_DEGREES ||
        definition.trigFunction == TrigFunction.SLOPE_TO_ANGLE ||
        definition.trigFunction == TrigFunction.GRADE_TO_ANGLE;
}

predicate trigUsesY(definition)
{
    definition.trigFunction == TrigFunction.ARC_TANGENT_2 ||
        definition.trigFunction == TrigFunction.SLOPE_TO_ANGLE;
}

predicate unitsUsesA(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_NUMBER ||
        definition.unitsFunction == UnitsFunction.STRIP_UNITS ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_TEXT ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_FRACTION ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_FEET_INCHES ||
        definition.unitsFunction == UnitsFunction.ROUND_LENGTH ||
        definition.unitsFunction == UnitsFunction.ADD_LENGTHS ||
        definition.unitsFunction == UnitsFunction.SUBTRACT_LENGTHS ||
        definition.unitsFunction == UnitsFunction.RATIO_OF_LENGTHS ||
        definition.unitsFunction == UnitsFunction.SCALE_LENGTH;
}

predicate unitsUsesAreaA(definition)
{
    definition.unitsFunction == UnitsFunction.AREA_TO_NUMBER;
}

predicate unitsUsesB(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_FRACTION ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_FEET_INCHES ||
        definition.unitsFunction == UnitsFunction.ROUND_LENGTH ||
        definition.unitsFunction == UnitsFunction.ADD_LENGTHS ||
        definition.unitsFunction == UnitsFunction.SUBTRACT_LENGTHS ||
        definition.unitsFunction == UnitsFunction.RATIO_OF_LENGTHS;
}

predicate unitsUsesFlag(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_TEXT;
}

predicate unitsUsesLengthUnit(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_NUMBER ||
        definition.unitsFunction == UnitsFunction.NUMBER_TO_LENGTH ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_TEXT ||
        definition.unitsFunction == UnitsFunction.AREA_TO_NUMBER ||
        definition.unitsFunction == UnitsFunction.VOLUME_TO_NUMBER;
}

predicate unitsUsesN(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_TEXT;
}

predicate unitsUsesRoundingDirection(definition)
{
    definition.unitsFunction == UnitsFunction.LENGTH_TO_FRACTION ||
        definition.unitsFunction == UnitsFunction.LENGTH_TO_FEET_INCHES ||
        definition.unitsFunction == UnitsFunction.ROUND_LENGTH;
}

predicate unitsUsesVolumeA(definition)
{
    definition.unitsFunction == UnitsFunction.VOLUME_TO_NUMBER;
}

predicate unitsUsesX(definition)
{
    definition.unitsFunction == UnitsFunction.NUMBER_TO_LENGTH ||
        definition.unitsFunction == UnitsFunction.SCALE_LENGTH;
}

predicate vectorUsesPhi(definition)
{
    definition.vectorFunction == VectorFunction.SPHERICAL_TO_CARTESIAN;
}

predicate vectorUsesTheta(definition)
{
    definition.vectorFunction == VectorFunction.ROTATE_ABOUT_AXIS ||
        definition.vectorFunction == VectorFunction.SPHERICAL_TO_CARTESIAN ||
        definition.vectorFunction == VectorFunction.CYLINDRICAL_TO_CARTESIAN ||
        definition.vectorFunction == VectorFunction.POLAR_TO_CARTESIAN;
}

predicate vectorUsesVector1(definition)
{
    definition.vectorFunction == VectorFunction.MAKE_VECTOR ||
        definition.vectorFunction == VectorFunction.MAGNITUDE ||
        definition.vectorFunction == VectorFunction.SQUARED_MAGNITUDE ||
        definition.vectorFunction == VectorFunction.NORMALIZE_VECTOR ||
        definition.vectorFunction == VectorFunction.DOT_PRODUCT ||
        definition.vectorFunction == VectorFunction.CROSS_PRODUCT ||
        definition.vectorFunction == VectorFunction.ANGLE_BETWEEN ||
        definition.vectorFunction == VectorFunction.ADD_VECTORS ||
        definition.vectorFunction == VectorFunction.SUBTRACT_VECTORS ||
        definition.vectorFunction == VectorFunction.SCALE_VECTOR ||
        definition.vectorFunction == VectorFunction.PROJECT_ONTO ||
        definition.vectorFunction == VectorFunction.PERPENDICULAR_COMPONENT ||
        definition.vectorFunction == VectorFunction.PERPENDICULAR_VECTOR ||
        definition.vectorFunction == VectorFunction.SCALAR_TRIPLE_PRODUCT ||
        definition.vectorFunction == VectorFunction.ARE_PARALLEL ||
        definition.vectorFunction == VectorFunction.ARE_PERPENDICULAR ||
        definition.vectorFunction == VectorFunction.DISTANCE_BETWEEN ||
        definition.vectorFunction == VectorFunction.MIDPOINT ||
        definition.vectorFunction == VectorFunction.INTERPOLATE_POINTS ||
        definition.vectorFunction == VectorFunction.ROTATE_ABOUT_AXIS ||
        definition.vectorFunction == VectorFunction.REFLECT_ACROSS_PLANE ||
        definition.vectorFunction == VectorFunction.TRIANGLE_AREA_FROM_VECTORS ||
        definition.vectorFunction == VectorFunction.CARTESIAN_TO_SPHERICAL ||
        definition.vectorFunction == VectorFunction.CARTESIAN_TO_CYLINDRICAL ||
        definition.vectorFunction == VectorFunction.CARTESIAN_TO_POLAR ||
        definition.vectorFunction == VectorFunction.VECTOR_TO_TEXT;
}

predicate vectorUsesVector2(definition)
{
    definition.vectorFunction == VectorFunction.DOT_PRODUCT ||
        definition.vectorFunction == VectorFunction.CROSS_PRODUCT ||
        definition.vectorFunction == VectorFunction.ANGLE_BETWEEN ||
        definition.vectorFunction == VectorFunction.ADD_VECTORS ||
        definition.vectorFunction == VectorFunction.SUBTRACT_VECTORS ||
        definition.vectorFunction == VectorFunction.PROJECT_ONTO ||
        definition.vectorFunction == VectorFunction.PERPENDICULAR_COMPONENT ||
        definition.vectorFunction == VectorFunction.SCALAR_TRIPLE_PRODUCT ||
        definition.vectorFunction == VectorFunction.ARE_PARALLEL ||
        definition.vectorFunction == VectorFunction.ARE_PERPENDICULAR ||
        definition.vectorFunction == VectorFunction.DISTANCE_BETWEEN ||
        definition.vectorFunction == VectorFunction.MIDPOINT ||
        definition.vectorFunction == VectorFunction.INTERPOLATE_POINTS ||
        definition.vectorFunction == VectorFunction.ROTATE_ABOUT_AXIS ||
        definition.vectorFunction == VectorFunction.REFLECT_ACROSS_PLANE ||
        definition.vectorFunction == VectorFunction.TRIANGLE_AREA_FROM_VECTORS;
}

predicate vectorUsesVector3(definition)
{
    definition.vectorFunction == VectorFunction.SCALAR_TRIPLE_PRODUCT;
}

predicate vectorUsesX(definition)
{
    definition.vectorFunction == VectorFunction.SCALE_VECTOR ||
        definition.vectorFunction == VectorFunction.INTERPOLATE_POINTS ||
        definition.vectorFunction == VectorFunction.SPHERICAL_TO_CARTESIAN ||
        definition.vectorFunction == VectorFunction.CYLINDRICAL_TO_CARTESIAN ||
        definition.vectorFunction == VectorFunction.POLAR_TO_CARTESIAN;
}

predicate vectorUsesY(definition)
{
    definition.vectorFunction == VectorFunction.CYLINDRICAL_TO_CARTESIAN;
}

// ===========================================================================================
//  GENERIC INPUT SLOTS
// ===========================================================================================

predicate inputX(definition, suffix)
{
    annotation { "Name" : "x" }
    isReal(definition["x" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputY(definition, suffix)
{
    annotation { "Name" : "y" }
    isReal(definition["y" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputZ(definition, suffix)
{
    annotation { "Name" : "z" }
    isReal(definition["z" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputW(definition, suffix)
{
    annotation { "Name" : "w" }
    isReal(definition["w" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputV(definition, suffix)
{
    annotation { "Name" : "v" }
    isReal(definition["v" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputS(definition, suffix)
{
    annotation { "Name" : "Text" }
    definition["s" ~ suffix] is string;
}

predicate inputT(definition, suffix)
{
    annotation { "Name" : "Second text" }
    definition["t" ~ suffix] is string;
}

predicate inputU(definition, suffix)
{
    annotation { "Name" : "Third text" }
    definition["u" ~ suffix] is string;
}

predicate inputTheta(definition, suffix)
{
    annotation { "Name" : "Angle" }
    isAngle(definition["theta" ~ suffix], ANGLE_360_BOUNDS);
}

predicate inputPhi(definition, suffix)
{
    annotation { "Name" : "Second angle" }
    isAngle(definition["phi" ~ suffix], ANGLE_360_BOUNDS);
}

predicate inputPsi(definition, suffix)
{
    annotation { "Name" : "Third angle" }
    isAngle(definition["psi" ~ suffix], ANGLE_360_BOUNDS);
}

predicate inputFlag(definition, suffix)
{
    annotation { "Name" : "Condition" }
    definition["flag" ~ suffix] is boolean;
}

predicate inputFlag2(definition, suffix)
{
    annotation { "Name" : "Second condition" }
    definition["flag2" ~ suffix] is boolean;
}

predicate inputAreaA(definition, suffix)
{
    annotation { "Name" : "Area" }
    isReal(definition["areaValue" ~ suffix], AREA_VALUE_BOUNDS);
    annotation { "Name" : "Area unit (squared)" }
    definition["areaUnit" ~ suffix] is LengthUnit;
}

predicate inputVolumeA(definition, suffix)
{
    annotation { "Name" : "Volume" }
    isReal(definition["volumeValue" ~ suffix], VOLUME_VALUE_BOUNDS);
    annotation { "Name" : "Volume unit (cubed)" }
    definition["volumeUnit" ~ suffix] is LengthUnit;
}

predicate inputVector1(definition, suffix)
{
    annotation { "Name" : "Vector 1 x" }
    isReal(definition["vx" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 1 y" }
    isReal(definition["vy" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 1 z" }
    isReal(definition["vz" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputVector2(definition, suffix)
{
    annotation { "Name" : "Vector 2 x" }
    isReal(definition["ux" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 2 y" }
    isReal(definition["uy" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 2 z" }
    isReal(definition["uz" ~ suffix], ANY_REAL_BOUNDS);
}

predicate inputVector3(definition, suffix)
{
    annotation { "Name" : "Vector 3 x" }
    isReal(definition["wx" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 3 y" }
    isReal(definition["wy" ~ suffix], ANY_REAL_BOUNDS);
    annotation { "Name" : "Vector 3 z" }
    isReal(definition["wz" ~ suffix], ANY_REAL_BOUNDS);
}

// ===========================================================================================
//  PER CATEGORY INPUTS
// ===========================================================================================

predicate mathInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.mathFunction is MathFunction;

    if (mathUsesX(definition))
        inputX(definition, "Mth");
    if (mathUsesY(definition))
        inputY(definition, "Mth");
    if (mathUsesZ(definition))
        inputZ(definition, "Mth");
    if (mathUsesW(definition))
        inputW(definition, "Mth");
    if (mathUsesV(definition))
        inputV(definition, "Mth");
    if (mathUsesN(definition))
    {
        annotation { "Name" : "n (decimal places when rounding)" }
        isInteger(definition["n" ~ "Mth"], NONNEGATIVE_INTEGER_BOUNDS);
    }
}

predicate trigInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.trigFunction is TrigFunction;

    if (trigUsesX(definition))
        inputX(definition, "Trg");
    if (trigUsesY(definition))
        inputY(definition, "Trg");
    if (trigUsesA(definition))
    {
        annotation { "Name" : "Side a" }
        isLength(definition["a" ~ "Trg"], POSITIVE_LENGTH_BOUNDS);
    }
    if (trigUsesB(definition))
    {
        annotation { "Name" : "Side b" }
        isLength(definition["b" ~ "Trg"], POSITIVE_LENGTH_BOUNDS);
    }
    if (trigUsesC(definition))
    {
        annotation { "Name" : "Side c" }
        isLength(definition["c" ~ "Trg"], POSITIVE_LENGTH_BOUNDS);
    }
    if (trigUsesTheta(definition))
        inputTheta(definition, "Trg");
    if (trigUsesPhi(definition))
        inputPhi(definition, "Trg");
    if (trigUsesPsi(definition))
        inputPsi(definition, "Trg");
}

predicate vectorInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.vectorFunction is VectorFunction;

    if (vectorUsesVector1(definition))
        inputVector1(definition, "Vec");
    if (vectorUsesVector2(definition))
        inputVector2(definition, "Vec");
    if (vectorUsesVector3(definition))
        inputVector3(definition, "Vec");
    if (vectorUsesX(definition))
    {
        annotation { "Name" : "Scale, fraction or radius" }
        isReal(definition["x" ~ "Vec"], ANY_REAL_BOUNDS);
    }
    if (vectorUsesY(definition))
    {
        annotation { "Name" : "Height" }
        isReal(definition["y" ~ "Vec"], ANY_REAL_BOUNDS);
    }
    if (vectorUsesTheta(definition))
    {
        annotation { "Name" : "Angle (polar or azimuth)" }
        isAngle(definition["theta" ~ "Vec"], ANGLE_360_BOUNDS);
    }
    if (vectorUsesPhi(definition))
    {
        annotation { "Name" : "Azimuth angle" }
        isAngle(definition["phi" ~ "Vec"], ANGLE_360_BOUNDS);
    }
}

predicate listInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.listFunction is ListFunction;

    if (listUsesNumbers(definition))
    {
        annotation { "Name" : "Values", "Item name" : "value", "Item label template" : "#valueLst",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
        definition.numbersLst is array;
        for (var item in definition.numbersLst)
        {
            annotation { "Name" : "Value" }
            isReal(item.valueLst, ANY_REAL_BOUNDS);
        }
    }
    if (listUsesNumbers2(definition))
    {
        annotation { "Name" : "Second list", "Item name" : "value", "Item label template" : "#value2Lst",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
        definition.numbers2Lst is array;
        for (var item in definition.numbers2Lst)
        {
            annotation { "Name" : "Value" }
            isReal(item.value2Lst, ANY_REAL_BOUNDS);
        }
    }
    if (listUsesX(definition))
    {
        annotation { "Name" : "x (percentile 0 to 100 for Percentile)" }
        isReal(definition["x" ~ "Lst"], ANY_REAL_BOUNDS);
    }
    if (listUsesY(definition))
        inputY(definition, "Lst");
    if (listUsesZ(definition))
    {
        annotation { "Name" : "Step" }
        isReal(definition["z" ~ "Lst"], ANY_REAL_BOUNDS);
    }
    if (listUsesN(definition))
    {
        annotation { "Name" : "n (index, count, decimal places or seed)" }
        isInteger(definition["n" ~ "Lst"], NONNEGATIVE_INTEGER_BOUNDS);
    }
    if (listUsesM(definition))
    {
        annotation { "Name" : "End index" }
        isInteger(definition["m" ~ "Lst"], NONNEGATIVE_INTEGER_BOUNDS);
    }
    if (listUsesS(definition))
    {
        annotation { "Name" : "Separator" }
        definition["s" ~ "Lst"] is string;
    }
}

predicate matrixInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.matrixFunction is MatrixFunction;

    if (matrixUsesNumbers(definition))
    {
        annotation { "Name" : "Values", "Item name" : "value", "Item label template" : "#valueMtx",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
        definition.numbersMtx is array;
        for (var item in definition.numbersMtx)
        {
            annotation { "Name" : "Value" }
            isReal(item.valueMtx, ANY_REAL_BOUNDS);
        }
    }
    if (matrixUsesN(definition))
    {
        annotation { "Name" : "Columns in the first matrix (size for Identity)" }
        isInteger(definition["n" ~ "Mtx"], POSITIVE_COUNT_BOUNDS);
    }
    if (matrixUsesNumbers2(definition))
    {
        annotation { "Name" : "Second list", "Item name" : "value", "Item label template" : "#value2Mtx",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
        definition.numbers2Mtx is array;
        for (var item in definition.numbers2Mtx)
        {
            annotation { "Name" : "Value" }
            isReal(item.value2Mtx, ANY_REAL_BOUNDS);
        }
    }
    if (matrixUsesM(definition))
    {
        annotation { "Name" : "Columns in the second matrix" }
        isInteger(definition["m" ~ "Mtx"], POSITIVE_COUNT_BOUNDS);
    }
}

predicate textInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.textFunction is TextFunction;

    if (definition.textFunction == TextFunction.REPLACE_TEXT || definition.textFunction == TextFunction.REPLACE_REGEX)
    {
        annotation { "Name" : "Text" }
        definition["s" ~ "Txt01"] is string;
        annotation { "Name" : "Find" }
        definition["t" ~ "Txt01"] is string;
        annotation { "Name" : "Replace with" }
        definition["u" ~ "Txt01"] is string;
    }
    else if (definition.textFunction == TextFunction.SPLIT_TEXT || definition.textFunction == TextFunction.SPLIT_REGEX)
    {
        annotation { "Name" : "Text" }
        definition["s" ~ "Txt02"] is string;
        annotation { "Name" : "Separator" }
        definition["t" ~ "Txt02"] is string;
    }
    else if (definition.textFunction == TextFunction.PAD_START_TEXT || definition.textFunction == TextFunction.PAD_END_TEXT)
    {
        annotation { "Name" : "Text" }
        definition["s" ~ "Txt03"] is string;
        annotation { "Name" : "Total length" }
        isInteger(definition["n" ~ "Txt03"], NONNEGATIVE_INTEGER_BOUNDS);
        annotation { "Name" : "Pad character" }
        definition["t" ~ "Txt03"] is string;
    }
    else if (definition.textFunction == TextFunction.JOIN_WORDS)
    {
        annotation { "Name" : "Words", "Item name" : "word", "Item label template" : "#textTxt04",
                    "UIHint" : UIHint.PREVENT_ARRAY_REORDER }
        definition.wordsTxt04 is array;
        for (var item in definition.wordsTxt04)
        {
            annotation { "Name" : "Word" }
            item.textTxt04 is string;
        }
        annotation { "Name" : "Separator" }
        definition["s" ~ "Txt04"] is string;
    }
    else
    {
        if (textUsesS(definition))
            inputS(definition, "Txt05");
        if (textUsesT(definition))
            inputT(definition, "Txt05");
        if (textUsesU(definition))
            inputU(definition, "Txt05");
        if (textUsesX(definition))
        {
            annotation { "Name" : "Number" }
            isReal(definition["x" ~ "Txt05"], ANY_REAL_BOUNDS);
        }
        if (textUsesN(definition))
        {
            annotation { "Name" : "n (index, character count or decimal places)" }
            isInteger(definition["n" ~ "Txt05"], ANY_INTEGER_BOUNDS);
        }
        if (textUsesM(definition))
        {
            annotation { "Name" : "End index" }
            isInteger(definition["m" ~ "Txt05"], NONNEGATIVE_INTEGER_BOUNDS);
        }
    }
}

predicate logicInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.logicFunction is LogicFunction;

    if (logicUsesFlag(definition))
        inputFlag(definition, "Lgc");
    if (logicUsesFlag2(definition))
        inputFlag2(definition, "Lgc");
    if (logicUsesX(definition))
        inputX(definition, "Lgc");
    if (logicUsesY(definition))
        inputY(definition, "Lgc");
    if (logicUsesZ(definition))
    {
        annotation { "Name" : "Upper limit or tolerance" }
        isReal(definition["z" ~ "Lgc"], ANY_REAL_BOUNDS);
    }
    if (logicUsesN(definition))
    {
        annotation { "Name" : "Whole number" }
        isInteger(definition["n" ~ "Lgc"], ANY_INTEGER_BOUNDS);
    }
    if (logicUsesS(definition))
        inputS(definition, "Lgc");
    if (logicUsesT(definition))
        inputT(definition, "Lgc");
}

predicate randomInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.randomFunction is RandomFunction;

    if (randomUsesN(definition))
    {
        annotation { "Name" : "Seed, whole number or base" }
        isInteger(definition["n" ~ "Rnd"], ANY_INTEGER_BOUNDS);
    }
    if (randomUsesM(definition))
    {
        annotation { "Name" : "Count, base, bit width or places" }
        isInteger(definition["m" ~ "Rnd"], ANY_INTEGER_BOUNDS);
    }
    if (randomUsesX(definition))
    {
        annotation { "Name" : "Lowest" }
        isReal(definition["x" ~ "Rnd"], ANY_REAL_BOUNDS);
    }
    if (randomUsesY(definition))
    {
        annotation { "Name" : "Highest" }
        isReal(definition["y" ~ "Rnd"], ANY_REAL_BOUNDS);
    }
    if (randomUsesS(definition))
    {
        annotation { "Name" : "Digits" }
        definition["s" ~ "Rnd"] is string;
    }
}

predicate colorInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.colorFunction is ColorFunction;

    if (definition.colorFunction == ColorFunction.RGB_TO_HEX ||
        definition.colorFunction == ColorFunction.RGB_TO_HSV ||
        definition.colorFunction == ColorFunction.RGB_TO_HSL)
    {
        annotation { "Name" : "Red (0 to 255)" }
        isReal(definition["x" ~ "Clr01"], CHANNEL_BOUNDS);
        annotation { "Name" : "Green (0 to 255)" }
        isReal(definition["y" ~ "Clr01"], CHANNEL_BOUNDS);
        annotation { "Name" : "Blue (0 to 255)" }
        isReal(definition["z" ~ "Clr01"], CHANNEL_BOUNDS);
    }
    else if (definition.colorFunction == ColorFunction.HSV_TO_RGB || definition.colorFunction == ColorFunction.HSV_TO_HEX)
    {
        annotation { "Name" : "Hue (0 to 360)" }
        isReal(definition["x" ~ "Clr02"], HUE_BOUNDS);
        annotation { "Name" : "Saturation (0 to 1)" }
        isReal(definition["y" ~ "Clr02"], UNIT_INTERVAL_BOUNDS);
        annotation { "Name" : "Value (0 to 1)" }
        isReal(definition["z" ~ "Clr02"], UNIT_INTERVAL_BOUNDS);
    }
    else if (definition.colorFunction == ColorFunction.HSL_TO_RGB || definition.colorFunction == ColorFunction.HSL_TO_HEX)
    {
        annotation { "Name" : "Hue (0 to 360)" }
        isReal(definition["x" ~ "Clr03"], HUE_BOUNDS);
        annotation { "Name" : "Saturation (0 to 1)" }
        isReal(definition["y" ~ "Clr03"], UNIT_INTERVAL_BOUNDS);
        annotation { "Name" : "Lightness (0 to 1)" }
        isReal(definition["z" ~ "Clr03"], UNIT_INTERVAL_BOUNDS);
    }
    else if (definition.colorFunction == ColorFunction.GRADIENT_HEX)
    {
        annotation { "Name" : "First hex color" }
        definition["s" ~ "Clr04"] is string;
        annotation { "Name" : "Middle hex color" }
        definition["t" ~ "Clr04"] is string;
        annotation { "Name" : "Last hex color" }
        definition["u" ~ "Clr04"] is string;
        annotation { "Name" : "Fraction (0 to 1)" }
        isReal(definition["x" ~ "Clr04"], UNIT_INTERVAL_BOUNDS);
    }
    else if (definition.colorFunction == ColorFunction.BLEND_HEX)
    {
        annotation { "Name" : "First hex color" }
        definition["s" ~ "Clr05"] is string;
        annotation { "Name" : "Second hex color" }
        definition["t" ~ "Clr05"] is string;
        annotation { "Name" : "Fraction (0 to 1)" }
        isReal(definition["x" ~ "Clr05"], UNIT_INTERVAL_BOUNDS);
    }
    else if (definition.colorFunction == ColorFunction.CONTRAST_RATIO)
    {
        annotation { "Name" : "First hex color" }
        definition["s" ~ "Clr06"] is string;
        annotation { "Name" : "Second hex color" }
        definition["t" ~ "Clr06"] is string;
    }
    else if (definition.colorFunction == ColorFunction.LIGHTEN_HEX || definition.colorFunction == ColorFunction.DARKEN_HEX)
    {
        annotation { "Name" : "Hex color" }
        definition["s" ~ "Clr07"] is string;
        annotation { "Name" : "Amount (0 to 1)" }
        isReal(definition["x" ~ "Clr07"], UNIT_INTERVAL_BOUNDS);
    }
    else
    {
        annotation { "Name" : "Hex color" }
        definition["s" ~ "Clr08"] is string;
    }
}

predicate unitsInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.unitsFunction is UnitsFunction;

    if (definition.unitsFunction == UnitsFunction.CONVERT)
    {
        annotation { "Name" : "Value" }
        isReal(definition["x" ~ "Unt01"], ANY_REAL_BOUNDS);
        annotation { "Name" : "Unit family" }
        definition["unitFamily" ~ "Unt01"] is UnitFamily;
        annotation { "Name" : "From unit" }
        definition["s" ~ "Unt01"] is string;
        annotation { "Name" : "To unit" }
        definition["t" ~ "Unt01"] is string;
    }
    else if (definition.unitsFunction == UnitsFunction.UNIT_NAMES)
    {
        annotation { "Name" : "Unit family" }
        definition["unitFamily" ~ "Unt02"] is UnitFamily;
    }
    else if (definition.unitsFunction == UnitsFunction.FRACTION_TO_LENGTH ||
        definition.unitsFunction == UnitsFunction.FEET_INCHES_TO_LENGTH)
    {
        annotation { "Name" : "Text" }
        definition["s" ~ "Unt03"] is string;
    }
    else
    {
        if (unitsUsesA(definition))
        {
            annotation { "Name" : "Length" }
            isLength(definition["a" ~ "Unt04"], ANY_LENGTH_BOUNDS);
        }
        if (unitsUsesB(definition))
        {
            annotation { "Name" : "Second length or rounding increment" }
            isLength(definition["b" ~ "Unt04"], POSITIVE_LENGTH_BOUNDS);
        }
        if (unitsUsesAreaA(definition))
        {
            inputAreaA(definition, "Unt04");
        }
        if (unitsUsesVolumeA(definition))
        {
            inputVolumeA(definition, "Unt04");
        }
        if (unitsUsesX(definition))
        {
            annotation { "Name" : "Value or factor" }
            isReal(definition["x" ~ "Unt04"], ANY_REAL_BOUNDS);
        }
        if (unitsUsesLengthUnit(definition))
        {
            annotation { "Name" : "Unit" }
            definition["lengthUnit" ~ "Unt04"] is LengthUnit;
        }
        if (unitsUsesRoundingDirection(definition))
        {
            annotation { "Name" : "Rounding", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition["roundingDirection" ~ "Unt04"] is RoundingDirection;
        }
        if (unitsUsesN(definition))
        {
            annotation { "Name" : "Decimal places" }
            isInteger(definition["n" ~ "Unt04"], NONNEGATIVE_INTEGER_BOUNDS);
        }
        if (unitsUsesFlag(definition))
        {
            annotation { "Name" : "Add the unit suffix" }
            definition["flag" ~ "Unt04"] is boolean;
        }
    }
}

predicate sheetMetalInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.sheetMetalFunction is SheetMetalFunction;

    if (sheetMetalUsesA(definition))
    {
        annotation { "Name" : "Flange 1 (outside)" }
        isLength(definition["a" ~ "Shm"], POSITIVE_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesE(definition))
    {
        annotation { "Name" : "Flange 2 (outside)" }
        isLength(definition["e" ~ "Shm"], POSITIVE_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesF(definition))
    {
        annotation { "Name" : "Known bend allowance or deduction" }
        isLength(definition["f" ~ "Shm"], ANY_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesG(definition))
    {
        annotation { "Name" : "V die opening" }
        isLength(definition["g" ~ "Shm"], POSITIVE_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesC(definition))
    {
        annotation { "Name" : "Material thickness" }
        isLength(definition["c" ~ "Shm"], POSITIVE_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesB(definition))
    {
        annotation { "Name" : "Inside bend radius" }
        isLength(definition["b" ~ "Shm"], POSITIVE_LENGTH_BOUNDS);
    }
    if (sheetMetalUsesTheta(definition))
    {
        annotation { "Name" : "Bend angle" }
        isAngle(definition["theta" ~ "Shm"], ANGLE_STRICT_180_BOUNDS);
    }
    if (sheetMetalUsesX(definition))
    {
        annotation { "Name" : "K factor (springback factor for springback)" }
        isReal(definition["x" ~ "Shm"], K_OR_SPRINGBACK_BOUNDS);
    }
}

predicate machiningInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.machiningFunction is MachiningFunction;

    if (machiningUsesA(definition))
    {
        annotation { "Name" : "Tool or work diameter" }
        isLength(definition["a" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesG(definition))
    {
        annotation { "Name" : "Hole or pocket diameter" }
        isLength(definition["g" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesB(definition))
    {
        annotation { "Name" : "Chip load per tooth or thread pitch" }
        isLength(definition["b" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesC(definition))
    {
        annotation { "Name" : "Depth of cut" }
        isLength(definition["c" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesE(definition))
    {
        annotation { "Name" : "Width of cut or stepover" }
        isLength(definition["e" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesF(definition))
    {
        annotation { "Name" : "Scallop height" }
        isLength(definition["f" ~ "Mac"], POSITIVE_LENGTH_BOUNDS);
    }
    if (machiningUsesN(definition))
    {
        annotation { "Name" : "Number of flutes" }
        isInteger(definition["n" ~ "Mac"], POSITIVE_COUNT_BOUNDS);
    }
    if (machiningUsesX(definition))
    {
        annotation { "Name" : "Spindle speed (rpm)" }
        isReal(definition["x" ~ "Mac"], POSITIVE_REAL_BOUNDS);
    }
    if (machiningUsesY(definition))
    {
        annotation { "Name" : "Surface speed" }
        isReal(definition["y" ~ "Mac"], POSITIVE_REAL_BOUNDS);
    }
    if (machiningUsesZ(definition))
    {
        annotation { "Name" : "Feed rate (mm/min)" }
        isReal(definition["z" ~ "Mac"], POSITIVE_REAL_BOUNDS);
    }
    if (machiningUsesTheta(definition))
    {
        annotation { "Name" : "Drill point angle" }
        isAngle(definition["theta" ~ "Mac"], ANGLE_STRICT_180_BOUNDS);
    }
}

predicate geometryInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.geometryFunction is GeometryFunction;

    if (definition.geometryFunction == GeometryFunction.CIRCLE_AREA ||
        definition.geometryFunction == GeometryFunction.CIRCLE_CIRCUMFERENCE ||
        definition.geometryFunction == GeometryFunction.SPHERE_VOLUME ||
        definition.geometryFunction == GeometryFunction.SPHERE_SURFACE_AREA)
    {
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Geo01"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.CIRCLE_AREA_FROM_DIAMETER)
    {
        annotation { "Name" : "Diameter" }
        isLength(definition["a" ~ "Geo02"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.CIRCLE_DIAMETER_FROM_CIRCUMFERENCE)
    {
        annotation { "Name" : "Circumference" }
        isLength(definition["a" ~ "Geo03"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.CIRCLE_RADIUS_FROM_AREA ||
        definition.geometryFunction == GeometryFunction.SQUARE_SIDE_FROM_AREA)
    {
        inputAreaA(definition, "Geo04");
    }
    else if (definition.geometryFunction == GeometryFunction.SPHERE_RADIUS_FROM_VOLUME)
    {
        inputVolumeA(definition, "Geo05");
    }
    else if (definition.geometryFunction == GeometryFunction.ARC_LENGTH ||
        definition.geometryFunction == GeometryFunction.ARC_CHORD ||
        definition.geometryFunction == GeometryFunction.ARC_SAGITTA ||
        definition.geometryFunction == GeometryFunction.SECTOR_AREA ||
        definition.geometryFunction == GeometryFunction.SEGMENT_AREA ||
        definition.geometryFunction == GeometryFunction.POINT_ON_CIRCLE)
    {
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Geo06"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Angle" }
        isAngle(definition["theta" ~ "Geo06"], ANGLE_360_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.ARC_RADIUS_FROM_CHORD_SAGITTA)
    {
        annotation { "Name" : "Chord" }
        isLength(definition["a" ~ "Geo07"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Sagitta (bulge height)" }
        isLength(definition["b" ~ "Geo07"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.ARC_ANGLE_FROM_CHORD_RADIUS)
    {
        annotation { "Name" : "Chord" }
        isLength(definition["a" ~ "Geo08"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Radius" }
        isLength(definition["b" ~ "Geo08"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.ANNULUS_AREA)
    {
        annotation { "Name" : "Outer radius" }
        isLength(definition["a" ~ "Geo09"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Inner radius" }
        isLength(definition["b" ~ "Geo09"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.ELLIPSE_AREA ||
        definition.geometryFunction == GeometryFunction.ELLIPSE_PERIMETER)
    {
        annotation { "Name" : "Semi axis a" }
        isLength(definition["a" ~ "Geo10"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Semi axis b" }
        isLength(definition["b" ~ "Geo10"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.RECTANGLE_AREA ||
        definition.geometryFunction == GeometryFunction.RECTANGLE_PERIMETER ||
        definition.geometryFunction == GeometryFunction.RECTANGLE_DIAGONAL)
    {
        annotation { "Name" : "Width" }
        isLength(definition["a" ~ "Geo11"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Geo11"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.SQUARE_DIAGONAL ||
        definition.geometryFunction == GeometryFunction.EQUILATERAL_TRIANGLE_AREA)
    {
        annotation { "Name" : "Side length" }
        isLength(definition["a" ~ "Geo12"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TRIANGLE_AREA_BASE_HEIGHT)
    {
        annotation { "Name" : "Base" }
        isLength(definition["a" ~ "Geo13"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Geo13"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TRIANGLE_AREA_HERON ||
        definition.geometryFunction == GeometryFunction.TRIANGLE_PERIMETER ||
        definition.geometryFunction == GeometryFunction.TRIANGLE_INRADIUS ||
        definition.geometryFunction == GeometryFunction.TRIANGLE_CIRCUMRADIUS)
    {
        annotation { "Name" : "Side a" }
        isLength(definition["a" ~ "Geo14"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Side b" }
        isLength(definition["b" ~ "Geo14"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Side c" }
        isLength(definition["c" ~ "Geo14"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TRAPEZOID_AREA)
    {
        annotation { "Name" : "Parallel side 1" }
        isLength(definition["a" ~ "Geo15"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Parallel side 2" }
        isLength(definition["b" ~ "Geo15"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["c" ~ "Geo15"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.POLYGON_AREA ||
        definition.geometryFunction == GeometryFunction.POLYGON_SIDE_FROM_CIRCUMRADIUS ||
        definition.geometryFunction == GeometryFunction.POLYGON_APOTHEM)
    {
        annotation { "Name" : "Number of sides" }
        isInteger(definition["n" ~ "Geo16"], POLYGON_SIDE_BOUNDS);
        annotation { "Name" : "Circumradius" }
        isLength(definition["a" ~ "Geo16"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.POLYGON_PERIMETER ||
        definition.geometryFunction == GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_SIDE)
    {
        annotation { "Name" : "Number of sides" }
        isInteger(definition["n" ~ "Geo17"], POLYGON_SIDE_BOUNDS);
        annotation { "Name" : "Side length" }
        isLength(definition["a" ~ "Geo17"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.POLYGON_CIRCUMRADIUS_FROM_APOTHEM)
    {
        annotation { "Name" : "Number of sides" }
        isInteger(definition["n" ~ "Geo18"], POLYGON_SIDE_BOUNDS);
        annotation { "Name" : "Apothem" }
        isLength(definition["a" ~ "Geo18"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.POLYGON_INTERIOR_ANGLE ||
        definition.geometryFunction == GeometryFunction.POLYGON_EXTERIOR_ANGLE)
    {
        annotation { "Name" : "Number of sides" }
        isInteger(definition["n" ~ "Geo19"], POLYGON_SIDE_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.HEX_ACROSS_CORNERS)
    {
        annotation { "Name" : "Across flats" }
        isLength(definition["a" ~ "Geo20"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.HEX_ACROSS_FLATS)
    {
        annotation { "Name" : "Across corners" }
        isLength(definition["a" ~ "Geo21"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.SPHERE_CAP_VOLUME)
    {
        annotation { "Name" : "Sphere radius" }
        isLength(definition["a" ~ "Geo22"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Cap height" }
        isLength(definition["b" ~ "Geo22"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.CYLINDER_VOLUME ||
        definition.geometryFunction == GeometryFunction.CYLINDER_SURFACE_AREA ||
        definition.geometryFunction == GeometryFunction.CYLINDER_LATERAL_AREA ||
        definition.geometryFunction == GeometryFunction.CONE_VOLUME ||
        definition.geometryFunction == GeometryFunction.CONE_SLANT_HEIGHT ||
        definition.geometryFunction == GeometryFunction.CONE_LATERAL_AREA ||
        definition.geometryFunction == GeometryFunction.CONE_HALF_ANGLE)
    {
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Geo23"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Geo23"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.FRUSTUM_VOLUME ||
        definition.geometryFunction == GeometryFunction.FRUSTUM_SLANT_HEIGHT)
    {
        annotation { "Name" : "Bottom radius" }
        isLength(definition["a" ~ "Geo24"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Top radius" }
        isLength(definition["b" ~ "Geo24"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["c" ~ "Geo24"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.PYRAMID_VOLUME)
    {
        annotation { "Name" : "Base length" }
        isLength(definition["a" ~ "Geo25"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Base width" }
        isLength(definition["b" ~ "Geo25"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["c" ~ "Geo25"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.BOX_VOLUME ||
        definition.geometryFunction == GeometryFunction.BOX_SURFACE_AREA ||
        definition.geometryFunction == GeometryFunction.BOX_DIAGONAL)
    {
        annotation { "Name" : "Length" }
        isLength(definition["a" ~ "Geo26"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Width" }
        isLength(definition["b" ~ "Geo26"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["c" ~ "Geo26"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TORUS_VOLUME ||
        definition.geometryFunction == GeometryFunction.TORUS_SURFACE_AREA)
    {
        annotation { "Name" : "Major radius" }
        isLength(definition["a" ~ "Geo27"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Tube radius" }
        isLength(definition["b" ~ "Geo27"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TUBE_VOLUME)
    {
        annotation { "Name" : "Outside diameter" }
        isLength(definition["a" ~ "Geo28"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Inside diameter" }
        isLength(definition["b" ~ "Geo28"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Length" }
        isLength(definition["c" ~ "Geo28"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TUBE_WALL_AREA)
    {
        annotation { "Name" : "Outside diameter" }
        isLength(definition["a" ~ "Geo29"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Inside diameter" }
        isLength(definition["b" ~ "Geo29"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.HELIX_LENGTH)
    {
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Geo30"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Pitch" }
        isLength(definition["b" ~ "Geo30"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Turns" }
        isReal(definition["x" ~ "Geo30"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.HELIX_LEAD_ANGLE)
    {
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Geo31"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Pitch" }
        isLength(definition["b" ~ "Geo31"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.SPIRAL_LENGTH)
    {
        annotation { "Name" : "Start radius" }
        isLength(definition["a" ~ "Geo32"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Radius growth per turn" }
        isLength(definition["b" ~ "Geo32"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Turns" }
        isReal(definition["x" ~ "Geo32"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TAPER_ANGLE_FROM_RATIO)
    {
        annotation { "Name" : "Taper ratio, 1 in x" }
        isReal(definition["x" ~ "Geo33"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.TAPER_RATIO_FROM_ANGLE)
    {
        annotation { "Name" : "Taper angle" }
        isAngle(definition["theta" ~ "Geo34"], ANGLE_STRICT_90_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.DRAFT_OFFSET)
    {
        annotation { "Name" : "Depth" }
        isLength(definition["a" ~ "Geo35"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Draft angle" }
        isAngle(definition["theta" ~ "Geo35"], ANGLE_STRICT_90_BOUNDS);
    }
    else if (definition.geometryFunction == GeometryFunction.BOLT_CIRCLE_POSITION)
    {
        annotation { "Name" : "Bolt circle diameter" }
        isLength(definition["a" ~ "Geo36"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Number of holes" }
        isInteger(definition["n" ~ "Geo36"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Hole index (starting at 0)" }
        isInteger(definition["m" ~ "Geo36"], NONNEGATIVE_INTEGER_BOUNDS);
        annotation { "Name" : "Start angle" }
        isAngle(definition["theta" ~ "Geo36"], ANGLE_360_ZERO_DEFAULT_BOUNDS);
    }
}

predicate mechanicalInputs(definition)
{
    annotation { "Name" : "Function" }
    definition.mechanicalFunction is MechanicalFunction;

    if (definition.mechanicalFunction == MechanicalFunction.GEAR_PITCH_DIAMETER_MODULE ||
        definition.mechanicalFunction == MechanicalFunction.GEAR_OUTSIDE_DIAMETER)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec01"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Number of teeth" }
        isInteger(definition["n" ~ "Mec01"], POSITIVE_COUNT_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_ROOT_DIAMETER)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec02"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Number of teeth" }
        isInteger(definition["n" ~ "Mec02"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Dedendum factor" }
        isReal(definition["x" ~ "Mec02"], DEDENDUM_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_BASE_DIAMETER)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec03"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Number of teeth" }
        isInteger(definition["n" ~ "Mec03"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Pressure angle" }
        isAngle(definition["theta" ~ "Mec03"], PRESSURE_ANGLE_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_ADDENDUM ||
        definition.mechanicalFunction == MechanicalFunction.GEAR_CIRCULAR_PITCH ||
        definition.mechanicalFunction == MechanicalFunction.GEAR_TOOTH_THICKNESS ||
        definition.mechanicalFunction == MechanicalFunction.DP_FROM_MODULE)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec04"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_DEDENDUM)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec05"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Dedendum factor" }
        isReal(definition["x" ~ "Mec05"], DEDENDUM_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_CENTER_DISTANCE)
    {
        annotation { "Name" : "Module" }
        isLength(definition["a" ~ "Mec06"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Teeth on gear 1" }
        isInteger(definition["n" ~ "Mec06"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Teeth on gear 2" }
        isInteger(definition["m" ~ "Mec06"], POSITIVE_COUNT_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_RATIO)
    {
        annotation { "Name" : "Teeth on driver" }
        isInteger(definition["n" ~ "Mec07"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Teeth on driven" }
        isInteger(definition["m" ~ "Mec07"], POSITIVE_COUNT_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.GEAR_PITCH_DIAMETER_DP)
    {
        annotation { "Name" : "Diametral pitch (per inch)" }
        isReal(definition["x" ~ "Mec08"], POSITIVE_REAL_BOUNDS);
        annotation { "Name" : "Number of teeth" }
        isInteger(definition["n" ~ "Mec08"], POSITIVE_COUNT_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.MODULE_FROM_DP)
    {
        annotation { "Name" : "Diametral pitch (per inch)" }
        isReal(definition["x" ~ "Mec09"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.BELT_LENGTH)
    {
        annotation { "Name" : "Pulley 1 diameter" }
        isLength(definition["a" ~ "Mec10"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Pulley 2 diameter" }
        isLength(definition["b" ~ "Mec10"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Centre distance" }
        isLength(definition["c" ~ "Mec10"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.PULLEY_RATIO)
    {
        annotation { "Name" : "Driver diameter" }
        isLength(definition["a" ~ "Mec11"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Driven diameter" }
        isLength(definition["b" ~ "Mec11"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.PULLEY_SPEED)
    {
        annotation { "Name" : "Driver speed (rpm)" }
        isReal(definition["x" ~ "Mec12"], POSITIVE_REAL_BOUNDS);
        annotation { "Name" : "Driver diameter" }
        isLength(definition["a" ~ "Mec12"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Driven diameter" }
        isLength(definition["b" ~ "Mec12"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.CHAIN_LENGTH)
    {
        annotation { "Name" : "Teeth on sprocket 1" }
        isInteger(definition["n" ~ "Mec13"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Teeth on sprocket 2" }
        isInteger(definition["m" ~ "Mec13"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Chain pitch" }
        isLength(definition["a" ~ "Mec13"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Centre distance" }
        isLength(definition["c" ~ "Mec13"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.LEAD_SCREW_TRAVEL)
    {
        annotation { "Name" : "Lead" }
        isLength(definition["a" ~ "Mec14"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Turns" }
        isReal(definition["x" ~ "Mec14"], ANY_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.LEAD_SCREW_TURNS)
    {
        annotation { "Name" : "Lead" }
        isLength(definition["a" ~ "Mec15"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Travel" }
        isLength(definition["b" ~ "Mec15"], ANY_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.SPRING_RATE)
    {
        annotation { "Name" : "Wire diameter" }
        isLength(definition["a" ~ "Mec16"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Mean coil diameter" }
        isLength(definition["b" ~ "Mec16"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Active coils" }
        isInteger(definition["n" ~ "Mec16"], POSITIVE_COUNT_BOUNDS);
        annotation { "Name" : "Shear modulus (GPa)" }
        isReal(definition["x" ~ "Mec16"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.INERTIA_RECTANGLE ||
        definition.mechanicalFunction == MechanicalFunction.SECTION_MODULUS_RECTANGLE)
    {
        annotation { "Name" : "Width" }
        isLength(definition["a" ~ "Mec17"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Mec17"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.INERTIA_HOLLOW_RECTANGLE)
    {
        annotation { "Name" : "Width" }
        isLength(definition["a" ~ "Mec18"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Mec18"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Wall thickness" }
        isLength(definition["c" ~ "Mec18"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.INERTIA_CIRCLE ||
        definition.mechanicalFunction == MechanicalFunction.POLAR_MOMENT_CIRCLE)
    {
        annotation { "Name" : "Diameter" }
        isLength(definition["a" ~ "Mec19"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.INERTIA_TUBE)
    {
        annotation { "Name" : "Outside diameter" }
        isLength(definition["a" ~ "Mec20"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Inside diameter" }
        isLength(definition["b" ~ "Mec20"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.RADIUS_OF_GYRATION_RECTANGLE)
    {
        annotation { "Name" : "Height" }
        isLength(definition["b" ~ "Mec21"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.MASS_FROM_VOLUME)
    {
        inputVolumeA(definition, "Mec22");
        annotation { "Name" : "Density (kg/m^3)" }
        isReal(definition["x" ~ "Mec22"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.DENSITY_FROM_MASS)
    {
        annotation { "Name" : "Mass (kg)" }
        isReal(definition["x" ~ "Mec23"], POSITIVE_REAL_BOUNDS);
        inputVolumeA(definition, "Mec23");
    }
    else if (definition.mechanicalFunction == MechanicalFunction.FORCE_FROM_PRESSURE)
    {
        annotation { "Name" : "Pressure (Pa)" }
        isReal(definition["x" ~ "Mec24"], ANY_REAL_BOUNDS);
        inputAreaA(definition, "Mec24");
    }
    else if (definition.mechanicalFunction == MechanicalFunction.PRESSURE_FROM_FORCE)
    {
        annotation { "Name" : "Force (N)" }
        isReal(definition["x" ~ "Mec25"], ANY_REAL_BOUNDS);
        inputAreaA(definition, "Mec25");
    }
    else if (definition.mechanicalFunction == MechanicalFunction.TORQUE_FROM_FORCE)
    {
        annotation { "Name" : "Force (N)" }
        isReal(definition["x" ~ "Mec26"], ANY_REAL_BOUNDS);
        annotation { "Name" : "Radius" }
        isLength(definition["a" ~ "Mec26"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.BOLT_TORQUE)
    {
        annotation { "Name" : "Nut factor K" }
        isReal(definition["x" ~ "Mec27"], POSITIVE_REAL_BOUNDS);
        annotation { "Name" : "Bolt nominal diameter" }
        isLength(definition["a" ~ "Mec27"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Preload (N)" }
        isReal(definition["y" ~ "Mec27"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.BOLT_STRESS_AREA ||
        definition.mechanicalFunction == MechanicalFunction.THREAD_MINOR_DIAMETER ||
        definition.mechanicalFunction == MechanicalFunction.THREAD_PITCH_DIAMETER)
    {
        annotation { "Name" : "Major diameter" }
        isLength(definition["a" ~ "Mec28"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Thread pitch" }
        isLength(definition["b" ~ "Mec28"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.TAP_DRILL_DIAMETER)
    {
        annotation { "Name" : "Major diameter" }
        isLength(definition["a" ~ "Mec29"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Thread pitch" }
        isLength(definition["b" ~ "Mec29"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Percent thread engagement" }
        isReal(definition["x" ~ "Mec29"], THREAD_PERCENT_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.PITCH_FROM_TPI)
    {
        annotation { "Name" : "Threads per inch" }
        isReal(definition["x" ~ "Mec30"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.TPI_FROM_PITCH)
    {
        annotation { "Name" : "Thread pitch" }
        isLength(definition["a" ~ "Mec31"], POSITIVE_LENGTH_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.CLEARANCE_HOLE)
    {
        annotation { "Name" : "Nominal diameter" }
        isLength(definition["a" ~ "Mec32"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Clearance factor (1.07 close, 1.12 normal, 1.20 loose)" }
        isReal(definition["x" ~ "Mec32"], CLEARANCE_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.POWER_FROM_TORQUE)
    {
        annotation { "Name" : "Torque (N*m)" }
        isReal(definition["x" ~ "Mec33"], ANY_REAL_BOUNDS);
        annotation { "Name" : "Speed (rpm)" }
        isReal(definition["y" ~ "Mec33"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.TORQUE_FROM_POWER)
    {
        annotation { "Name" : "Power (W)" }
        isReal(definition["x" ~ "Mec34"], ANY_REAL_BOUNDS);
        annotation { "Name" : "Speed (rpm)" }
        isReal(definition["y" ~ "Mec34"], POSITIVE_REAL_BOUNDS);
    }
    else if (definition.mechanicalFunction == MechanicalFunction.RIM_SPEED)
    {
        annotation { "Name" : "Diameter" }
        isLength(definition["a" ~ "Mec35"], POSITIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Speed (rpm)" }
        isReal(definition["x" ~ "Mec35"], POSITIVE_REAL_BOUNDS);
    }
}

// ===========================================================================================
//  THE FEATURE
// ===========================================================================================

/** Trims a result down to something that fits in the feature name. */
function shortResultText(value) returns string
{
    var text = value is string ? value : toString(value);
    text = replace(text, "[\n\r]+", " ");
    if (length(text) > 48)
        text = substring(text, 0, 45) ~ "...";
    return text;
}

annotation {
        "Feature Type Name" : "Functions",
        "Feature Name Template" : "Function: #computedName",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "Calculate a value and store it in a Part Studio variable. Math, trigonometry, geometry, vectors, lists and statistics, matrices, text, unit conversion, mechanical, sheet metal and machining formulas, color and logic."
    }
export const functions = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Output name" }
        definition.outputName is string;

        annotation { "Name" : "Output description" }
        definition.outputDescription is string;

        annotation { "Name" : "Category" }
        definition.category is FunctionCategory;

        if (definition.category == FunctionCategory.MATH)
            mathInputs(definition);
        else if (definition.category == FunctionCategory.TRIGONOMETRY)
            trigInputs(definition);
        else if (definition.category == FunctionCategory.GEOMETRY)
            geometryInputs(definition);
        else if (definition.category == FunctionCategory.VECTOR)
            vectorInputs(definition);
        else if (definition.category == FunctionCategory.LIST)
            listInputs(definition);
        else if (definition.category == FunctionCategory.MATRIX)
            matrixInputs(definition);
        else if (definition.category == FunctionCategory.TEXT)
            textInputs(definition);
        else if (definition.category == FunctionCategory.UNITS)
            unitsInputs(definition);
        else if (definition.category == FunctionCategory.MECHANICAL)
            mechanicalInputs(definition);
        else if (definition.category == FunctionCategory.SHEET_METAL)
            sheetMetalInputs(definition);
        else if (definition.category == FunctionCategory.MACHINING)
            machiningInputs(definition);
        else if (definition.category == FunctionCategory.COLOR)
            colorInputs(definition);
        else if (definition.category == FunctionCategory.LOGIC)
            logicInputs(definition);
        else if (definition.category == FunctionCategory.RANDOM)
            randomInputs(definition);

        annotation { "Name" : "Store the result as text" }
        definition.resultAsText is boolean;
    }
    {
        if (trimString(definition.outputName) == "")
            throw regenError("Give the output a name.", ["outputName"]);

        verifyVariableName(context, definition.outputName, "outputName");

        const implementation = selectedImplementation(definition);
        var result = implementation(selectedArguments(definition));

        if (definition.resultAsText && !(result is string))
            result = toString(result);

        setVariable(context, definition.outputName, result, definition.outputDescription);

        setFeatureComputedParameter(context, id, {
                    "name" : "computedName",
                    "value" : definition.outputName ~ " = " ~ shortResultText(result)
                });
    });

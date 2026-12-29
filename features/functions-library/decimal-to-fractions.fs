FeatureScript 2411;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2411.0");

/**
 * Enum for the rounding direction.
 *
 * @value Up : Rounds up.
 * @value Down : Rounds down.
 * @value Closest : Rounds to the closest.
 */
export enum RoundingDirection
{
    Up,
    Down,
    Closest,
}

/**
 * Converts a length to a string of inches with a fraction, to the nearest 1/256 inch at finest.
 *
 * @param x {length} : The length to convert.
 * @param roundingIncrements {length} : The step to round to.
 * @param roundingDirection {RoundingDirection} : Round up, down or to the closest step.
 *
 * @return {string} : The whole number and fraction, without a unit.
 */
export function decimalToFractionalInches(x is ValueWithUnits, roundingIncrements is ValueWithUnits, roundingDirection is RoundingDirection) returns string
{
    // Applies the rounding direction.
    if (roundingDirection == RoundingDirection.Up)
    {
        x = ceil(x / roundingIncrements) * roundingIncrements;
    }
    else if (roundingDirection == RoundingDirection.Down)
    {
        x = floor(x / roundingIncrements) * roundingIncrements;
    }
    else // Closest
    {
        x = round(x / roundingIncrements) * roundingIncrements;
    }

    // Splits off the whole number of inches.
    var wholeNumber = floor((x + 1e-11 * meter) / inch);
    var remainder = x / inch - wholeNumber;
    var fraction = 1;

    // Doubles the remainder until it is a whole numerator.
    for (var i = 0; i < 8; i += 1)
    {
        if (abs(remainder - round(remainder)) < 1e-11)
        {
            break;
        }
        remainder *= 2;
        fraction *= 2;
    }

    if (fraction == 1)
    {
        return wholeNumber->toString();
    }

    var fractionalPart = round(remainder) ~ "/" ~ fraction;

    if (wholeNumber == 0)
    {
        return fractionalPart->toString();
    }

    return wholeNumber ~ " " ~ fractionalPart;
}

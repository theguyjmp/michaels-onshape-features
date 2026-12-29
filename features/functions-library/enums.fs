FeatureScript 1948;
import(path : "onshape/std/common.fs", version : "1948.0");

/**
 * Enum for the boolean scope of a new body.
 *
 * @value NEW : New.
 * @value ADD : Add.
 * @value SUBTRACT : Subtract.
 * @value INTERSECT : Intersect.
 * @value SPLIT : Split.
 */
export enum BooleonScopeEnumPascoe
{
    annotation { "Name" : "New" }
    NEW,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT,
    annotation { "Name" : "Intersect" }
    INTERSECT,
    annotation { "Name" : "Split" }
    SPLIT
}

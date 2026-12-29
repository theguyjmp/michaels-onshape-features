
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________



// Side panel table code piggy backed off of Neil Cooke's beam features. Thank you Neil!
// https://cad.onshape.com/documents/e15c2c668d138f01242d0c80/w/0664d65a957c7bfba7cfbddd/e/2d5660fc1012df9598f00251
//__________________________________________________________________________________________________________________________

// FeatureScript 1913;
// import(path : "onshape/std/geometry.fs", version : "1913.0");

// FeatureScript 2399;
// import(path : "onshape/std/common.fs", version : "2399.0");

FeatureScript 2679;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2679.0");

// Imports frame attributes and utilities.
import(path : "onshape/std/frameAttributes.fs", version : "2399.0");
import(path : "onshape/std/frameUtils.fs", version : "2399.0");


// Imports CADSharp functions for this feature studio.
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Imports the description image.
descImage::import(path : "3af3ed78a4ee4edb77e44430", version : "9a9c2da67284d992da4de1df");

// Custom table.
export import(path : "4ea9bff59924d93da0beb03e", version : "888bf1ff647090965ac6acf0");

/**
 * Enum for how the table data is entered.
 *
 * @value FROM_CSV : Read from a CSV file.
 * @value MANUAL_ENTRY : Typed into the feature dialog.
 */
export enum CreationType
{
    annotation { "Name" : "From CSV" }
    FROM_CSV,
    annotation { "Name" : "Manual entry" }
    MANUAL_ENTRY
}

/**
 * Enum for the direction in which variables are read from the table.
 *
 * @value COLUMN : Names and values are in columns.
 * @value ROW : Names and values are in rows.
 */
export enum TableReadDirection
{
    annotation { "Name" : "Column" }
    COLUMN,
    annotation { "Name" : "Row" }
    ROW
}

/**
 * Enum for the table column being edited.
 *
 * @value ONE : Column 1.
 * @value TWO : Column 2.
 * @value THREE : Column 3.
 * @value FOUR : Column 4.
 * @value FIVE : Column 5.
 * @value SIX : Column 6.
 * @value SEVEN : Column 7.
 * @value EIGHT : Column 8.
 * @value NINE : Column 9.
 * @value TEN : Column 10.
 * @value ELEVEN : Column 11.
 */
export enum TableColumnEnum
{
    annotation { "Name" : "1" }
    ONE,
    annotation { "Name" : "2" }
    TWO,
    annotation { "Name" : "3" }
    THREE,
    annotation { "Name" : "4" }
    FOUR,
    annotation { "Name" : "5" }
    FIVE,
    annotation { "Name" : "6" }
    SIX,
    annotation { "Name" : "7" }
    SEVEN,
    annotation { "Name" : "8" }
    EIGHT,
    annotation { "Name" : "9" }
    NINE,
    annotation { "Name" : "10" }
    TEN,
    annotation { "Name" : "11" }
    ELEVEN,
}

annotation {
        "Feature Type Name" : "Table",
        "Feature Name Template" : "Table - " ~ "#tableName",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a custom table or cutlist table from either a CSV or manual entry. <br> <br> <b>Tip</b> <br> Cutlist tables can be inserted into drawings via the \"Table data\" composite part.",
        "Description Image" : descImage::BLOB_DATA,
        "Editing Logic Function" : "editLogic"
    }
export const tablePascoe = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Table parameters.
        annotation { "Name" : "Table name", "Default" : "Table 1" }
        definition.tableName is string;

        annotation { "Name" : "\"Cut list\" table for drawing", "Default" : true }
        definition.cutlistTableForDrawing is boolean;

        annotation { "Group Name" : "My Group", "Driving Parameter" : "cutlistTableForDrawing", "Collapsed By Default" : false }
        {
            if (definition.cutlistTableForDrawing)
            {
                annotation { "Name" : "Simplified part for drawing" }
                definition.simplified is boolean;
            }
        }

        // Variable parameters.
        annotation { "Name" : "Create variables", "Default" : false }
        definition.createVariables is boolean;

        annotation { "Group Name" : "My Group", "Driving Parameter" : "createVariables", "Collapsed By Default" : false }
        {
            if (definition.createVariables)
            {
                // Horizontal or by row needs work, hiding this for now.
                annotation { "Name" : "Direction", "UIHint" : [UIHint.HORIZONTAL_ENUM, UIHint.ALWAYS_HIDDEN] }
                definition.tableReadDirection is TableReadDirection;

                annotation { "Name" : "Names (column/row)" }
                isInteger(definition.variableName, { (unitless) : [1, 1, 10000] } as IntegerBoundSpec);

                annotation { "Name" : "Values (column/row)" }
                isInteger(definition.variableValue, { (unitless) : [1, 2, 10000] } as IntegerBoundSpec);

                annotation { "Name" : "Prefix" }
                definition.prefix is string;

                // annotation { "Name" : "Delimiter", "Default" : "_" }
                // definition.delimiter is string;
            }
        }

        // Data source parameters.
        annotation { "Name" : "Creation type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.creationType is CreationType;

        if (definition.creationType == CreationType.FROM_CSV)
        {
            annotation { "Name" : "CSV file" }
            definition.myCsvFile is TableData;
        }

        if (definition.creationType == CreationType.MANUAL_ENTRY)
        {
            // Manual entry parameters.
            annotation { "Name" : "Export to Excel" }
            definition.exportExcel is boolean;

            annotation { "Group Name" : "Export to Excel", "Driving Parameter" : "exportExcel", "Collapsed By Default" : false }
            {
                if (definition.exportExcel)
                {
                    annotation {
                                "Name" : "JSON",
                                "Description" : "Right click to copy.",
                                "UIHint" : UIHint.UNCONFIGURABLE,
                                "Default" : "" }
                    definition.csvData is string;
                }
            }

            annotation { "Name" : "Column", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.column is TableColumnEnum;

            // Row parameters. Each column has its own array and only the selected column is shown.
            if (definition.column == TableColumnEnum.ONE)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name1" }
                definition.rows1 is array;
                for (var row in definition.rows1)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name1 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden1 is boolean;

                    if (!row.isExpressionHidden1)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value1 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression1);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression1 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.TWO)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name2" }
                definition.rows2 is array;
                for (var row in definition.rows2)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name2 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden2 is boolean;

                    if (!row.isExpressionHidden2)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value2 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression2);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression2 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.THREE)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name3" }
                definition.rows3 is array;
                for (var row in definition.rows3)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name3 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden3 is boolean;

                    if (!row.isExpressionHidden3)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value3 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression3);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression3 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.FOUR)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name4" }
                definition.rows4 is array;
                for (var row in definition.rows4)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name4 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden4 is boolean;

                    if (!row.isExpressionHidden4)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value4 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression4);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression4 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.FIVE)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name5" }
                definition.rows5 is array;
                for (var row in definition.rows5)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name5 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden5 is boolean;

                    if (!row.isExpressionHidden5)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value5 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression5);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression5 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.SIX)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name6" }
                definition.rows6 is array;
                for (var row in definition.rows6)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name6 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden6 is boolean;

                    if (!row.isExpressionHidden6)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value6 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression6);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression6 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.SEVEN)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name7" }
                definition.rows7 is array;
                for (var row in definition.rows7)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name7 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden7 is boolean;

                    if (!row.isExpressionHidden7)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value7 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression7);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression7 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.EIGHT)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name8" }
                definition.rows8 is array;
                for (var row in definition.rows8)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name8 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden8 is boolean;

                    if (!row.isExpressionHidden8)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value8 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression8);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression8 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.NINE)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name9" }
                definition.rows9 is array;
                for (var row in definition.rows9)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name9 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden9 is boolean;

                    if (!row.isExpressionHidden9)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value9 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression9);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression9 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.TEN)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name10" }
                definition.rows10 is array;
                for (var row in definition.rows10)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name10 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden10 is boolean;

                    if (!row.isExpressionHidden10)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value10 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression10);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression10 is boolean;
                }
            }
            else if (definition.column == TableColumnEnum.ELEVEN)
            {
                annotation { "Name" : "Rows", "Item name" : "row", "Item label template" : "#name11" }
                definition.rows11 is array;
                for (var row in definition.rows11)
                {
                    annotation { "Name" : "Element name", "UIHint" : UIHint.ALWAYS_HIDDEN, "Default" : "Loading..." }
                    row.name11 is string;

                    annotation { "Name" : "Use variable" } // , "UIHint" : UIHint.ALWAYS_HIDDEN }
                    row.isExpressionHidden11 is boolean;

                    if (!row.isExpressionHidden11)
                    {
                        annotation { "Name" : "Value (abc)" }
                        row.value11 is string;
                    }
                    else
                    {
                        annotation { "Name" : "Value (x=y)" }
                        isAnything(row.expression11);
                    }

                    // annotation { "Name" : "Switch between Expression or Text based input.", "UIHint" : UIHint.OPPOSITE_DIRECTION }
                    // row.isExpression11 is boolean;
                }
            }
        }

        // CADSharp link.
        cadsharpUrlPredicate(definition);
    }
    {
        // Reads the table data from the chosen source.
        var tableData = [];

        if (definition.creationType == CreationType.FROM_CSV) // CSV entry.
        {
            reportFeatureInfo(context, id, "If importing from excel, follow these steps for proper CSV exporting: https://www.ablebits.com/office-addins-blog/change-excel-csv-delimiter/#default");
            tableData = definition.myCsvFile["csvData"];

        }
        else // Manual entry.
        {
            tableData = createTableDataArray(definition);

            // Tells the user how to convert the exported JSON to Excel.
            if (definition.exportExcel)
            {
                reportFeatureInfo(context, id, "Convert JSON to Excel here:ㅤㅤwtools.io/convert-json-to-excelㅤㅤ");
            }
        }

        // Creates the composite part that carries the cut list table.
        if (definition.cutlistTableForDrawing)
            doOneCutlist(context, id, definition, tableData);


        // Stores the table name and data in a variable.
        const tableNumber = getTableNumber(context);

        var tableVar = {};
        tableVar.tableData = tableData;
        tableVar.tableName = getTableName(context, definition);

        setVariable(context, tableVariablePrefix ~ tableNumber, tableVar);



        // Creates a variable from each name and value pair.
        if (definition.createVariables)
        {
            // Converts a sample array string and draws it with debug.
            var s = stringToValue("[4 meter, -5 meter]");
            debug(context, s, DebugColor.RED);

            var rows = tableVar.tableData;

            if (definition.tableReadDirection == TableReadDirection.COLUMN)
            {
                for (var i = 0; i < size(rows); i += 1)
                {
                    const thisRow = rows[i];

                    // Retries with a leading underscore if the name is not a valid variable name.
                    try silent
                    {
                        setVariable(context, thisRow[definition.variableName - 1], stringToValue(thisRow[definition.variableValue - 1]));
                    }
                    catch
                    {
                        setVariable(context, "_" ~ thisRow[definition.variableName - 1], stringToValue(thisRow[definition.variableValue - 1]));
                    }
                }
            }
            // Row direction: measures the table size. No variables are created yet.
            else
            {
                var maxColumns = 0;
                var maxRows = size(rows);

                for (var i = 0; i < size(rows); i += 1)
                {
                    if (size(rows[i]) > maxColumns)
                    {
                        maxColumns = size(rows[i]);
                    }
                }


                var columns = [[]];

                for (var i = 0; i < size(rows); i += 1)
                {
                    const thisRow = rows[i];

                    for (var k = 0; k < size(thisRow); k += 1)
                    {
                        if (k == definition.variableName)
                        {

                        }

                        if (k == definition.variableValue)
                        {

                        }
                    }
                }

                // debug(context, columns, DebugColor.RED);

            }
        }
    },
    {
            selectAllFrames : false,
            columnOverrides : []
        });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Converts a table cell string to a boolean or a value with units where possible.
 * Supports mm, in, ft, m and deg. Text that cannot be converted is returned as it is.
 *
 * @param s {string} : Text of the cell.
 *
 * @return {ValueWithUnits} : The converted value, a boolean, or the text.
 */
function stringToValue(s)
{
    // Converts true and false text to booleans.
    if (s == "true" || s == "True" || s == "TRUE")
    {
        s = true;
        return s;
    }
    else if (s == "false" || s == "False" || s == "FALSE")
    {
        s = false;
        return s;
    }

    // Remove multi spaces.
    try silent
    {
        s = replace(s, "  ", " ");
    }
    try silent
    {
        s = replace(s, "   ", " ");
    }
    try silent
    {
        s = replace(s, "   ", " ");
    }

    // Converts text with a unit suffix to a value with units.
    try silent
    {
        s = replace(s, " mm", "")->stringToNumber() * millimeter;
    }

    try silent
    {
        s = replace(s, " in", "")->stringToNumber() * inch;
    }

    try silent
    {
        s = replace(s, " In", "")->stringToNumber() * inch;
    }

    try silent
    {
        s = replace(s, " IN", "")->stringToNumber() * inch;
    }

    try silent
    {
        s = replace(s, " ft", "")->stringToNumber() * foot;
    }

    try silent
    {
        s = replace(s, " m", "")->stringToNumber() * meter;
    }

    try silent
    {
        s = replace(s, " deg", "")->stringToNumber() * degree;
    }

    // Converts quoted bracket or brace text to a number.
    try silent
    {
        s = replace(s, "\"[", "")->stringToNumber();
        s = replace(s, "]\"", "")->stringToNumber();
    }

    try silent
    {
        s = replace(s, "\"{", "")->stringToNumber();
        s = replace(s, "}\"", "")->stringToNumber();
    }

    return s;
}

// function transposeArrays(arrays is array) returns array
// {
//   var maxSize = 0;
//   for (var arr in arrays)
//       if (size(arr)> maxSize) maxSize = size(arr)

//   arrays = mapArray(arrays, function(arr){
//       return resize(arr, maxSize, undefined);
//   });

//   return zip(arrays);
// }

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a two dimensional array of table values from the row parameters of each column.
 *
 * @param definition {map} : Feature definition holding the row arrays.
 *
 * @return {array} : Rows of the table, each an array of cell values.
 */
function createTableDataArray(definition)
{
    var tableData = [];
    var maxColumnLength = 0;
    var furthestColumnRight = 0;

    // Finds the longest column and the furthest column that has rows.
    for (var k = 1; k < 12; k += 1)
    {
        var column = definition["rows" ~ k];
        if (column == undefined || column == [])
            continue;

        const thisLength = size(column);

        if (thisLength > maxColumnLength)
            maxColumnLength = thisLength;

        const thisColumn = k;

        if (thisColumn > furthestColumnRight)
            furthestColumnRight = thisColumn;
    }

    // Creates an empty table of that size.
    const columnQty = furthestColumnRight + 1;
    tableData = makeArray(maxColumnLength, makeArray(columnQty - 1, ""));

    // Fills each cell with the text value or the expression.
    for (var i = 0; i < columnQty; i += 1)
    {
        var column = definition["rows" ~ i];

        if (column == undefined)
            continue;

        for (var k = 0; k < size(column); k += 1)
        {
            var value;

            if (!column[k]["isExpressionHidden" ~ i])
                value = column[k]["value" ~ i];
            else
                value = column[k]["expression" ~ i]->toString();

            // The element position is adjusted by -1 because the precondition counts from 1, not 0.
            tableData[k][i - 1] = value;
        }
    }

    return tableData;
}

// function createTableDataArrayFromVariableTable(definition)
// {
//     var tableData = [];
//     var maxColumnLength = 0;
//     var furthestColumnRight = 0;


//     var lines = replace(definition.excelString, "Description ", "Description\t");
//         lines = splitByRegexp(lines, "\t");

//     // Variable tables have 4 columns.

//     const columnQty = furthestColumnRight + 1;
//     tableData = makeArray(maxColumnLength, makeArray(columnQty - 1, ""));

//     for (var i = 0; i < columnQty; i += 1)
//     {
//         var column = definition["rows" ~ i];

//         if (column == undefined)
//             continue;

//         for (var k = 0; k < size(column); k += 1)
//         {
//             var value;

//             if (!column[k]["isExpressionHidden" ~ i])
//                 value = column[k]["value" ~ i];
//             else
//                 value = column[k]["expression" ~ i]->toString();

//             // Element position is adjusted by -1 becasue we are counting from 1 not 0 in the precondition
//             tableData[k][i - 1] = value;
//         }
//     }

//     return tableData;
// }


// Reference Niklas E. from Stackoverflow:
// https://stackoverflow.com/questions/60698115/how-to-copy-a-javascript-2d-array-to-clipboard-to-paste-it-in-excel
// function copy2DToClipboard(data is array) {
//   var csv = '', row, cell;
//   for (row = 0; row < size(data); row += 1) {
//     for (cell = 0; cell < data[row].length; cell += 1) {
//       csv += (data[row][cell]+'').replace("/[\n\t]+/g, ' '");
//       if (cell+1 < size(data[row])) csv += '\t';
//     }
//     if (row+1 < size(data)) csv += '\n';
//   }
//   copyTextToClipboard(csv);
// }

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the sketch surface and closed composite part that hold the cut list table of a drawing.
 *
 * @param definition {map} : Feature definition.
 * @param tableData {array} : Rows of the table.
 */
function doOneCutlist(context is Context, id is Id, definition is map, tableData is array)
{
    // Builds the table rows and columns and places a sketch for this table number.
    const rows = tableRows(tableData);
    const columns = tableColumns(tableData);
    const textHeight = 2;
    const tableNumber = getTableNumber(context);
    const sketchPlane = plane(vector(0, 0, -textHeight * 2 * tableNumber) * inch, -XZ_PLANE.normal, YZ_PLANE.normal);
    const tableName = getTableName(context, definition);

    var sketch1 = newSketchOnPlane(context, id + "sketch1", {
            "sketchPlane" : sketchPlane
        });

    // Sketches the table name as text, or a triangle for the simplified part.
    if (!definition.simplified)
    {
        skText(sketch1, "text1", {
                    "text" : "[Table data] - " ~ tableName,
                    "fontName" : "OpenSans-Regular.ttf",
                    "firstCorner" : vector(0, 0) * inch,
                    "secondCorner" : vector(10 * inch, textHeight * inch)
                });
    }
    else
    {
        skRegularPolygon(sketch1, "polygon1", {
                    "center" : vector(0, 0) * inch,
                    "firstVertex" : vector(0, textHeight) * inch,
                    "sides" : 3
                });
    }

    skSolve(sketch1);

    // Turns the sketch regions into surfaces.
    var sketchEntities = qSketchRegion(id + "sketch1", true);

    opExtractSurface(context, id + 1 + "extractFace", {
                "faces" : sketchEntities,
                "offset" : 0 * inch });

    var surfaces = qCreatedBy(id + 1 + "extractFace", EntityType.BODY);

    // Creates the composite part with the table attribute and removes the sketch edges.
    createClosedComposite(context, definition, id, surfaces, { "rows" : rows, "columns" : columns });

    opDeleteBodies(context, id + "deleteBodies1", {
                "entities" : qCreatedBy(id + "sketch1", EntityType.EDGE)
            });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns a string wrapped in double quotes.
 *
 * @param word {string} : Text to quote.
 *
 * @return {string} : The quoted text.
 */
function stringQuotes(word is string)
{
    var newWord = "\"" ~ word ~ "\"";
    return newWord;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the table name, or a numbered default when the name is empty.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {string} : The table name.
 */
function getTableName(context, definition)
{
    const tableNumber = getTableNumber(context);
    const tableName = definition.tableName->isUndefinedOrEmptyString() ? "Table data " ~ tableNumber : definition.tableName;

    return tableName;
}


// Finalize {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a closed composite part and attaches a cut list table to it.
 *
 * @param definition {map} : Feature definition.
 * @param compositePartId : A unique id for the composite part operation.
 * @param frames {query} : Bodies to put in the composite part.
 * @param tableData {map} : Map with the keys rows and columns.
 */
function createClosedComposite(context is Context, definition, compositePartId is Id, frames is Query, tableData is map)
{
    // Creates a closed composite part containing the bodies and attaches the table attribute.
    opCreateCompositePart(context, compositePartId, { "bodies" : frames, "closed" : true });
    const compositePartQuery = qCreatedBy(compositePartId, EntityType.BODY)->qCompositePartTypeFilter(CompositePartType.CLOSED);
    const bodyQuery = qCreatedBy(compositePartId, EntityType.BODY);
    const attribute = cutlistAttribute(compositePartId, table("Cutlist", tableData.columns, tableData.rows, compositePartQuery));
    setCutlistAttribute(context, bodyQuery, attribute);

    // Sets the part color and name.
    setProperty(context, {
                "entities" : bodyQuery,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(1, .2, .05)
            });

    const tableName = getTableName(context, definition);

    setProperty(context, {
                "entities" : bodyQuery,
                "propertyType" : PropertyType.NAME,
                "value" : "[Table data] - " ~ tableName
            });

    // Sets the part to "Not revision managed" and "Exclude from BOM".

    setProperty(context, {
                "entities" : bodyQuery,
                "propertyType" : PropertyType.CUSTOM,
                "customPropertyId" : "57f3fb8efa3416c06701d61d",
                "value" : "true"
            });

    setProperty(context, {
                "entities" : bodyQuery,
                "propertyType" : PropertyType.EXCLUDE_FROM_BOM,
                "value" : true
            });
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates the CADSharp link, default table name and export text when the feature dialog changes.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Current definition.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters that the user has set.
 *
 * @return {map} : The updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);

    // Numbers the default table name.
    if (isCreating && definition.tableName == "Table 1")
    {
        const tableNumber = getTableNumber(context);

        definition.tableName = "Table " ~ tableNumber;
    }

    // Builds the export text with every string value quoted.
    if (definition.exportExcel)
    {
        try
        {
            var data = createTableDataArray(definition);

            for (var i = 0; i < size(data); i += 1)
            {
                for (var k = 0; k < size(data[i]); k += 1)
                {
                    if (data[i][k] is string)
                        data[i][k] = stringQuotes(data[i][k]);
                }
            }

            data = toString(data);

            definition.csvData = data;
        }
    }

    // !!!
    // Edit logic appears to be breaking expressions.

    // Manual table entry
    // for (var k = 1; k < 12; k += 1)
    // {
    //     // Row list on column k
    //     if (definition["rows" ~ k] == undefined)
    //         continue;

    //     // If the old row list on column k does not equal the new row list
    //     if (oldDefinition["rows" ~ k] != definition["rows" ~ k])
    //     {
    //         // Go through each row in the row array for column k
    //         for (var i = 0; i < size(definition["rows" ~ k]); i += 1)
    //         {
    //             // if (size(oldDefinition["rows" ~ k]) == 0)
    //             //     continue;

    //             // name, hidden value for table
    //             // The first two loop is reserved for column name, the rest are the row names
    //             var name = i == 0 ? "Column name" : "Row " ~ toString(i);
    //             definition["rows" ~ k][i]["name" ~ k] = name;



    //             // Commenting out and not using the fancy double boolean approach that is more compact with the opposite direction icon
    //             // Also, Onshape's try catch does not work sometimes.
    //             // try
    //             // {
    //             //     definition["rows" ~ k][i]["isExpressionHidden" ~ k] = definition["rows" ~ k][i]["isExpression" ~ k];
    //             // }
    //             // catch
    //             // {
    //             //     debug(context, "r" ~ i ~ " c" ~ k ~ " changed to " ~ definition["rows" ~ k][i]["isExpression" ~ k], DebugColor.RED);
    //             // }

    //             // try silent
    //             // {
    //             //     if (oldDefinition["rows" ~ k][i]["isExpression" ~ k] != definition["rows" ~ k][i]["isExpression" ~ k])
    //             //     {
    //             //         debug(context, "r" ~ i ~ " c" ~ k ~ " changed to " ~ definition["rows" ~ k][i]["isExpression" ~ k], DebugColor.RED);
    //             //         //definition["rows" ~ k][i]["isExpressionHidden" ~ k] = definition["rows" ~ k][i]["isExpression" ~ k];

    //             //         // Transfer values when switching between types of input
    //             //         if (oldDefinition["rows" ~ k][i]["isExpression" ~ k])
    //             //         {
    //             //             //definition["rows" ~ k][i]["value" ~ k] = toString(definition["rows" ~ k][i]["expression" ~ k]);
    //             //         }
    //             //     }
    //             // }
    //         }
    //     }
    // }

    return definition;
}

// Finalize }

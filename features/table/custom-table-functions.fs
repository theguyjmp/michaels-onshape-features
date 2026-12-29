FeatureScript 2180;
// Imports the standard library.
import(path : "12312312345abcabcabcdeff/786adae2f214595c70568f4a/0bb1ccbe071d83ab5f670342", version : "8f5b329c73530570d1468b81");


// Table code coppied from Neil Cooke's beam feature. Thank you Neil!
// https://cad.onshape.com/documents/e15c2c668d138f01242d0c80/w/0664d65a957c7bfba7cfbddd/e/2d5660fc1012df9598f00251


// Imports the icon.
export icon::import(path : "bb65178d61f231e40fa5b7c1", version : "9406bd257beccf6d0aa5ee30");

// Prefix of the variables that hold table data.
export const tableVariablePrefix = "customTableData";

annotation { "Table Type Name" : "Table", "Icon" : icon::BLOB_DATA }
export const cutListTable = defineTable(function(context is Context, definition is map) returns TableArray
    precondition
    {
    }
    {
        var toReturn = [];

        const tableNumber = getTableNumber(context) - 1; // Subtract 1 to account for the table variable we just created in this feature.

        // Builds one table from each table variable.
        for (var i = 1; i <= tableNumber; i += 1)
        {
            const tableVar = getVariable(context, tableVariablePrefix ~ i);
            const rows = tableRows(tableVar.tableData);
            const columns = tableColumns(tableVar.tableData);
            const tableName = tableVar.tableName;
            const thisTable = table(tableName, columns, rows);

            toReturn = append(toReturn, thisTable);
        }

        return tableArray(toReturn);
    });
    
    /**
     * Counts table variables until one is missing.
     *
     * @return {number} : The index of the first missing table variable.
     */
    export function getTableNumber(context)
{
    var keepSearching = true;
    var count = 0;

    // Loops until a table variable cannot be read.
    while (keepSearching)
    {
        count += 1;

        try silent
        {
            const tableData = getVariable(context, tableVariablePrefix ~ count);
        }
        catch
        {
            keepSearching = false;
        }
    }

    return count;
}

/**
 * Builds table rows from table data whose first row holds the column headers.
 *
 * @param tableData {array} : Array of rows, each an array of cell values.
 *
 * @return {array} : Array of table rows.
 */
export function tableRows(tableData)
{
    var tableRows = [];
    const dataRows = removeElementAt(tableData, 0);
    var columnHeaders = tableData[0];
    columnHeaders = labelColumns(columnHeaders);

    // Maps each cell to its column id.
    for (var b = 0; b < size(dataRows); b += 1)
    {
        var thisRow = {};

        for (var i = 0; i < size(columnHeaders); i += 1)
        {
            if (i + 1 > size(dataRows[b]))
                continue;

            thisRow = mergeMaps(thisRow, { columnHeaders[i] : dataRows[b][i] });
        }

        tableRows = append(tableRows, tableRow(thisRow, qNothing()));
    }

    return tableRows;
}

/**
 * Builds the column definitions from the header row of table data.
 *
 * @param tableData {array} : Array of rows, the first holding the column headers.
 *
 * @return {array} : Array of column definitions.
 */
export function tableColumns(tableData is array)
{
    var tableColumnDef = [];
    const columnHeaders = tableData[0];
    const columnHeaderIds = labelColumns(columnHeaders);

    for (var i = 0; i < size(columnHeaders); i += 1)
        tableColumnDef = append(tableColumnDef, tableColumnDefinition(columnHeaderIds[i], columnHeaders[i]));

    return tableColumnDef;
}

/**
 * Makes column ids unique by adding the column index to each header.
 *
 * @param columns {array} : Array of header strings.
 *
 * @return {array} : Array of column ids.
 */
export function labelColumns(columns is array)
{
    for (var i = 0; i < size(columns); i += 1)
        columns[i] = columns[i] ~ "(" ~ i ~ ")";

    return columns;
}

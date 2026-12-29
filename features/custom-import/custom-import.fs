FeatureScript 2473;
// Imports the standard library.
import(path : "onshape/std/common.fs", version : "2473.0");

// Imports an icon.
icon::import(path : "7ed009833e4e80c947cb2c3b", version : "3996ac1d54d5e1829540f1fd");


annotation { "Feature Type Name" : "Custom import", "Feature Type Description" : "", "Icon" : icon::BLOB_DATA }
export const customImport = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // File parameters.
        annotation { "Name" : "CAD Part File" }
        definition.file is CADImportData;

        // Import option parameters.
        annotation { "Name" : "Allow faulty parts", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
        definition.allowFaultyParts is boolean;

        annotation { "Name" : "Is modifiable", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
        definition.isModifiable is boolean;

        annotation { "Name" : "Import appearances", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : true }
        definition.importAppearances is boolean;

        annotation { "Name" : "Flatten assembly", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : false }
        definition.flatten is boolean;

        annotation { "Name" : "Y axis up", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : false }
        definition.yAxisUp is boolean;

        annotation { "Name" : "Create composite", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE, "Default" : false }
        definition.createComposite is boolean;
    }
    {
        // Imports the CAD file with the chosen options.
        opImportForeign(context, id + "importForeign1", {
                    "blobData" : definition.file,
                    "flatten" : definition.flatten,
                    "importAppearances" : definition.importAppearances,
                    "isModifiable" : definition.isModifiable,
                    "allowFaultyParts" : definition.allowFaultyParts,
                    "yAxisIsUp" : definition.yAxisUp,
                    "createComposite" : definition.createComposite,
                });
    });


//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1837;
import(path : "onshape/std/geometry.fs", version : "1837.0");
// Imports the feature icon and description image.
icon::import(path : "8fc73943b11207220e466c25", version : "919f46ed746192b304ad64fa");
descImage::import(path : "c2943fc5f089b1d162550e53", version : "c0b6f146608d968806126720");

/**
 * Enum for what is created to simulate regeneration time.
 *
 * @value SPHERE : Spheres.
 * @value VARIABLE : Variables.
 */
export enum TestType
{
    annotation { "Name" : "Sphere" }
    SPHERE,
    annotation { "Name" : "Variable" }
    VARIABLE,
}

/**
 * Enum for the sphere diameter.
 *
 * @value METER : 1 meter.
 * @value CENTIMETER : 1 centimeter.
 * @value KILOMETER : 1 kilometer.
 */
export enum Diameter
{
    annotation { "Name" : "1m " }
    METER,
    annotation { "Name" : "1cm" }
    CENTIMETER,
    annotation { "Name" : "1km" }
    KILOMETER
}

// Size and triangle count of each diameter option.
const sizes = {
        METER : { "size" : meter, "triangles" : 6821 },
        CENTIMETER : { "size" : centimeter, "triangles" : 5861 },
        KILOMETER : { "size" : meter * 1000, "triangles" : 6821 },
    };

annotation {
        "Feature Type Name" : "Regen sim",
        "Feature Type Description" : "This feature simulates features by creating a sphere. The sphere will be created as many times as the magnitude entered. <br><br> <b>Magnitude:</b> quantity of spheres created. <br><br> <b>WARNING:</b> With this feature, Onshape slows exponentially after a magnitude of 5,000 and stops functioning after 30,000.",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : descImage::BLOB_DATA }
export const regenSim = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Test type parameters.
        annotation { "Name" : "Type", "UIHint" : UIHint.SHOW_LABEL }
        definition.testType is TestType;

        if (definition.testType == TestType.SPHERE)
        {
            annotation { "Name" : "Diameter", "UIHint" : UIHint.SHOW_LABEL }
            definition.diameter is Diameter;
        }
        else if (definition.testType == TestType.VARIABLE)
        {
            annotation { "Name" : "Variable name", "Default" : "var" }
            definition.variableName is string;

            annotation { "Name" : "Value", "Default" : "\"Value goes here\"" }
            isAnything(definition.variableValue);
        }

        // Quantity and option parameters.
        annotation { "Name" : "Magnitude (qty)", "Description" : "Quantity of spheres to impact regen time." }
        isInteger(definition.magnitude, { (unitless) : [0, 1, 10000000] } as IntegerBoundSpec);

        if (definition.testType == TestType.SPHERE)
        {
            annotation { "Name" : "Delete test bodies" }
            definition.delete is boolean;

            annotation { "Name" : "Create variables" }
            definition.createVariables is boolean;
        }

        annotation { "Name" : "Suppress" }
        definition.suppress is boolean;
    }
    {
        // Warns about very large quantities.
        if (definition.magnitude >= 5000)
        {
            reportFeatureInfo(context, id, "WARNING: With this feature, Onshape slows exponentially after a magnitude of 5,000 and stops functioning after 30,000.");
        }

        if (!definition.suppress)
        {
            var toDelete = qNothing();

            // Creates one sphere or variable per unit of magnitude.
            for (var i = 0; i < definition.magnitude; i += 1)
            {
                if (definition.testType == TestType.SPHERE)
                {
                    opSphere(context, id + i + "sphere", {
                                "radius" : sizes[toString(definition.diameter)].size / 2,
                                "center" : vector(0, 0, 0) * inch
                            });
                    toDelete = qUnion([toDelete, qCreatedBy(id + i + "sphere", EntityType.BODY)]);
                }
                else if (definition.testType == TestType.VARIABLE)
                {
                    setVariable(context, definition.variableName ~ i, definition.variableValue);
                }
            }

            // Deletes the test spheres.
            if (definition.delete && !isQueryEmpty(context, toDelete))
            {
                opDeleteBodies(context, id + "deleteBodies1", {
                            "entities" : toDelete
                        });
            }

            // Stores the estimated triangle count.
            if (definition.createVariables)
                setVariable(context, "triangles", definition.magnitude * sizes[toString(definition.diameter)].triangles);
        }
    });

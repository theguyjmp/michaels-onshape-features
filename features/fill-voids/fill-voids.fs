
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2045;
import(path : "onshape/std/common.fs", version : "2045.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

// Imports the feature icon.
icon::import(path : "03b7788313f4babcab4777a7", version : "a792d1d4487c879abd2f0279");

/**
 * Enum for what the voids are selected from.
 *
 * @value ENTIRE_PART : Entire part.
 * @value FACE_SELECTION : Face selection.
 */
export enum SelectionTypeEnum
{
    annotation { "Name" : "Entire part" }
    ENTIRE_PART,
    annotation { "Name" : "Face selection" }
    FACE_SELECTION,
}


annotation {
        "Feature Type Name" : "Fill voids",
        "Icon" : icon::BLOB_DATA,
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Feature Type Description" : "<b> Summary </b> <br> Fills fully enclosed voids within a part. <br>",
        "Editing Logic Function" : "cadsharpUrlEditLogic" }
export const fillVoids = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        // Selection parameters.
        annotation { "Name" : "Selection type", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.selectionType is SelectionTypeEnum;

        if (definition.selectionType == SelectionTypeEnum.ENTIRE_PART)
        {
            annotation { "Name" : "Part", "Filter" : EntityType.BODY, "MaxNumberOfPicks" : 1 }
            definition.part is Query;
        }
        else
        {
            annotation { "Name" : "Faces", "Filter" : EntityType.FACE }
            definition.faces is Query;
        }

        // Option parameters.
        annotation { "Name" : "Leave open" }
        definition.leaveOpen is boolean;

        // CADSharp link parameters.
        cadsharpUrlPredicate(definition);
    }
    {
        var facesToDelete;

        // Finds the faces of the voids.
        if (definition.selectionType == SelectionTypeEnum.ENTIRE_PART)
        {
            facesToDelete = qInternalFaces(context, id, definition.part);
        }
        else
        {
            facesToDelete = qConnectedFaces2(context, id, definition.faces); // qConnectedFaces(context, id, definition.faces);
        }

        // Highlights the faces.
        debug(context, facesToDelete, DebugColor.CYAN);

        // Deletes the faces, leaving them open if requested or if healing fails.
        try
        {
            if (!definition.leaveOpen)
            {
                opDeleteFace(context, id + "deleteFace1", {
                            "deleteFaces" : facesToDelete,
                            "includeFillet" : false,
                            "capVoid" : false,
                            "leaveOpen" : false
                        });
            }
            else
            {
                opDeleteFace(context, id + "deleteFace3", {
                            "deleteFaces" : facesToDelete,
                            "includeFillet" : false,
                            "capVoid" : false,
                            "leaveOpen" : true
                        });
            }
        }
        catch (error)
        {
            opDeleteFace(context, id + "deleteFace2", {
                        "deleteFaces" : facesToDelete,
                        "includeFillet" : false,
                        "capVoid" : false,
                        "leaveOpen" : true
                    });

            reportFeatureInfo(context, id, "WARNING: Failed to enclose voids!");
        }
    });

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the faces of a body that are not connected to its outer shell.
 *
 * @param body {query} : Part to search.
 *
 * @return {query} : Faces of the internal voids.
 */
function qInternalFaces(context, id, body)
{
    // The face closest to a distant point belongs to the outer shell.
    const veryFarAway = vector(10000, 0, 0) * inch;
    var allPartFaces = qAdjacent(body, AdjacencyType.VERTEX, EntityType.FACE);
    allPartFaces = qAdjacent(allPartFaces, AdjacencyType.EDGE, EntityType.FACE);

    const closestExternalFace = qClosestTo(allPartFaces, veryFarAway);
    const connectedFacesArray = connectedComponents(context, allPartFaces, AdjacencyType.EDGE);

    // Loops through each connected group to find the outer shell.
    var externalFaces;

    for (var i = 0; i < size(connectedFacesArray); i += 1)
    {
        const thisFaces = connectedFacesArray[i]->qUnion();

        if (!isQueryEmpty(context, qIntersection([closestExternalFace, thisFaces])))
        {
            externalFaces = thisFaces;
        }
    }

    const internalFaces = qSubtraction(allPartFaces, externalFaces);

    return internalFaces;
}

/**
 * Returns every connected group of faces that contains a selected face.
 *
 * @param face {query} : Selected faces.
 *
 * @return {query} : All faces in the matching groups.
 */
export function qConnectedFaces(context, id, face)
{
    // Gathers the faces of the part and groups them by connection.
    var allPartFaces = qAdjacent(qOwnerBody(face), AdjacencyType.VERTEX, EntityType.FACE);
    allPartFaces = qAdjacent(allPartFaces, AdjacencyType.EDGE, EntityType.FACE);

    const connectedFacesArray = connectedComponents(context, allPartFaces, AdjacencyType.EDGE);

    var connectedFaces = qNothing();

    // Keeps the groups that contain a selected face.
    for (var i = 0; i < size(connectedFacesArray); i += 1)
    {
        const thisFaces = connectedFacesArray[i]->qUnion();

        if (!isQueryEmpty(context, qIntersection([face, thisFaces])))
        {
            connectedFaces = qUnion([connectedFaces, thisFaces]);
        }
    }

    return connectedFaces;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the faces connected to the selected faces by growing the selection.
 *
 * @param faces {query} : Selected faces.
 *
 * @return {query} : Connected faces.
 */
function qConnectedFaces2(context, id, faces)
{
    const allPartFaces = qAdjacent(qOwnerBody(faces), AdjacencyType.VERTEX, EntityType.FACE);
    const allPartFacesArray = evaluateQuery(context, allPartFaces);

    var connectedFaces = faces;
    var faceCount = 0;
    var keepSearching = true;

    // Adds neighboring faces until the count stops growing.
    while (keepSearching)
    {
        var adjFaces = qAdjacent(connectedFaces, AdjacencyType.EDGE, EntityType.FACE);

        connectedFaces = qUnion([connectedFaces, adjFaces]);

        const newFaceCount = size(evaluateQuery(context, connectedFaces));

        if (newFaceCount == faceCount)
            keepSearching = false;
        else
            faceCount = newFaceCount;
    }

    // Additional queries due to some faces not being picked up.
    connectedFaces = qConvexConnectedFaces(connectedFaces);
    connectedFaces = qConcaveConnectedFaces(connectedFaces);

    return connectedFaces;
}


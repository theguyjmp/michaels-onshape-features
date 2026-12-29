
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 2045;
import(path : "onshape/std/common.fs", version : "2045.0");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/409d65a3744fe434f32bdffc/a75ab01def146a42f55baa7f", version : "381046010d5aea697e433948");

icon::import(path : "03b7788313f4babcab4777a7", version : "a792d1d4487c879abd2f0279");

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

        annotation { "Name" : "Leave open" }
        definition.leaveOpen is boolean;

        cadsharpUrlPredicate(definition);
    }
    {
        var facesToDelete;

        if (definition.selectionType == SelectionTypeEnum.ENTIRE_PART)
        {
            facesToDelete = qInternalFaces(context, id, definition.part);
        }
        else
        {
            facesToDelete = qConnectedFaces2(context, id, definition.faces); // qConnectedFaces(context, id, definition.faces);
        }

        debug(context, facesToDelete, DebugColor.CYAN);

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

function qInternalFaces(context, id, body)
{
    const veryFarAway = vector(10000, 0, 0) * inch;
    var allPartFaces = qAdjacent(body, AdjacencyType.VERTEX, EntityType.FACE);
    allPartFaces = qAdjacent(allPartFaces, AdjacencyType.EDGE, EntityType.FACE);

    const closestExternalFace = qClosestTo(allPartFaces, veryFarAway);
    const connectedFacesArray = connectedComponents(context, allPartFaces, AdjacencyType.EDGE);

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

export function qConnectedFaces(context, id, face)
{
    var allPartFaces = qAdjacent(qOwnerBody(face), AdjacencyType.VERTEX, EntityType.FACE);
    allPartFaces = qAdjacent(allPartFaces, AdjacencyType.EDGE, EntityType.FACE);

    const connectedFacesArray = connectedComponents(context, allPartFaces, AdjacencyType.EDGE);

    var connectedFaces = qNothing();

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

function qConnectedFaces2(context, id, faces)
{
    const allPartFaces = qAdjacent(qOwnerBody(faces), AdjacencyType.VERTEX, EntityType.FACE);
    const allPartFacesArray = evaluateQuery(context, allPartFaces);

    var connectedFaces = faces;
    var faceCount = 0;
    var keepSearching = true;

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


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// This script goes on the parent object that holds all the puzzle tiles.
// It shuffles the tiles when the puzzle starts, and can check whether
// the tiles have all been rotated back into their original, solved positions.
public class puzzleshuffle : MonoBehaviour
{
    // Every rotating tile that belongs to this puzzle.
    // This fills itself automatically in Start() - no need to drag tiles in manually.
    public List<puzzlerotation> tileList = new List<puzzlerotation>();

    // The "solved" rotation for each tile, recorded before shuffling begins.
    public List<Vector3> solvedList = new List<Vector3>();

    // How many shuffle passes to do. More passes = more scrambled.
    public int shuffleAmount = 6;

    // The two possible spin directions: clockwise (1) or counter-clockwise (-1).
    int[] directions = new int[] { 1, -1 };

    // Drag your on-screen "Feedback" text object here in the Inspector.
    public TMP_Text feedbackText;

    public bool isSolved = false;

public int solvedPieces = 0;
public int totalPieces;
public SpriteRenderer doorRenderer;
public Sprite unlockedDoorSprite;  
 
    void Start()
    {
        // Find every puzzlerotation script on this object's children and store them.
        tileList.AddRange(GetComponentsInChildren<puzzlerotation>());
    totalPieces = GetComponentsInChildren<puzzlerotation>().Length;
        ShufflePuzzle();
    }

    void ShufflePuzzle()
    {
        //for each new call
        solvedList.Clear();
        // Before scrambling anything, remember each tile's current rotation.
        // This is what "solved" looks like, and what we'll compare against later.
        foreach (puzzlerotation tile in tileList)
        {
            solvedList.Add(tile.transform.localEulerAngles);
        }

        // Now randomly rotate every tile a few times so the puzzle starts scrambled.
        for (int pass = 0; pass < shuffleAmount; pass++)
        {
            for (int i = 0; i < tileList.Count; i++)
            {
                int randomDirection = directions[Random.Range(0, directions.Length)];
                tileList[i].transform.rotation *= Quaternion.Euler(0, 0, tileList[i].rotationAngle * randomDirection);
            }
        }
    }

    // Compares every tile's current rotation against its recorded "solved" rotation.
    // Returns true only if every single tile matches.
    public bool CheckIfSolved()
    {
        for (int i = 0; i < solvedList.Count; i++)
        {
           float currRotation =
                tileList[i].transform.localEulerAngles.z;

            float rightRotation = solvedList[i].z;

            if (Mathf.Abs(Mathf.DeltaAngle(
                currRotation, rightRotation)) > 1f)
            {
                if (feedbackText != null){
                    feedbackText.text = "";
                }
                return false;
            }
        }
        // All pieces are correctly rotated!
        isSolved = true;

        if (feedbackText != null) feedbackText.text = "Solved!";
        return true;
    }

    public void PieceLockedIn(puzzlerotation piece)
{
    solvedPieces++;

//check
    Debug.Log("Pieces solved: " + solvedPieces + "/" + totalPieces);

    if (solvedPieces >= totalPieces)
    {
        isSolved = true;
        Debug.Log("Puzzle completed!");

                        
                           // doorRenderer.sprite = unlockedDoorSprite;
                            //delay before next level
                            //int delay = 2; // Delay in seconds
                           // int num = 0;
                           // for (int i = 0; i < 100000000; i++) { 
                          //      num+= i*delay / 100000000;
                          //  }

    }
}
}
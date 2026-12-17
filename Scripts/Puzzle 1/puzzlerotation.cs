using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class puzzlerotation : MonoBehaviour
{
    puzzleshuffle puzzle;
    Collider2D tileCollider;

    bool isRotating;

    [HideInInspector] public int rotationAngle;
    float rotationSpeed = 300;

    float correctRotation = 0f;
    public enum Angles { SQUARE, TRIANGLE, HEXAGON }
    public Angles angle;
    public SpriteRenderer doorRenderer;
public Sprite unlockedDoorSprite;  
 bool isLocked = false;

    void Awake()
    {
        transform.localEulerAngles = RoundRotation(transform.localEulerAngles);

        switch (angle)
        {
            case Angles.HEXAGON: rotationAngle = 60; break;
            case Angles.SQUARE: rotationAngle = 90; break;
            case Angles.TRIANGLE: rotationAngle = 120; break;
        }
        //og rotation = transform.localEulerAngles.z;
        correctRotation = transform.localEulerAngles.z;
    }

    void Start()
    {
        puzzle = GetComponentInParent<puzzleshuffle>();
        tileCollider = GetComponent<Collider2D>();
    if (puzzle == null)
{
    Debug.LogError("No puzzleshuffle parent found for: " + gameObject.name);
}

if (tileCollider == null)
{
    Debug.LogError("No Collider2D found for: " + gameObject.name);
}
        //randomize the rotation of each pieces to be rotated by a multiple of the rotation angle
      //  int randomRotations = Random.Range(1, 360 / rotationAngle);
      //  transform.localEulerAngles = new Vector3(0, 0, randomRotations * rotationAngle);
    }

    void Update()
    {
        //no rot after the puzzle is solved
        if (puzzle == null || puzzle.isSolved || isLocked || isRotating)
    return;
        // Where is the mouse in the world, and is that point inside this tile?
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPosition.z = 0f;

        if (!tileCollider.OverlapPoint(mouseWorldPosition)) return;

        if (Mouse.current.leftButton.wasPressedThisFrame) StartCoroutine(Rotate(-1));
        else if (Mouse.current.rightButton.wasPressedThisFrame) StartCoroutine(Rotate(1));
    }

    // direction: -1 or 1, which way to spin.
    IEnumerator Rotate(int direction)
    {
        if (isRotating) yield break; // already spinning, ignore this click
        isRotating = true;

        Quaternion targetRotation = transform.rotation * Quaternion.Euler(0, 0, rotationAngle * direction);

        while (transform.rotation != targetRotation)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            yield return null;
        }

        transform.localEulerAngles = RoundRotation(transform.localEulerAngles); // clean up float drift
        
        if (IsCorrectRotation())
        {
            isLocked = true;

            // solved
            puzzle.PieceLockedIn(this);
        }
        
        //puzzle.CheckIfSolved();
        isRotating = false;
    }
    public bool IsCorrectRotation()
        {
            return Mathf.Abs(Mathf.DeltaAngle(
                transform.localEulerAngles.z,
                correctRotation
            )) < 1f;
        }

    public static Vector3 RoundRotation(Vector3 v)
    {
        return new Vector3(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Moves the player one grid cell at a time with the arrow keys.
// If a pushableBlock is in the way, it gets pushed along too -
// unless something is also blocking the cell behind it.
public class playerMovement : MonoBehaviour
{
    public float gridSize = 1f;   // size of one tile, in world units
    public float moveSpeed = 5f;  // how fast the player slides between tiles

    bool isMoving;

    void Update()
    {
        if (isMoving) return; // wait for the current move to finish

        Vector2 direction = Vector2.zero;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame) direction = Vector2.up;
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame) direction = Vector2.down;
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame) direction = Vector2.left;
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame) direction = Vector2.right;

        if (direction != Vector2.zero)
        {
            TryMove(direction);
        }
    }

    void TryMove(Vector2 direction)
    {
        Vector3 targetPosition = transform.position + (Vector3)direction * gridSize;
        Collider2D hit = Physics2D.OverlapPoint(targetPosition);

        if (hit == null)
        {
            // Nothing in the way.
            StartCoroutine(Slide(targetPosition));
            return;
        }

        pushableBlock block = hit.GetComponent<pushableBlock>();

        if (block != null)
        {
            Vector3 beyondPosition = targetPosition + (Vector3)direction * gridSize;

            // Only push if the cell beyond the block is empty.
            if (Physics2D.OverlapPoint(beyondPosition) == null)
            {
                block.MoveTo(beyondPosition);
                StartCoroutine(Slide(targetPosition));
            }
        }
        // Otherwise it's a wall (or anything without pushableBlock) - stay put.
    }

    IEnumerator Slide(Vector3 targetPosition)
    {
        isMoving = true;

        while (transform.position != targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        isMoving = false;
    }
}

using System.Collections;
using UnityEngine;

// Put this on any block the player should be able to push around.
// Blocks without this script (like walls) simply can't be pushed.
public class pushableBlock : MonoBehaviour
{
    public float moveSpeed = 5f;

    // Called by playerMovement when this block gets pushed.
    public void MoveTo(Vector3 targetPosition)
    {
        StartCoroutine(Slide(targetPosition));
    }

    IEnumerator Slide(Vector3 targetPosition)
    {
        while (transform.position != targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }
}

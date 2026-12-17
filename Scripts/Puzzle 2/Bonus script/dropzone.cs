using UnityEngine;

// Place this on a "landing spot" trigger collider. When a draggable piece
// enters it, the piece stops being draggable and switches back to normal
// (Dynamic) physics.
public class dropzone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        col.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        col.gameObject.GetComponent<dragAndDropIt>().enabled = false;
    }
}

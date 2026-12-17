using UnityEngine;
using UnityEngine.InputSystem; // Needed for the New Input System's Mouse class

// Lets the player pick this object up and drag it with the mouse.
// When they let go, dragEndedDelegate runs so other scripts (like snapIt)
// can react to where the object was dropped.
public class dragAndDropIt : MonoBehaviour
{
    public delegate void DragEndedDelegate(Transform transform);
    public DragEndedDelegate dragEndedDelegate;

    public float Xoffset = 0f; // Offset for X position
    public float Yoffset = 0f; // Offset for Y position

    Collider2D objectCollider;
    bool holding;

    public AudioClip pickUpS;
    void Start()
    {
        objectCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        // Where the mouse is in the world, kept at this object's own depth
        // so dragging doesn't change how it's drawn or sorted.
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        mouseWorldPosition.z = transform.position.z;
    
        if (holding)
        {
            
            transform.position = mouseWorldPosition;

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                holding = false;
                dragEndedDelegate?.Invoke(transform);
            }
        }
        // Only start dragging if the click landed on this object's own collider.
        else if (Mouse.current.leftButton.wasPressedThisFrame && objectCollider.OverlapPoint(mouseWorldPosition))
        {
           AudioSource.PlayClipAtPoint(pickUpS, transform.position);
            holding = true;
        }
    }
}

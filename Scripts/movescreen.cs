using UnityEngine;
using UnityEngine.InputSystem; // Needed for the New Input System's Mouse class

public class movescreen : MonoBehaviour
{
    public float xmove= 5f;
    public float ymove= 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (Keyboard.current.spaceKey.wasPressedThisFrame)
        //{
        //    transform.position += Vector3.up * ymove;
        //}
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.left * xmove;
        }
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.right * xmove;
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
       {
          transform.position += Vector3.down * ymove;
       }   

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
       {
          transform.position += Vector3.up * ymove;
       }   
        
    }
}

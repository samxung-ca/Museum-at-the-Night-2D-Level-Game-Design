using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Double-click anywhere on screen to reload the current scene from scratch.
// Put this script on any single GameObject in the scene (an empty
// "GameManager" object works well) - it doesn't need to go on every tile.
public class resetScene : MonoBehaviour
{
    // How many seconds apart two clicks can be and still count as a double-click.
    public float doubleClickTime = 0.3f;

    float lastClickTime = -1f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time - lastClickTime <= doubleClickTime)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            lastClickTime = Time.time;
        }
    }
}
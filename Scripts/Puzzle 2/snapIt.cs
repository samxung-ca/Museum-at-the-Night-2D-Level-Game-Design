using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Snaps a dropped piece onto the matching target (same Tag) if it lands
// close enough. Otherwise, sends it back to where it started.
public class snapIt : MonoBehaviour
{
    public List<Transform> snapPoints;
    public List<dragAndDropIt> dragScripts;
    public float snapRange = 0.5f;

    // Drag your on-screen feedback text object here in the Inspector (optional).
    public TMP_Text feedbackText;
    //public SpriteRenderer backgroundImage;
public SpriteRenderer doorRenderer;
public Sprite unlockedDoorSprite;   

public AudioClip clickS;
public puzzleshuffle shuffleScript;

    // Remembers each piece's starting position, so we can send it back if it doesn't snap.
    Dictionary<Transform, Vector3> startingPositions = new Dictionary<Transform, Vector3>();
    int numberOfSnappedPieces = 0;
    void Start()
    {
        // Find every dragAndDropIt script on this object's children
        dragScripts.AddRange(GetComponentsInChildren<dragAndDropIt>());
       //audio
        //audioS = GetComponent<AudioSource>();
        

        // Whenever any of these pieces finishes being dragged, check if it should snap.
        foreach (dragAndDropIt script in dragScripts)
        {
            script.dragEndedDelegate = SnapThings;
            startingPositions[script.transform] = script.transform.position;
        }
    }

    public void SnapThings(Transform obj)
    {
        foreach (Transform point in snapPoints)
        {
            if (point.CompareTag(obj.tag) && Vector2.Distance(point.position, obj.position) <= snapRange)
            {
                // Debug.Log("Snapped " + obj.name + " to " + point.name);
                obj.transform.position = point.transform.position;
                numberOfSnappedPieces++;
                int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                        if (numberOfSnappedPieces == 6 && currentSceneIndex == 0)
                        {
                            doorRenderer.sprite = unlockedDoorSprite;
                            //delay before next level
                            int delay = 2; // Delay in seconds
                            int num = 0;
                            for (int i = 0; i < 100000000; i++) { 
                                num+= i*delay / 100000000;
                            }
                            // nvm didnt work so

                            // get current scene index for level scene
                           // int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                            // only if theres a next scene in list will it load or else error from compiler without this
                            if (currentSceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings - 1)
                            {
                            int nextSceneIndex = currentSceneIndex + 1;
                            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneIndex);
                        // feedbackText.text = "All pieces are in place!";

                            }
                        }
                        if (currentSceneIndex == 1 && numberOfSnappedPieces == 2)
                        {
                             feedbackText.text = "test";
                              doorRenderer.sprite = unlockedDoorSprite;
                                                        // get current scene index for level scene
                            //int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                            // only if theres a next scene in list will it load or else error from compiler without this
                            if (currentSceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings - 1)
                            {
                            int nextSceneIndex = currentSceneIndex + 1;
                            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneIndex);
                        // feedbackText.text = "All pieces are in place!";
                            }
                        }
                        if (currentSceneIndex == 2 && numberOfSnappedPieces == 7)
                        {
                             feedbackText.text = "test";
                              doorRenderer.sprite = unlockedDoorSprite;
                                                        // get current scene index for level scene
                            //int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                            // only if theres a next scene in list will it load or else error from compiler without this
                            //if (currentSceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings - 1)
                            //{
                           // int nextSceneIndex = currentSceneIndex + 1;
                           // UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneIndex);
                        // feedbackText.text = "All pieces are in place!";
                           // }
                        }

                        //doorRenderer.sprite = unlockedDoorSprite;

                if (feedbackText != null){
                    feedbackText.text = "You got it!";
                    AudioSource.PlayClipAtPoint(clickS, transform.position);
                    } 

                return;
            }
        }
        Debug.Log("Number of snapped pieces: " + numberOfSnappedPieces);

        // No snap point was close enough - send the piece back where it started.
        obj.position = startingPositions[obj];
        if (feedbackText != null) feedbackText.text = "";
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// This script shows a "Connect!" message whenever another 2D collider
// (ie a puzzle piece) touches this object's trigger collider.

public class detection : MonoBehaviour
{
    // Drag the TextMeshPro text object here in the Inspector.
    public TMP_Text _text;

    // Called automatically the moment something enters this trigger collider.
    void OnTriggerEnter2D(Collider2D col)
    {
        _text.text = "Connect!";
    }

    // Called automatically the moment something leaves this trigger collider.
    void OnTriggerExit2D(Collider2D col)
    {
        _text.text = " ";
    }
}
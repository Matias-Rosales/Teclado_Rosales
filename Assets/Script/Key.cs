using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    void OnMouseDown(){
        Debug.Log("Click");
        transform.Translate(0f, -1f, 0f);
    }
    void OnMouseUp(){
        transform.Translate(0f, 1f, 0f);
    }
}

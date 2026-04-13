using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public void Yellow()
    {
        gameObject.GetComponent<Renderer>().material.color = Color.yellow;
    }
    public void Blue()
    {
        gameObject.GetComponent<Renderer>().material.color = Color.blue;
    }
    
}

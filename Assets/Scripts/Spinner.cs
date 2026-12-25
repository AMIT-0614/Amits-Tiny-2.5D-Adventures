using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float xrotate = 0;
    [SerializeField] float yrotate = 0;
    [SerializeField] float zrotate = 0;
    void Update()
    {
       transform.Rotate(xrotate, yrotate, zrotate); 
    }
}

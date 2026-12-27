using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class items : MonoBehaviour
{
    public float rotaspeed;
    

    void Update()
    {
        transform.Rotate(Vector3.up * rotaspeed * Time.deltaTime,Space.World);
    }
   
    
}

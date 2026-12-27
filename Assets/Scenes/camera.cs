using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class camera : MonoBehaviour
{
    Transform playerTrsnsform;
    Vector3 Offset;
    // Start is called before the first frame update
    void Awake()
    {
        playerTrsnsform = GameObject.FindGameObjectWithTag("Player").transform;
        Offset = transform.position - playerTrsnsform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = playerTrsnsform.position + Offset;
    }
}

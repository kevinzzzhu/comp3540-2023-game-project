using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBound : MonoBehaviour
{

    private float xRange = 14.5f;
    private float yRange = 5.5f;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Destroy bullet when out of bound
        if (transform.position.x < -xRange || transform.position.x > xRange ||
            transform.position.z < -yRange || transform.position.z > yRange)
        {
            Destroy(gameObject);
        }
    }
}

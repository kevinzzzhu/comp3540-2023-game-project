using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemainOutOfBound : MonoBehaviour
{
    public GameManager gameManager;

    private float xRange;
    private float yRange;

    // Start is called before the first frame update
    void Start()
    {
        xRange = (20 - gameManager.difficulty - 2) / 2;
        yRange = (20 - gameManager.difficulty - 2) / 2;
    }

    // Update is called once per frame
    void Update()
    {
        // Remain at same position when out of bound
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector2(-xRange, transform.position.y);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector2(xRange, transform.position.y);
        }
        if (transform.position.y < -yRange)
        {
            transform.position = new Vector2(transform.position.x, -yRange);
        }
        if (transform.position.y > yRange)
        {
            transform.position = new Vector2(transform.position.x, yRange);
        }
    }
}

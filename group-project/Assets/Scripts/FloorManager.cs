using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class FloorManager : MonoBehaviour
{
    public int columns = 20;
    public int rows = 20;
    public GameObject[] floorTiles;
    public GameObject[] wallTiles;

    private Transform floorHolder;

    void BoardSetup()
    {
        floorHolder = new GameObject("Floor").transform;

        int halfColumns = columns / 2;
        int halfRows = rows / 2;

        for (int i = -halfColumns; i < halfColumns + 1; i++)
        {
            for (int j = -halfRows; j < halfRows + 1; j++)
            {
                GameObject toInstantiate = floorTiles[Random.Range(0, floorTiles.Length)];

                if (i == -halfColumns || i == halfColumns || j == -halfRows || j == halfRows)
                {
                    toInstantiate = wallTiles[Random.Range(0, wallTiles.Length)];
                }

                GameObject instance = Instantiate(toInstantiate, new Vector3(i, j, 0f), Quaternion.identity) as GameObject;

                instance.transform.SetParent(floorHolder);
            }
        }
    }

    public void SetupScene(int difficulty)
    {
        columns = 20 - difficulty;
        rows = 20 - difficulty;
        //Creates the outer walls and floor.
        BoardSetup();
    }
}

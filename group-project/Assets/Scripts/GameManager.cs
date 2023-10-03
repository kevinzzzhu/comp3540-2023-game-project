using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public FloorManager floorManager;

    public int difficulty = 0;

    // Start is called before the first frame update
    void Awake()
    {
        floorManager = GetComponent<FloorManager>();
        InitGame();
    }

    void InitGame()
    {
        floorManager.SetupScene(difficulty);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwitchScenes : MonoBehaviour
{
    public GameObject initialScreen;
    public GameObject difficultyScreen;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartGame()
    {
        // Restart game
        SceneManager.LoadScene(sceneName: "StartScene");
    }

    public void PlayGame()
    {
        // Inactivate start and tutorial button
        // Activate difficulty button
        //SceneManager.LoadScene(sceneName: "GameScene");
        initialScreen.SetActive(false);
        difficultyScreen.SetActive(true);
    }

    public void Easy()
    {
        // Set difficulty and start game
        PlayerPrefs.SetInt("difficulty", 0);
        SceneManager.LoadScene(sceneName: "GameScene");
    }

    public void Medium()
    {
        PlayerPrefs.SetInt("difficulty", 0);
        SceneManager.LoadScene(sceneName: "GameScene");
    }

    public void Hard()
    {
        PlayerPrefs.SetInt("difficulty", 0);
        SceneManager.LoadScene(sceneName: "GameScene");
    }

}

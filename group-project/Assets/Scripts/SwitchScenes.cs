using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwitchScenes : MonoBehaviour
{
    public GameObject initialScreen;
    public GameObject difficultyScreen;
    public GameObject tutorialScreen;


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
        // Inactivate start button
        // Activate tutorial buttons
        initialScreen.SetActive(false);
        tutorialScreen.SetActive(true);
    }


    public void SetTutorialTrue()
    {
        // Inactivate tutorial button
        // Activate difficulty button
        // Set tutorial attribute
        PlayerPrefs.SetInt("tutorial", 1);
        tutorialScreen.SetActive(false);
        difficultyScreen.SetActive(true);
    }

    public void SetTutorialFalse()
    {
        PlayerPrefs.SetInt("tutorial", 0);
        tutorialScreen.SetActive(false);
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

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
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        SceneManager.LoadScene(sceneName: "StartScene");
    }

    public void PlayGame()
    {
        // Inactivate start button
        // Activate tutorial buttons

        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        initialScreen.SetActive(false);
        tutorialScreen.SetActive(true);
    }


    public void SetTutorialTrue()
    {
        // Inactivate tutorial button
        // Activate difficulty button
        // Set tutorial attribute
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        PlayerPrefs.SetInt("tutorial", 1);
        tutorialScreen.SetActive(false);
        difficultyScreen.SetActive(true);
    }

    public void SetTutorialFalse()
    {
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        PlayerPrefs.SetInt("tutorial", 0);
        tutorialScreen.SetActive(false);
        difficultyScreen.SetActive(true);
    }

    public void Easy()
    {
        // Set difficulty and start game
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        PlayerPrefs.SetInt("difficulty", 1);
        SceneManager.LoadScene(sceneName: "GameScene");
    }

    public void Medium()
    {
        PlayerPrefs.SetInt("difficulty", 2);
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        SceneManager.LoadScene(sceneName: "GameScene");
    }

    public void Hard()
    {
        PlayerPrefs.SetInt("difficulty", 3);
        GameObject.Find("Canvas").GetComponent<AudioSource>().Play();
        SceneManager.LoadScene(sceneName: "GameScene");
    }

}

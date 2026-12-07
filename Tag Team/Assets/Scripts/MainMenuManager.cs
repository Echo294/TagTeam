using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public Button startButton;
    public Button storeButton;
    public string gameSceneName;
    public TextAsset linkTextFile;
    private string linkText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (linkTextFile != null)
        {
            linkText = linkTextFile.text;
            Debug.Log(linkText);
        }
        startButton.onClick.AddListener(gameStart);
        storeButton.onClick.AddListener(openStore);
    }
    void gameStart()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    void openStore()
    {
        Application.OpenURL("https://curly-space-potato-v6wr7jx96j692x779-5000.app.github.dev/shop.html");
    }
}

using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button newGameBtn;
    [SerializeField] private Button continueBtn;
    [SerializeField] private Button settingBtn;
    [SerializeField] private Button exitBtn;
    [SerializeField] private string gameSceneName = "Prologue";
    [SerializeField] private GameObject settingModal;

    private void OnEnable()
    {
        newGameBtn.onClick.AddListener(newGame);
        continueBtn.onClick.AddListener(loadGame);
        settingBtn.onClick.AddListener(setting);
        exitBtn.onClick.AddListener(exit);
    }

    private void newGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    private void loadGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    private void setting()
    {
        settingModal.SetActive(true);
        
    }

    private void exit()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}

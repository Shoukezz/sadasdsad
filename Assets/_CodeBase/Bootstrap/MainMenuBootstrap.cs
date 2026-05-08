using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenu;

    private void Awake()
    {
        SetupUI();
    }

    private void SetupUI()
    {
        _mainMenu.SetActive(true);
    }
    public void OnPlayClicked()
    {
        SceneManager.LoadScene(Constants.GameSceneName);
    }

    public void OnQuitClicked()
    {
        Application.Quit();
    }
}

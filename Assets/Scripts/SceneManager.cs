using Unity.Netcode;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClickToTitle()
    {
        SoundManager.Instance.PlayButtonSE();
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene("Title");
    }

    public void OnClickToStageSelect()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("StageSelect");
    }

    public void OnClickGameStage()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameStage1");
    }

    public void OnClickToGameStage2()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameStage2");
    }

    public void OnClickToGameStage3()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameStage3");
    }

    public void OnClickOnlineLobby()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("OnlineLobby");
    }

    public void OnClickPlayTimeScene()
    {
        SoundManager.Instance.PlayButtonSE();
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlayTimeStage");
    }
}

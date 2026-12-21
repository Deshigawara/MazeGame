using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    [SerializeField] AudioSource bgmSource; // BGMの入れるため
    [SerializeField]AudioSource seSource; // SEを入れるため
    [SerializeField]AudioClip buttonClip; // ボタンのSE
    [SerializeField]AudioClip timerClip; // タイマーのSE
    [SerializeField] AudioClip menuBgm; // メニュー（Title、StageSelect、OnlineEnemy）のBGM
    [SerializeField] AudioClip gameBgm; // ゲームシーンのBGM
    [SerializeField] AudioClip clearBgm; // クリア画面のBGM
    [SerializeField] AudioClip overBgm; // ゲームオーバー画面のBGM

    // サウンドマネージャーのゲッタセッター
    public static SoundManager Instance
    {
        get; private set;
    }

    void Awake()
    {
        if(Instance == null)
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;            // インスタンスの中に自分自身を入れる
            Instance = this;
            // シーンが切り替わっても破棄されないようにする
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // そのオブジェクトを消す
            Destroy(gameObject);
        }
    }

    public void PlayButtonSE()
    {
        if (SoundManager.Instance == null || seSource == null || buttonClip == null)
        {
            return;
        }
        seSource.PlayOneShot(buttonClip);
    }

    public void PlayTimerSE()
    {
        if(SoundManager.Instance == null || seSource == null || timerClip == null)
        {
            return;
        }
        seSource.PlayOneShot(timerClip);
    }

    // それぞれのシーンの名前に対応したBGMを入れる
    void OnSceneLoaded(Scene scene,LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "Title":
            case "StageSelect":
            case "OnlineLobby":
                PlayBGM(menuBgm);
                break;

            case "GameStage1":
            case "GameStage2":
            case "GameStage3":
            case "OnlineMazeScene":
            case "PlayTimeStage":
                PlayBGM(gameBgm);
                break;

            case "GameClear":
                PlayBGM(clearBgm);
                break;

            case "GameOver":
                PlayBGM(overBgm);
                break;
        }
    }

    void PlayBGM(AudioClip clip)
    {
        // クリップに何も無ければ引き帰す
        if(clip == null)
        {
            return;
        }

        // BGMに既にクリップが入っていたとき、再生していたときは引き返す
        if(bgmSource.clip == clip && bgmSource.isPlaying)
        {
            return;
        }

        // BGMSourceのクリップの中にクリップを入れる
        bgmSource.clip = clip;

        // 再生する
        bgmSource.Play();
    }
}

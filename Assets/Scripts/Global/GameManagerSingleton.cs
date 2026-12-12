using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameManagerSingleton : MonoBehaviour
{
    public static GameManagerSingleton Instance { private set; get; }

    [SerializeField] CanvasGroup deathCanvas;
    [SerializeField] CanvasGroup winCanvas;
    [SerializeField] CanvasGroup pauseCanvas;
    [SerializeField] InputActionReference pauseButton;
    [SerializeField] AudioClip gameWonAudio;
    AudioSource winAudioSource;
    bool isPaused;
    public bool GamePaused => isPaused;
    bool isStarted;
    bool isDead;
    bool deathAnnounced;
    bool isWin;
    public bool PlayerDead => isDead;
    // play music on game win

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this);

        ResetCanvasStates();
    }

    void Start()
    {
        //Assign GameWin event handler here
    }

    //Other scripts make the announcement
    public void AnnouncePlayerDeath()
    {
        if (deathAnnounced)
        {
            return;
        }

        deathAnnounced = true;
        isDead = true;
        SetCanvasVisible(deathCanvas, true);
        RefreshCursor();
    }

    public void AnnounceGameWin()
    {
        isWin = true;
        isStarted = false;

        if (winAudioSource == null)
        {
            winAudioSource = gameObject.AddComponent<AudioSource>();
        }

        SetCanvasVisible(winCanvas, true);
        RefreshCursor();

        winAudioSource.loop = true;
        winAudioSource.playOnAwake = false;
        winAudioSource.clip = gameWonAudio;
        winAudioSource.mute = false;
        winAudioSource.enabled = true;
        winAudioSource.Play();
    }

    public void AnnounceGameStart()
    {
        isStarted = true;
        RefreshCursor();
        deathAnnounced = false;
    }

    public void PauseGame()
    {
        if (isPaused || isDead)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;
        SetCanvasVisible(pauseCanvas, true);
        EventSystem.current.SetSelectedGameObject(null);
        RefreshCursor();
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        ResetCanvasStates();
    }

    public void GoToMainMenu()
    {
        isStarted = false;
        isWin = false;
        winAudioSource.mute = true;
        winAudioSource.enabled = false;
        SceneLoaderSingleton.Instance.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        Debug.Log("Player Quits");
#endif
    }

    public void RestartLevel()
    {
        SceneLoaderSingleton.Instance.RestartLevel();
    }

    static void SetCanvasVisible(CanvasGroup group, bool visible)
    {
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }

    public void ResetCanvasStates()
    {
        isPaused = false;
        isDead = false;
        Time.timeScale = 1f;

        SetCanvasVisible(pauseCanvas, false);
        SetCanvasVisible(deathCanvas, false);
        SetCanvasVisible(winCanvas, false);

        EventSystem.current.SetSelectedGameObject(null);
        RefreshCursor();
    }

    void Update()
    {
        if (!isStarted)
        {
            return;
        }

        if (pauseButton.action.WasPressedThisFrame())
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    static void SetCursor(bool show)
    {
        Cursor.visible = show;
        Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
    }

    void RefreshCursor()
    {
        SetCursor(!isStarted || isPaused || isDead || isWin);
    }

    void OnDestroy()
    {
        //Remove game in events here
    }

}

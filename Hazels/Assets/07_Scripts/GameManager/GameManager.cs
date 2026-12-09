using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public ItemDataBase itemDataBase;
    public bool useStartStock;
    public LoadScene loadScene;
    public SaveData saveData;

    [Header("Booleans")]
    public bool inMenu;
    public bool inMinigame;
    public bool inDialogue;
    public bool inPC;

    public int dayInGame = 0;

    [Header("Player Data")]
    public int score;
    public int startScore = 0;
    public bool useStartScore;
    public TextMeshProUGUI scoreText;

    public float rep;
    public bool useStartRep;
    public float maxRep = 1;
    public float startRep = 0.5f;
    public Image repFill;

    public int coins;
    public int startCoins = 500;
    public bool useStartCoins;
    public TextMeshProUGUI coinsText;

    public TextMeshProUGUI dayText;

    public PlayerInput input;

    [Header("Pause")]
    public GameObject pauseMenu;
    public GameObject virtualMouseUI;
    public bool isGamePaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
        }

        //Initialize the DataBase
        if (itemDataBase != null) itemDataBase.InitializeDataBase();

        Cursor.lockState = CursorLockMode.Locked;

        Time.timeScale = 1;
    }

    void Start()
    {
        if (itemDataBase != null && useStartStock)
        {
            for (int i = 0; i < itemDataBase.items.Count; i++)
            {
                itemDataBase.items[i].shopStock = 5;
            }
        }

        if (useStartScore) score = startScore;
        if (useStartCoins) coins = startCoins;
        startRep = maxRep / 2;
        if (useStartRep) rep = startRep;

        UseSaveData();
    }

    void Update()
    {
        if (saveData != null)
        {
            saveData.day = dayInGame;
            saveData.score = score;
            saveData.rep = rep;
            saveData.coins = coins;
        }
        
        if (scoreText != null) scoreText.text = score.ToString();
        if (coinsText != null) coinsText.text = coins.ToString();
        if (dayText != null) dayText.text = "DAY: " + dayInGame.ToString();
        if (repFill != null) repFill.fillAmount = rep / maxRep;

        if (rep <= 0)
        {
            loadScene.OnLoadScene(3);
        }
    }

    public void OnPause(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            AudioManager.Instance.PlaySFX(1); //BtnClicked
            
            if (isGamePaused)
            {
                Resume();
            }

            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        HandlePauseUI();
        Time.timeScale = 1;
        isGamePaused = false;
    }

    public void Pause()
    {
        HandlePauseUI();
        Time.timeScale = 0;
        isGamePaused = true;
    }

    public void HandlePauseUI()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
    }

    //Add rep
    public void AddRep(float amount)
    {
        if (rep <= maxRep)
        {
            rep += amount;
        }
    }

    //Subtract rep
    public void SubRep(float amount)
    {
        if (rep > 0)
        {
            rep -= amount;
        }
    }

    public void UseSaveData()
    {
        if (saveData.useThisData)
        {
            useStartCoins = false;
            useStartScore = false;
            useStartStock = false;
            useStartRep = false;

            dayInGame = saveData.day;
            score = saveData.score;
            rep = saveData.rep;
            coins = saveData.coins;
        }
    }
}

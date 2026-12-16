using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BtnManager : MonoBehaviour
{
    public FadeInOut fade;
    public SaveData saveData;

    [Header("Ranking")]
    public GameObject rankingPanel;
    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI repText;
    public TextMeshProUGUI rankText;
    
    [Header("ToDoList")]
    public GameObject playerPanel;
    public GameObject toDoList;
    public GameObject customersLeft;
    
    [Header("Options")]
    public GameObject optionsPanel;
    public GameObject settignsScroll;
    public GameObject surrenderPanel;
    public GameObject controlsPanel;
    public GameObject savesPanel;

    [Header("Book")]
    public GameObject bookPanel;
    public GameObject bookInfo;
    public GameObject bookIcon;

    public GameObject materialsPanel;
    public TextMeshProUGUI materialsTitle;
    public TextMeshProUGUI materialsTemplate;

    public GameObject potionsScroll;
    public GameObject itemsScroll;

    [Header("Fullscreen")]
    public Toggle toggle;

    [Header("Resolutions")]
    public TMP_Dropdown resDropdown;
    List<Resolution> resolutions;

    [Header("Return Items")]
    public GameObject hotBar;
    private List<Slot> playerSlots = new List<Slot>();

    void Start()
    {
        Debug.Log(Application.persistentDataPath);
        
        Screen.fullScreen = PlayerPrefs.GetInt("FullScreen", 1) == 1;

        if (toggle != null) toggle.SetIsOnWithoutNotify(Screen.fullScreen);

        LookRes();

        if (hotBar != null) playerSlots.AddRange(hotBar.GetComponentsInChildren<Slot>());
    }

    public void Options()
    {
        if (optionsPanel == null) return;

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void Settings()
    {
        if (settignsScroll == null) return;

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        settignsScroll.SetActive(!settignsScroll.activeSelf);
        optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void SurrenderPanel()
    {
        if (surrenderPanel == null) return;

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        surrenderPanel.SetActive(!surrenderPanel.activeSelf);
        optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void Surrender()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        fade.GoToScene(3); //EndScene
    }

    public void ControlsPanel()
    {
        if (controlsPanel == null) return;

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        controlsPanel.SetActive(!controlsPanel.activeSelf);
        optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void OnFullScreen(bool fullScreen)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        Screen.fullScreen = fullScreen;
        PlayerPrefs.SetInt("FullScreen", fullScreen ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log("Full Screen " + fullScreen);
    }

    public void LookRes()
    {
        //For each width x height, it only takes the entry with the highest refreshRate value
        Dictionary<Vector2Int, Resolution> best = new Dictionary<Vector2Int, Resolution>();

        foreach (Resolution r in Screen.resolutions)
        {
            Vector2Int size = new Vector2Int(r.width, r.height);

            if (!best.TryGetValue(size, out Resolution existing) || r.refreshRateRatio.value > existing.refreshRateRatio.value)
            {
                best[size] = r;
            }
        }

        resolutions = new List<Resolution>(best.Values);

        if (resDropdown != null)
        {
            resDropdown.ClearOptions();
        }

        List<string> options = new List<string>();
        int currentRes = 0;

        for (int i = 0; i < resolutions.Count; i++)
        {
            int hz = Mathf.RoundToInt((float)resolutions[i].refreshRateRatio.value);

            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + hz + " Hz";
            options.Add(option);

            if (Screen.fullScreen
                && resolutions[i].width == Screen.currentResolution.width
                && resolutions[i].height == Screen.currentResolution.height)
            {
                currentRes = i;
            }
        }

        if (resDropdown != null)
        {
            resDropdown.AddOptions(options);
            resDropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("numResolution", currentRes));
            resDropdown.RefreshShownValue();
        }
    }

    public void ChangeRes(int resIndex)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        PlayerPrefs.SetInt("numResolution", resDropdown.value);
        PlayerPrefs.Save();

        Resolution res = resolutions[resIndex];
        FullScreenMode mode = Screen.fullScreen ? FullScreenMode.FullScreenWindow: FullScreenMode.Windowed;

        //Also applies the refreshRate of the resolution
        Screen.SetResolution(res.width, res.height, mode, res.refreshRateRatio);
    }

    public void Book()
    {
        if (bookPanel != null)
        {
            if (!(GameManager.Instance.inMinigame || GameManager.Instance.isGamePaused))
            {
                bookPanel.SetActive(!bookPanel.activeSelf);

                if (bookPanel.activeSelf)
                {
                    GameManager.Instance.inMenu = true;

                    UIManager.Instance.HandlePlayerUI();
                    bookIcon.SetActive(false);
                }

                else
                {
                    GameManager.Instance.inMenu = false;

                    UIManager.Instance.HandlePlayerUI();
                    bookIcon.SetActive(true);
                }
            }
        }
    }

    //For the PlayerInputSystem
    public void OnBookKey(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            Book();
        }
    }

    public void OnBookInfoKey()
    {
        bookInfo.SetActive(false);
    }

    public void BookInfo(Button clickedBtn)
    {
        if (bookInfo != null)
        {
            if (!(GameManager.Instance.inMinigame || GameManager.Instance.isGamePaused))
            {
                AudioManager.Instance.PlaySFX(1); //BtnClicked

                if (bookInfo.activeSelf)
                {
                    WriteBookInfo(clickedBtn);
                }

                else
                {
                    bookInfo.SetActive(!bookInfo.activeSelf);
                    WriteBookInfo(clickedBtn);
                }
            }
        }
    }

    void WriteBookInfo(Button cldBtn)
    {
        EntryTemplate btnInfo = cldBtn.GetComponent<EntryTemplate>();
        BookInfo bookInfoScript = bookInfo.GetComponent<BookInfo>();

        bookInfoScript.objName.text = btnInfo.itemData.itemName;
        bookInfoScript.objSprite.sprite = btnInfo.itemData.icon;
        bookInfoScript.objInfo.text = btnInfo.itemData.info;
        bookInfoScript.objFrase.text = btnInfo.itemData.frase;

        if (materialsPanel.activeSelf)
        {
            if (potionsScroll.activeSelf)
            {
                materialsTitle.text = "Materials: ";
                materialsTemplate.text = "";

                for (int i = 0; i < btnInfo.itemData.recipe.requiredMats.Length; i++)
                {
                    materialsTemplate.text += "x";
                    materialsTemplate.text += btnInfo.itemData.recipe.requiredMats[i].materialAmount;
                    materialsTemplate.text += " ";
                    materialsTemplate.text += btnInfo.itemData.recipe.requiredMats[i].material.itemName;

                    if (i < btnInfo.itemData.recipe.requiredMats.Length - 1)
                    {
                        materialsTemplate.text += "\n";
                        materialsTemplate.text += "\n";
                    }
                }
            }

            if (itemsScroll.activeSelf)
            {
                materialsTitle.text = "Work station: ";
                materialsTemplate.text = "";

                materialsTemplate.text = btnInfo.itemData.minigame.ToString();
            }
        }
    }

    public void PotionsBookBtn()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        potionsScroll.SetActive(true);
        bookInfo.SetActive(false);
        itemsScroll.SetActive(false);
    }

    public void ItemsBookBtn()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        potionsScroll.SetActive(false);
        bookInfo.SetActive(false);
        itemsScroll.SetActive(true);
    }

    public void ToggleToDoList(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            if (GameManager.Instance.inDialogue || 
                GameManager.Instance.inMenu || 
                GameManager.Instance.inMinigame || 
                GameManager.Instance.inPC || 
                GameManager.Instance.isGamePaused)
                return;
            
            toDoList.SetActive(!toDoList.activeSelf);
            customersLeft.SetActive(!customersLeft.activeSelf);
        }
    }

    public void ReturnItems()
    {
        if (playerSlots.Count == 0 || playerSlots == null || hotBar == null) return;

        foreach (Slot slot in playerSlots)
        {
            if (slot.itemData == null) continue;

            slot.itemData.shopStock += slot.stock;
            slot.ClearItem();
        }
    }

    public void ShowRanking()
    {
        AudioManager.Instance.PlaySFX(14); //BuyPC

        pointsText.text = "Points: " + GameManager.Instance.score.ToString();
        repText.text = "Rep: " + GameManager.Instance.rep.ToString();
        rankText.text = "Rank: " + GameManager.Instance.CalculateRank();

        GameManager.Instance.saveScore += GameManager.Instance.score;

        rankingPanel.SetActive(true);
    }

    public void NextScene(int sceneIndex)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        fade.GoToScene(sceneIndex);
    }

    public void SavesPanel()
    {
        if (savesPanel == null) return;

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        savesPanel.SetActive(!savesPanel.activeSelf);
    }

    //Restart SaveData values to default
    public void RestartSaveData()
    {
        if (saveData == null) return;
        
        saveData.useThisData = false;
        saveData.day = 0;
        saveData.score = 0;
        saveData.rep = 1;
        saveData.coins = 0;
        saveData.customersServed = 0;

        saveData.customers.Clear();
        saveData.items.Clear();
    }

    public void Save(int slotNum)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        //Volcar el estado actual del juego a SaveData antes de escribir el archivo
        GameManager.Instance.FillSaveData();
        saveData.useThisData = true;

        SaveSystem.SaveGame(saveData, slotNum);
    }

    public void Load(int slotNum)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        //Si el slot está vacío (o falla la carga) no hacemos nada
        if (!SaveSystem.LoadGame(saveData, slotNum)) return;

        saveData.useThisData = true; //Por si el save es antiguo y se guardó en false

        fade.GoToScene(2); //Gameplay
    }

    public void EndTutorial()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        fade.GoToScene(0); //MainMenu
    }

    //For the prototype
    public void EndDay()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        if (GameManager.Instance.dayInGame < 3)
        {
            GameManager.Instance.dayInGame++;

            saveData.customersServed = 0;
            GameManager.Instance.FillSaveData();
            foreach (SaveData.Customers customer in saveData.customers)
            {
                customer.released = false;
            }

            saveData.dayScore = 0;
            saveData.useThisData = true;
            GameManager.Instance.AddOrderItems();

            fade.GoToScene(2); //Gameplay
        }

        else fade.GoToScene(3); //EndScene
    }
    
    public void Exit()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        fade.CloseGame();
    }
}

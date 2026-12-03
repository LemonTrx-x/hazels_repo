using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BtnManager : MonoBehaviour
{
    [Header("ToDoList")]
    public GameObject playerPanel;
    public GameObject toDoList;
    public GameObject customersLeft;
    
    [Header("Options")]
    public GameObject optionsPanel;
    public GameObject settignsScroll;

    [Header("Book")]
    public GameObject bookPanel;
    public GameObject bookInfo;
    public GameObject bookIcon;

    public GameObject materialsPanel;
    public TextMeshProUGUI materialsTemplate;

    public GameObject potionsScroll;
    public GameObject itemsScroll;

    [Header("Fullscreen")]
    public Toggle toggle;

    [Header("Resolutions")]
    public TMP_Dropdown resDropdown;
    List<Resolution> resolutions;

    void Start()
    {
        Screen.fullScreen = PlayerPrefs.GetInt("FullScreen", 1) == 1;

        if (Screen.fullScreen)
        {
            if (toggle != null)
            {
                toggle.isOn = true;
            }
        }

        else
        {
            if (toggle != null)
            {
                toggle.isOn = false;
            }
        }

        LookRes();
    }

    public void Options()
    {
        if (optionsPanel != null)
        {
            AudioManager.Instance.PlaySFX(1); //BtnClicked

            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
    }

    public void Settings()
    {
        if (settignsScroll != null)
        {
            AudioManager.Instance.PlaySFX(1); //BtnClicked

            settignsScroll.SetActive(!settignsScroll.activeSelf);
            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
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
            resDropdown.value = currentRes;
            resDropdown.RefreshShownValue();

            resDropdown.value = PlayerPrefs.GetInt("numResolution", 0);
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
            AudioManager.Instance.PlaySFX(2); //Book
            
            Book();
        }
    }

    public void BookInfo(Button clickedBtn)
    {
        if (bookInfo != null)
        {
            if (!(GameManager.Instance.inMinigame || GameManager.Instance.isGamePaused))
            {
                AudioManager.Instance.PlaySFX(1); //BtnClicked

                bookInfo.SetActive(!bookInfo.activeSelf);

                if (bookInfo.activeSelf)
                {
                    EntryTemplate btnInfo = clickedBtn.GetComponent<EntryTemplate>();
                    BookInfo bookInfoScript = bookInfo.GetComponent<BookInfo>();

                    bookInfoScript.objName.text = btnInfo.itemData.itemName;
                    bookInfoScript.objSprite.sprite = btnInfo.itemData.icon;
                    bookInfoScript.objInfo.text = btnInfo.itemData.info;
                    bookInfoScript.objFrase.text = btnInfo.itemData.frase;

                    if (materialsPanel.activeSelf)
                    {
                        materialsTemplate.text = "";

                        for (int i = 0; i < btnInfo.itemData.recipe.requiredMats.Length; i++)
                        {
                            materialsTemplate.text += "x";
                            materialsTemplate.text += btnInfo.itemData.recipe.requiredMats[i].materialAmount;
                            materialsTemplate.text += " ";
                            materialsTemplate.text += btnInfo.itemData.recipe.requiredMats[i].material.itemName;

                            if (i < btnInfo.itemData.recipe.requiredMaterials.Count - 1)
                            {
                                materialsTemplate.text += "\n";
                            }
                        }
                    }
                }
            }
        }
    }

    public void PotionsBookBtn()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        potionsScroll.SetActive(true);
        bookInfo.SetActive(false);
        materialsPanel.SetActive(true);
        itemsScroll.SetActive(false);
    }

    public void ItemsBookBtn()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        potionsScroll.SetActive(false);
        bookInfo.SetActive(false);
        materialsPanel.SetActive(false);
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

    //For the prototype
    public void EndDay()
    {
        AudioManager.Instance.PlaySFX(14); //BuyPC

        SceneManager.LoadScene(2);
    }
    
    public void Exit()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        Debug.Log("You closed the game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        
        Application.Quit();
    }
}

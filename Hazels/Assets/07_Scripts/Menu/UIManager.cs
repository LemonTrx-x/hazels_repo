using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public Image ghostIcon;

    [Header("Player UI")]
    public GameObject playerPanel;
    public GameObject hotBar;
    public GameObject toDoList;
    public GameObject customersLeft;
    public GameObject repBar;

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
    }

    public void CloseUI()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        InventoryManager.Instance.HandleInventoryUI();
    }

    public void HandlePlayerUI()
    {
        if (GameManager.Instance.inMinigame || 
            GameManager.Instance.inPC || 
            GameManager.Instance.inMenu || 
            GameManager.Instance.inDialogue)
        {
            if (playerPanel != null) playerPanel.SetActive(false);
            if (customersLeft != null) customersLeft.SetActive(false);

            if (!GameManager.Instance.inMenu || GameManager.Instance.inPC)
                if (hotBar != null) hotBar.SetActive(false);

            if (!(GameManager.Instance.inDialogue || GameManager.Instance.inMenu) || GameManager.Instance.inPC)
                if (toDoList != null) toDoList.SetActive(false);
                if (repBar != null) repBar.SetActive(false);
        }

        else
        {
            if (playerPanel != null) playerPanel.SetActive(true);
            if (hotBar != null) hotBar.SetActive(true);
            if (toDoList != null) toDoList.SetActive(true);
            if (customersLeft != null) customersLeft.SetActive(true);
            if (repBar != null) repBar.SetActive(true);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class PC : MonoBehaviour
{
    public AudioSource source;
    
    [Header("Template")]
    public Transform orderParent;
    public GameObject orderTemplate;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI scoreText;
    public List<PCReturnItem> returnList = new List<PCReturnItem>();

    void Start()
    {
        if (orderTemplate != null) orderTemplate.SetActive(false);

        if (coinsText != null) coinsText.text = GameManager.Instance.coins.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        if (scoreText != null) scoreText.text = GameManager.Instance.score.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    }

    void Update()
    {
        if (coinsText != null) coinsText.text = GameManager.Instance.coins.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        if (scoreText != null) scoreText.text = GameManager.Instance.score.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    }

    public void OrderEntry(Button clickedBtn)
    {
        AudioManager.Instance.PlaySFX(1, source); //BtnClicked

        PCNewItem newItemScript = clickedBtn.GetComponent<PCNewItem>();

        if (newItemScript.itemData == null) return;
        if (GameManager.Instance.coins < newItemScript.price) return;

        //New entries
        if (returnList.Count == 0)
        {
            CreateEntry(newItemScript);
            return;
        }

        //Existing entries
        foreach (PCReturnItem returnItem in returnList)
        {
            //Same item
            if (returnItem.itemData == newItemScript.itemData)
            {
                returnItem.amount++;
                returnItem.itemAmount.text = returnItem.amount.ToString();
                GameManager.Instance.coins -= newItemScript.price;
                return;
            }
        }

        //Different item
        CreateEntry(newItemScript);
    }

    public void CreateEntry(PCNewItem newItem)
    {
        GameObject orderEntry;
        orderEntry = Instantiate(orderTemplate, orderParent);
        orderEntry.SetActive(true);
        PCReturnItem returnItemScript = orderEntry.GetComponent<PCReturnItem>();

        returnItemScript.itemSprite.sprite = newItem.itemData.icon;
        returnItemScript.itemName.text = newItem.itemData.itemName;

        returnItemScript.amount++;
        returnItemScript.itemAmount.text = returnItemScript.amount.ToString();
        GameManager.Instance.coins -= newItem.price;

        returnItemScript.newItemScript = newItem;
        returnItemScript.itemData = newItem.itemData;

        returnList.Add(returnItemScript);
    }

    public void ExitPC()
    {
        Minigames.Instance.EndMinigame();
        GameManager.Instance.inPC = false;
        UIManager.Instance.HandlePlayerUI();
    }
}

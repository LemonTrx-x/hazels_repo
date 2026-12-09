using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class PC : MonoBehaviour
{
    [Header("Template")]
    public Transform orderParent;
    public GameObject orderTemplate;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI scoreText;
    public List<PCReturnItem> returnList = new List<PCReturnItem>();

    void Start()
    {
        if (orderTemplate != null)
        {
            orderTemplate.SetActive(false);
        }

        if (coinsText != null)
        {
            coinsText.text = GameManager.Instance.coins.ToString();
        }

        if (scoreText != null)
        {
            scoreText.text = GameManager.Instance.score.ToString();
        }
    }

    void Update()
    {
        if (coinsText != null)
        {
            coinsText.text = GameManager.Instance.coins.ToString();
        }

        if (scoreText != null)
        {
            scoreText.text = GameManager.Instance.score.ToString();
        }
    }

    public void OrderEntry(Button clickedBtn)
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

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
                newItemScript.amount++;
                returnItem.itemAmount.text = newItemScript.amount.ToString();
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

        newItem.amount++;
        returnItemScript.itemAmount.text = newItem.amount.ToString();
        GameManager.Instance.coins -= newItem.price;

        returnItemScript.newItemScript = newItem;
        returnItemScript.itemData = newItem.itemData;

        returnList.Add(returnItemScript);
    }

    public void ExitPC()
    {
        GameManager.Instance.inPC = false;
        Minigames.Instance.EndMinigame();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class PCNewItem : MonoBehaviour
{
    [Header("Item Info")]
    public ItemData itemData;
    public Image imageSprite;
    public TextMeshProUGUI textPrice;
    public ItemDataBase itemDB;
    public Image coinSprite;
    public GameObject lockIcon;
    public bool unlock;

    [Header("Inflation")]
    public float price;
    [Tooltip("Price Change %")]
    [SerializeField, Min(0)] int priceChange = 10;
    float priceChangeValue;
    [SerializeField, Min(0f)] float priceUpChance = 10f;
    [SerializeField, Min(0f)] float priceDownChance = 10f;
    [SerializeField, Min(0f)] float priceNormalChance = 80f;

    int result;

    void Start()
    {
        unlock = CheckItemUnlock();

        if (unlock)
        {
            this.GetComponent<Button>().interactable = true;

            lockIcon.SetActive(false);
            imageSprite.enabled = true;
            coinSprite.enabled = true;
            textPrice.enabled = true;
        }

        else
        {
            this.GetComponent<Button>().interactable = false;

            lockIcon.SetActive(true);
            imageSprite.enabled = false;
            coinSprite.enabled = false;
            textPrice.enabled = false;
        }

        if (itemData != null) price = itemData.price;

        priceChangeValue = (price * priceChange) / 100;

        result = Throw();

        ShowItemData();
    }

    public bool CheckItemUnlock()
    {
        for (int i = 0; i < itemDB.items.Count; i++)
        {
            if (itemData == itemDB.items[i]) return true;
        }

        return false;
    }

    public int Throw()
    {
        float total = priceUpChance + priceDownChance + priceNormalChance;
        if (total <= 0f) return 0;

        float priceThrow = Random.Range(0f, total);

        if (priceThrow < priceUpChance)
        {
            price += priceChangeValue;
            return 1;
        }

        if (priceThrow < priceUpChance + priceDownChance)
        {
            price -= priceChangeValue;
            return -1;
        }

        return 0; //It does not change
    }

    public void ShowItemData()
    {
        if (itemData == null || 
            imageSprite == null || 
            textPrice == null) 
            return;

        imageSprite.sprite = itemData.icon;
        
        if (result == 1) textPrice.color = Color.red;

        if (result == -1) textPrice.color = Color.green;

        if (result == 0) textPrice.color = Color.white;

        textPrice.text = price.ToString();
    }
}

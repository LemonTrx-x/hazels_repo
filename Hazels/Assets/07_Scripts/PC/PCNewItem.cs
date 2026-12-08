using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PCNewItem : MonoBehaviour
{
    [Header("Item Info")]
    public ItemData itemData;
    public Image imageSprite;
    public TextMeshProUGUI textPrice;
    public int amount;

    [Header("Inflation")]
    public int price;
    [SerializeField, Min(0)] int priceChange = 1;
    [SerializeField, Min(0f)] float priceUpChance = 10f;
    [SerializeField, Min(0f)] float priceDownChance = 10f;
    [SerializeField, Min(0f)] float priceNormalChance = 80f;

    int result;

    void Start()
    {
        if (itemData != null) price = itemData.price;

        result = Throw();

        ShowItemData();
    }

    public int Throw()
    {
        float total = priceUpChance + priceDownChance + priceNormalChance;
        if (total <= 0f) return 0;

        float tirada = Random.Range(0f, total);

        if (tirada < priceUpChance)
        {
            price += priceChange;
            return 1;
        }

        if (tirada < priceUpChance + priceDownChance)
        {
            price -= priceChange;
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
        
        if (result == 1)
        {
            textPrice.color = Color.red;
        }

        if (result == -1)
        {
            textPrice.color = Color.green;
        }

        if (result == 0)
        {
            textPrice.color = Color.white;
        }

        textPrice.text = price.ToString();
    }
}

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New SaveData", menuName = "Save/SaveData")]
public class SaveData : ScriptableObject
{
    [System.Serializable]
    public class SavedItems
    {
        public ItemData itemData;
        public int itemShopStock;

        public SavedItems(ItemData data)
        {
            itemData = data;
            itemShopStock = data.shopStock;
        }
    }
    
    [Header("Bool")]
    public bool useThisData;

    [Header("Data")]
    public int day = 0;
    public int score = 0;
    public float rep = 1;
    public float coins = 0;

    [Header("Items Stock")]
    public List<SavedItems> items = new List<SavedItems>();
}

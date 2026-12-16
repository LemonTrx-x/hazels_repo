using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New SaveData", menuName = "Save/SaveData")]
public class SaveData : ScriptableObject
{
    [System.Serializable]
    public class SavedItems
    {
        public string itemId;      //Nombre del asset ItemData
        public int itemShopStock;

        public SavedItems(ItemData data)
        {
            itemId = data.name;
            itemShopStock = data.shopStock;
        }
    }

    [System.Serializable]
    public class Customers
    {
        public string customerId;  //Nombre del prefab
        public bool released;

        public Customers(GameObject cPrefab)
        {
            customerId = cPrefab.name;
        }
    }
    
    [Header("Bool")]
    public bool useThisData;

    [Header("Data")]
    public int day = 0;
    public int score = 0;
    public int dayScore = 0;
    public float rep = 1;
    public float coins = 0;

    [Header("Customers")]
    public int customersServed = 0;
    public List<Customers> customers = new List<Customers>();

    [Header("Items Stock")]
    public List<SavedItems> items = new List<SavedItems>();
}

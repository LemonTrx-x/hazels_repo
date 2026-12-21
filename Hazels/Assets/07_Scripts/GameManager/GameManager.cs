using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static SaveData;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Items")]
    public ItemDataBase itemDataBase;
    public List<ItemData> itemsDay1 = new List<ItemData>();
    public List<ItemData> itemsDay2 = new List<ItemData>();
    public List<ItemData> itemsDay3 = new List<ItemData>();

    [Header("Recipes")]
    public List<RecipeData> recipesDay1 = new List<RecipeData>();
    public List<RecipeData> recipesDay2 = new List<RecipeData>();
    public List<RecipeData> recipesDay3 = new List<RecipeData>();

    [Header("Potions")]
    public ItemDataBase potionsDataBase;
    public List<ItemData> potionsDay1 = new List<ItemData>();
    public List<ItemData> potionsDay2 = new List<ItemData>();
    public List<ItemData> potionsDay3 = new List<ItemData>();

    [Header("References")]
    public bool useStartStock;
    public LoadScene loadScene;
    public SaveData saveData;
    public PC pc;
    public InstantiateCustomer instCustomer;

    [Header("Booleans")]
    public bool inMenu;
    public bool inMinigame;
    public bool inDialogue;
    public bool inPC;
    public bool customerCanSpawn;

    [Header("Day")]
    public int dayInGame = 0;

    [Header("Player Data")]
    public float score;
    public float startScore = 0;
    public float saveScore = 0; //For the different finals
    public TextMeshProUGUI scoreText;

    public float rep;
    public bool useStartRep;
    public float maxRep = 100f;
    public float startRep = 50f;
    public Image repFill;

    public float coins;
    public float startCoins = 500;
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
        customerCanSpawn = false;

        UseSaveData();
        CheckDay();

        if (itemDataBase != null)
        {
            //Give SaveData items
            foreach (ItemData item in itemDataBase.items)
            {
                bool exists = saveData.items.Any(s => s.itemData == item);

                if (!exists)
                {
                    saveData.items.Add(new SavedItems(item));
                }
            }
        }

        /*
        if (instCustomer != null)
        {
            //Add customers to SaveData
            foreach (InstantiateCustomer.CustomersPrefabs customer in instCustomer.customersPrefabs) //Error
            {
                bool exists = saveData.customers.Any(c => c.customerPrefabs == customer.customerPrefab);

                if (!exists)
                {
                    saveData.customers.Add(new Customers(customer.customerPrefab));
                }
            }
        }
        */

        UseItemsSavedStock();

        if (itemDataBase != null && useStartStock)
        {
            for (int i = 0; i < itemDataBase.items.Count; i++)
            {
                itemDataBase.items[i].shopStock = 5;
            }
        }

        score = startScore;
        if (useStartCoins) coins = startCoins;
        if (startRep <= 0) startRep = maxRep / 2;
        if (useStartRep) rep = startRep;
    }

    void Update()
    {
        if (scoreText != null) scoreText.text = score.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        if (coinsText != null) coinsText.text = coins.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        if (dayText != null) dayText.text = "DAY: " + dayInGame.ToString();
        if (repFill != null) repFill.fillAmount = rep / maxRep;

        if (rep <= 0)
        {
            if (inDialogue || inMenu || inMinigame) return;

            loadScene.OnLoadScene(3);
        }
    }

    public void OnPause(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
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
        AudioManager.Instance.PlaySFX(1); //BtnClicked
        
        HandlePauseUI();
        Time.timeScale = 1;
        isGamePaused = false;
    }

    public void Pause()
    {
        AudioManager.Instance.PlaySFX(1); //BtnClicked

        HandlePauseUI();
        Time.timeScale = 0;
        isGamePaused = true;
    }

    public void HandlePauseUI()
    {
        if (pauseMenu != null) pauseMenu.SetActive(!pauseMenu.activeSelf);
    }

    //Add rep
    public void AddRep(float amount)
    {
        if (rep <= maxRep) rep += amount;
    }

    //Subtract rep
    public void SubRep(float amount)
    {
        if (rep > 0) rep -= amount;
    }

    public void FillSaveData()
    {
        //Give SaveData values to save
        if (saveData != null)
        {
            if (dayInGame == 0) return;

            saveData.day = dayInGame;
            saveData.score = saveScore;
            saveData.rep = rep;
            saveData.coins = coins;

            //Add shopStock from each item to SaveData
            foreach (ItemData item in itemDataBase.items)
            {
                SavedItems saved = saveData.items.FirstOrDefault(s => s.itemData == item);

                if (saved != null) saved.itemShopStock = item.shopStock;

                else
                {
                    SavedItems n = new SavedItems(item);
                    n.itemShopStock = item.shopStock;
                    saveData.items.Add(n);
                }
            }

            /*
            //Check if customers have been released
            foreach (InstantiateCustomer.CustomersPrefabs customer in instCustomer.customersPrefabs)
            {
                Customers customerSaved = saveData.customers.FirstOrDefault(c => c.customerPrefabs == customer.customerPrefab);

                if (customerSaved != null) customerSaved.released = customer.released;
            }
            */
        }
    }

    public void UseSaveData()
    {
        if (saveData.useThisData)
        {
            useStartStock = false;
            useStartCoins = false;
            useStartRep = false;

            dayInGame = saveData.day;
            saveScore = saveData.score;
            rep = saveData.rep;
            coins = saveData.coins;
        }
    }

    public void CheckDay()
    {
        if (itemDataBase == null || potionsDataBase == null) return;
        
        if (dayInGame == 1)
        {
            itemDataBase.items.Clear();
            itemDataBase.items.AddRange(itemsDay1);

            Minigames.Instance.allRecipes.Clear();
            Minigames.Instance.allRecipes.AddRange(recipesDay1);

            potionsDataBase.items.Clear();
            potionsDataBase.items.AddRange(potionsDay1);
        }

        else if (dayInGame == 2)
        {
            itemDataBase.items.Clear();
            itemDataBase.items.AddRange(itemsDay1);
            itemDataBase.items.AddRange(itemsDay2);

            Minigames.Instance.allRecipes.Clear();
            Minigames.Instance.allRecipes.AddRange(recipesDay1);
            Minigames.Instance.allRecipes.AddRange(recipesDay2);

            potionsDataBase.items.Clear();
            potionsDataBase.items.AddRange(potionsDay1);
            potionsDataBase.items.AddRange(potionsDay2);
        }

        else if (dayInGame == 3)
        {
            itemDataBase.items.Clear();
            itemDataBase.items.AddRange(itemsDay1);
            itemDataBase.items.AddRange(itemsDay2);
            itemDataBase.items.AddRange(itemsDay3);

            Minigames.Instance.allRecipes.Clear();
            Minigames.Instance.allRecipes.AddRange(recipesDay1);
            Minigames.Instance.allRecipes.AddRange(recipesDay2);
            Minigames.Instance.allRecipes.AddRange(recipesDay3);

            potionsDataBase.items.Clear();
            potionsDataBase.items.AddRange(potionsDay1);
            potionsDataBase.items.AddRange(potionsDay2);
            potionsDataBase.items.AddRange(potionsDay3);
        }
    }

    public void UseItemsSavedStock()
    {
        if (saveData.useThisData)
        {
            foreach (ItemData item in itemDataBase.items)
            {
                SavedItems saved = saveData.items.FirstOrDefault(s => s.itemData == item);

                //Give the items the saved stock
                if (saved != null)  item.shopStock = saved.itemShopStock;
            }
        }
    }

    public void UseCustomersSaved()
    {
        /*
        if (saveData.useThisData)
        {
            if (saveData.customersServed > 0) instCustomer.customersLeft -= saveData.customersServed;

            foreach (InstantiateCustomer.CustomersPrefabs customer in instCustomer.customersPrefabs)
            {
                Customers customerSaved = saveData.customers.FirstOrDefault(c => c.customerPrefabs == customer.customerPrefab);

                //If customer was released, bool to true
                if (customerSaved != null) customer.released = customerSaved.released;
            }

            customerCanSpawn = true;
        }

        else
        {
            customerCanSpawn = true;
        }
        */

        customerCanSpawn = true;
    }

    public void AddOrderItems()
    {
        if (pc == null) return;

        if (pc.returnList == null ||
            pc.returnList.Count <= 0)
            return;
        
        foreach (PCReturnItem returnItem in pc.returnList)
        {
            returnItem.itemData.shopStock += returnItem.amount;
            returnItem.amount = 0;
        }
    }

    public string CalculateRank()
    {
        if (instCustomer == null) return "X";
        
        float totalCustomers;

        if (dayInGame == 1) totalCustomers = instCustomer.customersDay1;
        else if (dayInGame == 2) totalCustomers = instCustomer.customersDay2;
        else if (dayInGame == 3) totalCustomers = instCustomer.customersDay3;
        else totalCustomers = 1;

        //Total score the player could have gotten in the day
        float rankScore;

        float bossScore = instCustomer.newOrderScore + (instCustomer.newOrderScore / 2);

        if (totalCustomers > 1) rankScore = (totalCustomers - 1) * instCustomer.newOrderScore + bossScore; //Common customers + boss customer

        else rankScore = totalCustomers * instCustomer.newOrderScore;
        
        if (score >= rankScore) return "S";

        else if (score >= rankScore * 0.75f) return "A";

        else if (score >= rankScore * 0.5f) return "B";

        else if (score >= rankScore * 0.25f) return "C";

        else if (score >= rankScore * 0.15f) return "D";

        else return "F";
    }
}

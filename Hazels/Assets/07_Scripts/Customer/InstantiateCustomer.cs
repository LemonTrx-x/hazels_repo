using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InstantiateCustomer : MonoBehaviour
{
    [System.Serializable]
    public class CustomersPrefabs
    {
        public GameObject customerPrefab;
        public bool released;
    }

    public GameObject customerBag;
    private bool isMerchant;

    [Header("Positions")]
    public Transform spawn;
    public GameObject midPos;
    public GameObject endPos;

    [Header("Customers")]
    public GameObject customer = null;
    public List<CustomersPrefabs> customersPrefabs = new List<CustomersPrefabs>();
    private GameObject customerPrefab;
    public GameObject customerTimerParent;
    public Image customerTimerFill;

    [Header("CustomerData")]
    public int customersLeft = 1;
    public int customersDay1;
    public int customersDay2;
    public int customersDay3;

    public TextMeshProUGUI customersLeftText;

    public int newMaxPotions = 1;
    public int maxPotionsDay1 = 2;
    public int maxPotionsDay2 = 3;
    public int maxPotionsDay3 = 5;

    public float newOrderScore = 1000f;
    public float newRepAmount = 10f;

    [Header("Merchant")]
    private Merchant merchant;
    public GameObject merchantPrefab;
    public float specialChance = 20f;

    public GameObject newInventory;
    public TextMeshProUGUI newPriceText;
    public TextMeshProUGUI newAmountText;
    public GameObject newObjSpawn;

    float chance;
    bool merchantReleased;

    void Start()
    {
        if (customersLeftText != null) customersLeftText.gameObject.SetActive(false);

        CheckDay();
        GameManager.Instance.UseCustomersSaved();
    }

    void Update()
    {
        if (!GameManager.Instance.customerCanSpawn) return;

        if (customersLeftText != null) customersLeftText.text = "Customers left: " + customersLeft.ToString();

        if (customer == null && customersLeft > 0)
        {
            if (!merchantReleased && customersLeft > 1)
            {
                chance = Random.value;

                bool isMerchant = chance <= (specialChance / 100);

                if (!isMerchant)
                {
                    for (int i = 0; i < customersPrefabs.Count; i++)
                    {
                        if (customersPrefabs[i].released) continue;

                        customerPrefab = customersPrefabs[i].customerPrefab;
                        customersPrefabs[i].released = true;
                        break;
                    }
                }

                GameObject prefabToUse = chance <= (specialChance / 100) ? merchantPrefab : customerPrefab;

                if (prefabToUse != null) OnInstantiateCustomer(prefabToUse); //Error (null???)
            }

            else
            {
                for (int i = 0; i < customersPrefabs.Count; i++)
                {
                    if (customersPrefabs[i].released) continue;

                    customerPrefab = customersPrefabs[i].customerPrefab;
                    customersPrefabs[i].released = true;
                    break;
                }
                
                OnInstantiateCustomer(customerPrefab);
            }
        }
    }

    public void CheckDay()
    {
        if (GameManager.Instance.dayInGame == 1)
        {
            customersLeft = customersDay1;
            newMaxPotions = maxPotionsDay1;
        }

        if (GameManager.Instance.dayInGame == 2)
        {
            customersLeft = customersDay2;
            newMaxPotions = maxPotionsDay2;
        }

        if (GameManager.Instance.dayInGame == 3)
        {
            customersLeft = customersDay3;
            newMaxPotions = maxPotionsDay3;
        }
    }

    public void OnInstantiateCustomer(GameObject prefab)
    {
        isMerchant = false;
        
        GameObject newCustomer;

        newCustomer = Instantiate(prefab, spawn.position, spawn.rotation);

        if (!merchantReleased && customersLeft > 1)
        {
            //Merchant
            if (chance <= (specialChance / 100))
            {
                Merchant merchantScript = newCustomer.GetComponent<Merchant>();
                merchant = merchantScript;

                merchantScript.instCustomer = this.GetComponent<InstantiateCustomer>();
                merchantScript.midPosition = midPos;
                merchantScript.endPosition = endPos;
                merchantScript.merchantInventory = newInventory;
                merchantScript.priceText = newPriceText;
                merchantScript.amountText = newAmountText;
                merchantScript.objSpawn = newObjSpawn;

                merchantReleased = true;
                isMerchant = true;
            }

            //Customer
            else
            {
                Customer customerScript = newCustomer.GetComponent<Customer>();

                customerScript.bagSlots.AddRange(customerBag.GetComponentsInChildren<Slot>());
                customerScript.instCustomer = this.GetComponent<InstantiateCustomer>();

                customerScript.orderScore = newOrderScore;
                customerScript.repAmount = newRepAmount;
                customerScript.maxPotions = newMaxPotions;

                customerScript.midPosition = midPos;
                customerScript.endPosition = endPos;

                customerScript.timerImage = customerTimerParent;
                customerScript.timerFill = customerTimerFill;
            }
        }

        //Customer
        else
        {
            Customer customerScript = newCustomer.GetComponent<Customer>();

            if (customersLeft == 1 && GameManager.Instance.dayInGame > 0) customerScript.isBoss = true;

            customerScript.bagSlots.AddRange(customerBag.GetComponentsInChildren<Slot>());
            customerScript.instCustomer = this.GetComponent<InstantiateCustomer>();

            customerScript.orderScore = newOrderScore;
            customerScript.repAmount = newRepAmount;
            customerScript.maxPotions = newMaxPotions;

            customerScript.midPosition = midPos;
            customerScript.endPosition = endPos;

            customerScript.timerImage = customerTimerParent;
            customerScript.timerFill = customerTimerFill;
        }

        customer = newCustomer;
        customersLeftText.gameObject.SetActive(true);
    }

    public void OnCustomerCheckOrder()
    {
        if (customer == null) return;
        if (isMerchant) return;

        Customer c = customer.GetComponent<Customer>();

        if (c.customerOrder.Count == 0 || c.customerOrder == null) return;

        c.CheckOrder();
        c.GetComponent<TakeOrder>().Interact();
    }

    public void HandleMerchantInv()
    {
        if (merchant == null) return;
        
        merchant.merchantInventory.SetActive(!merchant.merchantInventory.activeSelf);

        if (merchant.merchantInventory.activeSelf)
        {
            GameManager.Instance.inMenu = true;
        }

        else
        {
            GameManager.Instance.inMenu = false;
        }
    }

    public void OnSpawnMerchantItem()
    {
        if (GameManager.Instance.coins <= 0) return;
        
        if (merchant != null) merchant.SpawnItem();

        customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        if (merchant != null) merchant.finished = true;
    }

    public void OnFinishMerchant()
    {
        HandleMerchantInv();

        customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        if (merchant != null) merchant.finished = true;
    }
}

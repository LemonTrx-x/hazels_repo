using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InstantiateCustomer : MonoBehaviour
{
    [System.Serializable]
    public class CustomersPrefabs
    {
        public GameObject customerPrefab;
        public bool released;
    }

    public GameObject hotBarPlayer;

    [Header("Positions")]
    public Transform spawn;
    public GameObject midPos;
    public GameObject endPos;

    [Header("Customers")]
    public GameObject customer = null;
    public List<CustomersPrefabs> customersPrefabs = new List<CustomersPrefabs>();
    private GameObject customerPrefab;

    [Header("Merchant")]
    public GameObject merchantPrefab;
    public float specialChance = 20f;

    float chance;
    bool merchantReleased;

    [Header("CustomerData")]
    public int customersLeft = 1;
    public TextMeshProUGUI customersLeftText;
    public int newMaxPotions = 1;

    void Start()
    {
        customersLeftText.gameObject.SetActive(false);
    }

    void Update()
    {
        customersLeftText.text = "Customers left: " + customersLeft.ToString();

        if (customer == null && customersLeft > 0)
        {
            for (int i = 0; i < customersPrefabs.Count; i++)
            {
                if (customersPrefabs[i].released) continue;

                customerPrefab = customersPrefabs[i].customerPrefab;
                customersPrefabs[i].released = true;
                break;
            }
            
            if (!merchantReleased)
            {
                chance = Random.value;
                GameObject prefabToUse = chance <= (specialChance / 100) ? merchantPrefab : customerPrefab;

                OnInstantiateCustomer(prefabToUse);
            }

            else
            {
                OnInstantiateCustomer(customerPrefab);
            }
        }
    }

    public void OnInstantiateCustomer(GameObject prefab)
    {
        GameObject newCustomer;

        newCustomer = Instantiate(prefab, spawn.position, spawn.rotation);

        if (specialChance != 0 && !merchantReleased)
        {
            if (chance <= (specialChance / 100))
            {
                Merchant merchantScript = newCustomer.GetComponent<Merchant>();

                merchantScript.instCustomer = this.GetComponent<InstantiateCustomer>();
                merchantScript.midPosition = midPos;
                merchantScript.endPosition = endPos;

                merchantReleased = true;
            }
        }

        else
        {
            Customer customerScript = newCustomer.GetComponent<Customer>();
            
            customerScript.hotBarSlots.AddRange(hotBarPlayer.GetComponentsInChildren<Slot>());
            customerScript.instCustomer = this.GetComponent<InstantiateCustomer>();
            customerScript.maxPotions = newMaxPotions;
            customerScript.midPosition = midPos;
            customerScript.endPosition = endPos;
        }

        customer = newCustomer;
        customersLeftText.gameObject.SetActive(true);
    }
}

using System.Net;
using TMPro;
using UnityEngine;

public class InstantiateCustomer : MonoBehaviour
{
    public Transform spawn;
    public GameObject customer = null;
    public GameObject customerPrefab;
    public GameObject merchantPrefab;
    public float specialChance = 20f;
    public int newMaxPotions = 1;

    float chance;
    bool merchantReleased;

    public int customersLeft = 1;
    public TextMeshProUGUI customersLeftText;

    public GameObject hotBarPlayer;
    public GameObject midPos;
    public GameObject endPos;

    void Start()
    {
        customersLeftText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (customer == null && customersLeft > 0)
        {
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
            
                merchantScript.midPosition = midPos;
                merchantScript.endPosition = endPos;

                merchantReleased = true;
            }
        }

        else
        {
            Customer customerScript = newCustomer.GetComponent<Customer>();
            
            customerScript.hotBarSlots.AddRange(hotBarPlayer.GetComponentsInChildren<Slot>());
            customerScript.maxPotions = newMaxPotions;
            customerScript.midPosition = midPos;
            customerScript.endPosition = endPos;
        }

        customer = newCustomer;
        customersLeft--;

        customersLeftText.text = "Customers left: " + customersLeft.ToString();
        customersLeftText.gameObject.SetActive(true);
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Merchant : MonoBehaviour
{
    public AudioSource source;
    
    [Header("Merchant")]
    public InstantiateCustomer instCustomer;
    public GameObject midPosition;
    public GameObject endPosition;
    public int speed = 2;
    public bool goToMid = false;
    public bool finished = false;

    private bool soundPlayed;

    [Header("Inventory")]
    public GameObject merchantInventory;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI amountText;
    public int price;
    public int amount;
    [SerializeField] ItemData item;

    public bool itemsOffered;
    public bool spawnedItem;

    private int minPrice = 1;
    private int maxPrice = 30;

    private int minAmount = 1;
    private int maxAmount = 5;

    public GameObject objSpawn;
    public int itemForce = 50;

    public ItemDataBase itemDataBase;

    void Start()
    {
        goToMid = true;
    }

    void Update()
    {
        MoveToMid();
        MoveToEnd();

        if (goToMid)
        {
            transform.GetComponent<Collider>().enabled = false;
        }

        else
        {
            transform.GetComponent<Collider>().enabled = true;
        }
    }

    public void OfferItems()
    {
        if (itemsOffered) return;
        
        List<ItemData> itemsToOffer = new List<ItemData>();

        foreach (ItemData item in itemDataBase.items)
        {
            if (item.price != 0) itemsToOffer.Add(item);
        }

        item = itemsToOffer[Random.Range(0, itemsToOffer.Count)];
        price = Random.Range(minPrice, maxPrice + 1);
        amount = Random.Range(minAmount, maxAmount + 1);

        priceText.text = price.ToString();
        amountText.text = "x" + amount.ToString();

        instCustomer.HandleMerchantInv();
    }

    public void SpawnItem()
    {
        if (spawnedItem) return;

        GameObject newItem = Instantiate(item.prefab, objSpawn.transform.position, objSpawn.transform.rotation);

        newItem.GetComponent<Rigidbody>().AddForce(objSpawn.transform.up * itemForce);
        newItem.GetComponent<TakeItem>().stock = amount;

        GameManager.Instance.coins -= price;

        instCustomer.HandleMerchantInv();
        spawnedItem = true;
    }

    public void MoveToMid()
    {
        float distance = Vector3.Distance(this.transform.position, midPosition.transform.position);

        if (distance <= 0.01)
        {
            goToMid = false;

            if (soundPlayed == false)
            {
                AudioManager.Instance.PlaySFX(8, source); //Bell
                soundPlayed = true;
            }
        }
        
        if (goToMid == true)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, midPosition.transform.position, speed * Time.deltaTime);
        }
    }
    
    public void MoveToEnd()
    {
        if (finished == true)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, endPosition.transform.position, speed * Time.deltaTime);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EndPosition"))
        {
            finished = false;
            Destroy(gameObject);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InstantiateObj : MonoBehaviour
{
    public Transform spawn;
    public AudioSource source;
    public ItemData item;
    public Image itemIcon;
    public TextMeshProUGUI shopStockText;

    public ItemDataBase itemDB;
    public GameObject lockIcon;
    public bool unlock;

    public int itemForce = 250;

    void Start()
    {
        unlock = CheckItemUnlock();

        if (unlock)
        {
            this.GetComponent<Button>().interactable = true;

            lockIcon.SetActive(false);
            itemIcon.enabled = true;
            shopStockText.enabled = true;
        }

        else
        {
            this.GetComponent<Button>().interactable = false;

            lockIcon.SetActive(true);
            itemIcon.enabled = false;
            shopStockText.enabled = false;
        }

        if (item != null && itemIcon != null) itemIcon.sprite = item.icon; itemIcon.preserveAspect = true;
    }

    void Update()
    {
        if (item != null && shopStockText != null) shopStockText.text = item.shopStock.ToString();
    }

    public bool CheckItemUnlock()
    {
        for (int i = 0; i < itemDB.items.Count; i++)
        {
            if (item == itemDB.items[i]) return true;
        }

        return false;
    }

    public void OnInstantiateObj()
    {
        if (item != null && item.shopStock > 0)
        {
            AudioManager.Instance.PlaySFX(4, source); //Material

            GameObject newItem;

            newItem = Instantiate(item.prefab, spawn.position, spawn.rotation);

            newItem.GetComponent<Rigidbody>().AddForce(spawn.up * itemForce);

            item.shopStock--;
            ToDoList.Instance.materialsTaken = true;
        }
    }
}

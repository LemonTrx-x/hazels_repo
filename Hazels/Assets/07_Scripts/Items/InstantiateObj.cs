using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InstantiateObj : MonoBehaviour
{
    public Transform spawn;
    public ItemData item;
    public Image itemIcon;
    public TextMeshProUGUI shopStockText;

    public int itemForce = 250;

    void Start()
    {
        if (item != null && itemIcon != null) itemIcon.sprite = item.icon; itemIcon.preserveAspect = true;
    }

    void Update()
    {
        if (item != null && shopStockText != null) shopStockText.text = item.shopStock.ToString();
    }

    public void OnInstantiateObj()
    {
        if (item != null && item.shopStock > 0)
        {
            AudioManager.Instance.PlaySFX(4); //Material

            GameObject newItem;

            newItem = Instantiate(item.prefab, spawn.position, spawn.rotation);

            newItem.GetComponent<Rigidbody>().AddForce(spawn.up * itemForce);

            item.shopStock--;
            ToDoList.Instance.materialsTaken = true;
        }
    }
}

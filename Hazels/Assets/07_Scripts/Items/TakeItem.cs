
using UnityEngine;

public class TakeItem : InteractiveObj
{
    public ItemData itemData;
    public int stock;

    private GameObject pointerObj;
    private Pointer pointer;

    void Awake()
    {
        pointerObj = GameObject.Find("ChangePointer");
        pointer = pointerObj.GetComponent<Pointer>();
    }

    public override void Interact()
    {
        int stockLeft = InventoryManager.Instance.playerInventory.AddItem(itemData, stock);

        if (stockLeft == 0)
        {
            Destroy(gameObject);
            pointer.ReturnToOriginal();

            return;
        }

        stock = stockLeft;

    }
}

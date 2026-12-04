using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IPointerClickHandler
{
    //Slot whose item is currently "held" (picked up). Only one at a time.
    public static Slot heldSlot { get; private set; }

    [HideInInspector] public ItemData itemData;
    [HideInInspector] public int stock;

    public Image nullIcon;
    public Image icon;
    public TextMeshProUGUI stockText;

    public string iconColorString = "#694E32";
    public Color iconColor;

    public void SetItem(ItemData itemData, int stock)
    {
        this.itemData = itemData;
        this.stock = stock;

        if (ColorUtility.TryParseHtmlString(iconColorString, out Color c)) iconColor = c;

        icon.sprite = itemData.icon;
        icon.color = Color.white;

        stockText.text = stock.ToString();
    }

    public void ClearItem()
    {
        itemData = null;
        stock = 0;
        
        icon.color = iconColor;
        if (nullIcon != null) icon.sprite = nullIcon.sprite;
        else icon.sprite = null;

        stockText.text = "";
    }

    private void Update()
    {
        //Only the held slot moves the ghost icon
        if (heldSlot != this)
        {
            return;
        }

        UIManager.Instance.ghostIcon.transform.position = GetPointerPosition();
    }

    private void OnDisable()
    {
        //If the inventory closes while holding an item, return it to its slot
        if (heldSlot == this)
        {
            Release();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Right click cancels the move
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            CancelHold();
            return;
        }

        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        //Not holding anything -> pick up this slot
        if (heldSlot == null)
        {
            PickUp();
        }

        //Clicked the same slot again -> drop it back where it was
        else if (heldSlot == this)
        {
            CancelHold();
        }

        //Holding another slot's item -> drop it here
        else
        {
            heldSlot.DropOn(this);
        }
    }

    private void PickUp()
    {
        if (itemData == null)
        {
            return;
        }

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        heldSlot = this;

        stockText.text = "";
        icon.enabled = false;
        UIManager.Instance.ghostIcon.enabled = true;
        UIManager.Instance.ghostIcon.sprite = itemData.icon;
        UIManager.Instance.ghostIcon.transform.position = GetPointerPosition();
    }

    //Restores the visuals of the held slot and hides the ghost icon
    private void Release()
    {
        icon.enabled = true;
        UIManager.Instance.ghostIcon.enabled = false;
        stockText.text = itemData != null ? stock.ToString() : "";

        if (heldSlot == this)
        {
            heldSlot = null;
        }
    }

    //Can be called from outside (e.g. when closing the inventory)
    public static void CancelHold()
    {
        if (heldSlot != null)
        {
            heldSlot.Release();
        }
    }

    private void DropOn(Slot slotDestiny)
    {
        Release();

        if (slotDestiny == null || slotDestiny == this || itemData == null)
        {
            return;
        }

        //If empty we save it here
        if (slotDestiny.itemData == null)
        {
            slotDestiny.SetItem(itemData, stock);
            ClearItem();
        }

        //If is the same item, see if we can add all or some
        else if (slotDestiny.itemData == itemData)
        {
            if (slotDestiny.stock + stock <= itemData.maxStock) //We could add all
            {
                slotDestiny.SetItem(itemData, slotDestiny.stock + stock);
                ClearItem();
            }

            else //If not, we add as much as possible
            {
                int stockToMove = itemData.maxStock - slotDestiny.stock;
                slotDestiny.SetItem(itemData, itemData.maxStock);
                this.SetItem(itemData, stock - stockToMove);
            }
        }

        //If not empty nor the same item, swap them
        else
        {
            ItemData temporaryItemData = slotDestiny.itemData;
            int temporaryStock = slotDestiny.stock;

            slotDestiny.SetItem(itemData, stock);
            this.SetItem(temporaryItemData, temporaryStock);
        }
    }

    private Vector3 GetPointerPosition()
    {
        if (GameManager.Instance.input.currentControlScheme == "Gamepad")
        {
            return InventoryManager.Instance.virtualMouse.transform.position;
        }

        return Input.mousePosition;
    }
}

//Old code
/*
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public ItemData itemData;
    [HideInInspector] public int stock;

    public Image icon;
    public TextMeshProUGUI stockText;

    public void SetItem(ItemData itemData, int stock)
    {
        this.itemData = itemData;
        this.stock = stock;

        icon.sprite = itemData.icon;
        stockText.text = stock.ToString();
    }

    public void ClearItem()
    {
        itemData = null;
        stock = 0;
        icon.sprite = null;
        stockText.text= "";
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemData == null)
        {
            return;
        }

        AudioManager.Instance.PlaySFX(1); //BtnClicked

        stockText.text = "";
        icon.enabled = false;
        UIManager.Instance.ghostIcon.enabled = true;
        UIManager.Instance.ghostIcon.sprite = itemData.icon;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (itemData == null)
        {
            return;
        }

        if (GameManager.Instance.input.currentControlScheme == "Gamepad")
        {
            UIManager.Instance.ghostIcon.transform.position = InventoryManager.Instance.virtualMouse.transform.position;
        }

        else
        {
            UIManager.Instance.ghostIcon.transform.position = Input.mousePosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (itemData == null)
        {
            return;
        }

        icon.enabled = true;
        UIManager.Instance.ghostIcon.enabled= false;
        stockText.text = stock.ToString();

        //If it didn't land on a slot, we send it back to origin
        if (eventData.pointerEnter != null && eventData.pointerEnter.CompareTag("Slot"))
        {
            Slot slotDestiny = eventData.pointerEnter.GetComponent<Slot>();

            if (slotDestiny != null && slotDestiny != this)
            {
                //If empty we save it here
                if (slotDestiny.itemData == null)
                {
                    slotDestiny.SetItem(itemData, stock);
                    ClearItem();
                    return;
                }

                //If is the same slot, see if we can add all or some
                else if (slotDestiny.itemData == itemData)
                {
                    if (slotDestiny.stock + stock <= itemData.maxStock) //We could add all
                    {
                        slotDestiny.SetItem(itemData, slotDestiny.stock + stock);
                        ClearItem();
                    }

                    else //If not, we add as much as possible
                    {
                        int stockToMove = itemData.maxStock - slotDestiny.stock;
                        slotDestiny.SetItem(itemData, itemData.maxStock);
                        this.SetItem(itemData, stock - stockToMove);
                    }
                }

                //If not empty nor the same item
                else
                {
                    ItemData temporaryItemData = slotDestiny.itemData;

                    int temporaryStock = slotDestiny.stock;

                    slotDestiny.SetItem(itemData, stock);
                    this.SetItem(temporaryItemData, temporaryStock);
                }
            }
        }
    }
}
*/
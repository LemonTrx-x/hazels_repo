using UnityEngine;
using UnityEngine.EventSystems;

public class ShowInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public ExtraInfo extraInfo;

    void Start()
    {
        extraInfo.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        InstantiateObj btnItemData = this.GetComponent<InstantiateObj>();

        if (!btnItemData.unlock) return;
        
        extraInfo.nameText.text = btnItemData.item.itemName;
        extraInfo.infoText.text = btnItemData.item.info;
        
        extraInfo.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        extraInfo.gameObject.SetActive(false);
    }
}

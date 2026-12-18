using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PCReturnItem : MonoBehaviour
{
    public AudioSource source;
    [Header("Item Data")]
    public PCNewItem newItemScript;
    public ItemData itemData;
    public Image itemSprite;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemAmount;
    private PC pc;
    public int amount;

    void Start()
    {
        pc = GetComponentInParent<PC>();
        source = pc.source;
    }

    public void ReturnEntry()
    {
        AudioManager.Instance.PlaySFX(1, source); //BtnClicked

        GameManager.Instance.coins += newItemScript.price * amount;
        amount = 0;
        pc.returnList.Remove(gameObject.GetComponent<PCReturnItem>());
        Destroy(gameObject);
    }
}

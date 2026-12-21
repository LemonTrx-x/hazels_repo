using UnityEngine;
using UnityEngine.UI;

public class ChangeIcon : MonoBehaviour
{
    public Slider slider;
    public Sprite onEnable;
    public Sprite onDisable;
    Image image;
    public float minValue;
    
    void Start()
    {
        image = GetComponent<Image>();
        minValue = slider.minValue;
    }

    void Update()
    {
        if (slider.value <= minValue) image.sprite = onDisable;
        else image.sprite = onEnable;
    }
}

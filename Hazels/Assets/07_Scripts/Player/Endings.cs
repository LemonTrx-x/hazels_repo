using UnityEngine;
using UnityEngine.UI;

public class Endings : MonoBehaviour
{
    public SaveData saveData;

    //Based on max 4 customers
    //(Day1: 2; Day2: 3; Day3: 4)
    //counting with 1 BOSS per day
    public float maxScore = 11000f;

    public Image endImage;

    [Header("Good")]
    public Sprite end1;
    public Color color1;

    [Header("Bad")]
    public Sprite end2;
    public Color color2;

    [Header("Super Good")]
    public Sprite end3;
    public Color color3;

    [Header("Super Bad")]
    public Sprite end4;
    public Color color4;

    void Start()
    {
        CheckEnding();
    }

    public void CheckEnding()
    {
        if (endImage == null) return;

        if (saveData.score >= maxScore * 0.8f)
        {
            if (end3 == null) endImage.color = color3;
            
            else endImage.sprite = end3; //Super Good
        }

        else if (saveData.score >= maxScore * 0.5f)
        {
            if (end1 == null) endImage.color = color1;
            
            else endImage.sprite = end1; //Good
        }

        else if (saveData.score >= maxScore * 0.25f)
        {
            if (end2 == null) endImage.color = color2;
            
            else endImage.sprite = end2; //Bad
        }

        else
        {
            if (end4 == null) endImage.color = color4;
            
            else endImage.sprite = end4; //Super Bad
        }
    }
}

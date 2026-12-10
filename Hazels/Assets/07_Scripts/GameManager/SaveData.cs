using UnityEngine;

[CreateAssetMenu(fileName = "New SaveData", menuName = "SaveFile/SaveData")]
public class SaveData : ScriptableObject
{
    public bool useThisData;

    public int day = 0;
    public int score = 0;
    public float rep = 1;
    public int coins = 0;
}

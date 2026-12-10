using UnityEngine;

[CreateAssetMenu(fileName = "New SaveData", menuName = "Save/SaveData")]
public class SaveData : ScriptableObject
{
    public bool useThisData;

    public int day = 0;
    public int score = 0;
    public float rep = 1;
    public float coins = 0;
}

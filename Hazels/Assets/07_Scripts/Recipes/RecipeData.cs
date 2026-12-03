using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Crafting/Recipe")]
public class RecipeData : ScriptableObject
{
    [System.Serializable]
    public class RequiredMat
    {
        public ItemData material;
        public int materialAmount;
    }
    
    public RequiredMat[] requiredMats;
    //public List<ItemData> requiredMaterials;
    public ItemData potion;
}

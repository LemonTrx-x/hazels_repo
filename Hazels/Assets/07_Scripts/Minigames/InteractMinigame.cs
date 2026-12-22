using UnityEngine;
using System.Collections.Generic;

public class InteractMinigame : InteractiveObj
{
    public GameObject newParent;
    public GameObject chestUI;
    public GameObject newCookedObjSpawn;
    public int newCurrentMinigame;
    public float newProgressAmount;
    public float newMaxProgress;
    public List<GameObject> newVisualElements = new List<GameObject>();

    public override void Interact()
    {
        if (newParent != null) Minigames.Instance.newCameraParent = newParent;

        if (newCookedObjSpawn != null) Minigames.Instance.objSpawn = newCookedObjSpawn;

        if (newCurrentMinigame >= 0) Minigames.Instance.currentMinigame = newCurrentMinigame;

        if (newMaxProgress >= 0)
        {
            Minigames.Instance.maxProgress = newMaxProgress;
            Minigames.Instance.progressSlider.maxValue = newMaxProgress;
        }

        Minigames.Instance.visualElements.Clear();
        if (newVisualElements != null && newVisualElements.Count > 0)
        {
            Minigames.Instance.visualElements.AddRange(newVisualElements);
        }

        if (chestUI != null)
        {
            //Add the chestUI slots to chestSlots
            Minigames.Instance.chestSlots.Clear();
            Minigames.Instance.chestSlots.AddRange(chestUI.GetComponentsInChildren<Slot>());

            int hasMat = 0;

            //Checks if all the items can be cooked in the minigame
            foreach (Slot slot in Minigames.Instance.chestSlots)
            {
                if (slot.itemData == null) continue;

                if (slot.itemData.minigame != Minigames.Instance.currentMinigame)
                {
                    if (Minigames.Instance.wrongMinigameLines.Length <= 0) return;

                    Minigames.Instance.dialogueScript.lines = Minigames.Instance.wrongMinigameLines;
                    Minigames.Instance.dialogueScript.dialoguePanel.SetActive(true);
                    Minigames.Instance.dialogueScript.StartDialogue();
                    return;
                }

                hasMat++;
            }

            if (hasMat > 0) Minigames.Instance.StartMinigame();
        }
    }
}

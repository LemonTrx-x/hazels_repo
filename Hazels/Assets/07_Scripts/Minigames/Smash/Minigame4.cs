using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Minigame4 : MonoBehaviour
{
    public InteractMinigame interactMinigame;
    public AudioSource source;

    [Header("Minigame")]
    [Tooltip("< 50% progress")]
    public float divideAmount1 = 1f;
    [Tooltip(">= 50% progress")]
    public float divideAmount2 = 0.5f;
    [Tooltip(">= 75% progress")]
    public float divideAmount3 = 0.3f;
    
    [Header("Hand")]
    public GameObject hand;
    public GameObject handFBX;

    public Transform handInitialPos;
    private Quaternion handInitialRot;
    public Transform handFinalPos;
    public bool dropHand;
    public bool returnHand;
    public bool handMoving;
    public float speed = 10f;

    public Transform handNewPos;
    private Quaternion handNewRot = Quaternion.Euler(270, 0, 90);

    public bool goToNew;
    public bool goToOld;

    public float moveTime = 1f;

    [Header("References")]
    public Transform objSpawn;
    public GameObject objToSpawn;
    public List<Slot> slots = new List<Slot>();

    void Start()
    {
        handInitialPos.position = hand.transform.position;
        handInitialRot = handFBX.transform.localRotation;
    }

    void Update()
    {
        if (Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame && hand != null)
        {
            ChangeHandPos();
            DropHand();

            if (GameManager.Instance.inMinigame)
            {
                GetComponentInParent<Collider>().enabled = false;

                LowProgress();
                SpawnObj();
            }

            else
            {
                GetComponentInParent<Collider>().enabled = true;
            }
        }
    }

    public void ChangeHandPos()
    {
        if (goToNew)
        {
            hand.transform.position = Vector3.Lerp(hand.transform.position, handNewPos.position, moveTime * Time.deltaTime);
            handFBX.transform.rotation = Quaternion.Lerp(handFBX.transform.rotation, handNewRot, moveTime * Time.deltaTime);

            if (Vector3.Distance(hand.transform.position, handNewPos.position) < 0.001f)
            {
                hand.transform.position = handNewPos.position;
                handFBX.transform.localRotation = handNewRot;
                goToNew = false;
            }
        }

        if (goToOld)
        {
            hand.transform.position = Vector3.Lerp(hand.transform.position, handInitialPos.position, moveTime * Time.deltaTime);
            handFBX.transform.localRotation = Quaternion.Lerp(handFBX.transform.localRotation, handInitialRot, moveTime * Time.deltaTime);

            if (Vector3.Distance(hand.transform.position, handInitialPos.position) < 0.001f)
            {
                hand.transform.position = handInitialPos.position;
                handFBX.transform.localRotation = handInitialRot;
                goToOld = false;
            }
        }
    }

    public void SmashMaterials(InputAction.CallbackContext callbackContext)
    {
        if (goToNew || goToOld) return;
        if (GameManager.Instance.isGamePaused) return;

        if (callbackContext.performed &&
            GameManager.Instance.inMinigame &&
            Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame)
        {
            if (handMoving) return;

            dropHand = true;
        }
    }

    public void DropHand()
    {
        if (dropHand)
        {
            handMoving = true;
            
            hand.transform.position = Vector3.Lerp(hand.transform.position, handFinalPos.position, speed * Time.deltaTime);

            if (Vector3.Distance(hand.transform.position, handFinalPos.position) < 0.001f)
            {
                hand.transform.position = handFinalPos.position;
                Minigames.Instance.progress += interactMinigame.newProgressAmount;
                dropHand = false;
                returnHand = true;
                handMoving = false;
            }
        }

        if (returnHand)
        {
            handMoving = true;

            hand.transform.position = Vector3.Lerp(hand.transform.position, handNewPos.position, speed * Time.deltaTime);

            if (Vector3.Distance(hand.transform.position, handNewPos.position) < 0.001f)
            {
                hand.transform.position = handNewPos.position;
                AudioManager.Instance.PlaySFX(17, source); //MortarHand
                returnHand = false;
                handMoving = false;
            }
        }
    }

    public void SpawnObj()
    {
        if (objToSpawn != null) return;

        slots.Clear();
        slots.AddRange(Minigames.Instance.chestSlots);

        //Needs fix. Spawns the previous item. Might be due to for loop
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].itemData != null)
            {
                GameObject newObj = Instantiate(slots[i].itemData.prefab, objSpawn.position, objSpawn.rotation);
                objToSpawn = newObj;

                newObj.transform.localScale /= 4; //Temporary

                //Might need to change the GetComponent to GetComponentInChildren because of how we will implemenet the art in-engine
                newObj.GetComponent<TakeItem>().enabled = false;
                newObj.GetComponent<Outline>().enabled = false;
                newObj.tag = "CanSmash";
            }
        }
    }

    public void LowProgress()
    {
        if (Minigames.Instance.progress > 0)
        {
            if (GameManager.Instance.isGamePaused) return;

            if (Minigames.Instance.progress >= Minigames.Instance.maxProgress * 0.75f)
            {
                Minigames.Instance.progress -= interactMinigame.newProgressAmount / divideAmount3 * Time.deltaTime;
            }
            
            if (Minigames.Instance.progress >= Minigames.Instance.maxProgress / 2)
            {
                Minigames.Instance.progress -= interactMinigame.newProgressAmount / divideAmount2 * Time.deltaTime;
            }

            else
            {
                Minigames.Instance.progress -= interactMinigame.newProgressAmount / divideAmount1 * Time.deltaTime;
            }
        }
    }
}

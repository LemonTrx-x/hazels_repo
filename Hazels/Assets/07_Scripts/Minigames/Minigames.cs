using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Minigames : MonoBehaviour
{
    public static Minigames Instance { get; private set; }

    public Minigame1 min1;
    public Minigame2 min2;
    public Minigame4 min4;
    public DialogueScript dialogueScript;

    [System.Serializable]
    public class ItemsToCheck
    {
        public ItemData item;
        public int itemAmount;
    }

    [Header("Player")]
    public GameObject player;
    public string[] noPotionLines;
    public string[] wrongMinigameLines;
    public string[] burnedItemLines;

    [Header("Move Camera")]
    public MoveCameraPlayer moveCameraPlayerScript;
    public GameObject newCameraParent;

    [Header("Chest")]
    public GameObject objSpawn;
    public int spawnForce = 50;
    [HideInInspector] public List<Slot> chestSlots = new List<Slot>();
    public List<RecipeData> allRecipes;
    public int sameItems = 0;
    private List<ItemsToCheck> itemsToCheck = new List<ItemsToCheck>();

    [Header("Minigames")]
    public GameObject progressSliderObj;
    [HideInInspector] public Slider progressSlider;

    public GameObject timerSliderObj;
    [HideInInspector] public Slider timerSlider;
    public float time;
    public float timerMaxTime = 30f;

    public float progress = 0;
    public float maxProgress;
    public int currentMinigame = 0;
    public bool potionMade = false;

    public ItemData burnedItem;

    [Header("Minigames UI")]
    public List<GameObject> visualElements = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        progressSliderObj.SetActive(false);
        progressSlider = progressSliderObj.GetComponent<Slider>();

        timerSliderObj.SetActive(false);
        timerSlider = timerSliderObj.GetComponent<Slider>();
        
        progressSlider.minValue = 0f;
        progressSlider.maxValue = 10;
        progressSlider.value = 0;

        time = timerMaxTime;

        timerSlider.minValue = 0f;
        timerSlider.maxValue = timerMaxTime;
        timerSlider.value = timerSlider.maxValue;
    }

    void Update()
    {
        CheckProgress();
        CheckTimer();

        HandlePlayerInMinigame();
    }

    public void HandlePlayerInMinigame()
    {
        List<ShowHandObj> handList = new List<ShowHandObj>();
        handList.AddRange(UIManager.Instance.hotBar.GetComponentsInChildren<ShowHandObj>());

        for (int i = 0; i < handList.Count; i++)
        {
            if (handList[i].handObj != null)
            {
                if (GameManager.Instance.inMinigame)
                {
                    handList[i].handObj.GetComponentInChildren<MeshRenderer>().enabled = false;
                }

                else
                {
                    handList[i].handObj.GetComponentInChildren<MeshRenderer>().enabled = true;
                }
            }
        }
    }

    public void HandleVisualElements()
    {
        if (visualElements == null || visualElements.Count <= 0) return;
        
        for (int i = 0; i < visualElements.Count; i++)
        {
            if (GameManager.Instance.inMinigame)
            {
                visualElements[i].gameObject.SetActive(true);
            }

            else
            {
                visualElements[i].gameObject.SetActive(false);
            }
        }
    }

    public void StartMinigame()
    {
        potionMade = false;
        time = timerMaxTime;

        //Move camera player
        moveCameraPlayerScript.newCameraParent = newCameraParent;
        moveCameraPlayerScript.isMovingToNew = true;
        moveCameraPlayerScript.isMovingToOld = false;

        //For Minigames Scripts
        if (currentMinigame == 1 && min1 != null)
        {
            min1.outline.SetActive(true);
            min1.GenerateSequence();

            if (min1.directionsSequence != null && min1.directionsSequence.Count > 0)
            {
                min1.correctDirection = min1.directionsSequence[0];
            }
        }

        else if (currentMinigame == 2 && min2 != null)
        {
            min2.goToNew = true;
            min2.goToOld = false;
            min2.GenerateCuts();
        }

        else if (currentMinigame == 4 && min4 != null)
        {
            min4.goToNew = true;
            min4.goToOld = false;
        }

        if (!GameManager.Instance.inPC)
        {
            progressSliderObj.SetActive(true);
            timerSliderObj.SetActive(true);

            GameManager.Instance.inMinigame = true;
            UIManager.Instance.HandlePlayerUI();
            HandleVisualElements();
        }

        ToDoList.Instance.stepGuide.enabled = false;
    }

    public void EndMinigame()
    {
        progress = 0;
        timerSlider.value = timerSlider.maxValue;

        //Move camera player
        moveCameraPlayerScript.isMovingToNew = false;
        moveCameraPlayerScript.isMovingToOld = true;

        //For Minigames Scripts
        if (currentMinigame == 1 && min1 != null)
        {
            min1.outline.SetActive(false);
            min1.directionsSequence.Clear();

            foreach (RectTransform icon in min1.directionIcons)
            {
                icon.GetComponent<Image>().color = Color.white;
            }
        }

        else if (currentMinigame == 2 && min2 != null)
        {
            min2.goToNew = false;
            min2.goToOld = true;
        }

        else if (currentMinigame == 4 && min4 != null)
        {
            min4.returnHand = false;
            min4.handMoving = false;
            min4.goToNew= false;
            min4.goToOld = true;
        }

        if (!GameManager.Instance.inPC)
        {
            progressSliderObj.SetActive(false);
            timerSliderObj.SetActive(false);

            if (potionMade) CookMaterials();
            else GiveBurnedItem();

            GameManager.Instance.inMinigame = false;
            UIManager.Instance.HandlePlayerUI();
            HandleVisualElements();
        }

        ToDoList.Instance.stepGuide.enabled = true;
    }

    public void CheckProgress()
    {
        if (GameManager.Instance.inMinigame)
        {
            progressSlider.value = progress;

            if (progress >= maxProgress || maxProgress - progress <= 0.01f)
            {
                potionMade = true;
                EndMinigame();
            }
        }
    }

    public void CheckTimer()
    {
        if (GameManager.Instance.inMinigame && !GameManager.Instance.isGamePaused)
        {
            if (timerSlider.value > 0)
            {
                time -= Time.deltaTime;
                timerSlider.value = time;
            }

            else
            {
                EndMinigame();
            }
        }
    }

    public void GiveBurnedItem()
    {
        for (int i = 0; i < chestSlots.Count; i++)
        {
            chestSlots[i].ClearItem();
        }

        if (objSpawn != null)
        {
            GameObject burned = Instantiate(burnedItem.prefab, objSpawn.transform.position, objSpawn.transform.rotation);

            burned.GetComponent<Rigidbody>().useGravity = false;
            burned.GetComponent<Rigidbody>().isKinematic = true;
            burned.GetComponent<ControlObj>().levitate = true;

            AudioManager.Instance.PlaySFX(7); //PUFF
        }

        if (burnedItemLines.Length <= 0) return;

        dialogueScript.lines = burnedItemLines;
        dialogueScript.dialoguePanel.SetActive(true);
        dialogueScript.StartDialogue();
    }

    public void CookMaterials()
    {
        bool hasFinishedItems = false;

        //Iterate BACKWARDS so RemoveAt doesn't skip elements
        for (int i = chestSlots.Count - 1; i >= 0; i--)
        {
            ItemData item = chestSlots[i].itemData;

            if (item == null) continue;

            if (item.minigame != currentMinigame) continue;

            if (!item.isFinished)
            {
                if (item.nextStage != null)
                {
                    GameObject newStage = Instantiate(item.nextStage.prefab, objSpawn.transform.position, objSpawn.transform.rotation);

                    newStage.GetComponent<TakeItem>().stock = chestSlots[i].stock;
                    newStage.GetComponent<Rigidbody>().useGravity = false;
                    newStage.GetComponent<Rigidbody>().isKinematic = true;
                    newStage.GetComponent<ControlObj>().levitate = true;

                    AudioManager.Instance.PlaySFX(7); //PUFF

                    chestSlots[i].ClearItem();
                    chestSlots.RemoveAt(i); //Remove this line if chestSlots holds the chest's fixed slots
                }
            }

            else hasFinishedItems = true;
        }

        if (hasFinishedItems)
        {
            CookPotions();
        }
    }

    public void CookPotions()
    {
        itemsToCheck.Clear();

        //Iterate BACKWARDS (order doesn't matter when comparing recipes)
        for (int i = chestSlots.Count - 1; i >= 0; i--)
        {
            if (chestSlots[i].itemData != null)
            {
                //Group items by type: same item -> increase its amount
                AddToCheckList(itemsToCheck, chestSlots[i].itemData, chestSlots[i].stock);

                chestSlots[i].ClearItem();
                chestSlots.RemoveAt(i); //Remove this line if chestSlots holds the chest's fixed slots
            }
        }

        bool recipeFound = false;

        foreach (RecipeData recipe in allRecipes)
        {
            if (MatchesRecipe(recipe, itemsToCheck))
            {
                //Create potion
                GameObject newPotion = Instantiate(recipe.potion.prefab, objSpawn.transform.position, objSpawn.transform.rotation);

                newPotion.GetComponent<Rigidbody>().useGravity = false;
                newPotion.GetComponent<Rigidbody>().isKinematic = true;
                newPotion.GetComponent<ControlObj>().levitate = true;

                AudioManager.Instance.PlaySFX(7); //PUFF

                recipeFound = true;
                break; //Stop searching, we found the correct recipe
            }
        }

        //If no recipe matches, items go to the shop
        if (!recipeFound && itemsToCheck.Count > 0)
        {
            AddItemToShop(itemsToCheck);

            if (noPotionLines.Length <= 0) return;

            dialogueScript.lines = noPotionLines;
            dialogueScript.dialoguePanel.SetActive(true);
            dialogueScript.StartDialogue();
        }
    }

    //Adds an item to the list, or increases its amount if it's already there
    private void AddToCheckList(List<ItemsToCheck> list, ItemData item, int amount)
    {
        ItemsToCheck entry = list.Find(x => x.item == item);

        if (entry != null)
        {
            entry.itemAmount += amount;
        }

        else
        {
            list.Add(new ItemsToCheck { item = item, itemAmount = amount });
        }
    }

    //Returns true if the items match the recipe EXACTLY (regardless of order)
    private bool MatchesRecipe(RecipeData recipe, List<ItemsToCheck> items)
    {
        //Group the recipe materials the same way (in case a material appears more than once)
        List<ItemsToCheck> required = new List<ItemsToCheck>();

        foreach (RecipeData.RequiredMat mat in recipe.requiredMats)
        {
            int amount = Mathf.Max(1, mat.materialAmount); //0 (default value) counts as 1
            AddToCheckList(required, mat.material, amount);
        }

        //Different number of item types -> not this recipe
        if (required.Count != items.Count) return false;

        //Every required item must be in the chest with the exact same amount
        foreach (ItemsToCheck req in required)
        {
            ItemsToCheck found = items.Find(x => x.item == req.item);

            if (found == null || found.itemAmount != req.itemAmount) return false;
        }

        return true;
    }

    public void AddItemToShop(List<ItemsToCheck> items)
    {
        foreach (ItemsToCheck entry in items)
        {
            entry.item.shopStock += entry.itemAmount;
        }

        items.Clear();
    }
}

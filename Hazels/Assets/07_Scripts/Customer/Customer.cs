using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Customer : MonoBehaviour
{
    public AudioSource source;
    
    [Header("Customer")]
    [HideInInspector] public List<ItemData> customerOrder = new List<ItemData>();
    public InstantiateCustomer instCustomer;

    public ItemDataBase potionsDataBase;
    [HideInInspector] public List<ItemData> potions = new List<ItemData>();
    public int maxPotions = 1;
    [HideInInspector] public string potionsNames = "";

    public float orderCoins = 0f;
    public float orderExtra = 5f;
    public float orderScore;

    public float repAmount;
    float repToGive;

    public bool isBoss;

    [Header("Move Customer")]
    public GameObject midPosition;
    public GameObject endPosition;
    public int speed = 2;
    public bool goToMid;
    public bool finished;
    public bool goodFinish;
    public bool midFinish;
    public bool badFinish;
    public bool superBadFinish;
    private bool soundPlayed;

    [Header("Customer Timer")]
    public GameObject timerImage;
    public Image timerFill;
    public float time;
    public float maxTime;
    private bool startTimer;
    
    [Header("Customer Lines")]
    public string[] customerLines;
    public string[] goodLines;
    public string[] badLines;
    public string[] timerOffLines;
    public string[] objThrowLines;
    public string[] givenNoPotions;
    public string[] givenPartOfOrder;
    GameObject dialogueParent;
    DialogueScript dialogueScript;

    [Header("Player")]
    [HideInInspector] public List<Slot> bagSlots = new List<Slot>();
    [HideInInspector] public List<ItemData> potionsToCheck = new List<ItemData>();
    
    void Start()
    {
        goToMid = true;
        startTimer = false;

        for (int i = 0; i < potionsDataBase.items.Count; i++)
        {
            potions.Add(potionsDataBase.items[i]);
        }

        repToGive = isBoss ? repAmount + (repAmount / 2) : repAmount;
    }

    void Update()
    {
        MoveToMid();
        MoveToEnd();
        OrderTimer();

        if (goToMid)
        {
            transform.GetComponent<Collider>().enabled = false;
        }

        else
        {
            transform.GetComponent<Collider>().enabled = true;
        }
    }

    public void GenerateOrder()
    {
        customerOrder.Clear();
        potionsNames = "";
        maxTime = 0;
        time = 0;

        if (potions == null || potions.Count == 0 || maxPotions <= 0)
        {
            Debug.LogWarning("No potions available or maxPotions = 0.");
            return;
        }

        int bossOrder = maxPotions;
        
        int amountToOrder = isBoss ? bossOrder : Random.Range(1, Mathf.Min(maxPotions, potions.Count) + 1);

        for (int i = 0; i < amountToOrder; i++)
        {
            ItemData randomPotion = potions[Random.Range(0, potions.Count)];
            customerOrder.Add(randomPotion);
        }

        for (int i = 0; i < customerOrder.Count; i++)
        {
            potionsNames += customerOrder[i].itemName;

            maxTime += customerOrder[i].time;
            time = maxTime;

            if (i < customerOrder.Count - 1)
            {
                potionsNames += ", ";
            }
        }

        CalculateOrderCoins();

        startTimer = true;
        timerFill.fillAmount = time;
        if (timerImage != null) timerImage.SetActive(true);
    }

    public void CheckOrder()
    {
        potionsToCheck.Clear();

        int totalPotions = 0;
        
        for (int i = 0; i < bagSlots.Count; i++)
        {
            if (bagSlots[i].itemData != null)
            {
                potionsToCheck.Add(bagSlots[i].itemData);
                bagSlots[i].ClearItem();
                totalPotions++;
            }
        }

        if (totalPotions <= 0)
        {
            SuperBadFinish(givenNoPotions);
            return;
        }

        float correctPotions = 0;

        foreach (ItemData item in customerOrder)
        {
            if (potionsToCheck.Contains(item))
            {
                potionsToCheck.Remove(item);
                correctPotions++;
            }
        }

        Debug.Log("Correct potions: " + correctPotions + " / " + customerOrder.Count);

        if (correctPotions == customerOrder.Count)
        {
            GoodFinish();
            return;
        }

        if (correctPotions > 0)
        {
            MidFinish(correctPotions);
        }

        else
        {
            BadFinish();
        }
    }

    public void GoodFinish()
    {
        finished = true;
        goodFinish = true;

        GameManager.Instance.score += isBoss ? orderScore + (orderScore / 2) : orderScore; //1500 : 1000
        GameManager.Instance.coins += isBoss ? orderCoins + (orderCoins / 2) : orderCoins;
        GameManager.Instance.AddRep(repToGive);

        instCustomer.customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        AudioManager.Instance.PlaySFX(9, source); //Coins
    }

    public void MidFinish(float givenPotions)
    {
        finished= true;
        midFinish = true;

        float rewards = givenPotions / customerOrder.Count;

        GameManager.Instance.score += isBoss ? (orderScore + (orderScore / 2)) * rewards : orderScore * rewards; //1500 : 1000 in normal conditions
        GameManager.Instance.coins += isBoss ? (orderCoins + (orderCoins / 2)) * rewards : orderCoins * rewards;
        GameManager.Instance.AddRep(repToGive * rewards);

        instCustomer.customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        AudioManager.Instance.PlaySFX(9, source); //Coins

        //Dialogue
        dialogueParent = GameObject.Find("DialogueParent");
        dialogueScript = dialogueParent.GetComponent<DialogueScript>();

        dialogueScript.lines = givenPartOfOrder;
        dialogueScript.dialoguePanel.SetActive(true);
        dialogueScript.StartDialogue();
        dialogueScript.moveCamera = true;
    }

    public void BadFinish()
    {
        finished = true;
        badFinish = true;

        GameManager.Instance.score += orderScore / 4; //250
        GameManager.Instance.coins += orderCoins / 4;
        GameManager.Instance.SubRep(repToGive);

        instCustomer.customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        AudioManager.Instance.PlaySFX(9, source); //Coins
    }

    public void SuperBadFinish(string[] lines)
    {
        finished = true;
        superBadFinish = true;

        GameManager.Instance.score += 0;
        GameManager.Instance.coins += 0;
        GameManager.Instance.SubRep(repToGive);

        instCustomer.customersLeft--;
        GameManager.Instance.saveData.customersServed++;

        AudioManager.Instance.PlaySFX(9, source); //Coins

        //Dialogue
        dialogueParent = GameObject.Find("DialogueParent");
        dialogueScript = dialogueParent.GetComponent<DialogueScript>();

        dialogueScript.lines = lines;
        dialogueScript.dialoguePanel.SetActive(true);
        dialogueScript.StartDialogue();
        if (!(GameManager.Instance.inMinigame || 
            GameManager.Instance.inMenu || 
            GameManager.Instance.inPC)) 
            dialogueScript.moveCamera = true;
    }

    public void OrderTimer()
    {
        if (!startTimer) return;
        if (customerOrder == null || 
            customerOrder.Count <= 0 || 
            timerFill == null || 
            GameManager.Instance.isGamePaused || 
            GameManager.Instance.inDialogue) return;
        
        if (time > 0)
        {
            time -= Time.deltaTime;
            timerFill.fillAmount = time / maxTime;
        }

        else if (!finished)
        {
            timerImage.SetActive(false);

            SuperBadFinish(timerOffLines);
        }
    }

    public void CalculateOrderCoins()
    {
        orderCoins = 0;

        for (int i = 0; i < customerOrder.Count; i++)
        {
            //Per potion
            for (int j = 0; j < customerOrder[i].recipe.requiredMats.Length; j++)
            {
                //Mat price * Mat amount
                orderCoins += customerOrder[i].recipe.requiredMats[j].material.price * customerOrder[i].recipe.requiredMats[j].materialAmount;
            }

            //Per potion
            orderCoins += orderExtra;
        }
    }

    public void MoveToMid()
    {
        float distance = Vector3.Distance(this.transform.position, midPosition.transform.position);

        if (distance <= 0.01)
        {
            goToMid = false;

            if (soundPlayed == false)
            {
                AudioManager.Instance.PlaySFX(8); //Bell
                soundPlayed = true;
            }
        }
        
        if (goToMid == true)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, midPosition.transform.position, speed * Time.deltaTime);
        }
    }
    
    public void MoveToEnd()
    {
        if (finished == true)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, endPosition.transform.position, speed * Time.deltaTime);
            timerImage.SetActive(false);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EndPosition"))
        {
            finished = false;
            Destroy(gameObject);
        }

        if (other.gameObject.CompareTag("Obj"))
        {
            TakeItem takeItem = other.gameObject.GetComponent<TakeItem>();

            if (takeItem == null) return;
            
            SuperBadFinish(objThrowLines);
        }
    }
}

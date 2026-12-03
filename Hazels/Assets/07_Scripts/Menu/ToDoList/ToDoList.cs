using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class ToDoList : MonoBehaviour
{
    public static ToDoList Instance { get; private set; }

    public enum PlayerState
    {
        StartDay,
        TakeOrder,
        InOrder,
        FinishOrder,
        EndDay
    }

    [Header("Config")]
    public TextMeshProUGUI toDoListText;
    public InstantiateCustomer instCustomer;
    public DialogueScript dialogueScript;
    public Customer customer;
    public PlayerState currentStateType;

    [Header("Step Guide")]
    public GameObject stepGuide;
    public GameObject stepGuideSprite;
    public GameObject pos1;
    public GameObject pos2;
    public GameObject pos3;
    public GameObject pos4;
    public GameObject pos5;

    public bool inOrder;
    public bool goPC;

    public bool bookRead;
    public bool materialsTaken;
    
    [Header("Step Guide Levitate")]
    public float amplitude = 0.1f;
    public float speed = 1f;
    private Coroutine currentCoroutine;
    private bool isChangingState = false; //Lock to avoid loops in the same frame

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        inOrder = false;
        goPC = false;
        bookRead = false;
        materialsTaken = false;

        stepGuide.SetActive(false);

        ChangeState(PlayerState.StartDay);
    }

    void Update()
    {
        if (instCustomer != null && instCustomer.customer != null)
        {
            customer = instCustomer.customer.GetComponent<Customer>();
        }

        else
        {
            customer = null;
        }

        if (customer != null && customer.finished)
        {
            Minigames.Instance.potionMade = false;
        }

        MoveStepGuide();
        LevitateObj();
        HandleStepGuideSprite();
    }

    public void ChangeState(PlayerState newState)
    {
        //If already changing state at this exact moment, block recursive call to avoid StackOverflow
        if (isChangingState)
        {
            return;
        }

        //If the same state, return
        if (currentStateType == newState && currentCoroutine != null)
        {
            return;
        }

        isChangingState = true; //Activate lock

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }

        currentStateType = newState;
        currentCoroutine = StartCoroutine(GetStateEnumerator(newState));

        isChangingState = false; //Deactivate lock when finished
    }

    private IEnumerator GetStateEnumerator(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.StartDay:
                yield return StartCoroutine(StartDayState());
                break;
            case PlayerState.TakeOrder:
                yield return StartCoroutine(TakeOrderState());
                break;
            case PlayerState.InOrder:
                yield return StartCoroutine(InOrderState());
                break;
            case PlayerState.FinishOrder:
                yield return StartCoroutine(FinishOrderState());
                break;
            case PlayerState.EndDay:
                yield return StartCoroutine(EndDayState());
                break;
        }
    }

    private IEnumerator StartDayState()
    {
        toDoListText.text = "Day started!";

        yield return new WaitForSeconds(2f);

        ChangeState(PlayerState.TakeOrder);
    }

    private IEnumerator TakeOrderState()
    {
        toDoListText.text = "Take the costumer's order.";
        inOrder = false;
        bookRead = false;
        materialsTaken = false;

        yield return null;

        if (stepGuide != null)
        {
            stepGuide.SetActive(true);
        }

        while (true)
        {
            //Make sure costumer exists, has an order and hasn't finished yet
            if (customer != null)
            {
                if (customer.customerOrder != null)
                {
                    if (customer.customerOrder.Count > 0)
                    {
                        if (!customer.finished)
                        {
                            ChangeState(PlayerState.InOrder);
                            yield break;
                        }
                    }
                }
            }

            yield return null;
        }
    }

    private IEnumerator InOrderState()
    {
        while (dialogueScript.index == 0)
        {
            yield return null;
        }
        
        toDoListText.text = "Make " + customer.potionsNames;
        inOrder = true;

        yield return null;

        //Wait until current costumer finishes order
        while (customer != null && customer.finished == false)
        {
            yield return null;
        }

        ChangeState(PlayerState.FinishOrder);
    }

    private IEnumerator FinishOrderState()
    {
        toDoListText.text = "Wait for the next costumer.";
        yield return new WaitForSeconds(1f);

        //Return to TakeOrder to wait for next costumer, if there are any left
        if (instCustomer.customersLeft > 0)
        {
            ChangeState(PlayerState.TakeOrder);
        }

        else
        {
            ChangeState(PlayerState.EndDay);
        }
    }

    private IEnumerator EndDayState()
    {
        toDoListText.text = "Day finished! Go to the PC to buy new materials for tomorrow.";

        inOrder = false;
        goPC = true;
        
        AudioManager.Instance.PlayMusic(2); //MUS_Night

        yield return null;
    }

    void LevitateObj()
    {
        float newY = stepGuide.transform.position.y + Mathf.Sin(Time.time * speed) * amplitude;
        stepGuide.transform.position = new Vector3(stepGuide.transform.position.x, newY, stepGuide.transform.position.z);
    }

    void HandleStepGuideSprite()
    {
        if (stepGuideSprite == null) return;

        SpriteRenderer sprite = stepGuideSprite.GetComponent<SpriteRenderer>();

        if (customer == null) return;

        if (GameManager.Instance.inDialogue || 
            customer.goToMid) 
            sprite.enabled = false;

        else sprite.enabled = true;
    }

    void MoveStepGuide()
    {
        if (stepGuide != null)
        {
            //Talk to customer
            if (pos1 != null)
            {
                stepGuide.transform.position = pos1.transform.position;
            }

            if (inOrder == true)
            {
                //Read book
                if (pos2 != null)
                {
                    stepGuide.transform.position = pos2.transform.position;
                }

                //Take materials
                if (bookRead == true && pos3 != null)
                {
                    stepGuide.transform.position = pos3.transform.position;
                }

                //Make potions
                if (materialsTaken == true && pos4 != null)
                {
                    stepGuide.transform.position = pos4.transform.position;
                }

                //Give potion to customer
                if (Minigames.Instance.potionMade == true && pos1 != null)
                {
                    stepGuide.transform.position = pos1.transform.position;
                }
                
            }

            if (goPC == true)
            {
                if (pos5 != null)
                {
                    stepGuide.transform.position = pos5.transform.position;
                }
            }
        }
    }
}

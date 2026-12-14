using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    public Image stepGuide;
    public GameObject target;
    public GameObject cameraPlayer;
    public GameObject pos1;
    public GameObject pos2;
    public GameObject pos3;
    public GameObject pos4;
    public GameObject pos5;

    public bool inOrder;
    public bool goPC;

    public bool bookRead;
    public bool materialsTaken;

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

        stepGuide.enabled = false;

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

        ChangeStepGuideTarget();
        MoveStepGuide();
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
            stepGuide.enabled = true;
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

    void HandleStepGuideSprite()
    {
        if (stepGuide == null) return;

        if (customer == null) return;

        if (GameManager.Instance.inDialogue || 
            customer.goToMid)
            stepGuide.enabled = false;

        else stepGuide.enabled = true;
    }

    void ChangeStepGuideTarget()
    {
        if (stepGuide != null)
        {
            //Talk to customer
            if (pos1 != null)
            {
                target.transform.position = pos1.transform.position;
            }

            if (inOrder == true)
            {
                //Read book
                if (pos2 != null)
                {
                    target.transform.position = pos2.transform.position;
                }

                //Take materials
                if (bookRead == true && pos3 != null)
                {
                    target.transform.position = pos3.transform.position;
                }

                //Make potions
                if (materialsTaken == true && pos4 != null)
                {
                    target.transform.position = pos4.transform.position;
                }

                //Give potion to customer
                if (Minigames.Instance.potionMade == true && pos1 != null)
                {
                    target.transform.position = pos1.transform.position;
                }
                
            }

            if (goPC == true)
            {
                if (pos5 != null)
                {
                    target.transform.position = pos5.transform.position;
                }
            }
        }
    }

    void MoveStepGuide()
    {
        float minX = stepGuide.GetPixelAdjustedRect().width / 2;
        float maxX = Screen.width - minX;

        float minY = stepGuide.GetPixelAdjustedRect().height / 2;
        float maxY = Screen.height - minY;

        Vector2 pos = Camera.main.WorldToScreenPoint(target.transform.position);

        if (Vector3.Dot((target.transform.position - cameraPlayer.transform.position), cameraPlayer.transform.forward) < 0)
        {
            //Target is behind the player
            if (pos.x < Screen.width / 2) pos.x = maxX;

            else pos.x = minX;
        }

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        stepGuide.transform.position = pos;
    }
}

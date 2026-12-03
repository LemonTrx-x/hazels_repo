using UnityEngine;

public class Merchant : MonoBehaviour
{
    [Header("Merchant")]
    public InstantiateCustomer instCustomer;
    public GameObject midPosition;
    public GameObject endPosition;
    public int speed = 2;
    public bool goToMid = false;
    public bool finished = false;

    public int price = 20;
    public ItemDataBase itemDataBase;

    private bool soundPlayed;

    void Start()
    {
        goToMid = true;
    }

    void Update()
    {
        MoveToMid();
        MoveToEnd();

        if (goToMid)
        {
            transform.GetComponent<Collider>().enabled = false;
        }

        else
        {
            transform.GetComponent<Collider>().enabled = true;
        }
    }

    public void OfferItems()
    {
        //Empty until we develop the offering system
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
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EndPosition"))
        {
            finished = false;
            Destroy(gameObject);
        }
    }
}

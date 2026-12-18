using UnityEngine;

public class HandleInteraction : MonoBehaviour
{
    public string objTag;

    private void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Instance.inMinigame) return;
        
        if (other.gameObject.CompareTag(objTag))
        {
            Debug.Log("Object Detected");
        }
    }
}

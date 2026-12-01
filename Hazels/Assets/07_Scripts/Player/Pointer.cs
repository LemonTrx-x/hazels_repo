using UnityEngine;
using UnityEngine.UI;

public class Pointer : MonoBehaviour
{
    public GameObject pointer;

    public Sprite originalSpr;
    public Sprite gamepadSpr;
    public Sprite keyboardSpr;

    private GameObject objOutline;

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Obj"))
        {
            if (other.GetComponent<Outline>() != null)
            {
                if (other.GetComponent<Outline>().outline == null) return;
                
                objOutline = other.GetComponent<Outline>().outline;
            }

            if (GameManager.Instance.input.currentControlScheme == "Gamepad")
            {
                pointer.GetComponent<Image>().sprite = gamepadSpr;
            }

            else
            {
                pointer.GetComponent<Image>().sprite = keyboardSpr;
            }

            if (objOutline != null) objOutline.SetActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Obj"))
        {
            if (GameManager.Instance.input.currentControlScheme == "Gamepad")
            {
                pointer.GetComponent<Image>().sprite = gamepadSpr;
            }

            else
            {
                pointer.GetComponent<Image>().sprite = keyboardSpr;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Obj"))
        {
            ReturnToOriginal();

            if (objOutline != null)
            {
                objOutline.SetActive(false);
                objOutline = null;
            }
        }
    }

    public void ReturnToOriginal()
    {
        pointer.GetComponent<Image>().sprite = originalSpr;
    }
}

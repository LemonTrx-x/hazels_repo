using UnityEngine;

public class Outline : MonoBehaviour
{
    public GameObject outline;

    void Awake()
    {
        if (outline != null) outline.SetActive(false);
    }

    void Update()
    {
        if (outline != null && GameManager.Instance.inMinigame) outline.SetActive(false);
    }
}

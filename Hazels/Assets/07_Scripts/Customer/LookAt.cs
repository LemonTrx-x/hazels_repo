using UnityEngine;

public class LookAt : MonoBehaviour
{
    public Transform obj;

    void Start()
    {
        if (obj == null)
        {
            GameObject objFound = GameObject.Find("Player");
            if (objFound != null) obj = objFound.transform;
        }
    }

    void Update()
    {
        if (obj != null) transform.LookAt(obj);
    }
}

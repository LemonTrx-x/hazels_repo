using System.Linq;
using UnityEngine;

public class WorldLimit : MonoBehaviour
{
    public string[] tags;

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
        
        if (tags.Contains(tag)) Destroy(other.gameObject);
    }
}

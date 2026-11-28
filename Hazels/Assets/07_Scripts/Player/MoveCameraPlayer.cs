using UnityEngine;

public class MoveCameraPlayer : MonoBehaviour
{
    [Header("Camera")]
    public GameObject newCameraParent;
    public GameObject oldCameraParent;
    public float camSpeed = 5f;
    
    public bool isMovingToNew = false;
    public bool isMovingToOld = false;
    
    void Start()
    {
        
    }

    void Update()
    {
        MoveCamera();
    }

    public void MoveCamera()
    {
        //Moving camera to new position
        if (isMovingToNew)
        {
            oldCameraParent.transform.rotation = transform.rotation;
            
            transform.position = Vector3.Lerp(transform.position, newCameraParent.transform.position, camSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, newCameraParent.transform.rotation, camSpeed * Time.deltaTime);

            //If camera is too close, we stop the movement to save recources
            if (Vector3.Distance(transform.position, newCameraParent.transform.position) < 0.001f)
            {
                transform.position = newCameraParent.transform.position;
                transform.rotation = newCameraParent.transform.rotation;
                isMovingToNew = false;
            }
        }

        //Moving camera to original position
        if (isMovingToOld)
        {
            transform.position = Vector3.Lerp(transform.position, oldCameraParent.transform.position, camSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, oldCameraParent.transform.rotation, camSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, oldCameraParent.transform.position) < 0.001f)
            {
                transform.position = oldCameraParent.transform.position;
                transform.rotation = oldCameraParent.transform.rotation;
                isMovingToOld = false;
            }
        }
    }
}

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Minigame1 : MonoBehaviour
{
    private float progressAmount;
    public InteractMinigame interactMinigame;
    
    [Header("Stick")]
    public Transform stickParent;
    public GameObject outline;
    public bool dragActive;
    public float rotationSpeed = 15f; //Smooth speed

    public enum RotationDirection { Clockwise, CounterClockwise }
    [Header("Direction")]
    public int maxSequence = 4;
    public List<RotationDirection> directionsSequence = new List<RotationDirection>(); //Sequence of directions to complete the minigame
    public RotationDirection correctDirection = RotationDirection.Clockwise;
    public GameObject iconsParent;
    [HideInInspector] public List<RectTransform> directionIcons = new List<RectTransform>();
    private bool stickActive; //True while the gamepad stick is outside the dead zone
    public float wrongWayTolerance = 2f; //Degrees allowed backwards before resetting
    private float wrongWayAngle = 0f;

    private Camera mainCamera;
    private Plane rotationPlane;
    private Quaternion initialParentRotation;
    private float initialMouseAngle;

    public float degreesNeeded = 360f; //Degrees needed to +1
    private float accumulatedAngle = 0f; //Keep track of the degrees completed
    private float previousMouseAngle; //Previous frame angle

    public int correctRotCount;

    void Start()
    {
        mainCamera = Camera.main;
        progressAmount = interactMinigame.newProgressAmount;

        outline.SetActive(false);
    }

    private void CacheIcons()
    {
        directionIcons.Clear();

        //Only direct children, the parent is not included
        foreach (Transform child in iconsParent.transform)
        {
            if (child is RectTransform rect) directionIcons.Add(rect);
        }
    }

    void Update()
    {
        ControllerMove();
    }

    void OnMouseEnter()
    {
        if (!GameManager.Instance.inMinigame || !GameManager.Instance.isGamePaused) return;
        if (dragActive) return;

        outline.SetActive(true);
    }

    void OnMouseExit()
    {
        if (!GameManager.Instance.inMinigame || !GameManager.Instance.isGamePaused) return;

        outline.SetActive(false);
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.inMinigame && 
            stickParent != null && 
            Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame)
        {
            dragActive = true;
            outline.SetActive(false);

            //Create a horizontal plane that passes through the position of stickParent
            rotationPlane = new Plane(Vector3.up, stickParent.position);

            //Obtain the point on the globe where the mouse touches the plane
            if (GetMouseWorldPositionOnPlane(out Vector3 mouseWorldPos))
            {
                Vector3 dir = mouseWorldPos - stickParent.position;
                initialMouseAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

                //Initialise previousMouseAngle with the current angle when the mouse is clicked
                previousMouseAngle = initialMouseAngle;

                initialParentRotation = stickParent.rotation;
            }
        }
    }

    void OnMouseDrag()
    {
        if (GameManager.Instance.inMinigame && 
            dragActive && 
            stickParent != null && 
            Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame)
        {
            if (GetMouseWorldPositionOnPlane(out Vector3 mouseWorldPos))
            {
                Vector3 dir = mouseWorldPos - stickParent.position;

                //If the cursor is positioned directly over the pivot point, we avoid abrupt calculations
                if (dir.sqrMagnitude < 0.001f)
                {
                    return;
                }

                float currentMouseAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

                //Calculate the angle difference between this frame and the previous one, and accumulate the rotation in the correct direction
                float deltaAngle = Mathf.DeltaAngle(previousMouseAngle, currentMouseAngle);
                previousMouseAngle = currentMouseAngle;
                AccumulateRotation(deltaAngle);

                //Work out how much the mouse has rotated since we clicked
                float angleDelta = currentMouseAngle - initialMouseAngle;

                //Apply relative rotation based on the initial orientation
                Quaternion targetRotation = initialParentRotation * Quaternion.Euler(0f, angleDelta, 0f);

                //Smooth out the movement to prevent fast turns
                stickParent.rotation = Quaternion.Slerp(stickParent.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
    }

    void OnMouseUp()
    {
        if (GameManager.Instance.inMinigame &&
            Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame)
        {
            dragActive = false;
        }
    }

    //Draw a ray from the camera to the XZ plane of the pivot
    private bool GetMouseWorldPositionOnPlane(out Vector3 worldPoint)
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (rotationPlane.Raycast(ray, out float enter))
        {
            worldPoint = ray.GetPoint(enter);
            return true;
        }
        worldPoint = Vector3.zero;
        return false;
    }

    public void ControllerMove()
    {
        if (GameManager.Instance.inMinigame && 
            stickParent != null &&
            Minigames.Instance.currentMinigame == interactMinigame.newCurrentMinigame)
        {
            if (GameManager.Instance.input.currentControlScheme == "Gamepad")
            {
                Vector2 move = GameManager.Instance.input.actions["Move"].ReadValue<Vector2>();
                Vector3 dir = new Vector3(move.x, 0f, move.y);

                if (dir.sqrMagnitude < 0.04f) //Dead zone of ~0.2
                {
                    stickActive = false;
                    return;
                }

                float currentAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

                //First frame outside the dead zone: only store the starting angle
                if (!stickActive)
                {
                    stickActive = true;
                    previousMouseAngle = currentAngle;
                }

                float deltaAngle = Mathf.DeltaAngle(previousMouseAngle, currentAngle);
                previousMouseAngle = currentAngle;
                AccumulateRotation(deltaAngle);

                Quaternion targetRotation = Quaternion.LookRotation(dir, Vector3.up);
                stickParent.rotation = Quaternion.Slerp(stickParent.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            /*
            else
            {
                Debug.Log("Not Gamepad");
            }
            */
        }
    }

    //Accumulate only the rotation made in the correct direction
    private void AccumulateRotation(float deltaAngle)
    {
        float signedDelta = correctDirection == RotationDirection.Clockwise ? deltaAngle : -deltaAngle;

        accumulatedAngle = Mathf.Max(0f, accumulatedAngle + signedDelta);

        //Backward movement adds up, forward movement cancels it out
        wrongWayAngle = Mathf.Max(0f, wrongWayAngle - signedDelta);

        if (wrongWayAngle >= wrongWayTolerance)
        {
            accumulatedAngle = 0f;
            wrongWayAngle = 0f;
        }

        if (accumulatedAngle >= degreesNeeded)
        {
            accumulatedAngle -= degreesNeeded;
            SumProgress();
        }
    }

    public void SumProgress()
    {
        Minigames.Instance.progress += progressAmount;

        if (Minigames.Instance.progress >= Minigames.Instance.maxProgress) return;
        
        directionIcons[correctRotCount].GetComponent<Image>().color = Color.green;
        correctRotCount++;

        correctDirection = directionsSequence[correctRotCount];
    }

    public void GenerateSequence()
    {
        if (directionsSequence != null && directionsSequence.Count > 0) return;

        correctRotCount = 0;
        CacheIcons();

        for (int i = 0; i < directionIcons.Count; i++)
        {
            directionIcons[i].rotation = Quaternion.identity;
        }

        for (int i = 0; i < maxSequence; i++)
        {
            bool isClockwise = Random.value > 0.5f;
            directionsSequence.Add(isClockwise ? RotationDirection.Clockwise : RotationDirection.CounterClockwise);

            if (i < directionIcons.Count)
            {
                directionIcons[i].localRotation = Quaternion.Euler(0f, isClockwise ? 0f : 180f, 0f);
            }
        }
    }
}
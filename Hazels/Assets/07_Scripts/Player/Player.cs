using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public Raycast raycast; //CLAUDE
    private PlayerInput playerInput;
    private Vector2 inputCamera;
    public MoveCameraPlayer moveCamera;

    [Header("Camera")]
    public Transform cameraPlayer;
    public GameObject mainCamera;

    [Header("Movement")]
    public CharacterController playerController;
    public float speed = 10;

    //CLAUDE
    public float gravity = -20f;
    [Tooltip("Normals with a Y value above this are considered floor")]
    public float floorNormalY = 0.99f;
    [Tooltip("Layers treated as obstacles (exclude the Player layer)")]
    public LayerMask obstacleMask = ~0;
    float verticalVelocity;
    //END CLAUDE

    [Header("Sensitivities")]
    public Slider gamepadSensSlider;
    public TextMeshProUGUI gamepadSensText;
    public Slider mouseSensSlider;
    public TextMeshProUGUI mouseSensText;
    public float gamepadSensitivity = 200f;
    public float mouseSensitivity = 300f;

    float xRotation = 0f;
    bool isGamepad;

    [Header("HotBar Inventory")]
    public GameObject hotBar;
    private List<Slot> playerSlots = new List<Slot>();
    public int dropForce = 100;
    public GameObject dropObjSpawn;

    void Start()
    {
        gamepadSensitivity = PlayerPrefs.GetFloat("gamepadSens", 200);
        gamepadSensSlider.value = gamepadSensitivity / 100;
        gamepadSensText.text = gamepadSensSlider.value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        mouseSensitivity = PlayerPrefs.GetFloat("mouseSens", 300);
        mouseSensSlider.value = mouseSensitivity / 100;
        mouseSensText.text = mouseSensSlider.value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        playerInput = GetComponent<PlayerInput>();
        OnControlsChanged(playerInput);
    }

    void Update()
    {
        if (!(GameManager.Instance.inMenu || 
            GameManager.Instance.inMinigame || 
            GameManager.Instance.isGamePaused || 
            GameManager.Instance.inDialogue || 
            GameManager.Instance.inPC || 
            moveCamera.isMovingToNew || 
            moveCamera.isMovingToOld))
        {
            PlayerPrefs.SetFloat("gamepadSens", gamepadSensitivity);
            PlayerPrefs.SetFloat("mouseSens", mouseSensitivity);

            HandleCamera();
            HandleMove();
        }
    }

    public void HandleCamera()
    {
        if (isGamepad)
        {
            inputCamera = playerInput.actions["Look"].ReadValue<Vector2>() * gamepadSensitivity * Time.deltaTime;
        }
        else
        {
            float inputX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float inputY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            inputCamera = new Vector2(inputX, inputY);
        }

        xRotation -= inputCamera.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraPlayer.localRotation = Quaternion.Euler(xRotation, 0, 0);
        transform.Rotate(Vector3.up * inputCamera.x);
    }

    public void AdjustGamepadSens(float newSpeed)
    {
        gamepadSensitivity = newSpeed * 100;
        gamepadSensText.text = gamepadSensSlider.value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    }

    public void AdjustMouseSens(float newSpeed)
    {
        mouseSensitivity = newSpeed * 100;
        mouseSensText.text = mouseSensSlider.value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    }

    public void HandleMove()
    {
        Vector2 input = playerInput.actions["Move"].ReadValue<Vector2>();

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move = Vector3.ClampMagnitude(move, 1f);          // Prevent faster diagonal movement
        Vector3 horizontal = move * speed * Time.deltaTime;

        //CLAUDE: Treat every obstacle as a vertical wall (two passes to handle corners)
        horizontal = BlockClimbing(horizontal);
        horizontal = BlockClimbing(horizontal);

        //CLAUDE: Always apply gravity so the player never stays on top of anything
        if (playerController.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        playerController.Move(horizontal + Vector3.up * verticalVelocity * Time.deltaTime);
    }

    //CLAUDE
    // Casts the controller's capsule along the horizontal movement. If it hits anything
    // that isn't flat floor, the movement is clamped to the contact point and slid along
    // the obstacle as if it were a vertical wall, so the player can never climb it.
    Vector3 BlockClimbing(Vector3 move)
    {
        float dist = move.magnitude;
        if (dist < 1e-5f) return Vector3.zero;
        Vector3 dir = move / dist;

        // Controller capsule in world space
        CharacterController cc = playerController;
        Vector3 center = transform.TransformPoint(cc.center);
        float half = Mathf.Max(0f, cc.height * 0.5f - cc.radius);
        Vector3 top = center + Vector3.up * half;
        Vector3 bottom = center - Vector3.up * half + Vector3.up * 0.01f; // Slightly raised to avoid touching the floor

        if (!Physics.CapsuleCast(top, bottom, cc.radius, dir, out RaycastHit hit,
                                 dist + cc.skinWidth, obstacleMask, QueryTriggerInteraction.Ignore))
            return move;

        if (hit.normal.y > floorNormalY) return move;    // Flat floor: ignore

        // Flatten the hit normal so the obstacle behaves like a vertical wall
        Vector3 n = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
        if (Vector3.Dot(move, n) >= 0f) return move;     // Moving away from the obstacle

        float approach = Mathf.Max(0f, hit.distance - cc.skinWidth);
        Vector3 toContact = dir * approach;               // Move up to the contact point
        Vector3 rest = move - toContact;
        rest -= n * Vector3.Dot(rest, n);                 // Slide along the obstacle
        return toContact + rest;
    }

    public void OnControlsChanged(PlayerInput input)
    {
        if (input.currentControlScheme == "Gamepad")
        {
            isGamepad = true;
            Debug.Log("Gamepad in use");
        }

        if (input.currentControlScheme == "Mouse&Keyboard")
        {
            isGamepad = false;
            Debug.Log("Mouse&Keyboard in use");
        }
    }

    public void DropObj(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            if (GameManager.Instance.inMenu
                || GameManager.Instance.inMinigame
                || GameManager.Instance.isGamePaused
                || GameManager.Instance.inDialogue
                || GameManager.Instance.inPC)
                return;

            playerSlots.Clear();
            playerSlots.AddRange(hotBar.GetComponentsInChildren<Slot>());

            int hasItems = 0;

            foreach (Slot slot in playerSlots)
            {
                if (slot.itemData == null) continue;

                hasItems += 1;
            }

            for (int i = 0; i < playerSlots.Count; i++)
            {
                if (hasItems < 1) return;
                
                if (playerSlots[i].itemData == null) continue;

                ItemData item = playerSlots[i].itemData;
                Slot itemSlot = playerSlots[i].GetComponent<Slot>();

                GameObject newHandObj = Instantiate(item.prefab, dropObjSpawn.transform.position, dropObjSpawn.transform.rotation);

                newHandObj.GetComponent<TakeItem>().stock = 1;
                itemSlot.stock--;
                itemSlot.stockText.text = itemSlot.stock.ToString();

                newHandObj.GetComponent<Rigidbody>().AddForce(dropObjSpawn.transform.forward * dropForce);

                if (itemSlot.stock <= 0) playerSlots[i].ClearItem();

                break;
            }
        }
    }
}
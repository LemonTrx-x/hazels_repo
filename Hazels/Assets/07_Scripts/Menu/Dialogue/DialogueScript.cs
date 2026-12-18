using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class DialogueScript : MonoBehaviour
{
    [Header("Dialogue")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI skipText;
    public string[] lines;
    public float textSpeed = 0.25f;

    public int index;

    //CLAUDE (almost everything)
    [Header("Camera")]
    public Transform camObj;
    public bool moveCamera;
    [Header("Objective")]
    public Transform camTarget;

    [Header("Pivots (camera parent)")]
    public Transform yawPivot;

    [Header("Smoothed")]
    public float rotationSpeed = 5f;

    [Header("Vertical limits")]
    public float maxUpAngle = 80f;
    public float maxDownAngle = 80f;

    void Update()
    {
        if (!GameManager.Instance.inDialogue)
        {
            moveCamera = false;
        }

        if (moveCamera)
        {
            OnMoveCamera();
        }
    }

    public void NextDialogue(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && GameManager.Instance.inDialogue)
        {
            if (dialogueText.text == lines[index])
            {
                NextLine();
            }

            else
            {
                StopAllCoroutines();
                dialogueText.text = lines[index];
            }
        }
    }

    public void StartDialogue()
    {
        index = 0;
        dialogueText.text = string.Empty;

        GameManager.Instance.inDialogue = true;
        UIManager.Instance.HandlePlayerUI();
        dialoguePanel.SetActive(true);
        StartCoroutine(WriteLine());
    }

    IEnumerator WriteLine()
    {
        foreach (var letter in lines[index].ToCharArray())
        {
            dialogueText.text += letter;

            AudioManager.Instance.PlaySFX(10); //Customer

            yield return new WaitForSeconds(textSpeed);
        }
    }

    public void NextLine()
    {
        if (index < lines.Length -1)
        {
            index++;
            dialogueText.text = string.Empty;
            StartCoroutine(WriteLine());
        }

        else
        {
            dialoguePanel.SetActive(false);
            GameManager.Instance.inDialogue = false;
            UIManager.Instance.HandlePlayerUI();
        }
    }

    //CLAUDE (almost everything)
    public void OnMoveCamera()
    {
        if (yawPivot == null) return;

        // 1. Elegir el punto al que mirar
        Vector3 point = camTarget.position;

        // 2. Calcular la dirección desde la cámara hasta el punto
        Vector3 direction = point - camObj.transform.position;
        if (direction.sqrMagnitude < 0.0001f) return; // evita errores si están en el mismo lugar

        float t = 1f - Mathf.Exp(-rotationSpeed * Time.deltaTime);

        // 3. DERECHA / IZQUIERDA → el padre gira en el eje Y
        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
        if (flatDirection.sqrMagnitude > 0.0001f) // si el punto está justo encima o debajo, no cambia el giro horizontal
        {
            Quaternion yawRotation = Quaternion.LookRotation(flatDirection, Vector3.up);
            yawPivot.rotation = Quaternion.Lerp(yawPivot.rotation, yawRotation, t);
        }

        // 4. ARRIBA / ABAJO → la cámara gira en su eje X local
        float horizontalDistance = flatDirection.magnitude;
        float pitch = -Mathf.Atan2(direction.y, horizontalDistance) * Mathf.Rad2Deg; // en Unity, X negativo = mirar arriba
        pitch = Mathf.Clamp(pitch, -maxUpAngle, maxDownAngle);

        Quaternion pitchRotation = Quaternion.Euler(pitch, 0f, 0f);
        camObj.transform.localRotation = Quaternion.Lerp(camObj.transform.localRotation, pitchRotation, t);
    }
}

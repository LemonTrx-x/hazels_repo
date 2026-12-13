using UnityEngine;

public class OpenUI : InteractiveObj
{
    public GameObject newInventoryUI;
    public int sxfToPlay;

    [Header("Move Camera")]
    public MoveCameraPlayer moveCameraPlayer;
    public GameObject newCameraParent;

    public override void Interact()
    {
        AudioManager.Instance.PlaySFX(sxfToPlay);

        if (!GameManager.Instance.inMinigame)
        {
            InventoryManager.Instance.inventoryUI = newInventoryUI;
            InventoryManager.Instance.HandleInventoryUI();
        }

        if (moveCameraPlayer != null && newCameraParent != null)
        {
            moveCameraPlayer.newCameraParent = newCameraParent;
            moveCameraPlayer.isMovingToNew = true;
            moveCameraPlayer.isMovingToOld = false;
        }
    }

    public void ReturnCamera()
    {
        if (moveCameraPlayer != null)
        {
            moveCameraPlayer.isMovingToNew = false;
            moveCameraPlayer.isMovingToOld = true;
        }
    }
}

using GameSettings;
using UnityEngine;

public class UIMovementControlsSettings : MonoBehaviour
{
    public void SetWasd()
    {
        KeyBindingsManager.Instance.SetMovementMode(KeyBindingsManager.MovementPresets.WASD);
    }

    public void SetIjkl()
    {
        KeyBindingsManager.Instance.SetMovementMode(KeyBindingsManager.MovementPresets.IJKL);
    }

    public void SetArrows()
    {
        KeyBindingsManager.Instance.SetMovementMode(KeyBindingsManager.MovementPresets.arrows);
    }
}
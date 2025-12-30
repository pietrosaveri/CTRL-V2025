using GameSettings;
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraPeek : MonoBehaviour
{
    [Header("Peek Settings")]
    [SerializeField] private float peekAmount = 2f;
    [SerializeField] private float peekSpeed = 5f;

    private CinemachineCamera cam;
    private CinemachinePositionComposer positionComposer;
    private float targetOffsetY;
    private float restingOffsetY; // original Y offset

    void Awake()
    {
        cam = GetComponent<CinemachineCamera>();
        positionComposer = cam.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachinePositionComposer;

        if (positionComposer == null)
        {
            Debug.LogError("CameraPeek requires PositionComposer on the camera body.");
            enabled = false;
            return;
        }

        restingOffsetY = positionComposer.TargetOffset.y;
    }

    void Update()
    {
        Vector2 movementInput = getMovementInput();
        float verticalInput = movementInput.y;

        // Compute target offset relative to resting position
        if (verticalInput > 0)
            targetOffsetY = restingOffsetY + peekAmount;
        else if (verticalInput < 0)
            targetOffsetY = restingOffsetY - peekAmount;
        else
            targetOffsetY = restingOffsetY;

        Vector3 offset = positionComposer.TargetOffset;
        offset.y = Mathf.Lerp(offset.y, targetOffsetY, Time.deltaTime * peekSpeed);
        positionComposer.TargetOffset = offset;
    }

    // Copies your movement input logic
    private Vector2 getMovementInput()
    {
        float y = Input.GetAxisRaw("Vertical");

        var keyBindingsManager = KeyBindingsManager.Instance;
        
        if ((keyBindingsManager.GetKey(PlayerAction.LookUp) != KeyCode.W 
             || keyBindingsManager.GetKey(PlayerAction.LookUp) == KeyCode.UpArrow) &&
            Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookUp))
        )
            y += 1f;

        if ((keyBindingsManager.GetKey(PlayerAction.LookDown) != KeyCode.S 
             || keyBindingsManager.GetKey(PlayerAction.LookDown) == KeyCode.DownArrow) &&
            Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookDown))
        )
            y -= 1f;

        return Vector2.ClampMagnitude(new Vector2(0, y), 1f);
    }
}

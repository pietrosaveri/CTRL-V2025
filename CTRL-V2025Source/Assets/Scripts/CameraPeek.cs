using GameSettings;
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraPeek : MonoBehaviour
{
    [Header("Peek Settings")]
    [SerializeField] private float peekAmount = 2f;
    [SerializeField] private float peekSpeed = 5f;
    [Tooltip("Time (seconds) the button must be held before the peek starts")]
    [SerializeField] private float holdDelay = 0.3f;
    [Tooltip("Return speed when releasing the peek")]
    [SerializeField] private float returnSpeed = 20f;

    private CinemachineCamera cam;
    private CinemachinePositionComposer positionComposer;

    private float restingOffsetY;
    private float targetOffsetY;
    private float holdTimer = 0f;

    // Store original damping to restore later
    private Vector3 originalDamping;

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
        targetOffsetY = restingOffsetY;

        // Store the original damping
        originalDamping = positionComposer.Damping;
    }

    void LateUpdate()
    {
        Vector2 input = GetMovementInput();
        float verticalInput = input.y;
        float horizontalInput = input.x;

        bool isHoldingVertical = Mathf.Abs(verticalInput) > 0.01f;
        bool isMovingHorizontally = Mathf.Abs(horizontalInput) > 0.01f;

        bool isJumping = IsJumping();
        
        // Cancel peek conditions (horizontal movement OR vertical released OR jumping)
        bool cancelPeek = !isHoldingVertical || isMovingHorizontally || isJumping;

        if (cancelPeek)
        {
            // Start returning immediately
            holdTimer = 0f;
            targetOffsetY = restingOffsetY;

            // Zero damping for instant return
            positionComposer.Damping = new Vector3(originalDamping.x, 0f, originalDamping.z);
        }
        else
        {
            // Increment hold timer
            holdTimer += Time.deltaTime;

            // Only peek if delay exceeded
            if (holdTimer >= holdDelay)
                targetOffsetY = restingOffsetY + Mathf.Sign(verticalInput) * peekAmount;
            else
                targetOffsetY = restingOffsetY;

            // Peeking active → zero Y damping
            if (targetOffsetY != restingOffsetY)
                positionComposer.Damping = new Vector3(originalDamping.x, 0f, originalDamping.z);
            else
                positionComposer.Damping = originalDamping;
        }

        // MoveTowards guarantees constant speed
        Vector3 offset = positionComposer.TargetOffset;
        float speed = (targetOffsetY == restingOffsetY) ? returnSpeed : peekSpeed;
        offset.y = Mathf.MoveTowards(offset.y, targetOffsetY, speed * Time.deltaTime);
        positionComposer.TargetOffset = offset;
    }


    private Vector2 GetMovementInput()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        var keyBindingsManager = KeyBindingsManager.Instance;

        // Horizontal
        if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.MoveRight))) x += 1f;
        if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.MoveLeft)))  x -= 1f;

        // Vertical (peek)
        if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookUp)))    y += 1f;
        if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookDown)))  y -= 1f;

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }
    
    private float _prevVerticalAxis; // make sure this is defined at class level
    
    private bool IsJumping()
    {
        bool jumpDown = false;
        bool jumpHeld = false;

        var keyBindings = KeyBindingsManager.Instance;

        if (!keyBindings.jumpWithUp)
        {
            jumpDown = Input.GetKeyDown(keyBindings.GetKey(PlayerAction.Jump));
            jumpHeld = Input.GetKey(keyBindings.GetKey(PlayerAction.Jump));
        }
        else
        {
            float verticalAxis = Input.GetAxisRaw("Vertical");

            jumpDown = Input.GetKeyDown(keyBindings.GetKey(PlayerAction.Jump))
                       || Input.GetKeyDown(keyBindings.GetKey(PlayerAction.LookUp));

            jumpHeld = Input.GetKey(keyBindings.GetKey(PlayerAction.Jump))
                       || Input.GetKey(keyBindings.GetKey(PlayerAction.LookUp));

            const float axisThreshold = 0.5f;
            bool jumpAxisDown = verticalAxis > axisThreshold && _prevVerticalAxis <= axisThreshold;
            bool jumpAxisHeld = verticalAxis > axisThreshold;

            jumpDown = jumpDown || jumpAxisDown;
            jumpHeld = jumpHeld || jumpAxisHeld;

            _prevVerticalAxis = verticalAxis;
        }

        return jumpDown || jumpHeld;
    }
}

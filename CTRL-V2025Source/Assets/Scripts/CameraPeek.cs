using GameSettings;
using TarodevController;
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraPeek : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    
    [Header("Peek Settings")]
    [SerializeField] private float peekAmount = 2f;
    [SerializeField] private float peekSpeed = 5f;
    [SerializeField] private float returnSpeed = 20f;
    [SerializeField] private float holdDelay = 0.3f;

    private CinemachineCamera cam;
    private CinemachinePositionComposer positionComposer;

    private float _baseOffsetY;      // The original offset from the composer
    private float _zoneOffsetY;      // Additional offset from camera zones
    private float restingOffsetY;    // Combined: _baseOffsetY + _zoneOffsetY
    private float targetOffsetY;

    private float holdTimer;

    private Vector3 originalDamping;
    private bool peekDampingActive;

    private float _prevVerticalAxis;

    private enum PeekState
    {
        Idle,
        Holding,
        Peeking,
        Returning
    }

    private PeekState state = PeekState.Idle;

    void Start()
    {
        if (!player)
            player = FindFirstObjectByType<PlayerController>();
    }

    void Awake()
    {
        cam = GetComponent<CinemachineCamera>();
        positionComposer = cam.GetCinemachineComponent(
            CinemachineCore.Stage.Body
        ) as CinemachinePositionComposer;

        if (positionComposer == null)
        {
            Debug.LogError("CameraPeek requires PositionComposer.");
            enabled = false;
            return;
        }

        _baseOffsetY = positionComposer.TargetOffset.y;
        _zoneOffsetY = 0f;
        restingOffsetY = _baseOffsetY;
        targetOffsetY = restingOffsetY;

        originalDamping = positionComposer.Damping;
    }

    /// <summary>
    /// Called by CinemachineCameraZone to adjust the camera's resting offset.
    /// </summary>
    /// <param name="zoneOffset">The offset to add (negative = look down, positive = look up)</param>
    public void SetZoneOffset(float zoneOffset)
    {
        _zoneOffsetY = zoneOffset;
        restingOffsetY = _baseOffsetY + _zoneOffsetY;
    }

    /// <summary>
    /// Get the base offset (without zone adjustments)
    /// </summary>
    public float GetBaseOffset() => _baseOffsetY;

    void LateUpdate()
    {
        Vector2 input = GetMovementInput();
        float vertical = input.y;
        float horizontal = input.x;

        bool holdingVertical = Mathf.Abs(vertical) > 0.01f;
        bool movingHorizontally = Mathf.Abs(horizontal) > 0.01f;
        bool jumping = IsJumping();
        bool isPlayerDisabled = !(player?.enabled ?? true);

        bool cancelPeek = !holdingVertical || movingHorizontally || jumping || isPlayerDisabled;

        // ─────────────────────────────
        // STATE MACHINE
        // ─────────────────────────────

        switch (state)
        {
            case PeekState.Idle:
                if (holdingVertical && !cancelPeek)
                {
                    state = PeekState.Holding;
                    holdTimer = 0f;
                }
                break;

            case PeekState.Holding:
                if (cancelPeek)
                {
                    state = PeekState.Returning;
                }
                else
                {
                    holdTimer += Time.deltaTime;
                    if (holdTimer >= holdDelay)
                    {
                        state = PeekState.Peeking;
                        EnablePeekDamping();
                    }
                }
                break;

            case PeekState.Peeking:
                if (cancelPeek)
                {
                    state = PeekState.Returning;
                }
                break;

            case PeekState.Returning:
                if (Mathf.Abs(positionComposer.TargetOffset.y - restingOffsetY) < 0.001f)
                {
                    state = PeekState.Idle;
                    DisablePeekDamping();
                }
                break;
        }

        // ─────────────────────────────
        // TARGET OFFSET
        // ─────────────────────────────

        switch (state)
        {
            case PeekState.Peeking:
                targetOffsetY = restingOffsetY + Mathf.Sign(vertical) * peekAmount;
                break;

            default:
                targetOffsetY = restingOffsetY;
                break;
        }

        // ─────────────────────────────
        // MOVE CAMERA
        // ─────────────────────────────

        float speed = (state == PeekState.Peeking) ? peekSpeed : returnSpeed;

        Vector3 offset = positionComposer.TargetOffset;
        offset.y = Mathf.MoveTowards(offset.y, targetOffsetY, speed * Time.deltaTime);
        positionComposer.TargetOffset = offset;
    }

    // ─────────────────────────────
    // DAMPING CONTROL
    // ─────────────────────────────

    private void EnablePeekDamping()
    {
        if (peekDampingActive)
            return;

        peekDampingActive = true;
        positionComposer.Damping = new Vector3(
            originalDamping.x,
            0f,
            originalDamping.z
        );
    }

    private void DisablePeekDamping()
    {
        if (!peekDampingActive)
            return;

        peekDampingActive = false;
        positionComposer.Damping = originalDamping;
    }

    // ─────────────────────────────
    // INPUT
    // ─────────────────────────────

    private Vector2 GetMovementInput()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        var keys = KeyBindingsManager.Instance;

        if (Input.GetKey(keys.GetKey(PlayerAction.MoveRight))) x += 1f;
        if (Input.GetKey(keys.GetKey(PlayerAction.MoveLeft)))  x -= 1f;

        if (Input.GetKey(keys.GetKey(PlayerAction.LookUp)))    y += 1f;
        if (Input.GetKey(keys.GetKey(PlayerAction.LookDown)))  y -= 1f;

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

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

            bool axisDown = verticalAxis > axisThreshold && _prevVerticalAxis <= axisThreshold;
            bool axisHeld = verticalAxis > axisThreshold;

            jumpDown |= axisDown;
            jumpHeld |= axisHeld;

            _prevVerticalAxis = verticalAxis;
        }

        return jumpDown || jumpHeld;
    }
}

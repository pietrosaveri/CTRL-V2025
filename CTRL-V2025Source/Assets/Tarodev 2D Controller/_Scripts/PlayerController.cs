using System;
using ActionController.Scripts;
using GameManagement.Audio;
using GameSettings;
using UI.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TarodevController
{
    /// <summary>
    /// Hey!
    /// Tarodev here. I built this controller as there was a severe lack of quality & free 2D controllers out there.
    /// I have a premium version on Patreon, which has every feature you'd expect from a polished controller. Link: https://www.patreon.com/tarodev
    /// You can play and compete for best times here: https://tarodev.itch.io/extended-ultimate-2d-controller
    /// If you hve any questions or would like to brag about your score, come to discord: https://discord.gg/tarodev
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerController : MonoBehaviour, IPlayerController
    {
        [SerializeField] private ScriptableStats _stats;
        private Rigidbody2D _rb;
        private CapsuleCollider2D _col;
        private FrameInput _frameInput;
        public Vector2 _frameVelocity;
        private bool _cachedQueryStartInColliders;
        
        // *** CUSTOM STUFF ****************************************************************************************************
        [SerializeField] private RamSystem ramSystem;
        private LayerMask _raycastMask; // Avoid collisions with these layers
        
        [SerializeField] private PauseManager pauseManager;

        [SerializeField] private PlayerAbilities playerAbilities;
        
        private float _nextStepTime;
        // *********************************************************************************************************************
        
        #region Interface

        public Vector2 FrameInput => _frameInput.Move;
        public event Action<bool, float> GroundedChanged;
        public event Action Jumped;

        #endregion

        private float _time;

        private void Start()
        {
            if (!ramSystem)
                ramSystem  = FindFirstObjectByType<RamSystem>();

            if (!pauseManager)
                pauseManager = FindFirstObjectByType<PauseManager>();
            
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<CapsuleCollider2D>();

            _cachedQueryStartInColliders = Physics2D.queriesStartInColliders;
            
            // *** CUSTOM STUFF ****************************************************************************************************
            int playerLayer = gameObject.layer;
            int noPasteLayer = LayerMask.NameToLayer("NoPasteZone");
            int resetClipboardLayer = LayerMask.NameToLayer("ResetClipboardWall");
            int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
            int enemyDeadPixelLayer = LayerMask.NameToLayer("EnemyDeadPixel");
            int enemyBugLayer = LayerMask.NameToLayer("EnemyBug");
            int avoidCollisionsLayer = LayerMask.NameToLayer("AvoidCollisions");
            // Exclude collisions (single frame check problem) between player and noPasteLayer & ResetClipboardWall
            _raycastMask = ~(1 << playerLayer | 1 << noPasteLayer | 1 << resetClipboardLayer | 1 << enemyDeadPixelLayer | 1 << enemyBugLayer | 1 << avoidCollisionsLayer | 1 << ignoreRaycastLayer);
            // *********************************************************************************************************************
        }

        private void Update()
        {
            if (PauseManager.IsPaused) return; 
            _time += Time.deltaTime;
            GatherInput();
        }
        
        private float _prevVerticalAxis; // make sure this is defined at class level
        
        private (bool jumpDown, bool jumpHeld) GetJumpInput()
        {
            bool jumpDown = false;
            bool jumpHeld = false;

            if (!KeyBindingsManager.Instance.jumpWithUp)
            {
                jumpDown = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump));
                jumpHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump));
            }
            else
            {
                float verticalAxis = Input.GetAxisRaw("Vertical");

                jumpDown = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump)) 
                           || Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.LookUp));

                jumpHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump)) 
                           || Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.LookUp));

                const float axisThreshold = 0.5f;
                bool jumpAxisDown = verticalAxis > axisThreshold && _prevVerticalAxis <= axisThreshold;
                bool jumpAxisHeld = verticalAxis > axisThreshold;

                jumpDown = jumpDown || jumpAxisDown;
                jumpHeld = jumpHeld || jumpAxisHeld;

                _prevVerticalAxis = verticalAxis;
            }

            return (jumpDown, jumpHeld);
        }


        private Vector2 getMovementInput()
        {
            float x = Input.GetAxisRaw("Horizontal"); // default: A/D or left/right arrows
            float y = Input.GetAxisRaw("Vertical");   // default: W/S or up/down arrows

            var keyBindingsManager = KeyBindingsManager.Instance;
            
            // Override/add custom keys from KeyBindingsManager
            /*
            if ((keyBindingsManager.GetKey(PlayerAction.MoveRight) != KeyCode.D 
                 || keyBindingsManager.GetKey(PlayerAction.MoveRight) == KeyCode.RightArrow) &&
                Input.GetKey(keyBindingsManager.GetKey(GameSettings.PlayerAction.MoveRight))
            )
                x += 1f;
            if ((keyBindingsManager.GetKey(PlayerAction.MoveLeft) != KeyCode.A 
                 || keyBindingsManager.GetKey(PlayerAction.MoveLeft) == KeyCode.LeftArrow) &&
                Input.GetKey(keyBindingsManager.GetKey(GameSettings.PlayerAction.MoveLeft))
               )
                x -= 1f;
            if ((keyBindingsManager.GetKey(PlayerAction.LookUp) != KeyCode.W 
                 || keyBindingsManager.GetKey(PlayerAction.LookUp) == KeyCode.UpArrow) &&
                Input.GetKey(keyBindingsManager.GetKey(GameSettings.PlayerAction.LookUp))
               )
                y += 1f;
            if ((keyBindingsManager.GetKey(PlayerAction.LookDown) != KeyCode.S 
                 || keyBindingsManager.GetKey(PlayerAction.LookDown) == KeyCode.DownArrow) &&
                Input.GetKey(keyBindingsManager.GetKey(GameSettings.PlayerAction.LookDown))
               )
                y -= 1f;
            */

            if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.MoveRight)))
                x += 1;
            if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.MoveLeft)))
                x -= 1;

            if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookUp)))
                y += 1;
            if (Input.GetKey(keyBindingsManager.GetKey(PlayerAction.LookDown)))
                y -= 1;

            // Clamp the vector to avoid >1 magnitude diagonals
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }

        private void GatherInput()
        {
            _frameInput = new FrameInput
            {
                //JumpDown = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump)),
                //JumpHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump)),
                
                // *** CUSTOM JUMP HANDLING ***
                JumpDown = GetJumpInput().jumpDown,
                JumpHeld = GetJumpInput().jumpHeld,
                
                // *** CUSTOM MOVEMENT HANDLING ***
                Move = getMovementInput()
                
                // Original Tarodev version
                //Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"))
            };


            if (_stats.SnapInput)
            {
                _frameInput.Move.x = Mathf.Abs(_frameInput.Move.x) < _stats.HorizontalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.x);
                _frameInput.Move.y = Mathf.Abs(_frameInput.Move.y) < _stats.VerticalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.y);
            }

            if (_frameInput.JumpDown)
            {
                _jumpToConsume = true;
                _timeJumpWasPressed = _time;
            }
        }

        private void FixedUpdate()
        {
            CheckCollisions();

            if (!ramSystem.IsCritical)
            {
                HandleJump();
                HandleDirection();
            }

            HandleGravity();
            
            ApplyMovement();
        }

        #region Collisions
        
        private float _frameLeftGrounded = float.MinValue;
        private bool _grounded;

        private void CheckCollisions()
        {
            Physics2D.queriesStartInColliders = false;

            // Ground and Ceiling
            //bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
            //bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0,Vector2.up, _stats.GrounderDistance, ~_stats.PlayerLayer);
            
            // *** CUSTOM STUFF ****************************************************************************************************
            bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0,
                Vector2.down, _stats.GrounderDistance, _raycastMask);

            bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0,
                Vector2.up, _stats.GrounderDistance, _raycastMask);
            // *********************************************************************************************************************
            
            // Hit a Ceiling
            if (ceilingHit) _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);

            // Landed on the Ground
            if (!_grounded && groundHit)
            {
                _grounded = true;
                _coyoteUsable = true;
                _bufferedJumpUsable = true;
                _endedJumpEarly = false;
                GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
            }
            // Left the Ground
            else if (_grounded && !groundHit)
            {
                _grounded = false;
                _frameLeftGrounded = _time;
                GroundedChanged?.Invoke(false, 0);
            }

            Physics2D.queriesStartInColliders = _cachedQueryStartInColliders;
        }

        #endregion


        #region Jumping

        private bool _jumpToConsume;
        private bool _bufferedJumpUsable;
        private bool _endedJumpEarly;
        private bool _coyoteUsable;
        private float _timeJumpWasPressed;

        private bool HasBufferedJump => _bufferedJumpUsable && _time < _timeJumpWasPressed + _stats.JumpBuffer;
        private bool CanUseCoyote => _coyoteUsable && !_grounded && _time < _frameLeftGrounded + _stats.CoyoteTime;

        private void HandleJump()
        {
            if (!_endedJumpEarly && !_grounded && !_frameInput.JumpHeld && _rb.linearVelocity.y > 0) _endedJumpEarly = true;

            if (!_jumpToConsume && !HasBufferedJump) return;

            if (_grounded || CanUseCoyote) ExecuteJump();

            _jumpToConsume = false;
        }

        private void ExecuteJump()
        {
            _endedJumpEarly = false;
            _timeJumpWasPressed = 0;
            _bufferedJumpUsable = false;
            _coyoteUsable = false;
            _frameVelocity.y = _stats.JumpPower;
            
            // CUSTOM - Audio
            AudioManager.Instance.PlayFromEvent(AudioClipEnum.Jump);
            
            Jumped?.Invoke();
        }

        #endregion

        #region Horizontal

        private void HandleDirection()
        {
            if (_frameInput.Move.x == 0)
            {
                var deceleration = _grounded ? _stats.GroundDeceleration : _stats.AirDeceleration;
                _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);
            }
            else
            {
                _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, _frameInput.Move.x * _stats.MaxSpeed, _stats.Acceleration * Time.fixedDeltaTime);
            }
            
            // CUSTOM - Audio
            if (_grounded && Mathf.Abs(_frameVelocity.x) > 0.1f && Time.time >= _nextStepTime)
            {
                AudioManager.Instance.PlayFromEvent(AudioClipEnum.Walk);
                _nextStepTime = Time.time + 0.25f; // step interval, tweak
            }
        }

        #endregion

        #region Gravity

        private void HandleGravity()
        {
            if (_grounded && _frameVelocity.y <= 0f)
            {
                _frameVelocity.y = _stats.GroundingForce;
            }
            else
            {
                var inAirGravity = _stats.FallAcceleration;
                if (_endedJumpEarly && _frameVelocity.y > 0) inAirGravity *= _stats.JumpEndEarlyGravityModifier;
                _frameVelocity.y = Mathf.MoveTowards(_frameVelocity.y, -_stats.MaxFallSpeed, inAirGravity * Time.fixedDeltaTime);
            }
        }

        #endregion

        private void ApplyMovement() => _rb.linearVelocity = _frameVelocity;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_stats == null) Debug.LogWarning("Please assign a ScriptableStats asset to the Player Controller's Stats slot", this);
        }
#endif
    }

    public struct FrameInput
    {
        public bool JumpDown;
        public bool JumpHeld;
        public Vector2 Move;
    }

    public interface IPlayerController
    {
        public event Action<bool, float> GroundedChanged;

        public event Action Jumped;
        public Vector2 FrameInput { get; }
    }
}
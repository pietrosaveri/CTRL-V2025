using System;
using ActionController.Scripts;
using UnityEngine;
using Random = UnityEngine.Random;
// Custom
using UnityEngine.Tilemaps;

namespace TarodevController
{
    /// <summary>
    /// VERY primitive animator example.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities _playerAbilities;
        
        [Header("References")] [SerializeField]
        private Animator _anim;
        [SerializeField]
        private Animator _animArm;

        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private SpriteRenderer _spriteArm;
        [SerializeField] private SpriteRenderer _deviceArm;
        
        [Header("Scanner")]
        [SerializeField] private GameObject _scannerObject;
        [SerializeField] private SpriteRenderer _scannerRenderer;
        [SerializeField] private Animator _scannerAnimator;
        
        [Header("Scanner Offsets")]
        [SerializeField] private Vector2 _scannerOffsetHorizontalRight = new Vector2(0.329f, 0.673f);
        [SerializeField] private Vector2 _scannerOffsetUp = new Vector2(0.313f, 1.094f);
        [SerializeField] private Vector2 _scannerOffsetDown = new Vector2(0.213f, 0.543f);
        
        [Header("Device Arm Sprites")]
        [SerializeField] private Sprite _deviceHorizontal;
        [SerializeField] private Sprite _deviceUp;
        [SerializeField] private Sprite _deviceDown;
        
        [Header("Rope Hanging")]
        [SerializeField] private Sprite _ropeHangingSprite;
        private Sprite _originalSprite;
        private RopeSwing _ropeSwing;

        [Header("Settings")] [SerializeField, Range(1f, 3f)]
        private float _maxIdleSpeed = 2;

        [SerializeField] private float _maxTilt = 5;
        [SerializeField] private float _tiltSpeed = 20;

        [Header("Particles")] [SerializeField] private ParticleSystem _jumpParticles;
        [SerializeField] private ParticleSystem _launchParticles;
        [SerializeField] private ParticleSystem _moveParticles;
        [SerializeField] private ParticleSystem _landParticles;

        [Header("Audio Clips")] [SerializeField]
        private AudioClip[] _footsteps;

        private AudioSource _source;
        private PlayerController _player;
        private bool _grounded;
        
        private ParticleSystem.MinMaxGradient _currentGradient;

        
        private enum ArmAim
        {
            Horizontal,
            Up,
            Down
        }

        private ArmAim _armAim;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _player = GetComponentInParent<PlayerController>();

            _playerAbilities = FindFirstObjectByType<PlayerAbilities>();
            
            _ropeSwing = GetComponentInParent<RopeSwing>();
            _originalSprite = _sprite.sprite;
        }

        private void OnEnable()
        {
            _player.Jumped += OnJumped;
            _player.GroundedChanged += OnGroundedChanged;

            _moveParticles.Play();
        }

        private void OnDisable()
        {
            _player.Jumped -= OnJumped;
            _player.GroundedChanged -= OnGroundedChanged;

            _moveParticles.Stop();
        }

        private void Update()
        {
            if (_player == null) return;
            
            HandleRopeHangingSprite();

            DetectGroundColor();

            HandleSpriteFlip();

            HandleIdleSpeed();

            if (_ropeSwing == null || !_ropeSwing.IsAttached())
            {
                HandleCharacterTilt();
            }
            
            UpdateArmAim();
            
            HandleArmVisibility();
            
            HandleScannerVisibility();
            
            HandleFallingState();
            
            _anim.SetFloat(SpeedX, Math.Abs(_player._frameVelocity.x));
            _animArm.SetFloat(SpeedX, Math.Abs(_player._frameVelocity.x));
        }

        private void HandleSpriteFlip()
        {
            if (_player.FrameInput.x != 0) _sprite.flipX = _player.FrameInput.x < 0;
            if (_player.FrameInput.x != 0) _spriteArm.flipX = _player.FrameInput.x < 0;
            if (_player.FrameInput.x != 0) _deviceArm.flipX = _player.FrameInput.x < 0;
        }

        private void HandleIdleSpeed()
        {
            var inputStrength = Mathf.Abs(_player.FrameInput.x);
            _anim.SetFloat(IdleSpeedKey, Mathf.Lerp(1, _maxIdleSpeed, inputStrength));
            _animArm.SetFloat(IdleSpeedKey, Mathf.Lerp(1, _maxIdleSpeed, inputStrength));
            _moveParticles.transform.localScale = Vector3.MoveTowards(_moveParticles.transform.localScale, Vector3.one * inputStrength, 2 * Time.deltaTime);
        }

        private void HandleCharacterTilt()
        {
            var runningTilt = _grounded ? Quaternion.Euler(0, 0, _maxTilt * _player.FrameInput.x) : Quaternion.identity;
            _anim.transform.up = Vector3.RotateTowards(_anim.transform.up, runningTilt * Vector2.up, _tiltSpeed * Time.deltaTime, 0f);
            _animArm.transform.up = Vector3.RotateTowards(_animArm.transform.up, runningTilt * Vector2.up, _tiltSpeed * Time.deltaTime, 0f);
        }

        private void OnJumped()
        {
            _anim.SetTrigger(JumpKey);
            _animArm.SetTrigger(JumpKey);
            
            _anim.ResetTrigger(GroundedKey);
            _animArm.ResetTrigger(GroundedKey);


            if (_grounded) // Avoid coyote
            {
                SetColor(_jumpParticles);
                SetColor(_launchParticles);
                _jumpParticles.Play();
            }
        }

        private void OnGroundedChanged(bool grounded, float impact)
        {
            _grounded = grounded;
            
            if (grounded)
            {
                DetectGroundColor();
                SetColor(_landParticles);

                _anim.SetTrigger(GroundedKey);
                _animArm.SetTrigger(GroundedKey);
                _source.PlayOneShot(_footsteps[Random.Range(0, _footsteps.Length)]);
                _moveParticles.Play();

                _landParticles.transform.localScale = Vector3.one * Mathf.InverseLerp(0, 40, impact);
                _landParticles.Play();
            }
            else
            {
                _moveParticles.Stop();
            }
        }

        /*private void DetectGroundColor()
        {
            var hit = Physics2D.Raycast(transform.position, Vector3.down, 2);

            if (!hit || hit.collider.isTrigger || !hit.transform.TryGetComponent(out SpriteRenderer r)) return;
            var color = r.color;
            _currentGradient = new ParticleSystem.MinMaxGradient(color * 0.9f, color * 1.2f);
            SetColor(_moveParticles);
        }*/
        
        // Custom ***************************************************************************************************************************************
        private void DetectGroundColor()
        {
            var hit = Physics2D.Raycast(transform.position, Vector2.down, 2f);
            if (!hit || hit.collider.isTrigger) return;

            if (hit.collider.TryGetComponent(out SurfaceColor surface))
            {
                ApplyColor(surface.Color);
            }
        }

        private void ApplyColor(Color c)
        {
            _currentGradient = new ParticleSystem.MinMaxGradient(
                c * 0.9f,
                c * 1.2f
            );
            SetColor(_moveParticles);
        }

        // **********************************************************************************************************************************************

        private void SetColor(ParticleSystem ps)
        {
            var main = ps.main;
            main.startColor = _currentGradient;
        }
        
        private void HandleArmVisibility()
        {
            bool ctrlHeld = _playerAbilities.ShowCtrlOverlay && _playerAbilities.enabled;

            _spriteArm.enabled = !ctrlHeld;
            _deviceArm.enabled = ctrlHeld;

            if (!ctrlHeld) return;

            switch (_armAim)
            {
                case ArmAim.Up:
                    _deviceArm.sprite = _deviceUp;
                    break;

                case ArmAim.Down:
                    _deviceArm.sprite = _deviceDown != null
                        ? _deviceDown
                        : _deviceHorizontal;
                    break;

                default:
                    _deviceArm.sprite = _deviceHorizontal;
                    break;
            }
        }

        private void HandleScannerVisibility()
        {
            if (_scannerObject == null) return;

            bool ctrlHeld = _playerAbilities.ShowCtrlOverlay && _playerAbilities.enabled;
            _scannerObject.SetActive(ctrlHeld);
            
            if (!ctrlHeld) return;
            
            // Position and rotate the scanner based on aim direction
            Vector2 offset;
            float rotation;
            bool flipX;
            
            bool facingLeft = _sprite.flipX;
            
            switch (_armAim)
            {
                case ArmAim.Up:
                    offset = _scannerOffsetUp;
                    rotation = 90f;
                    flipX = false;
                    
                    // Mirror X offset when facing left
                    if (facingLeft)
                    {
                        offset.x = -offset.x;
                    }
                    break;
                    
                case ArmAim.Down:
                    offset = _scannerOffsetDown;
                    rotation = -90f;
                    flipX = false;
                    
                    // Mirror X offset when facing left
                    if (facingLeft)
                    {
                        offset.x = -offset.x;
                    }
                    break;
                    
                default: // Horizontal
                    offset = _scannerOffsetHorizontalRight;
                    rotation = 0f;
                    flipX = facingLeft;
                    
                    // Mirror offset when facing left
                    if (facingLeft)
                    {
                        offset.x = -offset.x;
                    }
                    break;
            }
            
            // Apply position and rotation
            _scannerObject.transform.localPosition = offset;
            _scannerObject.transform.localRotation = Quaternion.Euler(0, 0, rotation);
            _scannerRenderer.flipX = flipX;
            
            // Ensure scanner is always behind the body sprite
            //_scannerRenderer.sortingOrder = _sprite.sortingOrder - 1;
        }

        
        private void UpdateArmAim()
        {
            // Vertical aim has priority
            if (_player.FrameInput.y > 0.1f)
            {
                _armAim = ArmAim.Up;
                return;
            }

            if (_player.FrameInput.y < -0.1f)
            {
                _armAim = ArmAim.Down;
                return;
            }

            // ONLY switch back to horizontal if vertical input is neutral
            if (Mathf.Abs(_player.FrameInput.x) > 0.1f)
            {
                _armAim = ArmAim.Horizontal;
            }
        }
        
        private void HandleFallingState()
        {
            bool isFalling = !_grounded && _player._frameVelocity.y < -0.1f;
            _anim.SetBool(FallKey, isFalling);
            _animArm.SetBool(FallKey, isFalling);
        }
        
        private void HandleRopeHangingSprite()
        {
            if (_ropeSwing != null && _ropeSwing.IsAttached())
            {
                // On rope - show hanging sprite and hide normal arm
                _sprite.sprite = _ropeHangingSprite;
                _spriteArm.enabled = false; // NEW: Hide the normal arm
                _anim.enabled = false;
                _animArm.enabled = false;
            }
            else
            {
                // Not on rope - restore normal sprite and animations
                if (!_anim.enabled)
                {
                    _sprite.sprite = _originalSprite;
                    _anim.enabled = true;
                    _animArm.enabled = true;
                    // Normal arm visibility will be handled by HandleArmVisibility()
                }
            }
        }


        private static readonly int GroundedKey = Animator.StringToHash("Grounded");
        private static readonly int IdleSpeedKey = Animator.StringToHash("IdleSpeed");
        private static readonly int JumpKey = Animator.StringToHash("Jump");
        private static readonly int SpeedX = Animator.StringToHash("SpeedX");
        private static readonly int FallKey = Animator.StringToHash("Fall");
    }
    
    
}
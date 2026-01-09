using System;
using System.Collections;
using GameSettings;
using TarodevController;
using UnityEngine;

namespace ActionController.Scripts
{
    public class RopeSwing : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D playerRb;
        private HingeJoint2D playerHj;

        [SerializeField] private float swingForce = 10f;
        private bool attached = false;
        [SerializeField] private Transform attachedTo;
        private GameObject disregard;
        [SerializeField] private float jumpBoostFromRope = 40f;

        [SerializeField] private float climbDuration = 0.15f;
        private bool isClimbing = false;

        private Vector2 cachedVelocity;
        private float attachedAtTime;
        [SerializeField] private float timeToEnableJump = 0.2f;
        private int _playerDirection = 0;
        
        [Header("Visual Rotation")]
        [SerializeField] private Transform visualTransform;


    void Awake()
        {
            playerRb = gameObject.GetComponent<Rigidbody2D>();
            playerHj = gameObject.GetComponent<HingeJoint2D>();
        }

        private void Update()
        {
            if (attached) gameObject.GetComponent<PlayerController>().enabled = false;
            else gameObject.GetComponent<PlayerController>().enabled = true;
    
            // Match rope segment rotation
            if (attached && playerHj.connectedBody != null && visualTransform != null)
            {
                visualTransform.rotation = playerHj.connectedBody.transform.rotation;
            }
    
            CheckPlayerInputs();
        }
        
        // Reads the Player's input just like Tarodev's PlayerController
        // (+ our custom keybindings)
        private Vector2 GetMovementInput()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");

            var kb = KeyBindingsManager.Instance;

            if (Input.GetKey(kb.GetKey(PlayerAction.MoveRight)))
                x += 1f;

            if (Input.GetKey(kb.GetKey(PlayerAction.MoveLeft)))
                x -= 1f;

            if (Input.GetKey(kb.GetKey(PlayerAction.LookUp)))
                y += 1f;

            if (Input.GetKey(kb.GetKey(PlayerAction.LookDown)))
                y -= 1f;

            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }
        
        private void CheckPlayerInputs()
        {
            if (!attached) return;

            Vector2 move = GetMovementInput();

            // ---------------- SWING LEFT / RIGHT ----------------
            if (move.x < -0.01f)
            {
                _playerDirection = -1;
                playerRb.AddForce(Vector2.left * swingForce, ForceMode2D.Force);
            }
            else if (move.x > 0.01f)
            {
                _playerDirection = 1;
                playerRb.AddForce(Vector2.right * swingForce, ForceMode2D.Force);
            }

            // ---------------- CLIMB UP / DOWN ----------------
            if (move.y > 0.5f)
            {
                Slide(1);
            }
            else if (move.y < -0.5f)
            {
                Slide(-1);
            }

            // ---------------- JUMP OFF ROPE ----------------
            if (Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Jump)))
            {
                if (Time.time - attachedAtTime >= timeToEnableJump)
                {
                    Detach();
                    cachedVelocity += new Vector2(
                        jumpBoostFromRope * _playerDirection,
                        jumpBoostFromRope
                    );
                }
            }
        }

        private void Attach(Rigidbody2D ropeRb)
        {
            ropeRb.gameObject.GetComponent<RopeSegment>().isPlayerAttached = true;
            playerHj.connectedBody = ropeRb; 
            playerHj.enabled = true;
            attached = true;
            attachedTo = ropeRb.gameObject.transform.parent;

            cachedVelocity = playerRb.linearVelocity;
            attachedAtTime = Time.time;
        }

        private void Detach()
        {
            // Only proceed if the joint is connected to something
            if (playerHj.connectedBody)
            {
                RopeSegment seg = playerHj.connectedBody.GetComponent<RopeSegment>();
                if (seg)
                    seg.isPlayerAttached = false;
            }
    
            cachedVelocity = playerRb.linearVelocity;

            // Reset visual rotation to upright
            if (visualTransform != null)
            {
                visualTransform.rotation = Quaternion.identity;
            }

            // Disable joint
            playerHj.enabled = false;
            playerHj.connectedBody = null;

            attached = false;

            StartCoroutine(AttachedNull());
        }


        private IEnumerator AttachedNull() 
        {
            yield return new WaitForSeconds(0.05f); // short delay is safer than 0.2

            attachedTo = null;
            
            var controller = gameObject.GetComponent<PlayerController>();
            controller.enabled = true;

            // -------------------------------------------------------------------------
            // 2. Give Tarodev controller our saved rope velocity
            // -------------------------------------------------------------------------
            controller._frameVelocity = cachedVelocity;
        }


        private void Slide(int direction)
        {
            if (isClimbing || !attached || playerHj.connectedBody == null) return;

            RopeSegment currentSeg = playerHj.connectedBody.GetComponent<RopeSegment>();
            if (!currentSeg) return;

            GameObject newSeg = null;

            // --------- CLIMB UP ----------
            if (direction > 0)
            {
                // If at the top of the rope (above is null or is the hook), don't allow climbing
                if (currentSeg.ropeConnectedAbove == null || 
                    !currentSeg.ropeConnectedAbove.GetComponent<RopeSegment>())
                {
                    return; // Just return, don't detach
                }

                newSeg = currentSeg.ropeConnectedAbove;
            }

            // --------- CLIMB DOWN ----------
            else
            {
                if (currentSeg.ropeConnectedBelow == null) return;
                newSeg = currentSeg.ropeConnectedBelow;
            }

            StartCoroutine(LerpSlideToSegment(currentSeg, newSeg));
        }


        private void OnTriggerEnter2D(Collider2D rope)
        {
            if (!attached)
            {
                if (rope.gameObject.CompareTag("Rope"))
                {
                    if (attachedTo != rope.gameObject.transform.parent)
                    {
                        if (disregard == null || rope.gameObject.transform.parent.gameObject != disregard)
                        {
                            Debug.Log("Attaching!");
                            Attach(rope.gameObject.GetComponent<Rigidbody2D>());
                        }
                    }
                }
            }
        }
        
        private IEnumerator LerpSlideToSegment(RopeSegment oldSeg, GameObject newSeg)
        {
            isClimbing = true;

            // Disable hinge joint temporarily
            playerHj.enabled = false;

            playerRb.bodyType = RigidbodyType2D.Kinematic;

            // Calculate the initial offset between segments (they're moving together)
            Vector3 initialOffset = newSeg.transform.position - oldSeg.gameObject.transform.position;
            float elapsed = 0f;

            while (elapsed < climbDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / climbDuration;

                // Follow the old segment's current position and smoothly lerp toward the offset
                Vector3 currentOldPos = oldSeg.gameObject.transform.position;
                Vector3 targetPos = currentOldPos + initialOffset;
        
                // Use MovePosition instead of directly setting transform.position
                // This respects collisions even for Kinematic bodies
                playerRb.MovePosition(Vector3.Lerp(currentOldPos, targetPos, t));

                yield return null;
            }

            // Snap to final position using MovePosition to respect collisions
            playerRb.MovePosition(newSeg.transform.position);

            // Re-enable attachments correctly
            oldSeg.isPlayerAttached = false;
            newSeg.GetComponent<RopeSegment>().isPlayerAttached = true;
            playerHj.connectedBody = newSeg.GetComponent<Rigidbody2D>();

            // Reactivate hinge + physics
            playerRb.bodyType = RigidbodyType2D.Dynamic;
            playerHj.enabled = true;

            isClimbing = false;
        }
        
        // Add this method anywhere in the RopeSwing class
        public bool IsAttached()
        {
            return attached;
        }
    }
}
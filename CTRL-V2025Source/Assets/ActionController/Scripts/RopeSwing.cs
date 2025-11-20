using System;
using System.Collections;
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
        [SerializeField] private float jumpBoostFromRope = 250f;
        
        [SerializeField] private float climbDuration = 0.15f;
        private bool isClimbing = false;


        void Awake()
        {
            playerRb = gameObject.GetComponent<Rigidbody2D>();
            playerHj = gameObject.GetComponent<HingeJoint2D>();
        }

        private void Update()
        {
            if (attached) gameObject.GetComponent<PlayerController>().enabled = false;
            else gameObject.GetComponent<PlayerController>().enabled = true;
            CheckPlayerInputs();
        }

        private void CheckPlayerInputs()
        {
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                if (attached)
                {
                    playerRb.AddRelativeForce(Vector3.left * swingForce);
                }
            }

            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                if (attached)
                {
                    playerRb.AddRelativeForce(Vector3.right * swingForce);
                }
            }

            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                Slide(1);
            }

            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                Slide(-1);
            }

            if (Input.GetKey(KeyCode.Space) && attached)
            {
                Detach();
                playerRb.AddForce(new Vector2(jumpBoostFromRope, jumpBoostFromRope));
            }
        }

        private void Attach(Rigidbody2D ropeRb)
        {
            ropeRb.gameObject.GetComponent<RopeSegment>().isPlayerAttached = true;
            playerHj.connectedBody = ropeRb; 
            playerHj.enabled = true;
            attached = true;
            attachedTo = ropeRb.gameObject.transform.parent;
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

            // Disable joint
            playerHj.enabled = false;
            playerHj.connectedBody = null;

            attached = false;

            StartCoroutine(AttachedNull());
        }


        private IEnumerator AttachedNull() 
        {
            yield return new WaitForSeconds(0.2f);
            attachedTo = null;
            gameObject.GetComponent<PlayerController>().enabled = true;
        }

        private void Slide(int direction)
        {
            
            if (isClimbing || !attached || playerHj.connectedBody == null) return;

            RopeSegment ropeConnectedTo = playerHj.connectedBody.GetComponent<RopeSegment>();
            GameObject newSegment = null;

            if (direction > 0)
            {
                if (ropeConnectedTo.ropeConnectedAbove)
                    newSegment = ropeConnectedTo.ropeConnectedAbove;
            }
            else
            {
                if (ropeConnectedTo.ropeConnectedBelow)
                    newSegment = ropeConnectedTo.ropeConnectedBelow;
            }

            if (newSegment)
                StartCoroutine(LerpSlideToSegment(ropeConnectedTo, newSegment));
            
            /*RopeSegment ropeConnectedTo = playerHj.connectedBody.gameObject.GetComponent<RopeSegment>();
            GameObject newSegment = null;
            if (direction > 0)
            {
                if (ropeConnectedTo.ropeConnectedAbove)
                {
                    if (ropeConnectedTo.ropeConnectedAbove.gameObject.GetComponent<RopeSegment>())
                    {
                        newSegment = ropeConnectedTo.ropeConnectedAbove;
                    }
                }
            }
            else
            {
                if (ropeConnectedTo.ropeConnectedBelow)
                {
                    newSegment = ropeConnectedTo.ropeConnectedBelow;
                }
            }

            if (newSegment)
            {
                transform.position = newSegment.transform.position;
                ropeConnectedTo.isPlayerAttached = false;
                newSegment.GetComponent<RopeSegment>().isPlayerAttached = true;
                playerHj.connectedBody = newSegment.GetComponent<Rigidbody2D>();
            }*/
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

            Vector3 startPos = transform.position;
            Vector3 endPos = newSeg.transform.position;
            float elapsed = 0f;

            while (elapsed < climbDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / climbDuration;

                transform.position = Vector3.Lerp(startPos, endPos, t);

                yield return null;
            }

            // Snap exactly to final position
            transform.position = endPos;

            // Re-enable attachments correctly
            oldSeg.isPlayerAttached = false;
            newSeg.GetComponent<RopeSegment>().isPlayerAttached = true;
            playerHj.connectedBody = newSeg.GetComponent<Rigidbody2D>();

            // Reactivate hinge + physics
            playerRb.bodyType = RigidbodyType2D.Dynamic;
            playerHj.enabled = true;

            isClimbing = false;
        }
    }
}
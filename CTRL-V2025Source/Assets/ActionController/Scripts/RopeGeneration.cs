using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace ActionController.Scripts
{
    public class RopeGeneration : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D hook;
        public GameObject[] ropeSegments;
        [SerializeField] private GameObject finalRopeSegment;
        [SerializeField] private int numLinks = 5;
        [SerializeField] private float ropeFlexibility = 15f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GenerateRope();
        }

        // Update is called once per frame
        private void GenerateRope()
        {
            Rigidbody2D prevBody = hook;

            // Generate all but the last rope segment randomly
            for (int i = 0; i < numLinks - 1; i++)
            {
                int index = Random.Range(0, ropeSegments.Length);
                GameObject segment = Instantiate(ropeSegments[index], transform.position, Quaternion.identity, transform);

                HingeJoint2D hinge = segment.GetComponent<HingeJoint2D>();
                hinge.connectedBody = prevBody;

                JointAngleLimits2D limits = hinge.limits;
                limits.max = ropeFlexibility;
                limits.min = -ropeFlexibility;
                hinge.limits = limits;

                prevBody = segment.GetComponent<Rigidbody2D>();
            }

            // Generate the final rope segment (specific prefab)
            if (finalRopeSegment != null)
            {
                GameObject finalSegment = Instantiate(finalRopeSegment, transform.position, Quaternion.identity, transform);

                HingeJoint2D hinge = finalSegment.GetComponent<HingeJoint2D>();
                hinge.connectedBody = prevBody;

                JointAngleLimits2D limits = hinge.limits;
                limits.max = ropeFlexibility;
                limits.min = -ropeFlexibility;
                hinge.limits = limits;
            }
            else
            {
                Debug.LogWarning("Final rope segment is not assigned!");
            }
        }

    }
}

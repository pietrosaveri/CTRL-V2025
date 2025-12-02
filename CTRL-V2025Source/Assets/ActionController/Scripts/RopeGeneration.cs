using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace ActionController.Scripts
{
    public class RopeGeneration : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D hook;
        public GameObject[] ropeSegments;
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
            //Starting with the hook
            Rigidbody2D prevBody = hook;
            
            //Generates a rope with random prefabs until you run out of links
            for (int i = 0; i < numLinks; i++)
            {
                int index = Random.Range(0, ropeSegments.Length);
                GameObject newGeneratedSegmented = Instantiate(ropeSegments[index]);
                newGeneratedSegmented.transform.parent = transform;
                newGeneratedSegmented.transform.position = transform.position;
                HingeJoint2D hinge = newGeneratedSegmented.GetComponent<HingeJoint2D>();
                hinge.connectedBody = prevBody;
                
                JointAngleLimits2D limits = hinge.limits;
                limits.max = ropeFlexibility;
                limits.min = -ropeFlexibility;
                hinge.limits = limits;
                
                prevBody = newGeneratedSegmented.GetComponent<Rigidbody2D>();
            }
        }
    }
}

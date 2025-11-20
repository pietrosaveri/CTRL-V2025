using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace ActionController.Scripts
{
    public class RopeSegment : MonoBehaviour
    {
        public GameObject ropeConnectedAbove, ropeConnectedBelow;
        public bool isPlayerAttached;

        void Start()
        {
            //Find what rope segment is connected above using the Hinge
            ropeConnectedAbove = GetComponent<HingeJoint2D>().connectedBody.gameObject;
            RopeSegment aboveSegment = ropeConnectedAbove.GetComponent<RopeSegment>();
            
            //If something above exists, we set the one below the one above as us
            if (aboveSegment != null)
            {
                aboveSegment.ropeConnectedBelow = gameObject;
                
                //Obtain the bottom of the sprite using the y value
                //Works because pivot point is top center
                float spriteBottom = ropeConnectedAbove.GetComponent<SpriteRenderer>().bounds.size.y;
                GetComponent<HingeJoint2D>().connectedAnchor = new Vector2(0, spriteBottom*-1);
            }
            else GetComponent<HingeJoint2D>().connectedAnchor = Vector2.zero;
            //Else, this is the top of the rope
        }
    }
}
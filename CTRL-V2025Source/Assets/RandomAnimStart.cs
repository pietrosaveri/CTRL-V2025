using UnityEngine;

public class RandomAnimStart : MonoBehaviour
{
    private Animator animator;

    [SerializeField] public float minOffset = 0f;
    [SerializeField] public float maxOffset = 1f;

    void Start()
    {
        animator = GetComponent<Animator>();
        var stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        animator.Play(stateInfo.fullPathHash, -1, Random.Range(minOffset, maxOffset));
    }
}
using UnityEngine;

namespace BlastDrive.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimation : MonoBehaviour
    {
        private Animator animator;
        private Rigidbody2D rb;

        private Vector2 lastDirection = Vector2.down;

        private static readonly int MoveX =
            Animator.StringToHash("MoveX");

        private static readonly int MoveY =
            Animator.StringToHash("MoveY");

        private static readonly int IsMoving =
            Animator.StringToHash("IsMoving");

        private void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponentInParent<Rigidbody2D>();
        }

        private void Update()
        {
            Vector2 velocity = rb.linearVelocity;

            bool isMoving = velocity.sqrMagnitude > 0.01f;

            if (isMoving)
            {
                if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
                {
                    lastDirection = new Vector2(
                        Mathf.Sign(velocity.x), 0
                    );
                }
                else
                {
                    lastDirection = new Vector2(
                        0, Mathf.Sign(velocity.y)
                    );
                }
            }

            animator.SetFloat(MoveX, lastDirection.x);
            animator.SetFloat(MoveY, lastDirection.y);
            animator.SetBool(IsMoving, isMoving);
        }
    }
}
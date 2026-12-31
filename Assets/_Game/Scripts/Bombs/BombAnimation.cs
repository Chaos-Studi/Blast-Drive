using UnityEngine;

namespace BlastDrive.Bombs
{
    [RequireComponent(typeof(Animator))]
    public class BombAnimation : MonoBehaviour
    {
        [Header("Animation Speed")]
        [SerializeField] private float minSpeed = 1f;
        [SerializeField] private float maxSpeed = 3f;

        private Animator animator;
        private Bomb bomb;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            bomb = GetComponentInParent<Bomb>();
        }

        private void Update()
        {
            animator.speed = Mathf.Lerp(
                minSpeed,
                maxSpeed,
                bomb.FuseProgress
            );
        }
    }
}
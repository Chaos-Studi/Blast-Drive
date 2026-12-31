using UnityEngine;

namespace BlastDrive.Bombs
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ExplosionVisual : MonoBehaviour
    {
        [Header("Center")]
        [SerializeField] private Sprite center;

        [Header("Segments")]
        [SerializeField] private Sprite horizontal;
        [SerializeField] private Sprite vertical;

        [Header("Ends")]
        [SerializeField] private Sprite endUp;
        [SerializeField] private Sprite endDown;
        [SerializeField] private Sprite endLeft;
        [SerializeField] private Sprite endRight;

        [Header("Second Frame")]
        [SerializeField] private Sprite centerFrame2;
        [SerializeField] private Sprite horizontalFrame2;
        [SerializeField] private Sprite verticalFrame2;
        [SerializeField] private Sprite endUpFrame2;
        [SerializeField] private Sprite endDownFrame2;
        [SerializeField] private Sprite endLeftFrame2;
        [SerializeField] private Sprite endRightFrame2;

        [Header("Animation Settings")]
        [SerializeField] private float frameDuration = 0.09f;

        private SpriteRenderer spriteRenderer;

        private Sprite firstFrame;
        private Sprite secondFrame;

        private float elapsedTime;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Configure(Vector3Int direction, bool isEnd)
        {
            if (direction == Vector3Int.zero)
            {
                firstFrame = center;
                secondFrame = centerFrame2;
            }
            else if (!isEnd)
            {
                if (direction.x != 0)
                {
                    firstFrame = horizontal;
                    secondFrame = horizontalFrame2;
                }
                else
                {
                    firstFrame = vertical;
                    secondFrame = verticalFrame2;
                }
            }
            else if (direction == Vector3Int.up)
            {
                firstFrame = endUp;
                secondFrame = endUpFrame2;
            }
            else if (direction == Vector3Int.down)
            {
                firstFrame = endDown;
                secondFrame = endDownFrame2;
            }
            else if (direction == Vector3Int.left)
            {
                firstFrame = endLeft;
                secondFrame = endLeftFrame2;
            }
            else
            {
                firstFrame = endRight;
                secondFrame = endRightFrame2;
            }

            elapsedTime = 0f;

            if (firstFrame != null)
            {
                spriteRenderer.sprite = firstFrame;
            }
        }

        private void Update()
        {
            if (firstFrame == null || secondFrame == null)
                return;

            elapsedTime += Time.deltaTime;

            int frameIndex = Mathf.FloorToInt(
                elapsedTime / Mathf.Max(frameDuration, 0.01f)
            ) % 2;

            spriteRenderer.sprite = frameIndex == 0
                ? firstFrame
                : secondFrame;
        }
    }
}
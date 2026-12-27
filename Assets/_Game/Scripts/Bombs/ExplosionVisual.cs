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

        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Configure(Vector3Int direction, bool isEnd)
        {
            Sprite selectedSprite;

            if (direction == Vector3Int.zero)
            {
                selectedSprite = center;
            }
            else if (!isEnd)
            {
                selectedSprite = direction.x != 0
                    ? horizontal
                    : vertical;
            }
            else if (direction == Vector3Int.up)
            {
                selectedSprite = endUp;
            }
            else if (direction == Vector3Int.down)
            {
                selectedSprite = endDown;
            }
            else if (direction == Vector3Int.left)
            {
                selectedSprite = endLeft;
            }
            else
            {
                selectedSprite = endRight;
            }

            if (selectedSprite != null)
            {
                spriteRenderer.sprite = selectedSprite;
            }
        }
    }
}
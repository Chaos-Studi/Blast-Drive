using BlastDrive.Match;
using BlastDrive.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlastDrive.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PlayerHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image accent;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Health Icons")]
        [SerializeField] private Image[] hearts;
        [SerializeField] private Sprite fullHeart;
        [SerializeField] private Sprite emptyHeart;

        private MatchParticipant participant;
        private CanvasGroup canvasGroup;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        public void Initialize(
            MatchParticipant participant,
            Color playerColor)
        {
            this.participant = participant;

            nameText.text =
                participant.DisplayName.ToUpperInvariant();

            nameText.color = playerColor;
            accent.color = playerColor;

            Refresh();
        }

        private void LateUpdate()
        {
            if (participant == null)
                return;

            Refresh();
        }

        private void Refresh()
        {
            PlayerHealth avatar = participant.Avatar;

            bool isAlive = participant.IsAlive;

            int currentHealth = avatar != null
                ? avatar.CurrentHealth
                : 0;

            int maxHealth = avatar != null
                ? avatar.MaxHealth
                : hearts.Length;

            UpdateHearts(currentHealth, maxHealth);

            healthText.gameObject.SetActive(!isAlive);
            healthText.text = "ELIMINATED";

            scoreText.text = $"PTS {participant.Score}";

            canvasGroup.alpha = isAlive ? 1f : 0.6f;
        }

        private void UpdateHearts(
            int currentHealth,
            int maxHealth)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(i < maxHealth);

                hearts[i].sprite = i < currentHealth
                    ? fullHeart
                    : emptyHeart;
            }
        }
    }
}
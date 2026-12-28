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

            if (isAlive)
            {
                healthText.text =
                    $"HP: {avatar.CurrentHealth} / {avatar.MaxHealth}";
            }
            else
            {
                healthText.text = "ELIMINATED";
            }

            scoreText.text = $"SCORE: {participant.Score}";

            canvasGroup.alpha = isAlive ? 1f : 0.45f;
        }
    }
}
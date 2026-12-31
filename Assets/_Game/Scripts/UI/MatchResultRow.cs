using BlastDrive.Match;
using TMPro;
using UnityEngine;

namespace BlastDrive.UI
{
    public class MatchResultRow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text killsText;
        [SerializeField] private TMP_Text winsText;
        [SerializeField] private TMP_Text scoreText;

        public void SetData(
            MatchParticipant participant,
            Color playerColor)
        {
            nameText.text =
                participant.DisplayName.ToUpperInvariant();

            nameText.color = playerColor;

            killsText.text =
                participant.Eliminations.ToString();

            winsText.text =
                participant.RoundWins.ToString();

            scoreText.text =
                participant.Score.ToString();
        }
    }
}
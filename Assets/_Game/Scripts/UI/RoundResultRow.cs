using BlastDrive.Match;
using TMPro;
using UnityEngine;

namespace BlastDrive.UI
{
    public class RoundResultRow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text roundPointsText;
        [SerializeField] private TMP_Text totalPointsText;

        public void SetData(
            MatchParticipant participant,
            Color playerColor)
        {
            nameText.text =
                participant.DisplayName.ToUpperInvariant();

            nameText.color = playerColor;

            roundPointsText.text =
                $"+{participant.RoundPoints}";

            totalPointsText.text =
                participant.Score.ToString();
        }
    }
}

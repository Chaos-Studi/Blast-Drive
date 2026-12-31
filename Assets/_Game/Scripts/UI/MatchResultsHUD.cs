using System.Collections.Generic;
using BlastDrive.Match;
using TMPro;
using UnityEngine;

namespace BlastDrive.UI
{
    public class MatchResultsHUD : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private ScoreManager scoreManager;

        [Header("Panel")]
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text winnerText;
        [SerializeField] private TMP_Text finalScoreText;

        [Header("Rows")]
        [SerializeField] private Transform rowsParent;
        [SerializeField] private MatchResultRow rowPrefab;

        private bool shown;

        private void Awake()
        {
            resultsPanel.SetActive(false);
        }

        private void LateUpdate()
        {
            if (shown)
                return;

            if (matchManager.State != MatchState.Finished)
                return;

            ShowResults();

            shown = true;
        }

        private void ShowResults()
        {
            titleText.text = "MATCH COMPLETE";

            List<MatchParticipant> leaders =
                scoreManager.GetMatchLeaders();

            if (leaders.Count == 1)
            {
                MatchParticipant winner = leaders[0];

                winnerText.text =
                    $"{winner.DisplayName.ToUpperInvariant()} WINS!";

                winnerText.color =
                    playerManager.GetPlayerColor(winner.PlayerId);

                finalScoreText.text =
                    $"FINAL SCORE: {winner.Score}";
            }
            else if (leaders.Count > 1)
            {
                winnerText.text = "MATCH DRAW!";
                winnerText.color = Color.white;

                finalScoreText.text =
                    $"TIED SCORE: {leaders[0].Score}";
            }
            else
            {
                winnerText.text = "NO WINNER";
                winnerText.color = Color.white;

                finalScoreText.text = "";
            }

            CreateScoreboard();

            resultsPanel.SetActive(true);
        }

        private void CreateScoreboard()
        {
            List<MatchParticipant> participants =
                new(playerManager.Participants);

            participants.Sort((a, b) =>
            {
                int result = b.Score.CompareTo(a.Score);

                return result != 0
                    ? result
                    : a.PlayerId.CompareTo(b.PlayerId);
            });

            foreach (MatchParticipant participant
                in participants)
            {
                MatchResultRow row = Instantiate(
                    rowPrefab,
                    rowsParent
                );

                row.SetData(
                    participant,
                    playerManager.GetPlayerColor(
                        participant.PlayerId
                    )
                );
            }
        }
    }
}
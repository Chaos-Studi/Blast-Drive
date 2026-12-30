using System.Collections.Generic;
using BlastDrive.Match;
using TMPro;
using UnityEngine;

namespace BlastDrive.UI
{
    public class RoundResultsHUD : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private RoundManager roundManager;
        [SerializeField] private PlayerManager playerManager;

        [Header("Panel")]
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text winnerText;

        [Header("Rows")]
        [SerializeField] private Transform rowsParent;
        [SerializeField] private RoundResultRow rowPrefab;

        private readonly List<RoundResultRow> rows = new();

        private bool wasVisible;

        private void Awake()
        {
            resultsPanel.SetActive(false);
        }

        private void LateUpdate()
        {
            bool visible =
                matchManager.State == MatchState.Playing &&
                roundManager.State == RoundState.Finished;

            if (visible && !wasVisible)
            {
                RefreshResults();
            }

            if (resultsPanel.activeSelf != visible)
            {
                resultsPanel.SetActive(visible);
            }

            wasVisible = visible;
        }

        private void RefreshResults()
        {
            titleText.text =
                $"ROUND {matchManager.CurrentRound} / " +
                $"{matchManager.TotalRounds} COMPLETE";

            MatchParticipant winner =
                roundManager.RoundWinner;

            if (winner != null)
            {
                winnerText.text =
                    $"{winner.DisplayName.ToUpperInvariant()} WINS!";

                winnerText.color =
                    playerManager.GetPlayerColor(winner.PlayerId);
            }
            else
            {
                winnerText.text = "NO ROUND WINNER";
                winnerText.color = Color.white;
            }

            UpdateScoreboard();
        }

        private void UpdateScoreboard()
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

            for (int i = 0; i < participants.Count; i++)
            {
                MatchParticipant participant =
                    participants[i];

                if (i >= rows.Count)
                {
                    RoundResultRow row = Instantiate(
                        rowPrefab,
                        rowsParent
                    );

                    rows.Add(row);
                }

                rows[i].gameObject.SetActive(true);

                rows[i].SetData(
                    participant,
                    playerManager.GetPlayerColor(
                        participant.PlayerId
                    )
                );
            }

            for (int i = participants.Count;
                i < rows.Count; i++)
            {
                rows[i].gameObject.SetActive(false);
            }
        }
    }
}
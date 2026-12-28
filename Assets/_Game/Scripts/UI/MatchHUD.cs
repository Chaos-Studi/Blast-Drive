using BlastDrive.Match;
using TMPro;
using UnityEngine;

namespace BlastDrive.UI
{
    public class MatchHUD : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private RoundManager roundManager;

        [Header("Text References")]
        [SerializeField] private TMP_Text roundText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text statusText;

        [Header("Colors")]
        [SerializeField] private Color normalColor = Color.white;

        [SerializeField]
        private Color warningColor =
            new Color32(255, 240, 0, 255);

        private void LateUpdate()
        {
            UpdateRoundText();
            UpdateRoundState();
        }

        private void UpdateRoundText()
        {
            int current = matchManager.CurrentRound;
            int total = matchManager.TotalRounds;

            roundText.text = current > 0
                ? $"ROUND {current} / {total}"
                : $"ROUND -- / {total}";
        }

        private void UpdateRoundState()
        {
            if (matchManager.State == MatchState.Waiting)
            {
                SetDisplay(
                    "--:--",
                    "WAITING TO START",
                    normalColor
                );

                return;
            }

            if (matchManager.State == MatchState.Finished)
            {
                SetDisplay(
                    "--:--",
                    "MATCH FINISHED",
                    normalColor
                );

                return;
            }

            switch (roundManager.State)
            {
                case RoundState.Countdown:

                    SetDisplay(
                        Mathf.CeilToInt(
                            roundManager.CountdownRemaining
                        ).ToString(),
                        "GET READY",
                        warningColor
                    );

                    break;

                case RoundState.Playing:

                    SetDisplay(
                        FormatTime(
                            roundManager.RoundTimeRemaining
                        ),
                        "CLASSIC BATTLE",
                        normalColor
                    );

                    break;

                case RoundState.Collapse:

                    SetDisplay(
                        "00:00",
                        "COLLAPSE!",
                        warningColor
                    );

                    break;

                case RoundState.Finished:

                    SetDisplay(
                        "--:--",
                        "ROUND OVER",
                        normalColor
                    );

                    break;

                default:

                    SetDisplay(
                        "--:--",
                        "WAITING",
                        normalColor
                    );

                    break;
            }
        }

        private void SetDisplay(
            string timer,
            string status,
            Color color)
        {
            timerText.text = timer;
            statusText.text = status;

            timerText.color = color;
            statusText.color = color;
        }

        private string FormatTime(float time)
        {
            int totalSeconds = Mathf.CeilToInt(
                Mathf.Max(0f, time)
            );

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return $"{minutes:00}:{seconds:00}";
        }
    }
}
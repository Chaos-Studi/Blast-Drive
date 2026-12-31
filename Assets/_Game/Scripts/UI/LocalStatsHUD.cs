using System.Globalization;
using BlastDrive.Match;
using BlastDrive.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlastDrive.UI
{
    public class LocalStatsHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private GameObject panel;

        [Header("Input")]
        [SerializeField] private InputActionReference showStatsAction;

        [Header("Local Player")]
        [SerializeField] private int localPlayerId = 1;

        [Header("Texts")]
        [SerializeField] private TMP_Text bombText;
        [SerializeField] private TMP_Text rangeText;
        [SerializeField] private TMP_Text speedText;

        private void OnEnable()
        {
            showStatsAction.action.Enable();
            panel.SetActive(false);
        }

        private void OnDisable()
        {
            showStatsAction.action.Disable();
            panel.SetActive(false);
        }

        private void Update()
        {
            bool show = showStatsAction.action.IsPressed();

            panel.SetActive(show);

            if (show)
            {
                RefreshStats();
            }
        }

        private MatchParticipant FindLocalParticipant()
        {
            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                if (participant.PlayerId == localPlayerId)
                {
                    return participant;
                }
            }

            return null;
        }

        private void RefreshStats()
        {
            MatchParticipant participant =
                FindLocalParticipant();

            if (participant == null ||
                participant.Avatar == null)
            {
                ShowEmptyStats();
                return;
            }

            PlayerHealth avatar = participant.Avatar;

            PlayerStats stats =
                avatar.GetComponent<PlayerStats>();

            PlayerBombPlacement bombPlacement =
                avatar.GetComponent<PlayerBombPlacement>();

            if (stats == null)
            {
                ShowEmptyStats();
                return;
            }

            if (bombPlacement != null)
            {
                int availableBombs = Mathf.Max(
                    0,
                    stats.BombCapacity -
                    bombPlacement.ActiveBombs
                );

                bombText.text =
                    $"BOMBS: {availableBombs}/{stats.BombCapacity}";
            }
            else
            {
                bombText.text = $"BOMBS: -/{stats.BombCapacity}";
            }

            rangeText.text =
                $"RANGE: {stats.ExplosionRange}";

            speedText.text =
                "SPEED: " + stats.MoveSpeed.ToString(
                    "0.#",
                    CultureInfo.InvariantCulture
                );
        }

        private void ShowEmptyStats()
        {
            bombText.text = "BOMBS: -";
            rangeText.text = "RANGE: -";
            speedText.text = "SPEED: -";
        }
    }
}
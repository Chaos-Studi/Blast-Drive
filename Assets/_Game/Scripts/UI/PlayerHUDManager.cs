using BlastDrive.Match;
using UnityEngine;

namespace BlastDrive.UI
{
    public class PlayerHUDManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerManager playerManager;

        [Header("Prefab")]
        [SerializeField] private PlayerHUD playerHUDPrefab;

        [Header("Containers")]
        [SerializeField] private Transform leftPlayers;
        [SerializeField] private Transform rightPlayers;

        private bool initialized;

        private void LateUpdate()
        {
            if (initialized)
                return;

            if (playerManager.Participants.Count == 0)
                return;

            CreatePlayerHUDs();

            initialized = true;
        }

        private void CreatePlayerHUDs()
        {
            int count = playerManager.Participants.Count;
            int leftCount = (count + 1) / 2;

            for (int i = 0; i < count; i++)
            {
                MatchParticipant participant =
                    playerManager.Participants[i];

                Transform parent = i < leftCount
                    ? leftPlayers
                    : rightPlayers;

                PlayerHUD hud = Instantiate(
                    playerHUDPrefab,
                    parent
                );

                hud.Initialize(
                    participant,
                    playerManager.GetPlayerColor(
                        participant.PlayerId
                    )
                );
            }
        }
    }
}
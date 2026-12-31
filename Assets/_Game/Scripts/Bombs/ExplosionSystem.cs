using System.Collections.Generic;
using BlastDrive.Arena;
using UnityEngine;

namespace BlastDrive.Bombs
{
    public class ExplosionSystem : MonoBehaviour
    {
        [SerializeField] private ArenaGrid arenaGrid;
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private float explosionDuration = 0.35f;

        private static readonly Vector3Int[] Directions =
        {
            Vector3Int.up,
            Vector3Int.down,
            Vector3Int.left,
            Vector3Int.right
        };

        public List<Vector3Int> GetAffectedCells(
        Vector3Int origin,
        int range)
        {
            List<Vector3Int> affectedCells =
                new List<Vector3Int>();

            affectedCells.Add(origin);

            foreach (Vector3Int direction in Directions)
            {
                for (int distance = 1; distance <= range; distance++)
                {
                    Vector3Int cell = origin + direction * distance;

                    if (!arenaGrid.HasGround(cell) || arenaGrid.HasWall(cell))
                        break;

                    affectedCells.Add(cell);

                    if (arenaGrid.HasDestructible(cell))
                        break;
                }
            }

            return affectedCells;
        }

        public void SpawnExplosions(
            Vector3Int origin,
            IReadOnlyList<Vector3Int> cells,
            int ownerPlayerId)
        {
            HashSet<Vector3Int> affectedCells =
                new HashSet<Vector3Int>(cells);

            foreach (Vector3Int cell in cells)
            {
                Vector3 position = arenaGrid.GetCellCenter(cell);

                GameObject explosion = Instantiate(
                    explosionPrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                Vector3Int delta = cell - origin;

                Vector3Int direction = new Vector3Int(
                    System.Math.Sign(delta.x),
                    System.Math.Sign(delta.y),
                    0
                );

                bool isEnd = direction != Vector3Int.zero
                    && !affectedCells.Contains(cell + direction);

                ExplosionVisual explosionVisual =
                    explosion.GetComponentInChildren<ExplosionVisual>();

                if (explosionVisual != null)
                {
                    explosionVisual.Configure(direction, isEnd);
                }

                ExplosionDamage explosionDamage =
                    explosion.GetComponentInChildren<ExplosionDamage>();

                if (explosionDamage != null)
                {
                    explosionDamage.Initialize(ownerPlayerId);
                }
                else
                {
                    Debug.LogError("Explosion prefab is missing ExplosionDamage.");
                }

                Destroy(explosion, explosionDuration);
            }
        }

        public void DestroyAffectedBlocks(IReadOnlyList<Vector3Int> cells)
        {
            foreach (Vector3Int cell in cells)
            {
                arenaGrid.DestroyBlock(cell);
            }
        }

        public void ClearExplosions()
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);

                Destroy(child.gameObject);
            }
        }
    }
}
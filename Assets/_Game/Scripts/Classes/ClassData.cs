using UnityEngine;

namespace BlastDrive.Classes
{
    [CreateAssetMenu(
        fileName = "NewClass",
        menuName = "Blast Drive/Classes/Class Data"
    )]
    public class ClassData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string classId;
        [SerializeField] private string displayName;

        [SerializeField, TextArea(3, 6)]
        private string description;

        [SerializeField] private Sprite icon;

        [Header("Base Stats")]
        [SerializeField, Min(1)]
        private int maxHealth = 2;

        [SerializeField, Min(0.01f)]
        private float moveSpeed = 3f;

        [SerializeField, Min(1)]
        private int bombCapacity = 1;

        [SerializeField, Min(1)]
        private int explosionRange = 1;

        public string ClassId => classId;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;

        public int MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public int BombCapacity => bombCapacity;
        public int ExplosionRange => explosionRange;
    }
}
using UnityEngine;

namespace BlastDrive.Skins
{
    [CreateAssetMenu(
        fileName = "NewSkin",
        menuName = "Blast Drive/Skins/Skin Data"
    )]
    public class SkinData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string skinId;
        [SerializeField] private string displayName;

        [SerializeField, TextArea(3, 6)]
        private string description;

        [Header("Visuals")]
        [SerializeField] private Sprite previewSprite;
        [SerializeField] private Sprite defaultSprite;

        [SerializeField]
        private RuntimeAnimatorController animatorController;

        public string SkinId => skinId;
        public string DisplayName => displayName;
        public string Description => description;

        public Sprite PreviewSprite => previewSprite;
        public Sprite DefaultSprite => defaultSprite;

        public RuntimeAnimatorController AnimatorController
            => animatorController;
    }
}
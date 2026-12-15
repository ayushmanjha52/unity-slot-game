using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Assets
{
    /// <summary>
    /// Assigns a sprite from <see cref="AssetLibrary"/> to an Image at runtime.
    /// Used on every UI element so scenes/prefabs stay valid whether or not the art pack is imported.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class SpriteBinder : MonoBehaviour
    {
        [SerializeField] private string assetName;
        [SerializeField] private Color placeholderColor = Color.gray;
        [SerializeField] private PlaceholderShape placeholderShape = PlaceholderShape.RoundedRect;
        [Tooltip("Optional label that is only shown when the real art is missing (real button art already contains text).")]
        [SerializeField] private GameObject placeholderOnlyLabel;

        public void Setup(string asset, Color color, PlaceholderShape shape, GameObject labelShownOnlyForPlaceholder = null)
        {
            assetName = asset;
            placeholderColor = color;
            placeholderShape = shape;
            placeholderOnlyLabel = labelShownOnlyForPlaceholder;
            Apply();
        }

        private void Awake() => Apply();

        public void Apply()
        {
            if (string.IsNullOrEmpty(assetName)) return;
            var image = GetComponent<Image>();
            image.sprite = AssetLibrary.Get(assetName, placeholderColor, placeholderShape);
            bool placeholder = AssetLibrary.IsPlaceholder(assetName);
            image.type = placeholder && placeholderShape == PlaceholderShape.RoundedRect ? Image.Type.Sliced : Image.Type.Simple;
            if (placeholderOnlyLabel != null) placeholderOnlyLabel.SetActive(placeholder);
        }
    }
}

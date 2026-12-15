using UnityEngine;
using UnityEngine.EventSystems;

namespace SlotGame.UI
{
    /// <summary>Squash-and-stretch on press so buttons feel tactile.</summary>
    public class ButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.92f;
        private Vector3 _target = Vector3.one;

        public void OnPointerDown(PointerEventData eventData) => _target = Vector3.one * pressedScale;
        public void OnPointerUp(PointerEventData eventData) => _target = Vector3.one;
        public void OnPointerExit(PointerEventData eventData) => _target = Vector3.one;

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, _target, 1f - Mathf.Exp(-25f * Time.unscaledDeltaTime));
        }
    }
}

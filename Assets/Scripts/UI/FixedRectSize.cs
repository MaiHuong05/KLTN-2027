using UnityEngine;

namespace CatKnight.UI
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class FixedRectSize : MonoBehaviour
    {
        [SerializeField, HideInInspector] private Vector2 lockedSize;
        [SerializeField, HideInInspector] private Vector3 lockedScale = Vector3.one;
        private RectTransform rectTransform;
        private DrivenRectTransformTracker tracker;

        private void Reset()
        {
            rectTransform = GetComponent<RectTransform>();
            lockedSize = rectTransform.sizeDelta;
            lockedScale = rectTransform.localScale;
        }

        private void OnEnable()
        {
            rectTransform = GetComponent<RectTransform>();
            tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDelta | DrivenTransformProperties.Scale);
            LateUpdate();
        }

        private void OnDisable() => tracker.Clear();

        private void LateUpdate()
        {
            if (rectTransform == null) return;
            if (rectTransform.sizeDelta != lockedSize) rectTransform.sizeDelta = lockedSize;
            if (rectTransform.localScale != lockedScale) rectTransform.localScale = lockedScale;
        }
    }
}

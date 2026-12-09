using UnityEngine;

namespace CatKnight.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;

        private void Awake() => rectTransform = GetComponent<RectTransform>();
        private void OnEnable() => Apply();
        private void Update()
        {
            if (lastSafeArea != Screen.safeArea || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height)
                Apply();
        }

        private void Apply()
        {
            if (rectTransform == null) return;
            var safeArea = Screen.safeArea;
            var size = new Vector2(Screen.width, Screen.height);
            if (size.x <= 0f || size.y <= 0f) return;
            rectTransform.anchorMin = new Vector2(safeArea.xMin / size.x, safeArea.yMin / size.y);
            rectTransform.anchorMax = new Vector2(safeArea.xMax / size.x, safeArea.yMax / size.y);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            lastSafeArea = safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        }
    }
}

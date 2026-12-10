using TMPro;
using UnityEngine;

namespace CatKnight.Loading
{
    public sealed class LoadingScreenController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float minimumSeconds = 2f;
        [SerializeField, TextArea(4, 10)] private string tipLines;
        [SerializeField] private TextMeshProUGUI tipLabel;

        public float MinimumSeconds => Mathf.Max(0f, minimumSeconds);
        public string CurrentTip => tipLabel == null ? string.Empty : tipLabel.text;

        private void Start()
        {
            if (tipLabel != null)
                tipLabel.text = LoadingTipSelector.SelectLine(tipLines, new System.Random());
        }
    }
}

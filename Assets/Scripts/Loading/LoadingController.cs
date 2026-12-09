using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CatKnight.Loading
{
    public sealed class LoadingController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup overlay;
        [SerializeField] private Text progressLabel;
        [SerializeField] private Image portalImage;
        [SerializeField] private Text tipHeading;
        [SerializeField] private Text tipLabel;
        [SerializeField] private Sprite[] frames = Array.Empty<Sprite>();
        [SerializeField] private LoadingTips tips;
        [SerializeField, Min(0.01f)] private float frameSeconds = 0.08f;

        private readonly System.Random random = new System.Random();
        private Coroutine animationRoutine;
        private string previousTip = string.Empty;

        public bool IsVisible => overlay != null && overlay.alpha > 0f;
        public string CurrentTip { get; private set; } = string.Empty;

        private void Awake() => Hide();
        private void OnDisable() => Hide();

        public void Show()
        {
            if (overlay == null || IsVisible) return;
            overlay.alpha = 1f;
            overlay.interactable = true;
            overlay.blocksRaycasts = true;
            SetProgress(0f);
            SelectTip();
            StartAnimation();
        }

        public void SetProgress(float value)
        {
            if (progressLabel == null) return;
            var percent = Mathf.Min(99, Mathf.FloorToInt(Mathf.Clamp01(value) * 100f));
            var label = percent <= 0 ? "Đang tải…" : $"Đang tải… {percent}%";
            if (progressLabel.text != label) progressLabel.text = label;
        }

        public void Hide()
        {
            StopAnimation();
            if (overlay == null) return;
            overlay.alpha = 0f;
            overlay.interactable = false;
            overlay.blocksRaycasts = false;
        }

        private void SelectTip()
        {
            CurrentTip = LoadingTipSelector.Select(tips == null ? null : tips.Tips, random, previousTip);
            previousTip = CurrentTip;
            if (tipHeading != null) tipHeading.gameObject.SetActive(!string.IsNullOrEmpty(CurrentTip));
            if (tipLabel != null)
            {
                tipLabel.gameObject.SetActive(!string.IsNullOrEmpty(CurrentTip));
                tipLabel.text = CurrentTip;
            }
        }

        private void StartAnimation()
        {
            StopAnimation();
            if (portalImage == null || frames == null || frames.Length == 0) return;
            animationRoutine = StartCoroutine(AnimateFrames());
        }

        private void StopAnimation()
        {
            if (animationRoutine == null) return;
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        private IEnumerator AnimateFrames()
        {
            var sequence = new LoadingFrameSequence(frames.Length);
            while (true)
            {
                var frameIndex = sequence.Next();
                if (frameIndex >= 0) portalImage.sprite = frames[frameIndex];
                yield return new WaitForSecondsRealtime(frameSeconds);
            }
        }
    }
}

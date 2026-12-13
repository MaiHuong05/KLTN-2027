using System.Collections.Generic;
using CatKnight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CatKnight.Story
{
    public sealed class StoryIntroController : MonoBehaviour
    {
        // Leave the last fifth of the page available to read the completed text.
        private const float RevealFraction = 0.8f;

        [SerializeField] private StoryIntroSlides slides;
        [SerializeField] private StoryIntroPage[] arr;
        [SerializeField, Tooltip("Tự chuyển trang khi hết time.")]
        private bool autoAdvance;
        [SerializeField] private AppServices servicesPrefab;
        [SerializeField] private Image storyImage;
        [SerializeField] private CanvasGroup imageCanvas;
        [SerializeField] private TMP_Text dialogueLabel;
        [SerializeField] private Button backButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button skipButton;
        // The shared scene generator still expects this field; StoryIntrov2 does not use it.
        [SerializeField, HideInInspector] private Button enterMapButton;
        [SerializeField, HideInInspector] private Text messageLabel;

        private StoryPlaybackState playback;
        private bool isConfigured;
        private bool isMapRequested;
        private bool holdCurrentPage;
        private int pageEntryFrame;
        private int dialogueCharacterCount;
        private float fadeDuration;
        private float fadeRemaining;

        public int SlideIndex => playback.PageIndex;
        public bool IsFading => fadeRemaining > 0f;
        public string LastMessage { get; private set; } = string.Empty;

        private void Start()
        {
            if (!isConfigured)
            {
                // An empty array explicitly means no pages. Null preserves older scenes.
                if (arr != null) Configure(arr, autoAdvance);
                else Configure(slides == null ? null : slides.CopyPages(), slides != null && slides.AutoAdvance);
            }
        }

        /// <summary>Replaces runtime pages without editing the asset or changing the Map 1 destination.</summary>
        public void Configure(IReadOnlyList<StoryIntroPage> pages, bool autoAdvance = false)
        {
            if (isMapRequested) return;
            isConfigured = true;
            ChangePage(new StoryPlaybackState(pages, autoAdvance, RevealFraction));
        }

        public void Back() => Navigate(playback.Previous());
        public void Next() => Navigate(playback.Next());
        public void Skip() => RequestMap();
        public void EnterMap() { if (playback.CanEnterMap) RequestMap(); }

        private void Navigate(StoryPlaybackState next)
        {
            if (!isActiveAndEnabled || isMapRequested || next.PageIndex == SlideIndex) return;
            ChangePage(next);
        }

        private void LateUpdate()
        {
            // UI events run first; never apply the old page's frame time after a manual change.
            if (!isConfigured || isMapRequested || holdCurrentPage || pageEntryFrame == Time.frameCount) return;
            AdvanceFade(Time.unscaledDeltaTime);
            var next = playback.Advance(Time.unscaledDeltaTime);
            if (next.PageIndex != SlideIndex)
            {
                ChangePage(next);
                BeginFade();
                return;
            }
            playback = next;
            RevealText();
        }

        private void ChangePage(StoryPlaybackState next)
        {
            playback = next;
            holdCurrentPage = false;
            pageEntryFrame = Time.frameCount;
            StopFade();
            var page = playback.CurrentPage;
            storyImage.sprite = page?.Image;
            storyImage.enabled = storyImage.sprite != null;
            UpdateBackgroundAspect();
            var overflowing = DisplayDialogue(page?.Dialogue ?? string.Empty);
            ShowMessage(PageMessage(page, overflowing));
            RefreshNavigation();
        }

        private void UpdateBackgroundAspect()
        {
            if (storyImage == null || storyImage.sprite == null) return;
            if (storyImage.TryGetComponent<AspectRatioFitter>(out var fitter))
                fitter.aspectRatio = storyImage.sprite.rect.width / storyImage.sprite.rect.height;
        }

        private bool DisplayDialogue(string dialogue)
        {
            if (dialogueLabel == null) return false;
            dialogueLabel.text = dialogue;
            dialogueLabel.maxVisibleCharacters = int.MaxValue;
            dialogueLabel.ForceMeshUpdate(true);
            dialogueCharacterCount = dialogueLabel.textInfo.characterCount;
            playback = playback.WithCharacterCount(dialogueCharacterCount);
            var overflowing = dialogueLabel.isTextOverflowing;
            RevealText();
            return overflowing;
        }

        private void ShowMessage(string message)
        {
            LastMessage = message;
            if (messageLabel != null) messageLabel.text = message;
            else if (!string.IsNullOrEmpty(message)) Debug.LogWarning(message, this);
        }

        private string PageMessage(StoryIntroPage page, bool overflowing)
        {
            if (!playback.HasPage) return "Chưa có trang cốt truyện.";
            if (page?.Image == null) return "Ảnh cốt truyện bị thiếu.";
            if (!page.HasValidDuration) return $"Thời lượng không hợp lệ; đang dùng {StoryIntroPage.DefaultDurationSeconds} giây.";
            if (overflowing) return "Nội dung quá dài; hãy tách thành nhiều trang.";
            if (string.IsNullOrWhiteSpace(page.Dialogue)) return "Trang chưa có nội dung khung chat.";
            return string.Empty;
        }

        private void RevealText()
        {
            if (dialogueLabel == null) return;
            var visible = playback.GetVisibleCharacterCount(dialogueCharacterCount);
            if (dialogueLabel.maxVisibleCharacters != visible) dialogueLabel.maxVisibleCharacters = visible;
        }

        private void BeginFade()
        {
            fadeDuration = slides != null && imageCanvas != null ? slides.FadeSeconds : 0f;
            if (fadeDuration <= 0f) return;
            fadeRemaining = fadeDuration;
            imageCanvas.alpha = 0f;
        }

        private void AdvanceFade(float delta)
        {
            if (!IsFading) return;
            fadeRemaining = Mathf.Max(0f, fadeRemaining - delta);
            imageCanvas.alpha = 1f - fadeRemaining / fadeDuration;
        }

        private void OnDisable() => StopFade();

        private void StopFade()
        {
            fadeRemaining = 0f;
            if (imageCanvas != null) imageCanvas.alpha = 1f;
        }

        private void RequestMap()
        {
            if (!isActiveAndEnabled || isMapRequested) return;
            StopFade();
            var mapScene = slides == null ? string.Empty : slides.MapScene;
            var services = AppServices.Instance;
            if (services == null && servicesPrefab != null && !string.IsNullOrWhiteSpace(mapScene))
                services = Instantiate(servicesPrefab);
            isMapRequested = true;
            var result = string.IsNullOrWhiteSpace(mapScene)
                ? new TransitionResult(false, false, "Map 1 chưa sẵn sàng.")
                : services == null
                    ? new TransitionResult(false, false, "Thiếu dịch vụ chuyển màn.")
                    : services.RequestScene(mapScene);
            isMapRequested = result.Started;
            holdCurrentPage = !result.Started;
            ShowMessage(result.Message);
            RefreshNavigation();
        }

        private void RefreshNavigation()
        {
            backButton.gameObject.SetActive(playback.HasPrevious);
            backButton.interactable = playback.HasPrevious && !isMapRequested;
            nextButton.interactable = playback.HasNext && !isMapRequested;
            skipButton.interactable = !isMapRequested;
        }
    }
}

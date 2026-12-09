using System.Collections;
using CatKnight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CatKnight.Story
{
    public sealed class StoryIntroController : MonoBehaviour
    {
        [SerializeField] private StoryIntroSlides slides;
        [SerializeField] private Image storyImage;
        [SerializeField] private CanvasGroup imageCanvas;
        [SerializeField] private Button backButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private Button enterMapButton;
        [SerializeField] private Text messageLabel;

        private StoryNavigationState navigation;
        private Coroutine fadeRoutine;
        public int SlideIndex => navigation.Index;
        public bool IsFading => fadeRoutine != null;

        private void Start()
        {
            navigation = new StoryNavigationState(slides == null ? 0 : slides.Count);
            DisplayCurrent();
            RefreshNavigation();
        }

        public void Back() => ChangeTo(navigation.Previous());
        public void Next() => ChangeTo(navigation.Next());
        public void Skip() => RequestMap();
        public void EnterMap() { if (navigation.EnterMapVisible && !IsFading) RequestMap(); }

        private void ChangeTo(StoryNavigationState next)
        {
            if (IsFading || next.Index == navigation.Index) return;
            var duration = slides.FadeSeconds;
            if (duration > 0f)
                fadeRoutine = StartCoroutine(FadeTo(next, duration));
            else
            {
                navigation = next;
                DisplayCurrent();
            }
            RefreshNavigation();
        }

        private IEnumerator FadeTo(StoryNavigationState next, float duration)
        {
            yield return Fade(1f, 0f, duration * 0.5f);
            navigation = next;
            DisplayCurrent();
            RefreshNavigation();
            yield return Fade(0f, 1f, duration * 0.5f);
            fadeRoutine = null;
            RefreshNavigation();
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                imageCanvas.alpha = Mathf.Lerp(from, to, elapsed / duration);
                yield return null;
            }
            imageCanvas.alpha = to;
        }

        private void OnDisable() => StopFade();

        private void StopFade()
        {
            if (!IsFading) return;
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
            imageCanvas.alpha = 1f;
            RefreshNavigation();
        }

        private void RequestMap()
        {
            StopFade();
            var mapScene = slides == null ? string.Empty : slides.MapScene;
            messageLabel.text = string.IsNullOrWhiteSpace(mapScene)
                ? "Map 1 chưa sẵn sàng."
                : AppServices.Instance == null
                    ? "Thiếu dịch vụ chuyển màn."
                    : AppServices.Instance.RequestScene(mapScene).Message;
        }

        private void DisplayCurrent()
        {
            var image = slides == null ? null : slides.GetImage(navigation.Index);
            storyImage.sprite = image;
            storyImage.enabled = image != null;
            messageLabel.text = slides == null || slides.Count == 0 ? "Chưa có ảnh cốt truyện."
                : image == null ? "Ảnh cốt truyện bị thiếu." : string.Empty;
        }

        private void RefreshNavigation()
        {
            backButton.gameObject.SetActive(navigation.BackVisible);
            backButton.interactable = navigation.BackVisible && !IsFading;
            nextButton.gameObject.SetActive(navigation.NextVisible);
            nextButton.interactable = navigation.NextInteractable && !IsFading;
            skipButton.interactable = navigation.SkipInteractable;
            enterMapButton.gameObject.SetActive(navigation.EnterMapVisible);
            enterMapButton.interactable = navigation.EnterMapVisible && !IsFading;
        }
    }
}

using System.Collections;
using System.Reflection;
using CatKnight.Core;
using CatKnight.Story;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CatKnight.Tests.PlayMode
{
    public sealed class StoryIntroPlaybackTests
    {
        private StoryIntroController controller;

        [UnitySetUp]
        public IEnumerator OpenStory()
        {
            if (AppServices.Instance != null) Object.Destroy(AppServices.Instance.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync("StoryIntro");
            yield return null;
            controller = Object.FindFirstObjectByType<StoryIntroController>();
            Assert.NotNull(controller);
        }

        [UnityTest]
        public IEnumerator SceneUsesDesignedV2WithSingleActiveController()
        {
            var root = GameObject.Find("StoryIntrov2");
            Assert.NotNull(root);
            Assert.AreEqual(root, controller.gameObject);
            Assert.AreEqual(1, Object.FindObjectsByType<StoryIntroController>(FindObjectsSortMode.None).Length);
            Assert.AreNotEqual(Vector3.zero, root.transform.localScale);
            Assert.AreEqual(root.transform.Find("background ").GetComponent<Image>(), Field<Image>("storyImage"));
            Assert.AreEqual(root.transform.Find("btn-skip").GetComponent<Button>(), Field<Button>("skipButton"));
            Assert.AreEqual(root.transform.Find("khung-chat/around-left").GetComponent<Button>(), Field<Button>("backButton"));
            Assert.AreEqual(root.transform.Find("khung-chat/around-right").GetComponent<Button>(), Field<Button>("nextButton"));
            Assert.AreEqual(root.transform.Find("khung-chat/Text (TMP)"), Field<Component>("dialogueLabel").transform);
            Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, root.GetComponent<CanvasScaler>().uiScaleMode);
            Assert.AreEqual(new Vector2(-418.33838f, -461f),
                ((RectTransform)root.transform.Find("khung-chat")).anchoredPosition);
            Assert.AreEqual(new Vector2(1103f, 450f),
                ((RectTransform)root.transform.Find("btn-skip")).anchoredPosition);
            var background = root.transform.Find("background ").GetComponent<Image>();
            var fitter = background.GetComponent<AspectRatioFitter>();
            Assert.NotNull(fitter, "Background cần phủ kín Canvas mà không kéo méo ảnh.");
            Assert.AreEqual(AspectRatioFitter.AspectMode.EnvelopeParent, fitter.aspectMode);
            Assert.AreEqual(1f, background.rectTransform.localScale.x, 0.001f);
            Assert.AreEqual(1f, background.rectTransform.localScale.y, 0.001f);
            Assert.AreEqual(1.7777778f, fitter.aspectRatio, 0.001f);
            Assert.IsNull(root.transform.Find("EnterMap"), "Nút cũ không thuộc giao diện StoryIntrov2.");
            Assert.IsNull(root.transform.Find("Back"));
            Assert.IsNull(root.transform.Find("Next"));
            Assert.IsNull(root.transform.Find("Message"));
            Assert.AreEqual(5, Field<StoryIntroPage[]>("arr").Length);
            Assert.AreEqual("sceen", Field<StoryIntroPage[]>("arr")[0].Background.texture.name);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BackgroundCoversCanvasWhenPageSpriteRatioChanges()
        {
            var texture = new Texture2D(64, 64);
            var sprite = Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            try
            {
                controller.Configure(new[] { new StoryIntroPage(sprite, "Trang vuông", 1f) });
                yield return null;
                Canvas.ForceUpdateCanvases();
                var background = Field<Image>("storyImage");
                var canvas = background.GetComponentInParent<Canvas>();
                var fitter = background.GetComponent<AspectRatioFitter>();
                Assert.AreEqual(1f, fitter.aspectRatio, 0.001f);
                var backgroundCorners = new Vector3[4];
                var canvasCorners = new Vector3[4];
                background.rectTransform.GetWorldCorners(backgroundCorners);
                ((RectTransform)canvas.transform).GetWorldCorners(canvasCorners);
                Assert.LessOrEqual(backgroundCorners[0].x, canvasCorners[0].x + 0.01f);
                Assert.LessOrEqual(backgroundCorners[0].y, canvasCorners[0].y + 0.01f);
                Assert.GreaterOrEqual(backgroundCorners[2].x, canvasCorners[2].x - 0.01f);
                Assert.GreaterOrEqual(backgroundCorners[2].y, canvasCorners[2].y - 0.01f);
            }
            finally
            {
                Object.Destroy(sprite);
                Object.Destroy(texture);
            }
        }

        [UnityTest]
        public IEnumerator ManualPagesTypeTextHoldAndNavigateImmediately()
        {
            var image = Field<Image>("storyImage").sprite;
            controller.Configure(new[]
            {
                new StoryIntroPage(image, "Trang đầu tiên\nDòng thứ hai", 0.25f),
                new StoryIntroPage(image, "Trang tiếp theo", 2f)
            });
            var text = Field<Component>("dialogueLabel");
            Assert.AreEqual(0, Visible(text));
            yield return new WaitForSecondsRealtime(0.35f);
            Assert.AreEqual(0, controller.SlideIndex);
            Assert.Greater(Visible(text), 0);
            var complete = Visible(text);
            controller.Next();
            Assert.AreEqual(1, controller.SlideIndex);
            Assert.AreEqual(0, Visible(text));
            controller.Back();
            Assert.AreEqual(0, controller.SlideIndex);
            Assert.AreEqual(0, Visible(text));
            yield return new WaitForSecondsRealtime(0.35f);
            Assert.AreEqual(complete, Visible(text));
            Assert.IsTrue(Field<Button>("skipButton").IsInteractable());
        }

        [UnityTest]
        public IEnumerator AutoAdvancesAndHoldsLastPageEvenWhenTimeScaleIsZero()
        {
            var original = Time.timeScale;
            try
            {
                Time.timeScale = 0f;
                var image = Field<Image>("storyImage").sprite;
                controller.Configure(new[]
                {
                    new StoryIntroPage(image, "Một", 0.1f),
                    new StoryIntroPage(image, "Hai", 0.1f)
                }, true);
                yield return new WaitForSecondsRealtime(0.4f);
                Assert.AreEqual(1, controller.SlideIndex);
                Assert.IsFalse(Field<Button>("nextButton").interactable);
                Assert.IsTrue(Field<Button>("skipButton").IsInteractable());
                Assert.Greater(Visible(Field<Component>("dialogueLabel")), 0);
            }
            finally { Time.timeScale = original; }
        }

        [UnityTest]
        public IEnumerator SkipCanRetryMissingMapAndDeduplicatesAcceptedRequests()
        {
            controller.Skip();
            controller.Skip();
            Assert.AreEqual("Map 1 chưa sẵn sàng.", controller.LastMessage);
            Assert.IsTrue(Field<Button>("skipButton").interactable);
            var originalSlides = Field<StoryIntroSlides>("slides");
            var runtimeSlides = Object.Instantiate(originalSlides);
            var services = AppServices.Instance;
            if (services == null)
            {
                var serviceObject = new GameObject("TestAppServices");
                services = serviceObject.AddComponent<AppServices>();
                yield return null;
            }
            var transitionField = typeof(AppServices).GetField("transitions", BindingFlags.Instance | BindingFlags.NonPublic);
            var originalTransitions = transitionField.GetValue(services);
            try
            {
                typeof(StoryIntroSlides).GetField("mapScene", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(runtimeSlides, "TestMap01");
                typeof(StoryIntroController).GetField("slides", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(controller, runtimeSlides);
                var loader = new FakeLoader();
                transitionField.SetValue(services, new SceneTransitionService(loader));
                Field<Button>("skipButton").onClick.Invoke();
                controller.Skip();
                Assert.AreEqual(1, loader.Calls);
                Assert.AreEqual("TestMap01", loader.Target);
            }
            finally
            {
                transitionField.SetValue(services, originalTransitions);
                typeof(StoryIntroController).GetField("slides", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(controller, originalSlides);
                Object.Destroy(runtimeSlides);
            }
            yield return null;
        }

        private T Field<T>(string name) => (T)typeof(StoryIntroController)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(controller);

        private static int Visible(Component text) => (int)text.GetType().GetProperty("maxVisibleCharacters").GetValue(text);

        private sealed class FakeLoader : ISceneLoader
        {
            public int Calls { get; private set; }
            public string Target { get; private set; }
            public bool IsAvailable(string sceneName) => sceneName == "TestMap01";
            public void Load(string sceneName) { Calls++; Target = sceneName; }
        }
    }
}

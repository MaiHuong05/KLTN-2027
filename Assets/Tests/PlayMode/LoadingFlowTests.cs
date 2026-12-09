using System.Collections;
using System.Reflection;
using CatKnight.Core;
using CatKnight.Loading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CatKnight.Tests.PlayMode
{
    public class LoadingFlowTests
    {
        [UnitySetUp]
        public IEnumerator OpenMenu()
        {
            Time.timeScale = 1f;
            if (AppServices.Instance != null) Object.Destroy(AppServices.Instance.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            if (AppServices.Instance != null) Object.Destroy(AppServices.Instance.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator PortalAnimatesDuringPauseAndTipStaysStableUntilHidden()
        {
            var view = Object.FindFirstObjectByType<LoadingController>();
            var config = ScriptableObject.CreateInstance<LoadingTips>();
            SetField(config, "tips", new[] { " ", "Mẫu A", "Mẫu A", "Mẫu B" });
            SetField(view, "tips", config);
            var portal = FindChild<Image>(view, "Portal");
            Assert.NotNull(portal, "Loading prefab needs a Portal image.");
            Time.timeScale = 0f;
            view.Show();
            var initial = portal.sprite;
            var tip = view.CurrentTip;
            Assert.That(tip, Is.EqualTo("Mẫu A").Or.EqualTo("Mẫu B"));
            Assert.AreEqual("loading_0", initial.name);
            var deadline = Time.realtimeSinceStartup + 2f;
            while (portal.sprite == initial && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreNotEqual(initial, portal.sprite);
            view.SetProgress(0.7f);
            view.Show();
            Assert.AreEqual(tip, view.CurrentTip, "Repeated Show while visible must not re-roll a tip.");
            view.Hide();
            Assert.IsFalse(view.IsVisible);
            view.Show();
            Assert.AreNotEqual(tip, view.CurrentTip);
            view.Hide();
            Object.Destroy(config);
        }

        [UnityTest]
        public IEnumerator EmptyTipsHideBothLabelsAndLoadingDoesNotClaimCompletion()
        {
            var view = Object.FindFirstObjectByType<LoadingController>();
            SetField(view, "tips", null);
            view.Show();
            view.SetProgress(1f);
            Assert.AreEqual(string.Empty, view.CurrentTip);
            Assert.IsFalse(FindChild<Text>(view, "TipHeading").gameObject.activeSelf);
            Assert.IsFalse(FindChild<Text>(view, "Tip").gameObject.activeSelf);
            StringAssert.DoesNotContain("100%", FindChild<Text>(view, "Progress").text);
            view.Hide();
            yield return null;
        }

        [UnityTest]
        public IEnumerator TransitionUsesDedicatedLoadingSceneBeforeStory()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded("Loading"));
            var result = AppServices.Instance.RequestScene("StoryIntro");
            Assert.IsTrue(result.Started);
            Assert.IsFalse(AppServices.Instance.RequestScene("StoryIntro").Started);
            var deadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "Loading" && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual("Loading", SceneManager.GetActiveScene().name);
            var screen = Object.FindFirstObjectByType<LoadingScreenController>();
            Assert.NotNull(screen);
            var animator = Object.FindFirstObjectByType<Animator>();
            var renderer = Object.FindFirstObjectByType<SpriteRenderer>();
            Assert.NotNull(animator);
            Assert.IsTrue(animator.runtimeAnimatorController != null);
            Assert.NotNull(renderer);
            Assert.IsTrue(renderer.sprite != null);
            Assert.GreaterOrEqual(screen.MinimumSeconds, 0f);
            while (SceneManager.GetActiveScene().name != "StoryIntro" && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual("StoryIntro", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1, Object.FindObjectsByType<AppServices>(FindObjectsSortMode.None).Length);
        }

        [UnityTest]
        public IEnumerator BootstrapEntersLoadingSceneBeforeMainMenu()
        {
            Object.Destroy(AppServices.Instance.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            var deadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "Loading" && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual("Loading", SceneManager.GetActiveScene().name);
            while (SceneManager.GetActiveScene().name != "MainMenu" && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1, Object.FindObjectsByType<AppServices>(FindObjectsSortMode.None).Length);
        }

        private static T FindChild<T>(Component root, string name) where T : Component
        {
            foreach (var component in root.GetComponentsInChildren<T>(true))
                if (component.name == name) return component;
            return null;
        }

        private static void SetField(object target, string field, object value)
        {
            var info = target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(info, field);
            info.SetValue(target, value);
        }
    }
}

using System.Collections;
using CatKnight.Core;
using CatKnight.Story;
using CatKnight.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

namespace CatKnight.Tests.PlayMode
{
    public class ScreenFlowTests
    {
        [UnitySetUp]
        public IEnumerator ResetServicesAndOpenMenu()
        {
            if (AppServices.Instance != null) Object.Destroy(AppServices.Instance.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        [UnityTest]
        public IEnumerator MenuSettingsAndExitPanelsRespondToButtons()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var menu = Object.FindFirstObjectByType<MainMenuController>();
            Assert.NotNull(menu);
            Assert.NotNull(Object.FindFirstObjectByType<InputSystemUIInputModule>());
            var controls = FindSceneObject("Controls").GetComponent<CanvasGroup>();
            var audio = FindSceneObject("AudioPanel");
            var exit = FindSceneObject("ConfirmExit");
            Assert.IsFalse(audio.activeSelf);
            Assert.IsFalse(exit.activeSelf);
            FindSceneObject("btn_setting").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(audio.activeSelf);
            Assert.IsFalse(controls.interactable);
            menu.CloseAudio();
            Assert.IsFalse(audio.activeSelf);
            FindSceneObject("btn_exit").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(exit.activeSelf);
            menu.CancelExit();
            Assert.IsFalse(exit.activeSelf);
            Assert.IsTrue(controls.interactable);
        }

        [UnityTest]
        public IEnumerator MenuStartLoadsStoryScene()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            var menuDeadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "MainMenu" && Time.realtimeSinceStartup < menuDeadline)
                yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            FindSceneObject("btn_play").GetComponent<Button>().onClick.Invoke();
            var deadline = Time.realtimeSinceStartup + 15f;
            while (SceneManager.GetActiveScene().name != "StoryIntro" && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.AreEqual("StoryIntro", SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator StoryButtonsWorkAndMissingMapDoesNotTriggerLoading()
        {
            yield return SceneManager.LoadSceneAsync("StoryIntro");
            yield return null;
            var controller = Object.FindFirstObjectByType<StoryIntroController>();
            Assert.NotNull(controller);
            var frame = GameObject.Find("StoryFrame");
            Assert.AreEqual(16f / 9f, frame.GetComponent<AspectRatioFitter>().aspectRatio, 0.001f);
            var image = GameObject.Find("StoryImage").GetComponent<Image>();
            Assert.IsTrue(image.preserveAspect);
            Assert.IsNotNull(image.sprite, "StoryIntro must display the configured first slide.");
            Assert.AreNotEqual(Vector3.zero, GameObject.Find("StoryIntro").transform.localScale);
            Assert.AreNotEqual(Vector3.zero, AppServices.Instance.transform.localScale);
            Assert.AreEqual("sceen", image.sprite.texture.name);
            Assert.IsFalse(FindSceneObject("Back").activeSelf);
            Assert.IsTrue(FindSceneObject("Skip").GetComponent<Button>().interactable);
            controller.Skip();
            Assert.AreEqual("StoryIntro", SceneManager.GetActiveScene().name);
            Assert.IsFalse(Object.FindFirstObjectByType<CatKnight.Loading.LoadingController>().IsVisible);
            Assert.AreEqual("Map 1 chưa sẵn sàng.", FindSceneObject("Message").GetComponent<Text>().text);
        }

        private static GameObject FindSceneObject(string name)
        {
            foreach (var transform in Resources.FindObjectsOfTypeAll<Transform>())
                if (transform.name == name && transform.gameObject.scene.IsValid()) return transform.gameObject;
            Assert.Fail($"Không tìm thấy GameObject '{name}'.");
            return null;
        }
    }
}

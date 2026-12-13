using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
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
            FindSceneObject("close-v2").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(audio.activeSelf);
            FindSceneObject("btn_exit").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(exit.activeSelf);
            menu.CancelExit();
            Assert.IsFalse(exit.activeSelf);
            Assert.IsTrue(controls.interactable);
        }

        [UnityTest]
        public IEnumerator AudioButtonsToggleIndependentlyAndKeepTheirIconsWhenReopened()
        {
            var settingsButton = FindSceneObject("btn_setting").GetComponent<Button>();
            settingsButton.onClick.Invoke();
            yield return null;
            var audioBox = FindSceneObject("AudioPanel").transform.Find("AudioBox");
            var music = audioBox.Find("music-check/icon").GetComponent<Button>();
            var sound = audioBox.Find("sound-check/icon").GetComponent<Button>();
            Assert.IsNotNull(music, "Nhạc nền phải bấm được.");
            Assert.IsNotNull(sound, "Âm thanh phải bấm được.");

            AssertAudioIcon(music, "btn_music-on");
            AssertAudioIcon(sound, "btn_sound-on");
            Canvas.ForceUpdateCanvases();
            var hits = new List<RaycastResult>();
            var pointer = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, music.transform.position) };
            EventSystem.current.RaycastAll(pointer, hits);
            Assert.AreEqual(music.gameObject, hits[0].gameObject, "Music icon phải nhận click thực.");
            hits.Clear();
            pointer.position = RectTransformUtility.WorldToScreenPoint(null, sound.transform.position);
            EventSystem.current.RaycastAll(pointer, hits);
            Assert.AreEqual(sound.gameObject, hits[0].gameObject, "Sound icon phải nhận click thực.");
            music.onClick.Invoke();
            var musicSource = AppServices.Instance.transform.Find("Music").GetComponent<AudioSource>();
            var sfxSource = AppServices.Instance.transform.Find("SFX").GetComponent<AudioSource>();
            Assert.IsTrue(musicSource.mute);
            Assert.IsFalse(sfxSource.mute);
            AssertAudioIcon(music, "btn_music-off");
            AssertAudioIcon(sound, "btn_sound-on");
            sound.onClick.Invoke();
            Assert.IsTrue(sfxSource.mute);
            Assert.IsTrue(musicSource.mute);
            AssertAudioIcon(sound, "btn_sound-off");

            audioBox.Find("close-v2").GetComponent<Button>().onClick.Invoke();
            settingsButton.onClick.Invoke();
            AssertAudioIcon(music, "btn_music-off");
            AssertAudioIcon(sound, "btn_sound-off");
            music.onClick.Invoke();
            AssertAudioIcon(sound, "btn_sound-off");
            sound.onClick.Invoke();
            Assert.IsFalse(musicSource.mute);
            Assert.IsFalse(sfxSource.mute);
            Assert.AreEqual(0.7f, musicSource.volume, 0.001f);
            Assert.AreEqual(0.8f, sfxSource.volume, 0.001f);
            AssertAudioIcon(music, "btn_music-on");
            AssertAudioIcon(sound, "btn_sound-on");
            yield return null;
        }

        [UnityTest]
        public IEnumerator AudioBoxKeepsDesignedSizeAndScale()
        {
            FindSceneObject("btn_setting").GetComponent<Button>().onClick.Invoke();
            var box = FindSceneObject("AudioPanel").transform.Find("AudioBox").GetComponent<RectTransform>();
            var size = box.sizeDelta;
            var scale = box.localScale;
            Assert.IsNull(box.Find("Close"), "Chỉ giữ nút close-v2.");
            box.sizeDelta = size * 0.5f;
            box.localScale = scale * 0.5f;
            yield return null;
            yield return null;
            Assert.AreEqual(size, box.sizeDelta);
            Assert.AreEqual(scale, box.localScale);
        }

        private static void AssertAudioIcon(Button button, string textureName)
        {
            Assert.IsTrue(button.IsInteractable());
            Assert.AreEqual(textureName, button.image.sprite.texture.name);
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
            var root = GameObject.Find("StoryIntrov2");
            Assert.NotNull(root);
            Assert.AreNotEqual(Vector3.zero, root.transform.localScale);
            var image = root.transform.Find("background ").GetComponent<Image>();
            Assert.IsTrue(image.preserveAspect);
            Assert.IsNotNull(image.sprite, "StoryIntro must display the configured first slide.");
            Assert.AreEqual("sceen", image.sprite.texture.name);
            Assert.IsFalse(root.transform.Find("khung-chat/around-left").gameObject.activeSelf);
            var skip = root.transform.Find("btn-skip").GetComponent<Button>();
            Assert.IsTrue(skip.interactable);
            skip.onClick.Invoke();
            yield return null;
            Assert.AreEqual("StoryIntro", SceneManager.GetActiveScene().name);
            var loading = Object.FindFirstObjectByType<CatKnight.Loading.LoadingController>();
            Assert.IsFalse(loading != null && loading.IsVisible);
            Assert.AreEqual("Map 1 chưa sẵn sàng.", controller.LastMessage);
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

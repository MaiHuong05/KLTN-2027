using System;
using System.Collections.Generic;
using CatKnight.Audio;
using CatKnight.Core;
using CatKnight.Loading;
using CatKnight.Story;
using CatKnight.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace CatKnight.Editor
{
    public static class ScreenSetup
    {
        private const string MenuScene = "Assets/Scenes/MainMenu.unity";
        private const string StoryScene = "Assets/Scenes/StoryIntro.unity";
        private const string SlidesPath = "Assets/Data/Story/StoryIntroSlides.asset";
        private const string InputPath = "Assets/Scenes/InputSystem_Actions.inputactions";
        private const string Prefabs = "Assets/Prefabs/UI/";
        private static readonly Color Plum = new Color(0.12f, 0.07f, 0.15f, 1f);
        private static readonly Color PanelColor = new Color(0.19f, 0.12f, 0.20f, 1f);
        private static readonly Color Gold = new Color(0.75f, 0.59f, 0.33f, 1f);
        private static readonly Color Cream = new Color(0.96f, 0.89f, 0.73f, 1f);
        private static Font font;

        [MenuItem("Cat Knight/Build Screens")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) throw new InvalidOperationException("LegacyRuntime.ttf unavailable.");
            var actions = RequiredAsset<InputActionAsset>(InputPath);
            if (actions.FindActionMap("UI") == null) throw new InvalidOperationException("UI action map missing.");
            EnsureFolder("Assets/Data/Story");
            EnsureFolder("Assets/Prefabs/UI");
            ValidateExistingDependencies();
            CreateSlides();
            AssetDatabase.SaveAssets();
            var audio = CreateAudioPanel();
            var exit = CreateExitPanel();
            var loading = CreateLoading();
            var services = CreateServices(loading);
            if (!AssetExists(MenuScene)) BuildMenuScene(actions, audio, exit, services);
            if (!AssetExists(StoryScene)) BuildStoryScene(actions, RequiredAsset<StoryIntroSlides>(SlidesPath), services);
            RepairMissingSlideReference();
            RegisterScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.LogWarning("Cat Knight: provisional UI created. Map scene, mixer groups and audio clips remain unassigned. Verify slide order and Vietnamese font.");
        }

        [MenuItem("Cat Knight/Create Audio Mixer (Unity Editor)")]
        public static void CreateAudioMixer()
        {
            // Use Unity's supported menu, not internal AudioMixerController reflection.
            // Unity opens its own naming workflow; the author creates Music/SFX groups.
            if (Application.isBatchMode) throw new InvalidOperationException("Create the mixer interactively in Unity, then assign its Music/SFX groups.");
            if (!EditorApplication.ExecuteMenuItem("Assets/Create/Audio Mixer"))
                Debug.LogWarning("Unity Audio Mixer creation menu unavailable. Create a mixer in the Audio Mixer window.");
        }

        private static void ValidateExistingDependencies()
        {
            if (!AssetExists(MenuScene)) return;
            foreach (var name in new[] { "AudioPanel", "ConfirmExit", "Loading", "AppServices" })
                if (!AssetExists(Prefabs + name + ".prefab"))
                    throw new InvalidOperationException("Prefab missing: " + name + ". Restore its .meta and prefab before rebuilding screens.");
        }

        private static void RepairMissingSlideReference()
        {
            var scene = EditorSceneManager.OpenScene(StoryScene, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var controller in root.GetComponentsInChildren<StoryIntroController>(true))
                {
                    var serialized = new SerializedObject(controller);
                    if (serialized.FindProperty("slides").objectReferenceValue != null) continue;
                    Assign(controller, "slides", RequiredAsset<StoryIntroSlides>(SlidesPath));
                    EditorSceneManager.MarkSceneDirty(scene);
                }
            }
            EditorSceneManager.SaveScene(scene);
        }

        private static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var parent = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = parent + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(parent, parts[i]);
                parent = next;
            }
        }

        private static bool AssetExists(string path) => AssetDatabase.LoadMainAssetAtPath(path) != null || System.IO.File.Exists(path);

        private static T RequiredAsset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new InvalidOperationException("Missing or incompatible asset: " + path);
            return asset;
        }

        private static StoryIntroSlides CreateSlides()
        {
            if (AssetExists(SlidesPath)) return RequiredAsset<StoryIntroSlides>(SlidesPath);
            var slides = ScriptableObject.CreateInstance<StoryIntroSlides>();
            var serialized = new SerializedObject(slides);
            var images = serialized.FindProperty("images");
            // Explicit provisional selection; author owns final Inspector order.
            var paths = new[] { "sceen.jpg", "sceen1.jpg", "sceen2.jpg", "sceen4.jpg", "sceen5.jpg" };
            images.arraySize = paths.Length;
            for (var i = 0; i < paths.Length; i++)
            {
                var path = "Assets/Sprites/map-01-story/" + paths[i];
                Sprite sprite = null;
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                    if (asset is Sprite candidate) { sprite = candidate; break; }
                if (sprite == null) Debug.LogWarning("Story sprite missing at " + path);
                images.GetArrayElementAtIndex(i).objectReferenceValue = sprite;
            }
            serialized.FindProperty("fadeSeconds").floatValue = 0.3f;
            serialized.FindProperty("mapScene").stringValue = "";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(slides, SlidesPath);
            return slides;
        }

        private static GameObject SavePrefab(GameObject root, string name)
        {
            var saved = PrefabUtility.SaveAsPrefabAsset(root, Prefabs + name + ".prefab");
            Object.DestroyImmediate(root);
            if (saved == null) throw new InvalidOperationException("Failed to save " + name);
            return saved;
        }

        private static GameObject CreateAudioPanel()
        {
            var path = Prefabs + "AudioPanel.prefab";
            if (AssetExists(path)) return RequiredAsset<GameObject>(path);
            var root = Panel("AudioPanel", null, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.8f));
            var box = Panel("AudioBox", root, new Vector2(0.27f, 0.16f), new Vector2(0.73f, 0.84f), PanelColor);
            Label("Title", box, "ÂM THANH", new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.96f), 42);
            var toggle = CreateToggle(box);
            Label("MusicLabel", box, "Nhạc", new Vector2(0.12f, 0.54f), new Vector2(0.35f, 0.64f), 28);
            var music = CreateSlider("Music", box, new Vector2(0.38f, 0.54f), new Vector2(0.88f, 0.64f));
            Label("SfxLabel", box, "Hiệu ứng", new Vector2(0.12f, 0.4f), new Vector2(0.35f, 0.5f), 28);
            var sfx = CreateSlider("SFX", box, new Vector2(0.38f, 0.4f), new Vector2(0.88f, 0.5f));
            var controller = root.gameObject.AddComponent<AudioPanelController>();
            Assign(controller, "muteToggle", toggle, "musicSlider", music, "sfxSlider", sfx);
            UnityEventTools.AddPersistentListener(toggle.onValueChanged, controller.SetMuted);
            UnityEventTools.AddPersistentListener(music.onValueChanged, controller.SetMusicVolume);
            UnityEventTools.AddPersistentListener(sfx.onValueChanged, controller.SetSfxVolume);
            CreateButton("Close", box, "ĐÓNG", new Vector2(0.3f, 0.12f), new Vector2(0.7f, 0.28f));
            return SavePrefab(root.gameObject, "AudioPanel");
        }

        private static GameObject CreateExitPanel()
        {
            var path = Prefabs + "ConfirmExit.prefab";
            if (AssetExists(path)) return RequiredAsset<GameObject>(path);
            var root = Panel("ConfirmExit", null, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.8f));
            var box = Panel("ExitBox", root, new Vector2(0.27f, 0.28f), new Vector2(0.73f, 0.72f), PanelColor);
            Label("Title", box, "Bạn muốn thoát trò chơi?", new Vector2(0.08f, 0.55f), new Vector2(0.92f, 0.85f), 36);
            CreateButton("Cancel", box, "HỦY", new Vector2(0.1f, 0.18f), new Vector2(0.45f, 0.4f));
            CreateButton("Confirm", box, "THOÁT", new Vector2(0.55f, 0.18f), new Vector2(0.9f, 0.4f));
            return SavePrefab(root.gameObject, "ConfirmExit");
        }

        private static GameObject CreateLoading()
        {
            var path = Prefabs + "Loading.prefab";
            if (AssetExists(path)) return RequiredAsset<GameObject>(path);
            var root = Rect("Loading", null, Vector2.zero, Vector2.one).gameObject;
            var overlay = Panel("Overlay", root.transform, Vector2.zero, Vector2.one, new Color(0.08f, 0.04f, 0.1f, 0.98f));
            var group = overlay.gameObject.AddComponent<CanvasGroup>();
            var label = Label("Progress", overlay, "Đang tải…", new Vector2(0.25f, 0.42f), new Vector2(0.75f, 0.58f), 40);
            var controller = root.AddComponent<LoadingController>();
            Assign(controller, "overlay", group, "progressLabel", label);
            return SavePrefab(root, "Loading");
        }

        private static GameObject CreateServices(GameObject loadingPrefab)
        {
            var path = Prefabs + "AppServices.prefab";
            if (AssetExists(path)) return RequiredAsset<GameObject>(path);
            var root = NewCanvas("AppServices");
            root.GetComponent<Canvas>().sortingOrder = 1000;
            root.AddComponent<AudioListener>();
            var musicObject = new GameObject("Music");
            musicObject.transform.SetParent(root.transform, false);
            var music = musicObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            var sfxObject = new GameObject("SFX");
            sfxObject.transform.SetParent(root.transform, false);
            var sfx = sfxObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            var audio = root.AddComponent<AudioSettingsService>();
            Assign(audio, "musicSource", music, "sfxSource", sfx);
            // Loading is now a dedicated scene; the scene loader does not need a persistent overlay.
            var loader = root.AddComponent<UnitySceneLoader>();
            var services = root.AddComponent<AppServices>();
            Assign(services, "audioSettings", audio, "sceneLoader", loader);
            return SavePrefab(root, "AppServices");
        }

        private static void BuildMenuScene(InputActionAsset actions, GameObject audioPrefab, GameObject exitPrefab, GameObject servicesPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PrefabUtility.InstantiatePrefab(servicesPrefab);
            CreateEventSystem(actions);
            var safe = CanvasRoot("MainMenu");
            var controls = Rect("Controls", safe, Vector2.zero, Vector2.one);
            var controlsGroup = controls.gameObject.AddComponent<CanvasGroup>();
            Label("Logo", controls, "CAT KNIGHT", new Vector2(0.07f, 0.72f), new Vector2(0.50f, 0.90f), 64);
            var start = CreateButton("Start", controls, "BẮT ĐẦU GAME", new Vector2(0.10f, 0.55f), new Vector2(0.43f, 0.65f));
            var settings = CreateButton("Settings", controls, "CÀI ĐẶT", new Vector2(0.10f, 0.40f), new Vector2(0.43f, 0.50f));
            var exit = CreateButton("Exit", controls, "THOÁT", new Vector2(0.10f, 0.25f), new Vector2(0.43f, 0.35f));
            var shortcut = CreateButton("Audio", controls, "ÂM THANH", new Vector2(0.78f, 0.85f), new Vector2(0.97f, 0.95f));
            var message = Label("Message", controls, "", new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.16f), 28);
            var audioPanel = (GameObject)PrefabUtility.InstantiatePrefab(audioPrefab, safe);
            var exitPanel = (GameObject)PrefabUtility.InstantiatePrefab(exitPrefab, safe);
            var controller = safe.gameObject.AddComponent<MainMenuController>();
            Assign(controller, "audioPanel", audioPanel.GetComponent<AudioPanelController>(), "exitPanel", exitPanel, "menuControls", controlsGroup, "messageLabel", message);
            UnityEventTools.AddPersistentListener(start.onClick, controller.StartStory);
            UnityEventTools.AddPersistentListener(settings.onClick, controller.OpenAudio);
            UnityEventTools.AddPersistentListener(shortcut.onClick, controller.OpenAudio);
            UnityEventTools.AddPersistentListener(exit.onClick, controller.OpenExit);
            UnityEventTools.AddPersistentListener(ChildButton(audioPanel, "AudioBox/Close").onClick, controller.CloseAudio);
            UnityEventTools.AddPersistentListener(ChildButton(exitPanel, "ExitBox/Cancel").onClick, controller.CancelExit);
            UnityEventTools.AddPersistentListener(ChildButton(exitPanel, "ExitBox/Confirm").onClick, controller.ConfirmExit);
            audioPanel.SetActive(false);
            exitPanel.SetActive(false);
            if (!EditorSceneManager.SaveScene(scene, MenuScene)) throw new InvalidOperationException("Could not save MainMenu.");
        }

        private static void BuildStoryScene(InputActionAsset actions, StoryIntroSlides slides, GameObject servicesPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PrefabUtility.InstantiatePrefab(servicesPrefab);

            slides = RequiredAsset<StoryIntroSlides>(SlidesPath);
            CreateEventSystem(actions);
            var safe = CanvasRoot("StoryIntro");
            var viewport = Rect("StoryViewport", safe, new Vector2(0.04f, 0.22f), new Vector2(0.96f, 0.96f));
            var frame = Panel("StoryFrame", viewport, Vector2.zero, Vector2.one, Color.black);
            var aspect = frame.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = 16f / 9f;
            var image = Panel("StoryImage", frame, Vector2.zero, Vector2.one, Color.white).GetComponent<Image>();
            image.preserveAspect = true;
            var imageCanvas = image.gameObject.AddComponent<CanvasGroup>();
            var back = CreateButton("Back", safe, "QUAY LẠI", new Vector2(0.03f, 0.025f), new Vector2(0.24f, 0.12f));
            var next = CreateButton("Next", safe, "TIẾP TỤC", new Vector2(0.27f, 0.025f), new Vector2(0.48f, 0.12f));
            var skip = CreateButton("Skip", safe, "BỎ QUA", new Vector2(0.52f, 0.025f), new Vector2(0.73f, 0.12f));
            var enter = CreateButton("EnterMap", safe, "VÀO MAP 1", new Vector2(0.76f, 0.025f), new Vector2(0.97f, 0.12f));
            var message = Label("Message", safe, "", new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.20f), 25);
            var controller = safe.gameObject.AddComponent<StoryIntroController>();
            Assign(controller, "slides", slides, "storyImage", image, "imageCanvas", imageCanvas,
                "backButton", back, "nextButton", next, "skipButton", skip, "enterMapButton", enter, "messageLabel", message);
            UnityEventTools.AddPersistentListener(back.onClick, controller.Back);
            UnityEventTools.AddPersistentListener(next.onClick, controller.Next);
            UnityEventTools.AddPersistentListener(skip.onClick, controller.Skip);
            UnityEventTools.AddPersistentListener(enter.onClick, controller.EnterMap);
            if (!EditorSceneManager.SaveScene(scene, StoryScene)) throw new InvalidOperationException("Could not save StoryIntro.");
        }

        private static void CreateEventSystem(InputActionAsset asset)
        {
            var root = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var module = root.GetComponent<InputSystemUIInputModule>();
            module.actionsAsset = asset;
            module.point = ActionReference(asset, "Point");
            module.leftClick = ActionReference(asset, "Click");
            module.rightClick = ActionReference(asset, "RightClick");
            module.middleClick = ActionReference(asset, "MiddleClick");
            module.scrollWheel = ActionReference(asset, "ScrollWheel");
            module.move = ActionReference(asset, "Navigate");
            module.submit = ActionReference(asset, "Submit");
            module.cancel = ActionReference(asset, "Cancel");
            module.trackedDevicePosition = ActionReference(asset, "TrackedDevicePosition");
            module.trackedDeviceOrientation = ActionReference(asset, "TrackedDeviceOrientation");
        }

        private static InputActionReference ActionReference(InputActionAsset asset, string name)
        {
            var action = asset.FindAction("UI/" + name, true);
            foreach (var item in AssetDatabase.LoadAllAssetsAtPath(InputPath))
                if (item is InputActionReference reference && reference.action == action) return reference;
            throw new InvalidOperationException("Imported UI action reference missing: " + name);
        }

        private static GameObject NewCanvas(string name)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return root;
        }

        private static RectTransform CanvasRoot(string name)
        {
            var root = NewCanvas(name);
            Panel("Background", root.transform, Vector2.zero, Vector2.one, Plum);
            var safe = Rect("SafeArea", root.transform, Vector2.zero, Vector2.one);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            return safe;
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var root = new GameObject(name, typeof(RectTransform));
            var rect = root.GetComponent<RectTransform>();
            if (parent != null) rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static RectTransform Panel(string name, Transform parent, Vector2 min, Vector2 max, Color color)
        {
            var rect = Rect(name, parent, min, max);
            rect.gameObject.AddComponent<Image>().color = color;
            return rect;
        }

        private static Text Label(string name, Transform parent, string value, Vector2 min, Vector2 max, int size)
        {
            var text = Rect(name, parent, min, max).gameObject.AddComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 14;
            text.resizeTextMaxSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Cream;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(string name, Transform parent, string title, Vector2 min, Vector2 max)
        {
            var outer = Panel(name, parent, min, max, Gold);
            var inner = Panel("Face", outer, Vector2.zero, Vector2.one, PanelColor);
            inner.offsetMin = new Vector2(3f, 3f);
            inner.offsetMax = new Vector2(-3f, -3f);
            var button = outer.gameObject.AddComponent<Button>();
            button.targetGraphic = inner.GetComponent<Image>();
            var colors = button.colors;
            colors.highlightedColor = new Color(1f, 0.9f, 0.7f);
            colors.pressedColor = Gold;
            colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.65f);
            button.colors = colors;
            Label("Label", inner, title, Vector2.zero, Vector2.one, 30);
            return button;
        }

        private static Toggle CreateToggle(Transform parent)
        {
            var root = Rect("Mute", parent, new Vector2(0.12f, 0.66f), new Vector2(0.88f, 0.78f));
            var box = Panel("Box", root, new Vector2(0f, 0.15f), new Vector2(0.15f, 0.85f), Gold);
            var check = Panel("Check", box, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), PanelColor).GetComponent<Image>();
            Label("Label", root, "Tắt âm", new Vector2(0.18f, 0f), Vector2.one, 28);
            var toggle = root.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = box.GetComponent<Image>();
            toggle.graphic = check;
            return toggle;
        }

        private static Slider CreateSlider(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var root = Rect(name, parent, min, max);
            Panel("Track", root, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Gold);
            var fillArea = Rect("Fill Area", root, new Vector2(0f, 0.25f), new Vector2(1f, 0.75f));
            var fill = Panel("Fill", fillArea, Vector2.zero, Vector2.one, Cream);
            var handleArea = Rect("Handle Area", root, Vector2.zero, Vector2.one);
            handleArea.offsetMin = new Vector2(14f, 0f);
            handleArea.offsetMax = new Vector2(-14f, 0f);
            var handle = Panel("Handle", handleArea, new Vector2(0f, 0.05f), new Vector2(0f, 0.95f), Cream);
            handle.sizeDelta = new Vector2(28f, 0f);
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.value = 0.7f;
            return slider;
        }

        private static Button ChildButton(GameObject parent, string path)
        {
            var child = parent.transform.Find(path);
            var button = child == null ? null : child.GetComponent<Button>();
            if (button == null) throw new InvalidOperationException("Prefab button missing: " + path);
            return button;
        }

        private static void Assign(Object target, params object[] fields)
        {
            if (target == null) throw new InvalidOperationException("Missing component during setup.");
            var serialized = new SerializedObject(target);
            for (var i = 0; i < fields.Length; i += 2)
            {
                var property = serialized.FindProperty((string)fields[i]);
                if (property == null) throw new InvalidOperationException("Missing serialized field " + fields[i]);
                property.objectReferenceValue = (Object)fields[i + 1];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void RegisterScenes()
        {
            var existing = EditorBuildSettings.scenes;
            var result = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MenuScene, true) };
            var hasStory = false;
            foreach (var entry in existing)
            {
                if (string.Equals(entry.path, MenuScene, StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(entry.path, StoryScene, StringComparison.OrdinalIgnoreCase))
                {
                    hasStory = true;
                    result.Add(new EditorBuildSettingsScene(StoryScene, true));
                }
                else result.Add(entry);
            }
            if (!hasStory) result.Add(new EditorBuildSettingsScene(StoryScene, true));
            EditorBuildSettings.scenes = result.ToArray();
        }
    }
}

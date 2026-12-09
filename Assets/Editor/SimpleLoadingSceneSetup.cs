using System;
using System.Collections.Generic;
using CatKnight.Loading;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CatKnight.Editor
{
    public static class SimpleLoadingSceneSetup
    {
        private const string LoadingScene = "Assets/Scenes/Loading.unity";
        private const string ControllerPath = "Assets/Sprites/loading/loading_0.controller";
        private const string FirstSpritePath = "Assets/Sprites/loading/loading.png";

        [MenuItem("Cat Knight/Create Simple Loading Scene")]
        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingScene) != null)
            {
                EditorBuildSettings.scenes = RegisterLoading(EditorBuildSettings.scenes);
                Debug.Log("Loading.unity đã có; không ghi đè phần bạn chỉnh trong scene.");
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            var sprite = FindFirstSprite();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (controller == null || sprite == null || font == null)
                throw new InvalidOperationException("Thiếu animation controller, sprite loading hoặc font Unity.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera));
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.tag = "MainCamera";
            camera.GetComponent<Camera>().orthographic = true;
            camera.GetComponent<Camera>().backgroundColor = Color.black;
            camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;

            var screen = new GameObject("LoadingScreen").AddComponent<LoadingScreenController>();
            var visual = new GameObject("LoadingAnimation", typeof(SpriteRenderer), typeof(Animator));
            visual.transform.SetParent(screen.transform, false);
            visual.GetComponent<SpriteRenderer>().sprite = sprite;
            visual.GetComponent<Animator>().runtimeAnimatorController = controller;
            visual.GetComponent<Animator>().updateMode = AnimatorUpdateMode.UnscaledTime;
            visual.transform.localScale = Vector3.one * 0.65f;
            visual.transform.position = new Vector3(0f, 1.1f, 0f);

            var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            AddText(canvas.transform, "LoadingText", "Đang tải...", font, 42, 0.25f, 0.25f, 0.75f, 0.36f);
            var tip = AddText(canvas.transform, "RandomTip", "", font, 30, 0.15f, 0.08f, 0.85f, 0.23f);

            var serialized = new SerializedObject(screen);
            serialized.FindProperty("tipLabel").objectReferenceValue = tip;
            serialized.FindProperty("tipLines").stringValue = "Mẫu: Thay dòng này trong LoadingScreen.\nMẫu: Mỗi lần tải sẽ lấy ngẫu nhiên một dòng.\nMẫu: Thời gian chờ chỉnh bằng Minimum Seconds.";
            serialized.FindProperty("minimumSeconds").floatValue = 2f;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            if (!EditorSceneManager.SaveScene(scene, LoadingScene)) throw new InvalidOperationException("Không lưu được Loading.unity.");
            EditorBuildSettings.scenes = RegisterLoading(EditorBuildSettings.scenes);
            AssetDatabase.SaveAssets();
        }

        private static EditorBuildSettingsScene[] RegisterLoading(EditorBuildSettingsScene[] existing)
        {
            var result = new List<EditorBuildSettingsScene>();
            var inserted = false;
            foreach (var entry in existing)
            {
                if (string.Equals(entry.path, LoadingScene, StringComparison.OrdinalIgnoreCase)) continue;
                result.Add(entry);
                if (!inserted && entry.path.EndsWith("Bootstrap.unity", StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(new EditorBuildSettingsScene(LoadingScene, true));
                    inserted = true;
                }
            }
            if (!inserted) result.Insert(0, new EditorBuildSettingsScene(LoadingScene, true));
            return result.ToArray();
        }

        private static Sprite FindFirstSprite()
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(FirstSpritePath))
                if (asset is Sprite sprite && sprite.name == "loading_0") return sprite;
            return null;
        }

        private static Text AddText(Transform parent, string name, string value, Font font, int fontSize,
            float left, float bottom, float right, float top)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var text = root.GetComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 16;
            text.resizeTextMaxSize = fontSize;
            return text;
        }
    }
}

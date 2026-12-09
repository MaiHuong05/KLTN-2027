using System;
using System.Collections.Generic;
using CatKnight.Core;
using CatKnight.Loading;
using CatKnight.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CatKnight.Editor
{
    public static class LoadingSetup
    {
        internal const string BootstrapScene = "Assets/Scenes/Bootstrap.unity";
        private const string MenuScene = "Assets/Scenes/MainMenu.unity";
        private const string AppServicesPath = "Assets/Prefabs/UI/AppServices.prefab";
        private const string LoadingPath = "Assets/Prefabs/UI/Loading.prefab";
        private const string TipsPath = "Assets/Data/Loading/LoadingTips.asset";
        private const string SpriteSheetPath = "Assets/Sprites/loading/loading.png";
        private static readonly Color Ice = new Color32(156, 205, 255, 255);
        private static readonly Color Snow = new Color32(225, 237, 255, 255);

        [MenuItem("Cat Knight/Build Loading Preview")]
        public static void Build()
        {
            var services = AssetDatabase.LoadAssetAtPath<GameObject>(AppServicesPath);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPath);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (services == null || prefab == null || font == null)
                throw new InvalidOperationException("Thiếu AppServices, Loading prefab hoặc font Unity. Tạo hai màn trước.");

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene) == null)
                throw new InvalidOperationException("Thiếu MainMenu scene. Tạo hai màn trước.");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScene) == null && !Application.isBatchMode
                && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var frames = LoadFrames();
            var tips = EnsureTips();
            if (new SerializedObject(prefab.GetComponent<LoadingController>()).FindProperty("portalImage").objectReferenceValue == null)
                UpgradePrefab(frames, tips, font);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScene) == null)
                CreateBootstrap(services);
            EditorBuildSettings.scenes = WithBootstrapFirst(EditorBuildSettings.scenes);
            AssetDatabase.SaveAssets();
        }

        internal static EditorBuildSettingsScene[] WithBootstrapFirst(EditorBuildSettingsScene[] scenes)
        {
            var ordered = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(BootstrapScene, true) };
            foreach (var scene in scenes)
                if (!string.Equals(scene.path, BootstrapScene, StringComparison.OrdinalIgnoreCase)) ordered.Add(scene);
            return ordered.ToArray();
        }

        private static Sprite[] LoadFrames()
        {
            var frames = new Sprite[12];
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath))
            {
                if (asset is Sprite sprite && sprite.name.StartsWith("loading_", StringComparison.Ordinal)
                    && int.TryParse(sprite.name.Substring(8), out var index) && index >= 0 && index < frames.Length)
                    frames[index] = sprite;
            }
            for (var i = 0; i < frames.Length; i++)
                if (frames[i] == null) throw new InvalidOperationException($"Thiếu Sprite loading_{i} trong {SpriteSheetPath}.");
            return frames;
        }

        private static LoadingTips EnsureTips()
        {
            var existing = AssetDatabase.LoadAssetAtPath<LoadingTips>(TipsPath);
            if (existing != null) return existing;
            if (!AssetDatabase.IsValidFolder("Assets/Data")) AssetDatabase.CreateFolder("Assets", "Data");
            if (!AssetDatabase.IsValidFolder("Assets/Data/Loading")) AssetDatabase.CreateFolder("Assets/Data", "Loading");
            var tips = ScriptableObject.CreateInstance<LoadingTips>();
            var config = new SerializedObject(tips);
            var values = config.FindProperty("tips");
            values.arraySize = 3;
            values.GetArrayElementAtIndex(0).stringValue = "Mẫu: Mỗi lượt tải chỉ hiện một câu bật mí.";
            values.GetArrayElementAtIndex(1).stringValue = "Mẫu: Bạn có thể thay câu này trong LoadingTips.";
            values.GetArrayElementAtIndex(2).stringValue = "Mẫu: Các dòng trống sẽ không được hiển thị.";
            config.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(tips, TipsPath);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<LoadingTips>(TipsPath);
        }

        private static void UpgradePrefab(Sprite[] frames, LoadingTips tips, Font font)
        {
            var root = PrefabUtility.LoadPrefabContents(LoadingPath);
            try
            {
                var config = new SerializedObject(root.GetComponent<LoadingController>());
                var overlay = (CanvasGroup)config.FindProperty("overlay").objectReferenceValue;
                var progress = (Text)config.FindProperty("progressLabel").objectReferenceValue;
                overlay.GetComponent<Image>().color = Color.black;
                var safe = Layout(NewChild("SafeArea", overlay.transform), 0f, 0f, 1f, 1f);
                safe.gameObject.AddComponent<SafeAreaFitter>();
                var portal = Layout(NewChild("Portal", safe), .32f, .39f, .68f, .85f).gameObject.AddComponent<Image>();
                portal.sprite = frames[0];
                portal.preserveAspect = true;
                portal.raycastTarget = false;
                progress.transform.SetParent(safe, false);
                Layout(progress.rectTransform, .20f, .32f, .80f, .40f);
                Style(progress, font, Snow, 36);
                var heading = AddLabel(safe, "TipHeading", "Bật mí", font, Ice, 25, .24f, .30f);
                var tip = AddLabel(safe, "Tip", "", font, Snow, 30, .09f, .24f);
                ConfigureView(config, portal, heading, tip, tips, frames);
                if (PrefabUtility.SaveAsPrefabAsset(root, LoadingPath) == null)
                    throw new InvalidOperationException("Không lưu được Loading prefab.");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        private static void ConfigureView(SerializedObject config, Image portal, Text heading, Text tip, LoadingTips tips, Sprite[] frames)
        {
            config.FindProperty("portalImage").objectReferenceValue = portal;
            config.FindProperty("tipHeading").objectReferenceValue = heading;
            config.FindProperty("tipLabel").objectReferenceValue = tip;
            config.FindProperty("tips").objectReferenceValue = tips;
            var sprites = config.FindProperty("frames");
            sprites.arraySize = frames.Length;
            for (var i = 0; i < frames.Length; i++) sprites.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            config.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateBootstrap(GameObject services)
        {
            var previous = SceneManager.GetActiveScene();
            // Unity opens an untitled scene on a fresh batch process.
            if (string.IsNullOrEmpty(previous.path))
            {
                if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    throw new InvalidOperationException("Đã hủy tạo Bootstrap để giữ scene chưa lưu.");
                previous = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                var root = new GameObject("Bootstrap");
                SceneManager.MoveGameObjectToScene(root, scene);
                var config = new SerializedObject(root.AddComponent<BootstrapController>());
                config.FindProperty("servicesPrefab").objectReferenceValue = services;
                config.ApplyModifiedPropertiesWithoutUndo();
                if (!EditorSceneManager.SaveScene(scene, BootstrapScene))
                    throw new InvalidOperationException("Không lưu được Bootstrap scene.");
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static RectTransform NewChild(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Layout(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Text AddLabel(Transform parent, string name, string value, Font font, Color color, int size, float bottom, float top)
        {
            var label = Layout(NewChild(name, parent), .17f, bottom, .83f, top).gameObject.AddComponent<Text>();
            Style(label, font, color, size);
            label.text = value;
            return label;
        }

        private static void Style(Text label, Font font, Color color, int size)
        {
            label.font = font;
            label.color = color;
            label.fontSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.supportRichText = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 20;
            label.resizeTextMaxSize = size;
        }
    }
}

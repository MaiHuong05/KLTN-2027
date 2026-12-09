using System;
using System.Collections;
using CatKnight.Loading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatKnight.Core
{
    public sealed class UnitySceneLoader : MonoBehaviour, ISceneLoader
    {
        private bool isLoading;
        public event Action Completed;

        public bool IsAvailable(string sceneName) =>
            !string.IsNullOrWhiteSpace(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName);

        public void Load(string sceneName)
        {
            if (isLoading) throw new InvalidOperationException("Đang chuyển màn.");
            if (!IsAvailable(sceneName)) throw new InvalidOperationException("Scene chưa sẵn sàng.");
            if (sceneName == "Loading") throw new InvalidOperationException("Loading không phải màn đích.");
            if (!Application.CanStreamedLevelBeLoaded("Loading")) throw new InvalidOperationException("Thiếu Loading scene.");
            isLoading = true;
            StartCoroutine(LoadThroughLoadingScene(sceneName));
        }

        private IEnumerator LoadThroughLoadingScene(string sceneName)
        {
            try
            {
                yield return SceneManager.LoadSceneAsync("Loading", LoadSceneMode.Single);
                var screen = FindFirstObjectByType<LoadingScreenController>();
                if (screen == null) throw new InvalidOperationException("Loading thiếu LoadingScreenController.");
                var startedAt = Time.realtimeSinceStartup;
                yield return null;
                var operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                if (operation == null) throw new InvalidOperationException("Không thể tải màn đích.");
                operation.allowSceneActivation = false;
                while (operation.progress < 0.9f || Time.realtimeSinceStartup - startedAt < screen.MinimumSeconds)
                    yield return null;
                operation.allowSceneActivation = true;
                while (!operation.isDone) yield return null;
            }
            finally
            {
                isLoading = false;
                Completed?.Invoke();
            }
        }
    }
}

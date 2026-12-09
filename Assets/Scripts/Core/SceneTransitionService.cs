using System;

namespace CatKnight.Core
{
    public interface ISceneLoader
    {
        bool IsAvailable(string sceneName);
        void Load(string sceneName);
    }

    public readonly struct TransitionResult
    {
        public bool Started { get; }
        public bool Succeeded { get; }
        public string Message { get; }
        public TransitionResult(bool started, bool succeeded, string message)
        {
            Started = started;
            Succeeded = succeeded;
            Message = message;
        }
    }

    public sealed class SceneTransitionService
    {
        private readonly ISceneLoader loader;
        private bool isLoading;

        public SceneTransitionService(ISceneLoader loader)
        {
            this.loader = loader ?? throw new ArgumentNullException(nameof(loader));
        }

        public TransitionResult Request(string sceneName)
        {
            if (isLoading) return new TransitionResult(false, false, "Đang chuyển màn.");
            if (string.IsNullOrWhiteSpace(sceneName) || !loader.IsAvailable(sceneName))
                return new TransitionResult(false, false, "Map 1 chưa sẵn sàng.");
            isLoading = true;
            try
            {
                loader.Load(sceneName);
                return new TransitionResult(true, true, string.Empty);
            }
            catch (Exception exception)
            {
                isLoading = false;
                return new TransitionResult(false, false, "Không thể tải màn: " + exception.Message);
            }
        }

        public void Complete() => isLoading = false;
    }
}

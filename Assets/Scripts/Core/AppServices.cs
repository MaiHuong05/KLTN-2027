using CatKnight.Audio;
using UnityEngine;

namespace CatKnight.Core
{
    [DefaultExecutionOrder(-100)]
    public sealed class AppServices : MonoBehaviour
    {
        [SerializeField] private AudioSettingsService audioSettings;
        [SerializeField] private UnitySceneLoader sceneLoader;
        private SceneTransitionService transitions;

        public static AppServices Instance { get; private set; }
        public AudioSettingsService AudioSettings => audioSettings;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (sceneLoader != null)
            {
                transitions = new SceneTransitionService(sceneLoader);
                sceneLoader.Completed += transitions.Complete;
            }
        }

        public TransitionResult RequestScene(string sceneName) => transitions == null
            ? new TransitionResult(false, false, "Thiếu cấu hình dịch vụ chuyển màn.")
            : transitions.Request(sceneName);

        private void OnDestroy()
        {
            if (sceneLoader != null && transitions != null) sceneLoader.Completed -= transitions.Complete;
            if (Instance == this) Instance = null;
        }
    }
}

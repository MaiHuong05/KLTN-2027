using CatKnight.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CatKnight.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private AudioPanelController audioPanel;
        [SerializeField] private GameObject exitPanel;
        [SerializeField] private CanvasGroup menuControls;
        [SerializeField] private Text messageLabel;
        [SerializeField] private string storyScene = "StoryIntro";

        public void StartStory()
        {
            var result = AppServices.Instance == null
                ? new TransitionResult(false, false, "Thiếu dịch vụ chuyển màn.")
                : AppServices.Instance.RequestScene(storyScene);
            ShowMessage(result.Message);
        }

        public void OpenAudio() { audioPanel.Open(); SetModal(true); }
        public void CloseAudio() { audioPanel.Close(); SetModal(false); }
        public void OpenExit() { exitPanel.SetActive(true); SetModal(true); }
        public void CancelExit() { exitPanel.SetActive(false); SetModal(false); }

        public void ConfirmExit()
        {
#if UNITY_IOS
            ShowMessage("Thoát ứng dụng không được hỗ trợ trên iOS.");
            CancelExit();
#elif UNITY_EDITOR
            ShowMessage("Thoát chỉ hoạt động trong bản build.");
            CancelExit();
#else
            Application.Quit();
#endif
        }

        private void SetModal(bool isOpen)
        {
            menuControls.interactable = !isOpen;
            menuControls.blocksRaycasts = !isOpen;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        private void ShowMessage(string message) => messageLabel.text = message;
    }
}

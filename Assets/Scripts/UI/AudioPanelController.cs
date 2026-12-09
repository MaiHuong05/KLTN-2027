using CatKnight.Audio;
using CatKnight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CatKnight.UI
{
    public sealed class AudioPanelController : MonoBehaviour
    {
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private static AudioSettingsService Settings => AppServices.Instance == null ? null : AppServices.Instance.AudioSettings;

        public void Open()
        {
            gameObject.SetActive(true);
            var settings = Settings;
            if (settings == null) return;
            muteToggle.SetIsOnWithoutNotify(settings.IsMuted);
            musicSlider.SetValueWithoutNotify(settings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
        }

        public void Close() => gameObject.SetActive(false);
        public void SetMuted(bool value) { if (Settings != null) Settings.SetMuted(value); }
        public void SetMusicVolume(float value) { if (Settings != null) Settings.SetMusicVolume(value); }
        public void SetSfxVolume(float value) { if (Settings != null) Settings.SetSfxVolume(value); }
    }
}

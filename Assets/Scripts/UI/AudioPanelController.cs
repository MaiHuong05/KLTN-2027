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
        [SerializeField] private AppServices servicesPrefab;
        [SerializeField] private Button musicButton;
        [SerializeField] private Button sfxButton;
        [SerializeField] private Sprite musicOnIcon;
        [SerializeField] private Sprite musicOffIcon;
        [SerializeField] private Sprite sfxOnIcon;
        [SerializeField] private Sprite sfxOffIcon;

        private static AudioSettingsService Settings => AppServices.Instance == null ? null : AppServices.Instance.AudioSettings;

        private void Awake()
        {
            if (musicButton != null) musicButton.onClick.AddListener(ToggleMusic);
            if (sfxButton != null) sfxButton.onClick.AddListener(ToggleSfx);
        }

        private void OnDestroy()
        {
            if (musicButton != null) musicButton.onClick.RemoveListener(ToggleMusic);
            if (sfxButton != null) sfxButton.onClick.RemoveListener(ToggleSfx);
        }

        public void Open()
        {
            if (AppServices.Instance == null && servicesPrefab != null) Instantiate(servicesPrefab);
            gameObject.SetActive(true);
            var settings = Settings;
            if (settings == null) return;
            if (muteToggle != null) muteToggle.SetIsOnWithoutNotify(settings.IsMuted);
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(settings.MusicVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
            RefreshIcons(settings);
        }

        public void Close() => gameObject.SetActive(false);
        public void ToggleMusic()
        {
            var settings = Settings;
            if (settings == null) return;
            settings.SetMusicMuted(!settings.IsMusicMuted);
            RefreshIcons(settings);
        }

        public void ToggleSfx()
        {
            var settings = Settings;
            if (settings == null) return;
            settings.SetSfxMuted(!settings.IsSfxMuted);
            RefreshIcons(settings);
        }

        public void SetMuted(bool value) { if (Settings != null) Settings.SetMuted(value); }
        public void SetMusicVolume(float value) { if (Settings != null) Settings.SetMusicVolume(value); }
        public void SetSfxVolume(float value) { if (Settings != null) Settings.SetSfxVolume(value); }

        private void RefreshIcons(AudioSettingsService settings)
        {
            if (musicButton != null) musicButton.image.sprite = settings.IsMusicMuted ? musicOffIcon : musicOnIcon;
            if (sfxButton != null) sfxButton.image.sprite = settings.IsSfxMuted ? sfxOffIcon : sfxOnIcon;
        }
    }
}

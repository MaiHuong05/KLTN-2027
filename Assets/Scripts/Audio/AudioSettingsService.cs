using UnityEngine;
using UnityEngine.Audio;

namespace CatKnight.Audio
{
    public sealed class AudioSettingsService : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private bool isMuted;
        [SerializeField] private bool isMusicMuted;
        [SerializeField] private bool isSfxMuted;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

        public bool IsMuted => isMuted;
        public bool IsMusicMuted => isMusicMuted;
        public bool IsSfxMuted => isSfxMuted;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        private void Start()
        {
            Apply();
            if (musicSource != null && musicSource.clip != null && !musicSource.isPlaying)
                musicSource.Play();
        }

        public void SetMuted(bool value) { isMuted = value; Apply(); }
        public void SetMusicMuted(bool value) { isMusicMuted = value; Apply(); }
        public void SetSfxMuted(bool value) { isSfxMuted = value; Apply(); }
        public void SetMusicVolume(float value) { musicVolume = ClampVolume(value); Apply(); }
        public void SetSfxVolume(float value) { sfxVolume = ClampVolume(value); Apply(); }

        private static float ClampVolume(float value) => float.IsNaN(value) ? 0f : Mathf.Clamp01(value);

        private void Apply()
        {
            if (musicSource != null)
            {
                musicSource.outputAudioMixerGroup = musicGroup;
                musicSource.mute = isMuted || isMusicMuted;
                musicSource.volume = musicVolume;
            }
            if (sfxSource != null)
            {
                sfxSource.outputAudioMixerGroup = sfxGroup;
                sfxSource.mute = isMuted || isSfxMuted;
                sfxSource.volume = sfxVolume;
            }
        }
    }
}

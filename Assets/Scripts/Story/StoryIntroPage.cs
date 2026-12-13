using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace CatKnight.Story
{
    [Serializable]
    public sealed class StoryIntroPage
    {
        public const float DefaultDurationSeconds = 5f;
        public const float MaxDurationSeconds = 3600f;

        [FormerlySerializedAs("image"), SerializeField] private Sprite background;
        [FormerlySerializedAs("dialogue"), SerializeField, TextArea] private string content = "";
        [FormerlySerializedAs("durationSeconds"), SerializeField, Min(0.01f)] private float time = DefaultDurationSeconds;

        public StoryIntroPage(Sprite background, string content, float time = DefaultDurationSeconds)
        {
            this.background = background;
            this.content = content;
            this.time = time;
        }

        public Sprite Background => background;
        public string Content => content ?? string.Empty;
        public bool HasValidDuration => time > 0f && time <= MaxDurationSeconds
            && !float.IsNaN(time) && !float.IsInfinity(time);
        public float Time => HasValidDuration ? time : DefaultDurationSeconds;

        // Compatibility aliases for existing playback code.
        public Sprite Image => Background;
        public string Dialogue => Content;
        public float DurationSeconds => Time;
    }
}

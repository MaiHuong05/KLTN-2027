using System.Collections.Generic;
using UnityEngine;

namespace CatKnight.Story
{
    public readonly struct StoryPlaybackState
    {
        private readonly StoryIntroPage[] pages;
        private readonly StoryNavigationState navigation;
        private readonly bool autoAdvance;
        private readonly float revealFraction;
        private readonly float elapsed;
        private readonly int characterCount;

        public StoryPlaybackState(IReadOnlyList<StoryIntroPage> pages, bool autoAdvance, float revealFraction)
            : this(Snapshot(pages), new StoryNavigationState(pages?.Count ?? 0), autoAdvance,
                revealFraction > 0f ? Mathf.Min(1f, revealFraction) : 1f, 0f, -1) { }

        private StoryPlaybackState(StoryIntroPage[] pages, StoryNavigationState navigation,
            bool autoAdvance, float revealFraction, float elapsed, int characterCount)
        {
            this.pages = pages;
            this.navigation = navigation;
            this.autoAdvance = autoAdvance;
            this.revealFraction = revealFraction;
            this.elapsed = elapsed;
            this.characterCount = characterCount;
        }

        public int PageIndex => navigation.Index;
        public bool HasPage => pages != null && PageIndex < pages.Length;
        public bool HasNext => navigation.NextInteractable;
        public bool HasPrevious => navigation.BackVisible;
        public bool CanEnterMap => navigation.EnterMapVisible;
        public StoryIntroPage CurrentPage => HasPage ? pages[PageIndex] : null;
        private float Duration => CurrentPage?.DurationSeconds ?? StoryIntroPage.DefaultDurationSeconds;
        public float TextProgress => !HasPage || elapsed >= Duration ? 1f
            : elapsed == 0f ? 0f : Mathf.Clamp01(elapsed / (Duration * revealFraction));
        private int CharacterCount => characterCount >= 0 ? characterCount : CurrentPage?.Dialogue.Length ?? 0;
        public int VisibleCharacterCount => GetVisibleCharacterCount(CharacterCount);
        public bool IsTextComplete => CharacterCount == 0 || TextProgress >= 1f;
        public int GetVisibleCharacterCount(int count) => Mathf.FloorToInt(TextProgress * Mathf.Max(0, count));
        public StoryPlaybackState WithCharacterCount(int count) => new StoryPlaybackState(
            pages, navigation, autoAdvance, revealFraction, elapsed, Mathf.Max(0, count));

        public StoryPlaybackState Next() => ChangePage(navigation.Next());
        public StoryPlaybackState Previous() => ChangePage(navigation.Previous());

        public StoryPlaybackState Advance(float deltaSeconds)
        {
            if (!HasPage || !(deltaSeconds > 0f) || float.IsInfinity(deltaSeconds)) return this;
            var nextElapsed = Mathf.Min(elapsed + deltaSeconds, Duration);
            if (autoAdvance && HasNext && nextElapsed >= Duration) return Next();
            return new StoryPlaybackState(pages, navigation, autoAdvance, revealFraction, nextElapsed, characterCount);
        }

        private StoryPlaybackState ChangePage(StoryNavigationState next) => next.Index == PageIndex
            ? this
            : new StoryPlaybackState(pages, next, autoAdvance, revealFraction, 0f, -1);

        private static StoryIntroPage[] Snapshot(IReadOnlyList<StoryIntroPage> source)
        {
            var copy = new StoryIntroPage[source?.Count ?? 0];
            for (var index = 0; index < copy.Length; index++) copy[index] = source[index];
            return copy;
        }
    }
}

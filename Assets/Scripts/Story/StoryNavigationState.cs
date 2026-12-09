namespace CatKnight.Story
{
    public readonly struct StoryNavigationState
    {
        private readonly int count;
        public int Index { get; }
        public bool BackVisible => Index > 0;
        public bool NextVisible => true;
        public bool NextInteractable => Index + 1 < count;
        public bool SkipInteractable => true;
        public bool EnterMapVisible => count > 0 && !NextInteractable;

        public StoryNavigationState(int count) : this(System.Math.Max(count, 0), 0) { }

        private StoryNavigationState(int count, int index)
        {
            this.count = count;
            Index = index;
        }

        public StoryNavigationState Next() => NextInteractable ? new StoryNavigationState(count, Index + 1) : this;
        public StoryNavigationState Previous() => BackVisible ? new StoryNavigationState(count, Index - 1) : this;
    }
}

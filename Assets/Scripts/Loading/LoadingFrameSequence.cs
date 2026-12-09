namespace CatKnight.Loading
{
    public sealed class LoadingFrameSequence
    {
        private readonly int frameCount;
        private int nextIndex;

        public LoadingFrameSequence(int frameCount)
        {
            this.frameCount = frameCount;
        }

        public int Next()
        {
            if (frameCount <= 0) return -1;
            var result = nextIndex;
            nextIndex = (nextIndex + 1) % frameCount;
            return result;
        }
    }
}

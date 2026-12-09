using UnityEngine;

namespace CatKnight.Story
{
    [CreateAssetMenu(menuName = "Cat Knight/Story Slides")]
    public sealed class StoryIntroSlides : ScriptableObject
    {
        [SerializeField] private Sprite[] images = new Sprite[0];
        [SerializeField, Min(0f)] private float fadeSeconds = 0.3f;
        [SerializeField] private string mapScene = "";

        public int Count => images == null ? 0 : images.Length;
        public Sprite GetImage(int index) => index >= 0 && index < Count ? images[index] : null;
        public float FadeSeconds => Mathf.Max(0f, fadeSeconds);
        public string MapScene => mapScene;
    }
}

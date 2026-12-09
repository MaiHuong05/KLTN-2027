using UnityEngine;

namespace CatKnight.Loading
{
    [CreateAssetMenu(menuName = "Cat Knight/Loading Tips")]
    public sealed class LoadingTips : ScriptableObject
    {
        [SerializeField, TextArea(2, 5)] private string[] tips = new string[0];
        public System.Collections.Generic.IReadOnlyList<string> Tips => tips;
    }
}

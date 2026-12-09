using System.Collections;
using UnityEngine;

namespace CatKnight.Core
{
    public sealed class BootstrapController : MonoBehaviour
    {
        [SerializeField] private string firstScene = "MainMenu";
        [SerializeField] private GameObject servicesPrefab;

        private IEnumerator Start()
        {
            if (AppServices.Instance == null && servicesPrefab != null)
                Instantiate(servicesPrefab);
            yield return null;
            if (AppServices.Instance == null)
            {
                Debug.LogError("Bootstrap thiếu AppServices.");
                yield break;
            }
            var result = AppServices.Instance.RequestScene(firstScene);
            if (!result.Started) Debug.LogError(result.Message);
        }
    }
}

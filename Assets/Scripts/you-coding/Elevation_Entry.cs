using UnityEngine;

namespace CatKnight
{
    public class Elevation_Entry : MonoBehaviour
    {
        
        public Collider2D[] MountainColliders;
        public Collider2D[] BoundaryColliders;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                foreach (Collider2D mountain in MountainColliders)
                {
                    mountain.enabled = false;
                }

                foreach (Collider2D boundary in BoundaryColliders)
                {
                    boundary.enabled = true;
                }
                collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 15;
            }
        }

    }
}

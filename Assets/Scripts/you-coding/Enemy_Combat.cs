using UnityEngine;

namespace CatKnight
{
    public class Enemy_Combat : MonoBehaviour
    {
        public int damage = 10;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.gameObject.tag == "Player")
            {
                collision.gameObject.GetComponent<PlayerHealth>().ChangeHealth(-damage);
            }
        }
    }
}

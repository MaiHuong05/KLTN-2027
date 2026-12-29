using UnityEngine;

namespace CatKnight
{
    public class Player_Combat : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public Animator anim;

        public void Attack()
        {
            anim.SetBool("isAttacking", true);
        }
    }
}

using UnityEngine;

namespace CatKnight
{
    public class Enemy_Combat : MonoBehaviour
    {
        public int damage = 10;
        public Transform attackPoint;
        public float weaponRange;
        public float KnockbackForce;
        public LayerMask playerLayer;
        public float stunTime;

        // Animation event on the impact frame of crep-bongma-atack.
        public void attack()
        {
            // foreach (Collider2D hit in Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer))
            // {
            //     PlayerHealth health = hit.GetComponentInParent<PlayerHealth>();
            //     if (health == null) continue;
            //     health.ChangeHealth(-damage);
            //     health.Knockback(attackPoint);
            //     return;
            // }
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);

            if (hits.Length > 0)
            {
                hits[0].GetComponent<PlayerHealth>().ChangeHealth(-damage);
                hits[0].GetComponent<PlayerMovement>().Knockback(transform, KnockbackForce, stunTime);
            }

        }
    }
}

using UnityEngine;

namespace CatKnight
{
    public class Player_Combat : MonoBehaviour
    {
        public Transform attackPoint;
        public float weaponRange = 1;
        public float KnockbackForce = 50;
        public float knockbackTime= .15f;
        public float stunTime = .3f;
        public LayerMask enemyLayers;
        public int damage;

        public Animator anim;
        
        public float cooldown = 2;
        private float timer;

        private void Update()
        {
            if(timer > 0 )
            {
                timer -= Time.deltaTime;
            }

        }
        public void Attack()
        {
            anim.SetBool("isAttacking", true);

            
            DealDamage();
            timer= cooldown;
        }


        public void DealDamage()
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, enemyLayers);

            if(enemies.Length > 0)
            {
                enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-damage);
                enemies[0].GetComponent<Enemy_Knockback>().Knockback(transform, KnockbackForce, knockbackTime, stunTime);
            }
        }

        public void FinishAttack()
        {
            anim.SetBool("isAttacking", false);
        }

        private void OnDrawGizmosSelected()
        {
            if (attackPoint == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
        }
    }
}

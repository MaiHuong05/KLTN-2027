using UnityEngine;

namespace CatKnight
{
    public class Enemy_Movement : MonoBehaviour
    {
        public float speed;
        public float attackRange = 2;
        public float attackCooldown = 2;
        public float playerDetectRange = 5;
        public Transform detectionPoint;
        public LayerMask playerLayer;

        private float nextAttackTime;
        private EnemyState enemyState;
        private Rigidbody2D rb;
        private Animator animator;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            ChangeState(EnemyState.Idle);
        }

      
        void FixedUpdate()
        {
            if (enemyState == EnemyState.Knockback)
                return;

            if (enemyState == EnemyState.Attacking)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            Collider2D target = Physics2D.OverlapCircle(detectionPoint.position, playerDetectRange, playerLayer);
            if (target == null)
            {
                rb.linearVelocity = Vector2.zero;
                ChangeState(EnemyState.Idle);
                return;
            }

            Vector2 offset = (Vector2)target.transform.position - rb.position;
            Vector3 scale = transform.localScale;
            if (offset.x * scale.x < 0)
                transform.localScale = new Vector3(-scale.x, scale.y, scale.z);

            if (offset.magnitude > attackRange)
            {
                ChangeState(EnemyState.Chasing);
                rb.linearVelocity = offset.normalized * speed;
                return;
            }

            rb.linearVelocity = Vector2.zero;
            if (Time.time < nextAttackTime)
            {
                ChangeState(EnemyState.Idle);
                return;
            }

            nextAttackTime = Time.time + attackCooldown;
            ChangeState(EnemyState.Attacking);
        }

        // Called by the final animation event, even when the swing misses.
        public void FinishAttack()
        {
            if (enemyState == EnemyState.Attacking)
                ChangeState(EnemyState.Idle);
        }

        public void ChangeState(EnemyState newState)
        {
            enemyState = newState;
            animator.SetBool("isIdle", newState == EnemyState.Idle);
            animator.SetBool("isChasing", newState == EnemyState.Chasing);
            animator.SetBool("isAttacking", newState == EnemyState.Attacking);
            animator.SetBool("isKnockback", newState == EnemyState.Knockback);
        }

        private void OnDrawGizmosSelected()
        {
            if (detectionPoint == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(detectionPoint.position, playerDetectRange);
        }
    }

    public enum EnemyState
    {
        Idle,
        Chasing,
        Attacking,
        Knockback
    }
}

using UnityEngine;

namespace CatKnight
{
    public class Enemy_Movement : MonoBehaviour
    {
        public float speed;
        private Rigidbody2D rb;
        private Transform player;
        private int facingDirection = -1;
        private  Animator animator;
        private EnemyState enemyState, newState;

        void Start()
        {
            
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            ChangeState(EnemyState.Idle);
        }

        void Update()
        {
            if (enemyState == EnemyState.Chasing)
            {
                if (player.position.x > transform.position.x && facingDirection == -1
                || player.position.x < transform.position.x && facingDirection == 1)
                {
                    Flip();
                }
                Vector2 direction = (player.position - transform.position).normalized;
                rb.linearVelocity = direction * speed;
            }

        }

        void Flip()
        {
            facingDirection *= -1;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.tag == "Player")
            {
                if (player == null)
                {
                    player = collision.transform;

                }
                ChangeState(EnemyState.Chasing);
            }
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
                return;

            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }

        void ChangeState(EnemyState newState)
        {
            switch (enemyState)
            {
                case EnemyState.Idle:
                    animator.SetBool("isIdle", false);
                    break;
                case EnemyState.Chasing:
                    animator.SetBool("isChasing", false);
                    break;
               
            }
            enemyState = newState;

            switch (enemyState)
            {
                case EnemyState.Idle:
                    animator.SetBool("isIdle", true);
                    break;
                case EnemyState.Chasing:
                    animator.SetBool("isChasing", true);
                    break;
            
            }
        }
    }

    public enum EnemyState
    {
        Idle,
        Chasing,
    }
}
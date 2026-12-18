using UnityEngine;
using UnityEngine.InputSystem;

namespace CatKnight
{
    public class PlayerMovement : MonoBehaviour
    {



        public float speed = 5;

        public Rigidbody2D rb;

        public Animator anim;

        public int facingDirection  = 1;
        void FixedUpdate()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            float horizontal = 0;
            float vertical = 0;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                horizontal -= 1;

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                horizontal += 1;

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                vertical -= 1;

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                vertical += 1;


            if (horizontal > 0 && transform.localScale.x < 0 || horizontal < 0 && transform.localScale.x > 0)
            {

                Flip();
            }


            anim.SetFloat("horizontal", Mathf.Abs(horizontal));
            anim.SetFloat("vertical", Mathf.Abs(vertical));
            rb.linearVelocity = new Vector2(horizontal, vertical) * speed;
        }



        void Flip()
        {
            facingDirection *= -1;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }
    }
}



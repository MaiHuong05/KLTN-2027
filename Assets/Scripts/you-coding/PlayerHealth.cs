using UnityEngine;
using TMPro;
namespace CatKnight
{
    public class PlayerHealth : MonoBehaviour
    {
        public int maxHealth = 100;
        public int currentHealth;

        public TMP_Text healthText;

        public Animator healthAnimator;


        void Start()
        {
            healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        }
        public void ChangeHealth(int amount)
        {
            currentHealth += amount;

            healthAnimator.Play("TextUpdate");
            healthText.text = "HP: " + currentHealth + " / " + maxHealth;
            if(currentHealth <=0)
            {
                gameObject.SetActive(false);
            }
            
        }
    }
}

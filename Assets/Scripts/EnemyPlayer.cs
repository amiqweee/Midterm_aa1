using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyPlayer : MonoBehaviour
{
    public Animator animatorController;
    public int herohealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffect;
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            AttackState();
        }
        if (Keyboard.current.qKey.wasReleasedThisFrame)
        {
            HitState();
        }
    }

    public void AttackState()
    {
        animatorController.SetTrigger("Attack");
        hitEffect.SetActive(true);
    }

    public void DeadState()
    {
        animatorController.SetBool("Death", true);
    }

    public void HitState()
    {
        animatorController.SetTrigger("Hit");
        herohealth -= 20;

        if (herohealth <= 0)
        {
            DeadState();
            healthText.text = "Hero Health: 0";
        }
        else
        {
            healthText.text = "Enemy Health: " + herohealth.ToString();
            
        }
    }
}

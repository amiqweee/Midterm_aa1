using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class HeroPlayer : MonoBehaviour
{
    public Animator animatorController;
    public int herohealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffect;
    public GameObject attackEffect;
    public bool isDead { get; private set; }
    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            AttackState();
        }
        if (Keyboard.current.eKey.wasReleasedThisFrame)
        {
            HitState();
        }
        if (Keyboard.current.aKey.isPressed)
        {

        }
        if (Keyboard.current.dKey.isPressed)
        {

        }
        if (Keyboard.current.spaceKey.isPressed)
        {

        }
    }

    public void AttackState()
    {
        animatorController.SetTrigger("Attack");
        attackEffect.SetActive(true);
    }

    public void DeadState()
    {
        isDead = true;
        animatorController.SetBool("Death", true);
    }

    public void HitState()
    {
        animatorController.SetTrigger("Hit");
        herohealth -= 20;
        
        if(herohealth <= 0)
        {
            DeadState();
            healthText.text = "Hero Health: 0";
        }
        else
        {
            healthText.text = "Hero Health: " + herohealth.ToString();
            hitEffect.SetActive(true);
        }
    }
}

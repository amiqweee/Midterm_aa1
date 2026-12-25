using DG.Tweening;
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
    private bool facingL = false;
    private bool facingR = true;
    public FightCount fightCount;
    public bool isDead { get; private set; }
    private bool hasJumped = false;
    void Update()
    {
        if (!fightCount.fightCount || isDead)
        {
            return;
        };
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            AttackState();
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.DOMoveX(transform.position.x - 0.2f, 0.1f);
            if (facingR)
            {
                transform.localScale = new Vector3(-8.454082f, 7.821116f, 1);
                facingR = false;
                facingL = true;
            };
        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.DOMoveX(transform.position.x + 0.2f, 0.1f);
            if (facingL)
            {
                transform.localScale = new Vector3(8.454082f, 7.821116f, 1);
                facingR = true;
                facingL = false;
            };
        }
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (!hasJumped)
            {
                transform.DOMoveY(transform.position.y + 4f, 0.6f);
                JumpState();
            }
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

    public void JumpState()
    {
        animatorController.SetTrigger("Jump");
        hasJumped = true;
        Invoke("ResetJump", 1.2f);
    }

    private void ResetJump()
    {
        hasJumped = false;
    }
}

using System;
using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyPlayer : MonoBehaviour
{
    public Animator animatorController;
    public int herohealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffect;
    private float minDelay = 1f; 
    private float maxDelay = 3f;
    public FightCount fightCount;
    public HeroPlayer heroPlayer;

    private void Start()
    {
        StartCoroutine(attackRoutine());
    }
    void Update()
    {

        /*if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            AttackState();
        }
        if (Keyboard.current.qKey.wasReleasedThisFrame)
        {
            HitState();
        }*/
    }

    public void AttackState()
    {
        heroPlayer.HitState();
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

    IEnumerator attackRoutine()
    {
        yield return new WaitUntil(() => fightCount.fightCount);
        while (!heroPlayer.isDead)
        { 
            yield return new WaitForSeconds(UnityEngine.Random.Range(minDelay, maxDelay));
            AttackState();
        }
    }
}

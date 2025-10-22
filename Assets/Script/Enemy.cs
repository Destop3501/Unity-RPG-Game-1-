using UnityEngine;

public class Enemy : Entity
{
    private bool playerDetection;
    protected override void Update()
    {
        base.Update();
        TrytoAttack();

    }
    protected override void HadleAnimations()
    {
        Animations.SetFloat("XVelocity", rd.linearVelocity.x);
    }
    protected override void Move()
    {
        if (CanMove)
        {
            rd.linearVelocity = new Vector2(Facingdir * MoveSpeed, rd.linearVelocity.y);
        }
        else
        {
            rd.linearVelocity = new Vector2(0, rd.linearVelocity.y);
        }
    }
    protected override void TrytoAttack()
    {
        if (playerDetection)
        {
            Animations.SetTrigger("Attack");
        }
    }
    protected override void GroundCollistionCheck()
    {
        base.GroundCollistionCheck();
        playerDetection = Physics2D.OverlapCircle(AttackPoint.position, AttackRadious, WhatIsTarget);
    }
    protected override void Die()
    {
        base.Die();
        UI.instance.AddKillCount();
    }
}

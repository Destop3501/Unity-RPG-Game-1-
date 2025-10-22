using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Rigidbody2D rd;
    protected Animator Animations;
    protected Collider2D col;
    protected SpriteRenderer Sr;

    [Header("Health")]
    [SerializeField] private int maxhealth = 1;
    [SerializeField] private int CurrentHealth;

    [Header("Attack Deatails")]
    [SerializeField] protected float AttackRadious = 1.2f;
    [SerializeField] protected Transform AttackPoint;
    [SerializeField] protected LayerMask WhatIsTarget;

    [Header("Movement Details")]
    [SerializeField] protected float MoveSpeed = 8f;
    protected int Facingdir = 1;
    protected bool CanMove = true;
    protected bool FacingRight = true;

    [Header("Jump Details")]
    [SerializeField] protected float JumpVelocity = 16f;
    [SerializeField] private float GroundCheck = 1.9f;
    protected bool IsGround;
    [SerializeField] private LayerMask Ground;

    [Header("Die")]
    [SerializeField] private Material DamageMaterial;
    [SerializeField] private float DamageFeedbackDuration = .1f;
    private Coroutine DamageFeedbackCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        rd = GetComponent<Rigidbody2D>();
        Animations = GetComponentInChildren<Animator>();
        col = GetComponent<Collider2D>();
        Sr = GetComponentInChildren<SpriteRenderer>();
        CurrentHealth = maxhealth;
    }
    private void Start()
    {

    }

    // Update is called once per frame
    protected virtual void Update()
    {
        GroundCollistionCheck();
        Move();
        HadleAnimations();
    }
    public virtual void EnableMovemntAndJump(bool Enable)
    {
        CanMove = Enable;
    }
    protected virtual void HadleAnimations()
    {
        Animations.SetBool("IsGround", IsGround);
        Animations.SetFloat("XVelocity", rd.linearVelocity.x);
        Animations.SetFloat("YVelocity", rd.linearVelocity.y);
    }
    protected virtual void GroundCollistionCheck()
    {
        IsGround = Physics2D.Raycast(transform.position, Vector2.down, GroundCheck, Ground);
    }
    protected virtual void Move()
    {
    }
    protected virtual void TrytoAttack()
    {
        if (IsGround)
        {
            Animations.SetTrigger("IsAttacking");
        }
    }
    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        FacingRight = !FacingRight;
        Facingdir *= -1; 
    }
    public void DamageTarget()
    {
        Collider2D[] EnemiesCollider = Physics2D.OverlapCircleAll(AttackPoint.position, AttackRadious, WhatIsTarget);
        foreach (Collider2D enemy in EnemiesCollider)
        {
            Entity entityTarget = enemy.GetComponent<Entity>();
            entityTarget.TakeDamage();
        }
    }
    private void TakeDamage()
    {
        CurrentHealth -= 1;
        playDamageFeedBack();

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }
    private void playDamageFeedBack()
    {
        if (DamageFeedbackCoroutine != null)
        {
            StopCoroutine(DamageFeedbackCoroutine);
        }
        StartCoroutine(DamageFeedBackCo());
    }
    private IEnumerator DamageFeedBackCo()
    {
        Material originalMat = Sr.material;

        Sr.material = DamageMaterial;

        yield return new WaitForSeconds(DamageFeedbackDuration);

        Sr.material = originalMat;
    } 
    protected virtual void Die()
    {
        Animations.enabled = false;
        col.enabled = false;

        rd.gravityScale = 12;
        rd.linearVelocity = new Vector2(rd.linearVelocity.x, 15);

        Destroy(gameObject, 3);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0f, -GroundCheck));

        if (AttackPoint != null)
        {    
            Gizmos.DrawWireSphere(AttackPoint.position, AttackRadious);
        }
    }
}
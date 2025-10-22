using UnityEngine;

public class Player : Entity
{
    private float side;
    private bool CanJump = true;

    protected override void Update()
    {
        base.Update();
        Inputs();
    }
    protected override void Move()
    {
        if (CanMove)
        {
            rd.linearVelocity = new Vector2(side * MoveSpeed, rd.linearVelocity.y);
        }
        else
        {
            rd.linearVelocity = new Vector2(0, rd.linearVelocity.y);
        }
        if (rd.linearVelocity.x < 0)
        {
            if (FacingRight)
            {
                Flip();
            }
        }
        else if (rd.linearVelocity.x > 0)
        {
            if (!FacingRight)
            {
                Flip();
            }

        }
    }
    private void Inputs()
    {
        side = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && IsGround && CanJump)
        {
            TrytoJump();
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            TrytoAttack();
        }
    }
    private void TrytoJump()
    {
        rd.linearVelocity = new Vector2(rd.linearVelocity.x, JumpVelocity);
    }
    public override void EnableMovemntAndJump(bool Enable)
    {
        base.EnableMovemntAndJump(Enable);
        CanJump = Enable;
    }
    protected override void Die()
    {
        base.Die();
        UI.instance.EnableGameOverUI();
    }
}

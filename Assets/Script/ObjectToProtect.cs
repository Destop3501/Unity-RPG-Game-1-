using UnityEngine;

public class ObjectToProtect : Entity   
{
    [Header("Facing Direction of Object")]
    private Transform player;
    protected override void Awake()
    {
        base.Awake();
        player = FindFirstObjectByType<Player>().transform;
    }
    protected override void Update()
    {
        Move();
    }
    protected override void Move()
    {
        if (player == null)
        {
            return;
        }
        if (player.transform.position.x < transform.position.x)
        {
            if (FacingRight)
            {
                Flip();
            }
        }
        else if (player.transform.position.x < transform.position.x)
        {
            if (!FacingRight)
            {
                Flip();
            }
        }
    }
    protected override void Die()
    {
        base.Die();
        UI.instance.EnableGameOverUI();
    }
}

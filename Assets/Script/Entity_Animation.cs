using UnityEngine;

public class Entity_Animation : MonoBehaviour
{

    [SerializeField] private Entity entity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void DisableMovemntAndJump()
    {
        entity.EnableMovemntAndJump(false);
    }
    private void EnableMovemntAndJump()
    {
        entity.EnableMovemntAndJump(true);
    }
    private void DamageEnimies()
    {
        entity.DamageTarget();
    }
}

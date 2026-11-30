using UnityEngine;

[RequireComponent(typeof(EntityPlayer))]
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTrigger = "Attack";

    private EntityPlayer entity;
    private float cooldown;

    private void Awake()
    {
        entity = GetComponent<EntityPlayer>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (entity.IsDead) return;

        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        var target = FindNearestEnemy();
        if (target == null) return;

        target.TakeDamage(entity.ATK);
        cooldown = 1f / entity.ATKSpeed;

        if (animator != null) animator.SetTrigger(attackTrigger);
    }

    private EntityEnemy FindNearestEnemy()
    {
        EntityEnemy best = null;
        float bestDist = float.MaxValue;

        foreach (var hit in Physics2D.OverlapCircleAll(transform.position, attackRange))
        {
            var e = hit.GetComponentInParent<EntityEnemy>();
            if (e == null || e.IsDead) continue;

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < bestDist) { bestDist = d; best = e; }
        }
        return best;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

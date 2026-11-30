using UnityEngine;

public class EntityEnemy : MonoBehaviour
{
    public enum Kind { Ayam, Domba, Sapi, Babi }   // urutan sama dengan sheet "Malam - HP Musuh"

    [SerializeField] private Kind kind;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private float attackInterval = 2f;   // detik per serangan (angka sementara)

    public float HP { get; private set; }
    public float Attack { get; private set; }
    public bool IsDead => dead;

    private NightManager owner;
    private EntityPlayer player;
    private float attackTimer;
    private bool dead;

    // Dipanggil NightManager tepat setelah Instantiate
    public void Init(int level, NightManager manager)
    {
        owner = manager;
        HP = GameBalance.EnemyHp((int)kind, level);
        Attack = GameBalance.EnemyAttack(level);
    }

    private void Start()
    {
        player = FindFirstObjectByType<EntityPlayer>();
    }

    private void Update()
    {
        if (dead || player == null || player.IsDead) return;
        if (GameManager.Instance.PhaseEnded) return;

        float dist = Vector2.Distance(transform.position, player.transform.position);

        if (dist > attackRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position, player.transform.position, moveSpeed * Time.deltaTime);
            return;
        }

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            player.TakeDamage(Attack);
        }
    }

    public void TakeDamage(float dmg)
    {
        if (dead) return;

        HP -= dmg;
        if (HP <= 0f) Die();
    }

    private void Die()
    {
        dead = true;

        // Coin hasil kill = uang malam (dipakai upgrade siang)
        GameManager.Instance.AddMoney(CurrType.NightMoney,
            GameBalance.CoinPerKill(GameManager.Instance.CurrentDay));

        if (owner != null) owner.ReportKill();
        Destroy(gameObject);
    }
}

using System;
using UnityEngine;

public class EntityPlayer : MonoBehaviour
{
    private readonly Entity entity = new Entity();

    private float _maxHP;
    private float _playerHP;
    private float _moveSpeed;
    private float _ATK;
    private float _ATKSpeed;
    private bool died;

    public event Action OnDied;

    public bool IsDead => died;
    public float MaxHP => _maxHP;
    public float PlayerHP => _playerHP;
    public float MoveSpeed => _moveSpeed;
    public float ATK => _ATK;
    public float ATKSpeed => _ATKSpeed;

    private void Awake()
    {
        // Nilai cadangan kalau GameManager belum ada
        _maxHP = entity.HP;
        _playerHP = _maxHP;
        _moveSpeed = entity.moveSpeed;
        _ATK = entity.ATK;
        _ATKSpeed = entity.ATKSpeed;
    }

    private void Start()
    {
        if (GameManager.Instance == null) return;
        ApplyStats(true);
        GameManager.Instance.OnUpgraded += HandleUpgraded;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnUpgraded -= HandleUpgraded;
    }

    private void HandleUpgraded(Upgrades u)
    {
        ApplyStats(false);
    }

    // Stat dihitung dari level skill. refillHP = true hanya saat pertama kali muncul.
    // Saat upgrade, HP sekarang bertambah sebesar kenaikan HP maksimal.
    private void ApplyStats(bool refillHP)
    {
        var gm = GameManager.Instance;
        float oldMax = _maxHP;

        _maxHP = GameBalance.PlayerMaxHp(gm.skillHp.level);
        _moveSpeed = GameBalance.PlayerMoveSpeed(gm.skillMoveSpeed.level);
        _ATK = GameBalance.PlayerAttack(gm.skillAtk.level);
        _ATKSpeed = GameBalance.PlayerAttackSpeed(gm.skillAtkSpeed.level);

        if (refillHP) _playerHP = _maxHP;
        else _playerHP = Mathf.Clamp(_playerHP + (_maxHP - oldMax), 0f, _maxHP);
    }

    // Dipanggil musuh saat menyerang
    public void TakeDamage(float dmg)
    {
        if (died) return;

        _playerHP = Mathf.Max(0f, _playerHP - dmg);
        if (_playerHP <= 0f)
        {
            died = true;
            if (OnDied != null) OnDied();
        }
    }
}

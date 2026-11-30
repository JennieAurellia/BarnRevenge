using System.Collections;
using UnityEngine;

public class NightManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int maxAlive = 5;

    public int Total { get; private set; }
    public int Killed { get; private set; }

    private int spawned;
    private EntityPlayer player;

    private void Start()
    {
        Total = GameBalance.EnemyCount(GameManager.Instance.CurrentDay);

        player = FindFirstObjectByType<EntityPlayer>();
        if (player != null) player.OnDied += HandlePlayerDied;

        StartCoroutine(SpawnRoutine());
    }

    private void OnDestroy()
    {
        if (player != null) player.OnDied -= HandlePlayerDied;
    }

    private IEnumerator SpawnRoutine()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogError("NightManager: Enemy Prefabs / Spawn Points belum diisi.");
            yield break;
        }

        while (spawned < Total)
        {
            if (GameManager.Instance.PhaseEnded) yield break;

            if (spawned - Killed < maxAlive)
            {
                var prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                var point = spawnPoints[Random.Range(0, spawnPoints.Length)];

                var go = Instantiate(prefab, point.position, Quaternion.identity);
                go.GetComponent<EntityEnemy>().Init(GameManager.Instance.CurrentDay, this);
                spawned++;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void ReportKill()
    {
        Killed++;
        if (Killed >= Total)
            GameManager.Instance.EndNight(false);
    }

    private void HandlePlayerDied()
    {
        GameManager.Instance.EndNight(true);
    }
}

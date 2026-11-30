using System.Collections;
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private float spawnInterval = 20f;
    [SerializeField] private float firstDelay = 5f;

    public int Total { get; private set; }
    public int Spawned { get; private set; }
    public int Finished { get; private set; }
    public int Served { get; private set; }

    private void Start()
    {
        Total = GameBalance.CustomerCount(GameManager.Instance.CurrentDay);
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(firstDelay);

        while (Spawned < Total)
        {
            if (GameManager.Instance.PhaseEnded) yield break;

            var go = Instantiate(npcPrefab, transform.position, Quaternion.identity);
            go.GetComponent<NPCMovement>().Init(GameBalance.PickCustomerItem(), this);
            Spawned++;

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void ReportFinished(bool served)
    {
        Finished++;
        if (served) Served++;

        if (Finished >= Total && !GameManager.Instance.PhaseEnded)
            GameManager.Instance.EndDay(false);
    }
}

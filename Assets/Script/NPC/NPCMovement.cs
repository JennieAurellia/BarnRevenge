using TMPro;
using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patience = 20f;
    [SerializeField] private TMP_Text requestLabel;

    public ItemType Request { get; private set; }
    public bool AtCashier { get; private set; }

    private NPCSpawner owner;
    private Transform blocker;
    private bool onQueue;
    private bool finished;

    public void Init(ItemType request, NPCSpawner spawner)
    {
        Request = request;
        owner = spawner;

        if (requestLabel != null && GameManager.Instance != null)
            requestLabel.text = GameManager.Instance.GetItem(request).name;
    }

    private void Update()
    {
        if (finished) return;

        if (onQueue && !AtCashier && blocker == null)
            onQueue = false;

        if (!onQueue)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            return;
        }

        if (AtCashier)
        {
            patience -= Time.deltaTime;
            if (patience <= 0f) Leave(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (finished || onQueue) return;

        var cashier = other.GetComponentInParent<Cashier>();
        if (cashier != null)
        {
            onQueue = true;
            AtCashier = true;
            blocker = other.transform;
            cashier.Register(this);
            return;
        }

        var otherNpc = other.GetComponentInParent<NPCMovement>();
        if (otherNpc != null && otherNpc != this)
        {
            onQueue = true;
            blocker = otherNpc.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (AtCashier) return;

        var otherNpc = other.GetComponentInParent<NPCMovement>();
        if (otherNpc != null && otherNpc.transform == blocker)
        {
            onQueue = false;
            blocker = null;
        }
    }

    public void Serve()
    {
        if (!AtCashier || finished) return;
        Leave(true);
    }

    private void Leave(bool served)
    {
        finished = true;

        if (AtCashier && Cashier.Instance != null)
            Cashier.Instance.Unregister(this);

        if (!served && HealthManager.Instance != null)
            HealthManager.Instance.LoseLife();

        if (owner != null) owner.ReportFinished(served);

        Destroy(gameObject);
    }
}

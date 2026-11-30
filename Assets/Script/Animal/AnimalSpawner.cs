using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Pen
    {
        public AnimalType type;
        public GameObject prefab;
        public BoxCollider2D area;
    }

    [SerializeField] private Pen[] pens;
    [SerializeField] private BoxCollider2D[] sharedAreas;

    private bool hasFence;
    private Bounds fence;

    private void Start()
    {
        BuildFenceBounds();

        GameManager.Instance.OnUpgraded += HandleUpgraded;
        Sync();

        foreach (var m in FindObjectsByType<AnimalMovement>(FindObjectsSortMode.None))
            ApplyBounds(m);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnUpgraded -= HandleUpgraded;
    }

    private void HandleUpgraded(Upgrades u)
    {
        Sync();
    }

    private void BuildFenceBounds()
    {
        hasFence = false;

        if (sharedAreas != null)
            foreach (var a in sharedAreas) AddToFence(a);

        foreach (var pen in pens) AddToFence(pen.area);
    }

    private void AddToFence(BoxCollider2D a)
    {
        if (a == null) return;

        if (!hasFence) { fence = a.bounds; hasFence = true; }
        else fence.Encapsulate(a.bounds);
    }

    private void ApplyBounds(AnimalMovement m)
    {
        if (hasFence) m.SetBounds(fence);
    }

    private void Sync()
    {
        var gm = GameManager.Instance;
        var existing = FindObjectsByType<AnimalProducer>(FindObjectsSortMode.None);

        foreach (var pen in pens)
        {
            int have = 0;
            foreach (var a in existing)
                if (a.Type == pen.type) have++;

            int need = Mathf.Min(gm.GetAnimalSkill(pen.type).level, GameBalance.MaxAnimalLevel);
            for (int i = have; i < need; i++) Spawn(pen);
        }
    }

    private void Spawn(Pen pen)
    {
        if (pen.prefab == null)
        {
            Debug.LogError("AnimalSpawner: prefab untuk " + pen.type + " belum diisi.");
            return;
        }

        BoxCollider2D area = pen.area;
        if (area == null && sharedAreas != null && sharedAreas.Length > 0)
            area = sharedAreas[Random.Range(0, sharedAreas.Length)];

        Vector2 pos = transform.position;
        if (area != null)
        {
            Bounds b = area.bounds;
            pos = new Vector2(Random.Range(b.min.x, b.max.x), Random.Range(b.min.y, b.max.y));
        }

        var go = Instantiate(pen.prefab, pos, Quaternion.identity, transform);

        var mv = go.GetComponent<AnimalMovement>();
        if (mv != null) ApplyBounds(mv);
    }
}
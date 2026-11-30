using UnityEngine;

public class AnimalProducer : MonoBehaviour
{
    [SerializeField] private AnimalType type;
    [SerializeField] private float produceInterval = 5f;
    [SerializeField] private int maxStock = 3;
    [SerializeField] private int startStock = 1;
    [SerializeField] private GameObject productIndicator;

    public AnimalType Type => type;
    public int Stock { get; private set; }
    public bool HasProduct => Stock > 0;
    public Item Product => GameManager.Instance.GetProduct(type);

    private float timer;

    private void Start()
    {
        Stock = Mathf.Min(startStock, maxStock);
        RefreshIndicator();
    }

    private void Update()
    {
        if (Stock >= maxStock) { timer = 0f; return; }

        timer += Time.deltaTime;
        if (timer >= produceInterval)
        {
            timer = 0f;
            Stock++;
            RefreshIndicator();
        }
    }

    public bool TakeOne()
    {
        if (Stock <= 0) return false;
        Stock--;
        RefreshIndicator();
        return true;
    }

    private void RefreshIndicator()
    {
        if (productIndicator != null) productIndicator.SetActive(Stock > 0);
    }
}

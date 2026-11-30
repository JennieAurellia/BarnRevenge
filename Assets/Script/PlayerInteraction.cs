using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerInteraction : MonoBehaviour
{
    [Header("Jangkauan")]
    [SerializeField] private float animalRange = 1.2f;
    [SerializeField] private float cashierRange = 2f;

    [Header("Ambil produk")]
    [SerializeField] private float pickupDuration = 0.8f;
    [SerializeField] private Animator animator;
    [SerializeField] private string pickupTrigger = "Pickup";

    [Header("UI")]
    [SerializeField] private GameObject interactPrompt;

    public bool IsBusy { get; private set; }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.PhaseEnded || IsBusy || Time.timeScale == 0f)
        {
            SetPrompt(false);
            return;
        }

        SetPrompt(CanServe() != null || CanPickup() != null);

        if (InteractPressed()) Interact();
    }

    public void Interact()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.PhaseEnded || IsBusy || Time.timeScale == 0f) return;

        var customer = CanServe();
        if (customer != null)
        {
            Serve(customer);
            return;
        }

        var animal = CanPickup();
        if (animal != null)
            StartCoroutine(PickupRoutine(animal));
    }

    private NPCMovement CanServe()
    {
        var cashier = Cashier.Instance;
        if (cashier == null || cashier.Current == null) return null;
        if (Vector2.Distance(transform.position, cashier.transform.position) > cashierRange) return null;

        var customer = cashier.Current;
        var item = GameManager.Instance.GetItem(customer.Request);
        return item.itemCount > 0 ? customer : null;
    }

    private void Serve(NPCMovement customer)
    {
        var gm = GameManager.Instance;
        var item = gm.GetItem(customer.Request);

        if (!item.sellItem()) return;

        gm.AddMoney(CurrType.DayMoney, item.sellValue);
        customer.Serve();
    }

    private AnimalProducer CanPickup()
    {
        if (!GameManager.Instance.CanCarryMore) return null;

        var animal = FindNearestAnimal();
        return (animal != null && animal.HasProduct) ? animal : null;
    }

    private IEnumerator PickupRoutine(AnimalProducer animal)
    {
        IsBusy = true;
        if (animator != null) animator.SetTrigger(pickupTrigger);

        yield return new WaitForSeconds(pickupDuration);

        if (animal != null && GameManager.Instance.CanCarryMore && animal.TakeOne())
            animal.Product.AddItem();

        IsBusy = false;
    }

    private AnimalProducer FindNearestAnimal()
    {
        AnimalProducer best = null;
        float bestDist = float.MaxValue;

        foreach (var hit in Physics2D.OverlapCircleAll(transform.position, animalRange))
        {
            var a = hit.GetComponentInParent<AnimalProducer>();
            if (a == null) continue;

            float d = Vector2.Distance(transform.position, a.transform.position);
            if (d < bestDist) { bestDist = d; best = a; }
        }
        return best;
    }

    private bool InteractPressed()
    {
    #if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
    #else
        return Input.GetKeyDown(KeyCode.E);
    #endif
    }

    private void SetPrompt(bool v)
    {
        if (interactPrompt != null && interactPrompt.activeSelf != v)
            interactPrompt.SetActive(v);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, animalRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, cashierRange);
    }
}

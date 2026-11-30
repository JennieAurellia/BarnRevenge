using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeKey key;
    [SerializeField] private string displayName = "Upgrade";
    [SerializeField] private TMP_Text label;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void OnClick()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;
        gm.TryUpgrade(gm.GetUpgrade(key));
    }

    private void Refresh()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        var u = gm.GetUpgrade(key);
        bool maxed = gm.IsMaxed(u);
        bool canAfford = !maxed && gm.GetMoney(u.currType) >= u.upgradeCost;

        button.interactable = canAfford;

        if (label == null) return;

        string cost = maxed ? "MAX" : u.upgradeCost.ToString();
        string extra = (u is Item it) ? "  (jual " + it.sellValue + ")" : "";
        label.text = displayName + "  Lv." + u.level + "  |  " + cost + extra;
    }
}

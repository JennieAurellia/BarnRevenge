using UnityEngine;

[System.Serializable]
public class Item : Upgrades
{
    [SerializeField] private int _itemCount;
    [SerializeField] private float _sellBase;
    [SerializeField] private float _sellMultiplier;

    public int itemCount { get { return _itemCount; } protected set { _itemCount = value; } }
    public float sellBase { get { return _sellBase; } protected set { _sellBase = value; } }
    public float sellMultiplier { get { return _sellMultiplier; } protected set { _sellMultiplier = value; } }

    public float sellValue => GameBalance.ItemSellValue(sellBase, sellMultiplier, level);
    public override float upgradeCost => GameBalance.ItemBuyCost(upgradeCostBase, upgradeCostMultiplier, level);

    public Item(string Name, int Level, int ItemCount, float SellBase, float SellMultiplier,
                float UpgradeCostBase, float UpgradeCostMultiplier, CurrType currType)
        : base(Name, Level, UpgradeCostBase, UpgradeCostMultiplier, currType)
    {
        itemCount = ItemCount;
        sellBase = SellBase;
        sellMultiplier = SellMultiplier;
    }

    public void AddItem()
    {
        itemCount++;
    }

    public bool sellItem()
    {
        if (itemCount <= 0) return false;
        itemCount--;
        return true;
    }
}

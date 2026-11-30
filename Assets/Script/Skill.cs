using UnityEngine;

[System.Serializable]
public class Skill : Upgrades
{
    public override float upgradeCost => GameBalance.SkillCost(upgradeCostBase, upgradeCostMultiplier, level);
    public Skill(string Name, int Level, float UpgradeCostBase, float UpgradeCostMultiplier, CurrType currType) : base (Name, Level, UpgradeCostBase, UpgradeCostMultiplier, currType)
    {
        
    }
}

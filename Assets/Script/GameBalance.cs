using UnityEngine;

public static class GameBalance
{
    
    public static int Round(double x) =>
        (int)System.Math.Round(x, System.MidpointRounding.AwayFromZero);

    public const float StartDayMoney = 100f;
    public const float StartNightMoney = 100f;

    public const int MaxAnimalLevel = 10;

    public static float ItemBuyCost(float b, float exp, int lvl) => Round(b * System.Math.Pow(lvl, exp));
    public static float ItemSellValue(float b, float ratio, int lvl) => Round(b * System.Math.Pow(ratio, lvl - 1));
    public static float SkillCost(float b, float ratio, int lvl) => Round(b * System.Math.Pow(ratio, lvl - 1));

    public static int CustomerCount(int day) => Round(8 + 2 * day + 0.1 * day * day);

    public static readonly float[] CustomerShare = { 0.28f, 0.27f, 0.23f, 0.22f };

    public static ItemType PickCustomerItem()
    {
        float r = Random.value, sum = 0f;
        for (int i = 0; i < CustomerShare.Length; i++)
        {
            sum += CustomerShare[i];
            if (r <= sum) return (ItemType)i;
        }
        return ItemType.Susu;
    }

    public static float PlayerMoveSpeed(int lvl) => 5f + 0.3f * (lvl - 1);
    public static int BackpackCapacity(int lvl) => 10 + 2 * (lvl - 1);

    static readonly double[] enemyBaseHp = { 12, 20, 32, 48 };
    static readonly double[] enemyHpRatio = { 1.22, 1.24, 1.26, 1.28 };

    public static int EnemyHp(int kind, int lvl) =>
        Round(enemyBaseHp[kind] * System.Math.Pow(enemyHpRatio[kind], lvl - 1));
    public static float EnemyAttack(int lvl) => (float)(4 * System.Math.Pow(1.12, lvl - 1));
    public static int EnemyCount(int lvl) => Round(10 + 1.4 * lvl);
    public static int CoinPerKill(int lvl) => Round(12 * System.Math.Pow(1.26, lvl - 1));

    public static float PlayerMaxHp(int lvl) => (float)(100 * System.Math.Pow(1.12, lvl - 1));
    public static float PlayerAttack(int lvl) => (float)(8 * System.Math.Pow(1.2, lvl - 1));
    public static float PlayerAttackSpeed(int lvl) => (float)(1 * System.Math.Pow(1.04, lvl - 1));
}

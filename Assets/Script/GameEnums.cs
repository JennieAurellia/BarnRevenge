public enum AnimalType { Ayam, Sapi, Domba, Babi }

public enum ItemType { Susu, Telur, BuluDomba, LemakBabi }

public enum PhaseOutcome
{
    DayCompleted,
    DayFailed,
    NightCompleted,
    NightFailed,
    GameOver
}

public enum UpgradeKey
{
    ItemSusu, ItemTelur, ItemBuluDomba, ItemLemakBabi,
    SkillMoveSpeed,
    CapacityAyam, CapacitySapi, CapacityDomba, CapacityBabi,
    CapacityBackpack,
    SkillHp, SkillAtk, SkillAtkSpeed
}

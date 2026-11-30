using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Nama scene (harus ada di Build Profiles)")]
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private string daySceneName = "Day";
    [SerializeField] private string nightSceneName = "Night";

    private string saveFilePath;
    private bool loading;

    #region ===== Lifecycle =====
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        string folder = Path.Combine(Application.persistentDataPath, "Save");
        Directory.CreateDirectory(folder);
        saveFilePath = Path.Combine(folder, "save.json");

        SceneManager.sceneLoaded += OnSceneLoaded;
        ResetRunData();
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        loading = false;
        PhaseEnded = false;
        Time.timeScale = 1f;
    }
    #endregion

    #region ===== Data run =====
    public float DayMoney { get; private set; }
    public float NightMoney { get; private set; }
    public int CurrentDay { get; private set; }
    public bool DayFailed { get; private set; }

    private void ResetRunData()
    {
        DayMoney = GameBalance.StartDayMoney;
        NightMoney = GameBalance.StartNightMoney;
        CurrentDay = 1;
        DayFailed = false;
        PhaseEnded = false;
        InisiateItems();
        InisiateSkills();
    }
    #endregion

    #region ===== Uang =====
    public float GetMoney(CurrType type)
    {
        return type == CurrType.DayMoney ? DayMoney : NightMoney;
    }

    public void AddMoney(CurrType type, float amount)
    {
        if (type == CurrType.DayMoney) DayMoney += amount;
        else NightMoney += amount;
    }

    public bool TrySpend(CurrType type, float amount)
    {
        if (GetMoney(type) < amount) return false;
        AddMoney(type, -amount);
        return true;
    }
    #endregion

    #region ===== Items =====
    public Item itemSusu, itemTelur, itemBuluDomba, itemLemakBabi;

    private void InisiateItems()
    {
        itemSusu = new Item("Susu", 1, 0, 15f, 1.24f, 1.5f, 1.15f, CurrType.NightMoney);
        itemTelur = new Item("Telur", 1, 0, 12f, 1.22f, 1.2f, 1.15f, CurrType.NightMoney);
        itemBuluDomba = new Item("Bulu Domba", 1, 0, 25f, 1.26f, 2.5f, 1.18f, CurrType.NightMoney);
        itemLemakBabi = new Item("Lemak Babi", 1, 0, 35f, 1.28f, 3.5f, 1.2f, CurrType.NightMoney);
    }

    private List<Item> ItemList()
    {
        return new List<Item> { itemSusu, itemTelur, itemBuluDomba, itemLemakBabi };
    }

    public Item GetItem(ItemType t)
    {
        switch (t)
        {
            case ItemType.Susu: return itemSusu;
            case ItemType.Telur: return itemTelur;
            case ItemType.BuluDomba: return itemBuluDomba;
            default: return itemLemakBabi;
        }
    }

    public Item GetProduct(AnimalType a)
    {
        switch (a)
        {
            case AnimalType.Ayam: return itemTelur;
            case AnimalType.Sapi: return itemSusu;
            case AnimalType.Domba: return itemBuluDomba;
            default: return itemLemakBabi;
        }
    }
    #endregion

    #region ===== Skills =====
    public Skill skillAtk, skillAtkSpeed, skillHp, skillMoveSpeed;
    public Skill skillCapacityChiken, skillCapacityPig, skillCapacitySheep, skillCapacityCow, skillCapacityBackPack;

    private void InisiateSkills()
    {
        skillHp = new Skill("Hp", 1, 43f, 1.42f, CurrType.DayMoney);
        skillAtk = new Skill("Atk", 1, 51f, 1.42f, CurrType.DayMoney);
        skillAtkSpeed = new Skill("Atk Speed", 1, 56f, 1.42f, CurrType.DayMoney);

        skillMoveSpeed = new Skill("MoveSpeed", 1, 20f, 1.28f, CurrType.NightMoney);
        skillCapacityChiken = new Skill("CapacityChiken", 1, 24f, 1.24f, CurrType.NightMoney);
        skillCapacityPig = new Skill("CapacityPig", 1, 36f, 1.28f, CurrType.NightMoney);
        skillCapacitySheep = new Skill("CapacitySheep", 1, 28f, 1.25f, CurrType.NightMoney);
        skillCapacityCow = new Skill("CapacityCow", 1, 32f, 1.26f, CurrType.NightMoney);
        skillCapacityBackPack = new Skill("CapacityBackPack", 1, 40f, 1.27f, CurrType.NightMoney);
    }

    private List<Skill> SkillList()
    {
        return new List<Skill>
        {
            skillAtk, skillAtkSpeed, skillHp, skillMoveSpeed,
            skillCapacityChiken, skillCapacityPig, skillCapacitySheep,
            skillCapacityCow, skillCapacityBackPack
        };
    }

    public Skill GetAnimalSkill(AnimalType a)
    {
        switch (a)
        {
            case AnimalType.Ayam: return skillCapacityChiken;
            case AnimalType.Sapi: return skillCapacityCow;
            case AnimalType.Domba: return skillCapacitySheep;
            default: return skillCapacityPig;
        }
    }

    public bool IsAnimalSkill(Upgrades u)
    {
        return u == skillCapacityChiken || u == skillCapacityCow ||
               u == skillCapacitySheep || u == skillCapacityPig;
    }
    #endregion

    #region ===== Upgrade =====
    public event Action<Upgrades> OnUpgraded;

    public Upgrades GetUpgrade(UpgradeKey k)
    {
        switch (k)
        {
            case UpgradeKey.ItemSusu: return itemSusu;
            case UpgradeKey.ItemTelur: return itemTelur;
            case UpgradeKey.ItemBuluDomba: return itemBuluDomba;
            case UpgradeKey.ItemLemakBabi: return itemLemakBabi;
            case UpgradeKey.SkillMoveSpeed: return skillMoveSpeed;
            case UpgradeKey.CapacityAyam: return skillCapacityChiken;
            case UpgradeKey.CapacitySapi: return skillCapacityCow;
            case UpgradeKey.CapacityDomba: return skillCapacitySheep;
            case UpgradeKey.CapacityBabi: return skillCapacityPig;
            case UpgradeKey.CapacityBackpack: return skillCapacityBackPack;
            case UpgradeKey.SkillHp: return skillHp;
            case UpgradeKey.SkillAtk: return skillAtk;
            default: return skillAtkSpeed;
        }
    }

    public bool IsMaxed(Upgrades u)
    {
        return IsAnimalSkill(u) && u.level >= GameBalance.MaxAnimalLevel;
    }

    public bool TryUpgrade(Upgrades u)
    {
        if (IsMaxed(u)) return false;
        if (!TrySpend(u.currType, u.upgradeCost)) return false;

        u.Upgrade();
        OnUpgraded?.Invoke(u);
        return true;
    }
    #endregion

    #region ===== Backpack =====
    public int BackpackCapacity => GameBalance.BackpackCapacity(skillCapacityBackPack.level);

    public int CarriedCount =>
        itemSusu.itemCount + itemTelur.itemCount + itemBuluDomba.itemCount + itemLemakBabi.itemCount;

    public bool CanCarryMore => CarriedCount < BackpackCapacity;
    #endregion

    #region ===== Alur fase =====
    public bool PhaseEnded { get; private set; }
    public PhaseOutcome LastOutcome { get; private set; }
    public event Action<PhaseOutcome> OnPhaseEnded;

    public void EndDay(bool failed)
    {
        if (PhaseEnded) return;
        PhaseEnded = true;
        DayFailed = failed;
        LastOutcome = failed ? PhaseOutcome.DayFailed : PhaseOutcome.DayCompleted;
        Time.timeScale = 0f;
        OnPhaseEnded?.Invoke(LastOutcome);
    }

    public void EndNight(bool playerDied)
    {
        if (PhaseEnded) return;
        PhaseEnded = true;

        if (playerDied && DayFailed) LastOutcome = PhaseOutcome.GameOver;
        else LastOutcome = playerDied ? PhaseOutcome.NightFailed : PhaseOutcome.NightCompleted;

        Time.timeScale = 0f;
        OnPhaseEnded?.Invoke(LastOutcome);
    }

    public void Proceed()
    {
        if (loading) return;

        switch (LastOutcome)
        {
            case PhaseOutcome.DayCompleted:
            case PhaseOutcome.DayFailed:
                SaveGame();
                LoadScene(nightSceneName);
                break;

            case PhaseOutcome.NightCompleted:
            case PhaseOutcome.NightFailed:
                CurrentDay++;
                DayFailed = false;
                SaveGame();
                LoadScene(daySceneName);
                break;

            case PhaseOutcome.GameOver:
                StartNewRun();
                break;
        }
    }

    public void StartNewRun()
    {
        if (loading) return;
        ResetRunData();
        LoadScene(daySceneName);
    }

    public void GoToMenu()
    {
        if (loading) return;
        ResetRunData();
        LoadScene(menuSceneName);
    }

    private void LoadScene(string sceneName)
    {
        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    #endregion

    #region ===== Save =====
    public void SaveGame()
    {
        Save data = new Save
        {
            skills = SkillList(),
            items = ItemList(),
            dayMoney = DayMoney,
            nightMoney = NightMoney,
            currentDay = CurrentDay
        };

        File.WriteAllText(saveFilePath, JsonUtility.ToJson(data, true));
    }
    #endregion
}

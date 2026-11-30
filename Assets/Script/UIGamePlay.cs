using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGamePlay : MonoBehaviour
{
    public enum SceneMode { Day, Night }

    [SerializeField] private SceneMode mode = SceneMode.Day;

    [Header("Uang (Day & Night)")]
    public TMP_Text dayMoneyTxt;
    public TMP_Text nightMoneyTxt;
    public TMP_Text dayCountTxt;

    [Header("DAY HUD")]
    public GameObject dayHudRoot;
    public TMP_Text itemCountSusuTxt;
    public TMP_Text itemCountTelurTxt;
    public TMP_Text itemCountBuluDombaTxt;
    public TMP_Text itemCountLemakBabiTxt;
    public TMP_Text backpackTxt;
    public Image[] hearts;
    public TMP_Text customerTxt;
    public NPCSpawner npcSpawner;

    [Header("NIGHT HUD")]
    public GameObject nightHudRoot;
    public EntityPlayer playerEntity;
    public Image hpFill;
    public TMP_Text hpTxt;
    [SerializeField] private float hpSmoothSpeed = 8f;
    public NightManager nightManager;
    public TMP_Text enemyTxt;

    [Header("Popup upgrade")]
    public GameObject upgradePopup;

    [Header("Result")]
    public GameObject resultPanel;
    public TMP_Text resultTitleTxt;
    public TMP_Text resultMessageTxt;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverTxt;

    private void Start()
    {
        var gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogError("UIGamePlay: GameManager tidak ada. Mulai dari scene Menu, atau taruh GameManager di scene ini.");
            enabled = false;
            return;
        }

        SetActive(dayHudRoot, mode == SceneMode.Day);
        SetActive(nightHudRoot, mode == SceneMode.Night);
        SetActive(upgradePopup, false);
        SetActive(resultPanel, false);
        SetActive(gameOverPanel, false);

        gm.OnPhaseEnded += ShowPhaseEnd;

        if (mode == SceneMode.Day && HealthManager.Instance != null)
        {
            HealthManager.Instance.OnLivesChanged += UpdateHearts;
            UpdateHearts(HealthManager.Instance.CurrentLives);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPhaseEnded -= ShowPhaseEnd;
        if (HealthManager.Instance != null)
            HealthManager.Instance.OnLivesChanged -= UpdateHearts;
    }

    private void Update()
    {
        UpdateMoney();
        if (mode == SceneMode.Day) UpdateDayHud();
        else UpdateNightHud();
    }

    // ===================== Tampilan =====================
    private void UpdateMoney()
    {
        var gm = GameManager.Instance;
        SetText(dayMoneyTxt, "Uang Siang: " + Mathf.RoundToInt(gm.DayMoney));
        SetText(nightMoneyTxt, "Uang Malam: " + Mathf.RoundToInt(gm.NightMoney));
        SetText(dayCountTxt, "Hari " + gm.CurrentDay);
    }

    private void UpdateDayHud()
    {
        var gm = GameManager.Instance;
        SetText(itemCountSusuTxt, "S: " + gm.itemSusu.itemCount);
        SetText(itemCountTelurTxt, "T: " + gm.itemTelur.itemCount);
        SetText(itemCountBuluDombaTxt, "B: " + gm.itemBuluDomba.itemCount);
        SetText(itemCountLemakBabiTxt, "L: " + gm.itemLemakBabi.itemCount);
        SetText(backpackTxt, "Tas: " + gm.CarriedCount + "/" + gm.BackpackCapacity);

        if (npcSpawner != null)
            SetText(customerTxt, "Customer: " + npcSpawner.Finished + "/" + npcSpawner.Total);
    }

    private void UpdateHearts(int lives)
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < lives;
    }

    private void UpdateNightHud()
    {
        if (playerEntity != null)
        {
            float target = playerEntity.MaxHP > 0f ? playerEntity.PlayerHP / playerEntity.MaxHP : 0f;

            if (hpFill != null)
                hpFill.fillAmount = Mathf.Lerp(hpFill.fillAmount, target, hpSmoothSpeed * Time.unscaledDeltaTime);

            SetText(hpTxt, Mathf.CeilToInt(playerEntity.PlayerHP) + " / " + Mathf.CeilToInt(playerEntity.MaxHP));
        }

        if (nightManager != null)
            SetText(enemyTxt, "Musuh: " + nightManager.Killed + "/" + nightManager.Total);
    }

    // ===================== Hasil fase =====================
    private void ShowPhaseEnd(PhaseOutcome outcome)
    {
        var gm = GameManager.Instance;
        SetActive(upgradePopup, false);

        if (outcome == PhaseOutcome.GameOver)
        {
            SetActive(gameOverPanel, true);
            SetText(gameOverTxt, "Game Over\nKamu kalah di siang dan malam hari ke-" + gm.CurrentDay);
            return;
        }

        SetActive(resultPanel, true);

        switch (outcome)
        {
            case PhaseOutcome.DayCompleted:
                SetText(resultTitleTxt, "Siang Selesai");
                SetText(resultMessageTxt, "Uang siang: " + Mathf.RoundToInt(gm.DayMoney) + "\nSaatnya bertarung di malam hari!");
                break;
            case PhaseOutcome.DayFailed:
                SetText(resultTitleTxt, "Customer Kabur Terlalu Banyak!");
                SetText(resultMessageTxt, "Siang berakhir lebih awal.\nUang siang: " + Mathf.RoundToInt(gm.DayMoney) + "\nLanjut ke malam hari.");
                break;
            case PhaseOutcome.NightCompleted:
                SetText(resultTitleTxt, "Malam Selesai");
                SetText(resultMessageTxt, "Semua musuh dikalahkan.\nUang malam: " + Mathf.RoundToInt(gm.NightMoney));
                break;
            case PhaseOutcome.NightFailed:
                SetText(resultTitleTxt, "Kamu Kalah di Malam Hari");
                SetText(resultMessageTxt, "Siangmu berhasil, jadi kamu masih bisa lanjut.\nUang malam: " + Mathf.RoundToInt(gm.NightMoney));
                break;
        }
    }

    // ===================== Tombol =====================
    public void OpenPopup()
    {
        if (GameManager.Instance.PhaseEnded) return;
        SetActive(upgradePopup, true);
        Time.timeScale = 0f;
    }

    public void ClosePopup()
    {
        SetActive(upgradePopup, false);
        if (!GameManager.Instance.PhaseEnded) Time.timeScale = 1f;
    }

    public void OnContinueClicked() { GameManager.Instance.Proceed(); }
    public void OnRestartClicked() { GameManager.Instance.StartNewRun(); }
    public void OnMenuClicked() { GameManager.Instance.GoToMenu(); }

    private static void SetText(TMP_Text t, string s) { if (t != null) t.text = s; }
    private static void SetActive(GameObject o, bool v) { if (o != null) o.SetActive(v); }
}

using System;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public static HealthManager Instance { get; private set; }

    [SerializeField] private int maxLives = 3;

    public int CurrentLives { get; private set; }
    public int MaxLives => maxLives;

    public event Action<int> OnLivesChanged;

    private void Awake()
    {
        Instance = this;
        CurrentLives = maxLives;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        OnLivesChanged?.Invoke(CurrentLives);
    }

    public void LoseLife()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.PhaseEnded) return;

        CurrentLives = Mathf.Max(0, CurrentLives - 1);
        OnLivesChanged?.Invoke(CurrentLives);

        if (CurrentLives <= 0)
            gm.EndDay(true);
    }
}

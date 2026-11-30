using UnityEngine;

public class Cashier : MonoBehaviour
{
    public static Cashier Instance { get; private set; }
    public NPCMovement Current { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Register(NPCMovement npc)
    {
        Current = npc;
    }

    public void Unregister(NPCMovement npc)
    {
        if (Current == npc) Current = null;
    }
}

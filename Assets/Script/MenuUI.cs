using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public void Play()
    {
        GameManager.Instance.StartNewRun();
    }

    public void Quit()
    {
        Application.Quit();
    }
}

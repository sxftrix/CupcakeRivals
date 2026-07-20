using UnityEngine;

public class Start : MonoBehaviour
{
    void OnDisable()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.StartGame();
        }
        else
        {
            Debug.LogWarning("PanelStartTrigger: No GameManager found in scene!");
        }
    }
}
using UnityEngine;

public class Toggle : MonoBehaviour
{
    public GameObject panel;

    public void TogglePanel()
    {
        if (panel != null)
        {
            bool isActive = panel.activeSelf;
            panel.SetActive(!isActive);
        }
    }
}
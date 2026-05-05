using UnityEngine;
using UnityEngine.UI;

public class ClothingCategory : MonoBehaviour
{
    public Toggle categoryToggle;
    public GameObject categoryPanel;

    void Start()
    {
        if (categoryToggle != null)
            categoryToggle.onValueChanged.AddListener(OnToggleChanged);
        if (categoryPanel != null)
            categoryPanel.SetActive(false);
    }

    public void OnToggleChanged(bool isOn)
    {
        if (categoryPanel != null)
            categoryPanel.SetActive(isOn);
    }
}

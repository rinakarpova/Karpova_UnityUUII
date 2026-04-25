using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelector : MonoBehaviour
{
    public TMP_Dropdown characterDropdown;
    public GameObject character1Object;
    public GameObject character2Object;
    public TextMeshProUGUI characterDescriptionText;

    private string[] descriptions = new string[]
    {
        "Varonis 1: Specigs karotajs no ziemeliem. Vins ir drosmigs un uticams.",
        "Varonis 2: Gudra burve no dienvidiem. Vina parpvalda uguns magiju."
    };

    void Start()
    {
        OnCharacterChanged(0);
    }

    public void OnCharacterChanged(int index)
    {
        if (character1Object != null) character1Object.SetActive(false);
        if (character2Object != null) character2Object.SetActive(false);

        if (index == 0 && character1Object != null) character1Object.SetActive(true);
        if (index == 1 && character2Object != null) character2Object.SetActive(true);

        if (characterDescriptionText != null && index < descriptions.Length)
            characterDescriptionText.text = descriptions[index];
    }
}

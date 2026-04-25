using UnityEngine;
using TMPro;

public class CharacterInfo : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public TMP_InputField birthYearInputField;
    public TextMeshProUGUI resultText;

    public void OnApplyButtonClicked()
    {
        string heroName = nameInputField.text;
        string birthYearText = birthYearInputField.text;

        if (string.IsNullOrEmpty(heroName) || string.IsNullOrEmpty(birthYearText))
        {
            resultText.text = "Ludzu ievadi vardu un dzimsanas gadu!";
            return;
        }

        if (!int.TryParse(birthYearText, out int birthYear))
        {
            resultText.text = "Dzimsanas gada jabut skaitlim!";
            return;
        }

        int age = System.DateTime.Now.Year - birthYear;
        resultText.text = "Supervaronis " + heroName + " ir " + age + " gadus vecs!";
    }
}

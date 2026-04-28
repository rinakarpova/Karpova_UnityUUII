using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    public RectTransform character;

    public TMP_InputField nameInput;
    public TMP_InputField yearInput;
    public TMP_Text resultText;

    public void OnWidthChanged(float value)
    {
        if (character == null) return;

        float size = 100f + value * 200f;
        character.sizeDelta = new Vector2(size, size);
    }

    public void ShowResult()
    {
        string name = nameInput.text;
        string year = yearInput.text;

        resultText.text = name + " ir dzimis/dzimusi " + year + ". gadā.";
    }
}
using UnityEngine;
using UnityEngine.UI;

public class CharacterSizer : MonoBehaviour
{
    public Slider heightSlider;
    public Slider widthSlider;
    public Transform characterTransform;

    void Start()
    {
        if (heightSlider != null)
            heightSlider.onValueChanged.AddListener(OnHeightChanged);
        if (widthSlider != null)
            widthSlider.onValueChanged.AddListener(OnWidthChanged);
    }

    public void OnHeightChanged(float value)
    {
        if (characterTransform == null) return;
        Vector3 scale = characterTransform.localScale;
        scale.y = value;
        characterTransform.localScale = scale;
    }

    public void OnWidthChanged(float value)
    {
        if (characterTransform == null) return;
        Vector3 scale = characterTransform.localScale;
        scale.x = value;
        characterTransform.localScale = scale;
    }
}

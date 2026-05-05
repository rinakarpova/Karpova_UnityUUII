using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public GameObject[] characters;

    public void SelectCharacter(int index)
    {
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActive(i == index);
        }
    }
}
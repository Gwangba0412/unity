using UnityEngine;

public class CharacterSelect : MonoBehaviour
{   
    public int id;

    public void chooseCharacter()
    {
        PlayerPrefs.SetInt("PlayerId", id);
        PlayerPrefs.Save();
        Debug.Log(id);
    }
}

using UnityEngine;

public class StageMusicChanger : MonoBehaviour
{
    public AudioClip stageMusic;
    BGMManager bgmManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(BGMManager.instance != null)
        {
            BGMManager.instance.ChangeBGM(stageMusic);
            Debug.Log("À½¾Ç Å´");
        }

    }

 
}

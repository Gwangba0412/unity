using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class BGMManager : MonoBehaviour
{
    public AudioSource BGMaud;
    public AudioSource SFXaud;
    
    public AudioClip[] stageMusic;
    public static BGMManager instance;
    public AudioClip clickSound;
    public AudioClip nowStageMusic;
    bool isfading = false;
    void Awake()
    {   
        // 다시 처음화면으로 돌아왔을 때 중복생성을 방지하기위한 싱글톤 방식
       if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }

        
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬 내의 모든 오브젝트 중 "SoundButton" 태그를 가진 것들을 찾음
        GameObject[] buttons = GameObject.FindGameObjectsWithTag("SoundButton");

        foreach (GameObject obj in buttons)
        {
            Button btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                // 중복 방지 후 클릭 소리 연결
                btn.onClick.RemoveListener(ClickSound);
                btn.onClick.AddListener(ClickSound);
                
            }
        }
    }
    public void ChangeBGM(AudioClip nextClip)
    {
        
        if (nextClip == null) 
        {
            return;
        }
        if (BGMaud.clip != null && BGMaud.clip.name == nextClip.name)
        {
            return;
        }
        Debug.Log("지금 들어온 곡: " + nextClip.name);
        nowStageMusic = nextClip;
        StopAllCoroutines();
        StartCoroutine(CrossFadeBGM(nextClip));
    }
    
    public IEnumerator CrossFadeBGM(AudioClip newClip)
    {
        isfading = true;
        float duration = 1.0f; //페이드 시간 (1초)
        float currentTime = 0;
        float startVolume = BGMaud.volume;

        // 1. 현재 음악 볼륨 줄이기
        if (BGMaud.volume != 0) // 현재 볼륨 0이면 줄이기 스킵하고 바로 키움
        {
            while (currentTime < duration)
            {
                currentTime += Time.deltaTime;
                BGMaud.volume = Mathf.Lerp(startVolume, 0, currentTime / duration);
                yield return null;
            }
        }

        // 2. 음악 교체
        BGMaud.clip = newClip;
        BGMaud.Play();

        // 3. 다시 볼륨 키우기
        currentTime = 0;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            BGMaud.volume = Mathf.Lerp(0, 1, currentTime / duration);
            yield return null;
        }
        isfading = false;
    }
   
    // 음악을 즉시 바꾸고 싶을 때
    public void ChangeBGMInstantly(AudioClip newClip)
    {
        nowStageMusic = newClip;
        StopAllCoroutines();

        BGMaud.volume = 1.0f;

        BGMaud.clip = newClip;
        BGMaud.Play(); 
    }

    public void ClickSound()
    {
        SFXaud.Play();
        
    }
    public void Mute()
    {
        if (isfading)
        {
            StopAllCoroutines();
        }
       BGMaud.volume = 0f;
    }
   
}

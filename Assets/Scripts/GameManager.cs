using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    BGMManager bgmManager;
    public bool isPausing;
    public List<CharacterData> allCharacters;
    public Animator anim;
    public float jumpPower;

    void Awake()
    { 
        bgmManager = FindFirstObjectByType<BGMManager>();
    }
    public void pauseGame()
    {
        Time.timeScale = 0f;
        isPausing = true;
        Debug.Log("게임 퍼즈됨");
    }

    public void resumeGame()
    {
        Time.timeScale = 1f;
        isPausing = false;
        Debug.Log("게임 재개됨");
    }

    public void retryGame()
    {
        resumeGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        bgmManager.StartCoroutine(bgmManager.CrossFadeBGM(bgmManager.nowStageMusic));
        Debug.Log("게임 재시작");
    }
    public void LoadNextScene()
    {

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        {

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.Log("게임 클리어!");
            }
        }
    }
  
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void ChangeCharacter(int id)
    {
        CharacterData selected = allCharacters.Find(x => x.characterID == id);

        if (selected != null)
        {
            // 애니메이터 컨트롤러 자체를 해당 캐릭터용으로 교체
            anim.runtimeAnimatorController = selected.animatorController;
            jumpPower = selected.jumpPower;
        }
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }
}


using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Agava.YandexGames;

public class LevelSelector : MonoBehaviour
{
    public int level;
    public Text leveltext;

    private void Start()
    {
        leveltext.text = level.ToString();
    }

    public void OpenTestScene()
    {
        ShowAdsBanner();
        SceneManager.LoadScene("TestLevel");
    }
    
    public void OpenScene()
    {
        ShowAdsBanner();
        SceneManager.LoadScene("Level " + level.ToString());
    }

    public void ShowAdsBanner()
    {
        Time.timeScale = 0f;
#if !UNITY_EDITOR
        InterstitialAd.Show();  
#endif
        Time.timeScale = 1f;
    }
}

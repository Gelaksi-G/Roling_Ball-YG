using UnityEngine;
using UnityEngine.SceneManagement;
using Agava.YandexGames;
using UnityEngine.UI;

public class PauseActivator : MonoBehaviour
{
    public GameObject panel;
    public GameObject finalPanel;
    public GameObject pause_button;
    public GameObject resume_bn;
    public GameObject next_bn;

    public string receivedData;

    public Text cloudDataTestButtonText;

    [SerializeField] private int finalLevel = 9;

    public LevelSelectorBlock levelSelectorBlock;
    public string nextLevel = "Level 2";
    public int levelToUnlock = 2;


    public void Pause()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 0);
    }
    public void OpenMenuScene()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    public void PlayerWin()
    {
        Pause();

        pause_button.SetActive(false);
        resume_bn.SetActive(false);
        next_bn.SetActive(true);

        if (levelToUnlock == finalLevel)
        {
            finalPanel.SetActive(true);
        }


        if (levelToUnlock > Agava.YandexGames.Utility.PlayerPrefs.GetInt("levelReached"))
        {
            SaveCompletedLevels();
        }

    }
    public void NextLevel()
    {
        ShowAdsBanner();
        panel.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void CloseFinalPanel()
    {
        finalPanel.SetActive(false);
    }

    public void UnlockAllLevels()
    {
        levelToUnlock = 8;
        PlayerWin();
    }

    public void SaveCompletedLevels()
    {
        Agava.YandexGames.Utility.PlayerPrefs.SetInt("levelReached", levelToUnlock);

#if !UNITY_EDITOR
            Agava.YandexGames.Utility.PlayerPrefs.Save(); 
#endif
    }

    public void CloudDataTestButton()
    {
#if !UNITY_EDITOR
        Agava.YandexGames.PlayerAccount.GetCloudSaveData((data) => Agava.YandexGames.Utility.PlayerPrefs.ParseAndApplyData(data));
        Agava.YandexGames.PlayerAccount.GetCloudSaveData((data) => cloudDataTestButtonText.text = data);
#endif


        Debug.Log("Данные из облока получены");
    }

    public void ShowAdsBanner()
    {
#if !UNITY_EDITOR
        InterstitialAd.Show(); 
#endif
    }
}

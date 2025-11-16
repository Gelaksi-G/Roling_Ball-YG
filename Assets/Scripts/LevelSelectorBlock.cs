using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectorBlock : MonoBehaviour
{
    public Button[] levelButtons;
    public int levelReached;

    public Text CloudDataSuttonText;
    public Text CloudDataSuttonText2;

    private void Awake()
    {
        LevelButtonClosure();
    }
    void Start()
    {
        LevelButtonClosure();
    }
    public void RestartProgres()
    {
        int reset = 1;
        Agava.YandexGames.Utility.PlayerPrefs.SetInt("levelReached", reset);

#if !UNITY_EDITOR
        Agava.YandexGames.Utility.PlayerPrefs.Save();
#endif

        LevelButtonClosure();
    }
    
    public void LevelButtonClosure()
    {

        System.Action actionTest = () => TestCloudButton();

#if !UNITY_EDITOR
        Agava.YandexGames.Utility.PlayerPrefs.Load(actionTest);
#endif


        levelReached = Agava.YandexGames.Utility.PlayerPrefs.GetInt("levelReached", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 > levelReached)
                levelButtons[i].interactable = false;
        }
    }
    public void TestCloudButton()
    {
        CloudDataSuttonText.text = Agava.YandexGames.Utility.PlayerPrefs.GetString("levelReached", "000");
#if !UNITY_EDITOR
        Agava.YandexGames.PlayerAccount.GetCloudSaveData((data) => CloudDataSuttonText2.text = data);
#endif

    }
}

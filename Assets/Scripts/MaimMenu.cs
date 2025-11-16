
using UnityEngine;
using UnityEngine.SceneManagement;
using Agava.YandexGames;

public class MaimMenu : MonoBehaviour { 
 
    public void ExitGame()
    {
        StickyAd.Hide();
        Application.Quit();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agava.YandexGames;
using UnityEngine.SceneManagement;

public class Boot : MonoBehaviour
{
    private IEnumerator Start()
    {
#if !UNITY_EDITOR
        yield return YandexGamesSdk.Initialize();
        StickyAd.Show();
        InterstitialAd.Show();
#endif
        SceneManager.LoadScene("Menu");
        yield return null;
    }
}

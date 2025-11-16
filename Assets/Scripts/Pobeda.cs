using UnityEngine;
using UnityEngine.SceneManagement;

public class Pobeda : MonoBehaviour
{
    public GameObject panel;
    public void OnCollisionEnter2D(Collision2D collision)
    {

        WinComponent player_win = collision.gameObject.GetComponent<WinComponent>();
        if (player_win)
        {
            if (SceneManager.GetActiveScene().buildIndex == 10)
            {
                panel.GetComponent<PauseActivator>().Restart();
            }
            else
            {
            panel.GetComponent<PauseActivator>().PlayerWin();
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDie : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -11f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 0);
            Debug.Log("смерть");
        }
    }
}

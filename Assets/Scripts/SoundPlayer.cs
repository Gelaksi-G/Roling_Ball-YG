using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundPlayer : Sounds
{
    private float SoundVolume;
    private float SliderVolume;

    [Header("Keys")]
    [SerializeField] private string getVolumeKey;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        //SliderVolume = PlayerPrefs.GetFloat(getVolumeKey);
        SliderVolume = Agava.YandexGames.Utility.PlayerPrefs.GetFloat(getVolumeKey);
        SoundVolume = collision.relativeVelocity.magnitude * SliderVolume * 0.1f;
        PlaySound(sounds[0], SoundVolume);
    }
}

using UnityEngine;
using UnityEngine.UI;

public class SoundVolumeControllerComponent : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Slider slider;
    [SerializeField] private Text text;

    [Header("Keys")]
    [SerializeField] private string saveVolumeKey;

    [Header("Tags")]
    [SerializeField] private string sliderTag;
    [SerializeField] private string textVolumeTag;

    [Header("Parameters")]
    [SerializeField] private float volume;

    private void Awake()
    {
        if (Agava.YandexGames.Utility.PlayerPrefs.HasKey(this.saveVolumeKey))
        {
            //this.volume = PlayerPrefs.GetFloat(this.saveVolumeKey);
            this.volume = Agava.YandexGames.Utility.PlayerPrefs.GetFloat(this.saveVolumeKey);

            GameObject sliderObj = GameObject.FindWithTag(this.sliderTag);
            if (sliderObj != null)
            {
                this.slider = sliderObj.GetComponent<Slider>();
                this.slider.value = this.volume;
            }
        }
        else
        {
            this.volume = 0.5f;
            //PlayerPrefs.SetFloat(this.saveVolumeKey, this.volume);
            Agava.YandexGames.Utility.PlayerPrefs.SetFloat(this.saveVolumeKey, this.volume);
        }
    }

    private void LateUpdate()
    {
        GameObject sliderObj = GameObject.FindWithTag(this.sliderTag);
        if (sliderObj != null)
        {
            this.slider = sliderObj.GetComponent<Slider>();

            if (volume != slider.value)
            {
                this.volume = slider.value;
                //PlayerPrefs.SetFloat(this.saveVolumeKey, this.volume);
                Agava.YandexGames.Utility.PlayerPrefs.SetFloat(this.saveVolumeKey, this.volume);
            }

            GameObject textObj = GameObject.FindWithTag(this.textVolumeTag);
            if (textObj != null)
            {
                this.text = textObj.GetComponent<Text>();

                this.text.text = Mathf.Round(f: this.volume * 100) + "% Громкость звука";
            }
        }
    }
}
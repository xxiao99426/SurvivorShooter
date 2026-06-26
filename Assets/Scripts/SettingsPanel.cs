using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle vibrationToggle;

    void Start()
    {
        bgmSlider.value = GameSettings.BGMVolume;
        sfxSlider.value = GameSettings.SFXVolume;
        vibrationToggle.isOn = GameSettings.VibrationOn;

        bgmSlider.onValueChanged.AddListener(v => GameSettings.BGMVolume = v);
        sfxSlider.onValueChanged.AddListener(v => GameSettings.SFXVolume = v);
        vibrationToggle.onValueChanged.AddListener(v => GameSettings.VibrationOn = v);

        gameObject.SetActive(false);
    }

    public void Open()  => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);
}

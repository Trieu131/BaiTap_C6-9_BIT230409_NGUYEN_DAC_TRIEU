using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuSettingsUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    public Slider volumeSlider;
    public Toggle muteToggle;

    private const string VolumeKey = "MasterVolume";
    private const string MuteKey = "MasterMute";

    private void Awake()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void Start()
    {
        float vol = PlayerPrefs.GetFloat(VolumeKey, 1f);
        bool muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        AudioListener.volume = muted ? 0f : vol;

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
            volumeSlider.SetValueWithoutNotify(vol);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (muteToggle != null)
        {
            muteToggle.onValueChanged.RemoveListener(SetMute);
            muteToggle.SetIsOnWithoutNotify(muted);
            muteToggle.onValueChanged.AddListener(SetMute);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel == null) return;
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel == null) return;
        settingsPanel.SetActive(false);
    }

    [Header("Scene Navigation")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    public void PlayDefaultScene()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogWarning("[MenuSettingsUI] gameplaySceneName is empty!");
            return;
        }
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
        bool isMuted = muteToggle != null && muteToggle.isOn;
        AudioListener.volume = isMuted ? 0f : value;
    }

    public void SetMute(bool isMuted)
    {
        PlayerPrefs.SetInt(MuteKey, isMuted ? 1 : 0);
        float vol = volumeSlider != null ? volumeSlider.value : PlayerPrefs.GetFloat(VolumeKey, 1f);
        AudioListener.volume = isMuted ? 0f : vol;
    }
}
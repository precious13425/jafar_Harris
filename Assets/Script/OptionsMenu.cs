using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Basic options menu: master volume, quality, resolution, fullscreen.
/// Hook the UI references in the Inspector. Settings persist via PlayerPrefs.
/// Call Open() / Close() from your dungeon room gate (or any button).
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    private const string KeyVolume = "opt_volume";
    private const string KeyQuality = "opt_quality";
    private const string KeyResW = "opt_res_w";
    private const string KeyResH = "opt_res_h";
    private const string KeyFullscreen = "opt_fullscreen";

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    private bool suppressEvents;

    private void Awake()
    {
        BuildQualityOptions();
        BuildResolutionOptions();
        //LoadSettings();
        suppressEvents=false;


      if(masterVolumeSlider)
        {
        masterVolumeSlider.minValue = 0f;
        masterVolumeSlider.maxValue = 1f;
            
         masterVolumeSlider.onValueChanged.AddListener(SetVolume);
        }

       if(qualityDropdown) qualityDropdown.onValueChanged.AddListener(SetQuality);
       if(resolutionDropdown) resolutionDropdown.onValueChanged.AddListener(SetResolution);
       if(fullscreenToggle) fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

        if (panel != null) panel.SetActive(false);
    }

    private void OnDestroy()
    {
        masterVolumeSlider.onValueChanged.RemoveListener(SetVolume);
        qualityDropdown.onValueChanged.RemoveListener(SetQuality);
        resolutionDropdown.onValueChanged.RemoveListener(SetResolution);
        fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
    }

    // ---- Public API for the gate / buttons ----

    public void Open()
    {
        if (panel != null) panel.SetActive(true);
    }

    public void Close()
    {
        PlayerPrefs.Save();
        if (panel != null) panel.SetActive(false);
    }

    public void Toggle()
    {
        if (panel == null) return;
        if (panel.activeSelf) Close(); else Open();
    }

    // ---- Setup ----

    private void BuildQualityOptions()
    {
        if(!qualityDropdown)return;
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
    }

    private void BuildResolutionOptions()
    {
       

        resolutions.Clear();
        var labels = new List<string>();

        // Screen.resolutions repeats each size per refresh rate; keep unique sizes only.
        foreach (var r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (resolutions.Contains(size)) continue;
            resolutions.Add(size);
            labels.Add($"{r.width} x {r.height}");
        }

        // Fallback (e.g. in some editor/mobile cases where the list is empty)
        if (resolutions.Count == 0)
        {
            resolutions.Add(new Vector2Int(Screen.width, Screen.height));
            labels.Add($"{Screen.width} x {Screen.height}");
        }
        
         if(!resolutionDropdown)return;
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(labels);
    }

    // ---- Load / apply saved values ----

    private void LoadSettings()
    {
        suppressEvents = true;

        float volume = PlayerPrefs.GetFloat(KeyVolume, 1f);
        int quality = Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel()),
                                  0, QualitySettings.names.Length - 1);
        bool fullscreen = PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;

        int resIndex = FindResolutionIndex(
            PlayerPrefs.GetInt(KeyResW, Screen.currentResolution.width),
            PlayerPrefs.GetInt(KeyResH, Screen.currentResolution.height));

        masterVolumeSlider.SetValueWithoutNotify(volume);
        qualityDropdown.SetValueWithoutNotify(quality);
        resolutionDropdown.SetValueWithoutNotify(resIndex);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        qualityDropdown.RefreshShownValue();
        resolutionDropdown.RefreshShownValue();

        suppressEvents = false;

        // Apply to the game
        AudioListener.volume = volume;
        QualitySettings.SetQualityLevel(quality, true);
        ApplyResolution(resIndex, fullscreen);
    }

    private int FindResolutionIndex(int w, int h)
    {
        for (int i = 0; i < resolutions.Count; i++)
            if (resolutions[i].x == w && resolutions[i].y == h) return i;
        return resolutions.Count - 1; // default to highest
    }

    // ---- UI callbacks ----

    private void SetVolume(float value)
    {
        if (suppressEvents) return;
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(KeyVolume, value);
    }

    private void SetQuality(int index)
    {
        if (suppressEvents) return;
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(KeyQuality, index);
    }

    private void SetResolution(int index)
    {
        if (suppressEvents) return;
        ApplyResolution(index, fullscreenToggle.isOn);
    }

    private void SetFullscreen(bool isFullscreen)
    {
        if (suppressEvents) return;
        ApplyResolution(resolutionDropdown.value, isFullscreen);
    }

    private void ApplyResolution(int index, bool fullscreen)
    {
        index = Mathf.Clamp(index, 0, resolutions.Count - 1);
        var res = resolutions[index];

        Screen.SetResolution(res.x, res.y, fullscreen);

        PlayerPrefs.SetInt(KeyResW, res.x);
        PlayerPrefs.SetInt(KeyResH, res.y);
        PlayerPrefs.SetInt(KeyFullscreen, fullscreen ? 1 : 0);
    }
}

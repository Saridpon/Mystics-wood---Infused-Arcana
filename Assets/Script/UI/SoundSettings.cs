using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class SoundSettings : MonoBehaviour
{
    const string VolumeKey = "Audio.MasterVolume";
    public Slider volume;
    public TMP_Text percentage;
    public GameObject book;
    GameObject opener;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RestoreVolume()
    {
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
    }

    public void Open()
    {
        opener = EventSystem.current.currentSelectedGameObject;
        book.SetActive(true);
        volume.Select();
    }

    void OnEnable()
    {
        volume.SetValueWithoutNotify(Mathf.RoundToInt(AudioListener.volume * 100));
        ShowValue(volume.value);
        volume.onValueChanged.AddListener(ChangeVolume);
    }

    void ChangeVolume(float value)
    {
        AudioListener.volume = value / 100f;
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        ShowValue(value);
    }

    void ShowValue(float value) => percentage.text = $"{value:0}%";

    void Update()
    {
        if (book && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void Close()
    {
        book.SetActive(false);
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(opener);
    }

    void OnDisable()
    {
        volume.onValueChanged.RemoveListener(ChangeVolume);
        PlayerPrefs.Save();
    }
}

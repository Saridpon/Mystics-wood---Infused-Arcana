using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResetProgress : MonoBehaviour
{
    public Button reset, back, cancel, erase;
    public TMP_Text message, status;

    void Awake()
    {
        reset.onClick.AddListener(() => Confirming(true));
        cancel.onClick.AddListener(() => Confirming(false));
        erase.onClick.AddListener(Erase);
    }

    void OnEnable() => Confirming(false);

    void Confirming(bool asking)
    {
        reset.gameObject.SetActive(!asking);
        back.gameObject.SetActive(!asking);
        erase.gameObject.SetActive(asking);
        cancel.gameObject.SetActive(asking);
        status.text = "";
        message.text = asking
            ? "Erase all monster and item\ndiscoveries and coins?\nThis cannot be undone."
            : "";
        if (asking) cancel.Select();
    }

    void Erase()
    {
        if (!erase.gameObject.activeInHierarchy) return;
        foreach (var entry in JournalEntry.All)
            PlayerPrefs.DeleteKey(entry.SaveKey);
        CoinSystem.coinCount = 0;
        PlayerPrefs.Save();
        Confirming(false);
        status.text = "Progress reset.";
        back.Select();
    }
}



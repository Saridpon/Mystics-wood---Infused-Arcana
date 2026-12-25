using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BookJournal : MonoBehaviour
{
    public GameObject[] settings;
    public GameObject pages;
    public Button monsters, items, gear;
    public TMP_Text heading, progress, title, description, lore, loreLabel;
    public Image portrait;
    public Button rowTemplate;

    [SerializeField, Min(0)] float bookmarkInset = 38f;
    Button selected;

    void SelectBookmark(Button next)
    {
        if (selected == next) return;
        if (selected) selected.image.rectTransform.anchoredPosition += Vector2.right * bookmarkInset;
        next.image.rectTransform.anchoredPosition += Vector2.left * bookmarkInset;
        selected = next;
    }

    void Awake()
    {
        foreach (var tab in new[] { monsters, items, gear })
            tab.image.alphaHitTestMinimumThreshold = 0.1f;

        monsters.onClick.AddListener(() => Show(false));
        items.onClick.AddListener(() => Show(true));
        gear.onClick.AddListener(ShowSettings);
    }

    void OnEnable() => ShowSettings();

    void ShowSettings()
    {
        SelectBookmark(gear);
        pages.SetActive(false);
        foreach (var part in settings) part.SetActive(true);
    }

    void Show(bool showItems)
    {
        SelectBookmark(showItems ? items : monsters);
        foreach (var part in settings) part.SetActive(false);
        pages.SetActive(true);
        heading.text = showItems ? "Item Tips" : "Bestiary";
        var entries = JournalEntry.All.Where(e => (e.kind == JournalEntry.Kind.Item) == showItems)
            .OrderBy(e => e.kind).ThenBy(e => e.displayName).ToArray();
        var known = entries.Where(e => e.Discovered).ToArray();
        progress.text = $"{known.Length} / {entries.Length} " + (showItems ? "collected" : "slain");

        var list = rowTemplate.transform.parent;
        foreach (Transform child in list)
        {
            if (child == rowTemplate.transform) continue;
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (var entry in known)
        {
            var row = Instantiate(rowTemplate, list);
            row.gameObject.SetActive(true);
            row.GetComponentInChildren<TMP_Text>().text = entry.displayName;
            row.transform.Find("Icon").GetComponent<Image>().sprite = entry.Picture;
            row.onClick.AddListener(() => Read(entry, row));
            if (entry == known[0]) Read(entry, row);
        }

        if (known.Length != 0) return;
        portrait.enabled = false;
        title.text = showItems ? "Item Tips" : "Bestiary";
        description.text = showItems ? "Collect an item to record its effects and story here."
                                     : "Slay a creature to record its portrait and story here.";
        lore.text = "";
        loreLabel.gameObject.SetActive(false);
    }

    void Read(JournalEntry entry, Button selected)
    {
        foreach (Transform row in rowTemplate.transform.parent)
            row.GetComponent<Image>().color = row == selected.transform
                ? new Color(.57f, .28f, .14f, .23f) : new Color(.44f, .24f, .13f, .065f);
        portrait.sprite = entry.Picture;
        portrait.enabled = portrait.sprite;
        title.text = entry.displayName;
        description.text = entry.description;
        loreLabel.gameObject.SetActive(true);
        lore.text = entry.lore;
    }
}

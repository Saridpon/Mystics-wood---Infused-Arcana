using UnityEngine;

[CreateAssetMenu(menuName = "Book/Journal Entry")]
public sealed class JournalEntry : ScriptableObject
{
    public enum Kind { Skeleton, Shooter, Marksman, Thornveil, Item, SpearFrog }
    public Kind kind;
    public ItemData item;
    public string displayName;
    public Sprite portrait;
    [TextArea(2, 5)] public string description;
    [TextArea(2, 5)] public string lore;
    [SerializeField] string saveId;

    public Sprite Picture => portrait ? portrait : item ? item.icon : null;
    public string SaveKey => "Book.Discovered." + saveId;
    public bool Discovered => PlayerPrefs.HasKey(SaveKey);

    static JournalEntry[] entries;
    public static JournalEntry[] All => entries ??= Resources.LoadAll<JournalEntry>("Journal");

    public static void Discover(Kind kind, ItemData item = null)
    {
        foreach (var entry in All)
        {
            if (entry.kind != kind || entry.item != item || entry.Discovered) continue;
            PlayerPrefs.SetInt(entry.SaveKey, 1);
            PlayerPrefs.Save();
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        string path = UnityEditor.AssetDatabase.GetAssetPath(this);
        if (!string.IsNullOrEmpty(path)) saveId = UnityEditor.AssetDatabase.AssetPathToGUID(path);
    }
#endif
}


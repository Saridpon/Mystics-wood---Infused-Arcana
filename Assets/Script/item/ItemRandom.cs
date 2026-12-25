using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ItemRandom : MonoBehaviour
{
    public List<ItemData> itemspool = new List<ItemData>();

    // Drag Assets/Items folder here
#if UNITY_EDITOR
    public DefaultAsset itemFolder;
#endif

    public ItemData selecteditem;

    private void Start()
    {
        LoadItemsFromFolder();
        if (itemspool.Count == 0) return;
        selecteditem = itemspool[Random.Range(0, itemspool.Count)];
    }



    public void LoadItemsFromFolder()
    {
#if UNITY_EDITOR
        if (itemFolder == null) return;
        itemspool.Clear();

        string folderPath = AssetDatabase.GetAssetPath(itemFolder);

        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            Debug.LogWarning("Please drag a FOLDER into Item Folder!");
            return;
        }

        Debug.Log("Loading Items from: " + folderPath);

        string[] guids = AssetDatabase.FindAssets(
            "t:ItemData",
            new string[] { folderPath }
        );

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(path);

            if (item != null)
            {
                itemspool.Add(item);
            }
        }

        Debug.Log("Loaded " + itemspool.Count + " ItemData.");

#endif
    }
}
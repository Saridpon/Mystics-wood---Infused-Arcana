using UnityEngine;
using UnityEngine.UI;
public class DisplayItem : MonoBehaviour
{
    public ItemRandom itemRandom;
    public Image displaySprite; 

    public void Update()
    {   
        if(itemRandom.selecteditem == null)
            return;
        if(displaySprite == null)
            return;
        displaySprite.sprite = itemRandom.selecteditem.icon;
        Debug.Log("Display Item");   
        
        }
}

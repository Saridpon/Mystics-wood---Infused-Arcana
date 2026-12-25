using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class PickUpItem : MonoBehaviour
{
    public ItemRandom itemRandom;
    
    
    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory =
            other.GetComponent<PlayerInventory>();

        if (inventory == null || !itemRandom || !itemRandom.selecteditem)
            return;
        
        if(itemRandom.selecteditem.coinValue <= CoinSystem.coinCount)
        {
            inventory.AddItem(itemRandom.selecteditem);
            CoinSystem.RemoveCoin(itemRandom.selecteditem.coinValue);
            Destroy(gameObject);
        }
    
    }




}
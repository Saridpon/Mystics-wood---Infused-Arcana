using UnityEngine;
using TMPro;

public class CoinPrice : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text priceText;
    public ItemRandom itemRandom;
    

    private void Update()
    {
        UpdatePriceText();
    }

    private void UpdatePriceText()
    {
        if(itemRandom == null || itemRandom.selecteditem == null)
            return;
        if (priceText == null)
        {
            Debug.LogWarning($"{gameObject.name}: Price Text is missing!");
            return;
        }

        priceText.text = itemRandom.selecteditem.coinValue.ToString();
        
        
    }
}
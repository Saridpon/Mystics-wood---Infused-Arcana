using UnityEngine;

public class CoinUi : MonoBehaviour
{
    public TMPro.TextMeshProUGUI coinText;

    private void Update()
    {
        coinText.text =  CoinSystem.coinCount.ToString();
    }
}

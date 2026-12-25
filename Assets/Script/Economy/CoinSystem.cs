using UnityEngine;

public class CoinSystem : MonoBehaviour
{
    public static int coinCount = 0;

    public void AddCoin(int amount)
    {
        coinCount += amount;
        Debug.Log("Coins: " + coinCount);
    }

    public static void RemoveCoin(int amount)
    {
        coinCount -= amount;
        if (coinCount < 0)
        {
            coinCount = 0;
        }
        Debug.Log("Coins: " + coinCount);
    }

}

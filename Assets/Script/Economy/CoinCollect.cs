using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    public CoinSystem coinSystem;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (coinSystem != null)
            {
                coinSystem.AddCoin(1);
                Destroy(gameObject);
            }
        }
    }
}

using UnityEngine;

public class Coin : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        CoinsCounter coinsCounter = other.GetComponent<CoinsCounter>();
        if (coinsCounter != null)
        {
            coinsCounter.CollectCoins(); 
            Destroy(gameObject);
        }
    }
}

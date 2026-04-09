using UnityEngine;

public class CoinsCounter : MonoBehaviour
{
    public int coins;

    public void CollectCoins()
    {
        coins++;

        //audioSource.PlayOneShot(collectSound);

        print("Collected Coins: " + coins);
    }
}

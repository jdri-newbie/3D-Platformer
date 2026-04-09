using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public Health health; 
    public CoinsCounter coinsCounter; 
    public TextMeshProUGUI coinsCounterText;
    public Slider healthSlider;

    void Update()
    {
        // Update health bar
        healthSlider.maxValue = health.maxHealth;
        healthSlider.value = health.health;

        // Update coins text
        coinsCounterText.text = coinsCounter.coins.ToString();
    }
}

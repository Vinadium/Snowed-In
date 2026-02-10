using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public Image healthFill; // Assign HealthBar_Fill image in inspector
    public PlayerHealth playerHealth;

    void Update()
    {
        if (playerHealth != null && healthFill != null)
        {
            float healthPercent = (float)playerHealth.CurrentHealth / playerHealth.MaxHealth;
            healthFill.fillAmount = healthPercent;
        }
    }
}


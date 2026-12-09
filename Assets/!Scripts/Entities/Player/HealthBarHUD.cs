using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarHUD : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    private EntityHealth localPlayerHealth;

    public void SetLocalPlayer(EntityHealth health)
    {
        if (localPlayerHealth != null)
<<<<<<< Updated upstream
        {
            localPlayerHealth.HealthChanged -= OnHealthChanged;
        }
=======
            localPlayerHealth.HealthChanged -= OnHealthChanged;
>>>>>>> Stashed changes

        localPlayerHealth = health;
        localPlayerHealth.HealthChanged += OnHealthChanged;
        
        OnHealthChanged(localPlayerHealth.CurrHealth);
    }

    private void OnHealthChanged(float current)
    {
        var maxHealth = localPlayerHealth.MaxHealth;
        if (healthFill != null && maxHealth > 0)
            healthFill.fillAmount = current / maxHealth;
    }
}
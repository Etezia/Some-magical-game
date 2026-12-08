using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    public static PlayerHUD Instance;

    [SerializeField] private Image healthFill;
    private EntityHealth localPlayerHealth;

    private void Awake()
    {
        Instance = this;
    }

    public void SetLocalPlayer(EntityHealth health)
    {
        if (localPlayerHealth != null)
        {
            localPlayerHealth.HealthChanged -= OnHealthChanged;
        }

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
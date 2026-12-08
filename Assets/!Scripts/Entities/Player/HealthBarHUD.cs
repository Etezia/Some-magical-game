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
            localPlayerHealth.OnHealthChanged -= UpdateHealthBar;
        }

        localPlayerHealth = health;
        localPlayerHealth.OnHealthChanged += UpdateHealthBar;
        
        UpdateHealthBar(localPlayerHealth.CurrHealth, localPlayerHealth.MaxHealth);
    }

    private void UpdateHealthBar(float current, float max)
    {
        if (healthFill != null && max > 0)
            healthFill.fillAmount = current / max;
    }
}
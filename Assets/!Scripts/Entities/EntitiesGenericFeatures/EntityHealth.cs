using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EntityHealth : NetworkBehaviour
{
    [SerializeField] private EntityHealthData healthData;
	private readonly SyncVar<float> currHealth = new();

	public EntityType Type => healthData.EntityType;

	public float MaxHealth => healthData.MaxHealth;

	public event Action EntityDestroyed;
	public event Action<float> HealthChanged; 

	public float CurrHealth
	{
		get => currHealth.Value;
		private set => currHealth.Value = Mathf.Clamp(value, 0, healthData.MaxHealth);
	}
	private void Awake()
	{
		CurrHealth = MaxHealth;
		
		currHealth.OnChange += (prev, next, asServer) => 
    {
        HealthChanged?.Invoke(next);
    };
	}

	[Server]
	public void GetDamage(float value)
	{
		CurrHealth -= value;
		Debug.Log(CurrHealth);
		if (CurrHealth <= 0)
		{
			EntityDestroyed?.Invoke();
			Despawn(gameObject);
		}
	}

	[Server]
	public void HealUp(float value)
	{
		CurrHealth += value;
	}
}

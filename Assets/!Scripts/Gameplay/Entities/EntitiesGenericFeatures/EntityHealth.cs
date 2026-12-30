using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;
using Game.DataObjects;

namespace Game.Gameplay
{
	[RequireComponent(typeof(Collider))]
	public class EntityHealth : NetworkBehaviour
	{
		[SerializeField] private EntityHealthData healthData;

		private readonly SyncVar<EntityHealthModel> healthModel = new(new EntityHealthModel());

		public EntityType Type => healthData.EntityType;
		public float MaxHealth => healthData.MaxHealth;

		public event Action EntityDestroyed;
		public event Action<float> HealthChanged;

		public float CurrHealth
		{
			get => healthModel.Value.CurrHealth;
			private set => healthModel.Value.CurrHealth = Mathf.Clamp(value, 0, healthData.MaxHealth);
		}

		private void Awake()
		{
			CurrHealth = MaxHealth;
		}

		[Server]
		public void GetDamage(float value)
		{
			CurrHealth -= value;

			if (CurrHealth <= 0)
			{
				EntityDestroyed?.Invoke();
				Despawn(gameObject);
			}

			HealthChanged?.Invoke(value);
		}

		[Server]
		public void HealUp(float value)
		{
			CurrHealth += value;

			HealthChanged?.Invoke(value);
		}
	}
}
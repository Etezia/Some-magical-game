using FishNet.Object;
using FishNet.Object.Synchronizing;
using Game.DataObjects;
using System;
using UnityEngine;

namespace Game.Gameplay
{
	public class WandBase : NetworkBehaviour, IWand
	{
		[SerializeField] private WandData wandData;

		[field: SerializeField] public EquipableItemType ItemType { get; protected set; }
		[field: SerializeField] public Transform HoldingPoint { get; protected set; }

		private readonly SyncVar<WandModel> wandModel = new(new WandModel());

		public float CurrMana
		{
			get => wandModel.Value.currMana;
			private set => wandModel.Value.currMana = Mathf.Clamp(value, 0, wandData.MaxMana);
		}

		public event Action ManaChanged;
		public event Action SpellCasted;

		private void Awake()
		{
			CurrMana = wandData.MaxMana;
		}

		public override void OnStartClient()
		{
			base.OnStartClient();

			if (IsOwner)
				enabled = true;
		}

		public void CastMainSpell()
		{
			SpellCasted?.Invoke();
		}
	}
}
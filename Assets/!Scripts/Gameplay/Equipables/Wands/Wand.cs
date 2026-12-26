using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Game.DataObjects;

namespace Game.Gameplay
{
	public abstract class Wand : NetworkBehaviour, IWand
	{
		[field: SerializeField] public EquipableItemType ItemType { get; protected set; }
		[field: SerializeField] public Transform HoldingPoint { get; protected set; }

		[SerializeField] protected WandData wandData;

		protected readonly SyncVar<WandModel> wandModel = new();

		public abstract void CastMainSpell();
	}
}
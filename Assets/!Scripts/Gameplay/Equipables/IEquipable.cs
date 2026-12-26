using UnityEngine;

namespace Game.Gameplay
{
	public interface IEquipable
	{
		Transform HoldingPoint { get; }
		EquipableItemType ItemType { get; }
	}
}
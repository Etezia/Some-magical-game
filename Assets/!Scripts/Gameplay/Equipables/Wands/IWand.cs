using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay
{
	public interface IWand : IEquipable
	{
		void CastMainSpell();
	}
}
using System;
using UnityEngine;

namespace Game.Gameplay
{
	[Serializable]
	public class WandModel
	{
		public float currMana;
		public float secBeforeReload;
		public bool isReadyToSpell;
	}
}
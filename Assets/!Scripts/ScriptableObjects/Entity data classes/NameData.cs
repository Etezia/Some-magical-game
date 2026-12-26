using UnityEngine;
using UnityEngine.Localization;

namespace Game.DataObjects
{
	[CreateAssetMenu(
	fileName = "NameData",
	menuName = "Game/Name Data")]
	public sealed class NameData : ScriptableObject
	{
		[SerializeField] private LocalizedString name;

		public LocalizedString Name => name;
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Saving
{
	[Serializable]
	public sealed class SessionSaveData
	{
		public const int CurrentVersion = 1;

		public int saveVersion = CurrentVersion;
		public string scenePath;
		public string savedAtUtc;
		public List<PlayerSaveData> players = new List<PlayerSaveData>();
	}

	[Serializable]
	public sealed class PlayerSaveData
	{
		public string playerId;
		public Vector3 position;
		public Quaternion rotation;
	}
}
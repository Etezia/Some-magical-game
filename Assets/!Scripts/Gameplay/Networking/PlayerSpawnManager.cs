using FishNet.Object;
using UnityEngine;
using FishNet.Connection;
using System.Collections.Generic;

using static ConditionalLogger;

namespace Game.Gameplay
{
	public class PlayerSpawnManager : NetworkBehaviour
	{
		[SerializeField] private NetworkObject playerPrefab;

		[SerializeField] private List<Transform> spawnPoints;
		private int currSpawnId = 0;

		private bool isPlayersSpawned = false;

		private void Awake()
		{
			CheckForComponentReferences();
		}

		public override void OnSpawnServer(NetworkConnection connection)
		{
			SpawnPlayer(connection);
		}

		[Server]
		private void SpawnPlayer(NetworkConnection connection)
		{
			if (playerPrefab == null || spawnPoints.Count == 0)
				return;

			var currSpawnPoint = spawnPoints[currSpawnId];
			var currPlayer = Instantiate(playerPrefab, currSpawnPoint.position, currSpawnPoint.rotation);

			Spawn(currPlayer, connection, gameObject.scene);

			currSpawnId = (currSpawnId + 1) % spawnPoints.Count;
		}

		private void CheckForComponentReferences()
		{
			if (playerPrefab == null)
				MsgLog("Player prefab isn't assigned");
		}
	}
}
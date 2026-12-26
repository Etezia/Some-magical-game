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
			SpawnPlayers();
		}

		[Server]
		public void SpawnPlayers()
		{
			if (playerPrefab == null)
			{
				MsgLog("Player prefab isn't assigned");
				return;
			}

			if (isPlayersSpawned)
				return;

			foreach (var client in ServerManager.Clients.Values)
			{
				var currObj = Instantiate(playerPrefab, spawnPoints[currSpawnId].position, spawnPoints[currSpawnId].rotation);
				Spawn(currObj, client, gameObject.scene);
				currSpawnId = ++currSpawnId % spawnPoints.Count;
			}

			isPlayersSpawned = true;
		}

		private void CheckForComponentReferences()
		{
			if (playerPrefab == null)
				MsgLog("Player prefab isn't assigned");
		}
	}
}
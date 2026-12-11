using FishNet.Object;
using UnityEngine;
using FishNet.Connection;
using FishNet.Managing;
using System.Collections.Generic;

public class PlayerSpawnManager : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;

	[SerializeField] private List<Transform> spawnPoints;
	private int currSpawnId = 0;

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
			Debug.Log("Player prefab isn't assigned");
			return;
		}

		foreach (var client in ServerManager.Clients.Values)
		{
			var currObj = Instantiate(playerPrefab, spawnPoints[currSpawnId].position, spawnPoints[currSpawnId].rotation);
			Spawn(currObj, client, gameObject.scene);
			currSpawnId = ++currSpawnId % spawnPoints.Count;
		}
	}

	private void CheckForComponentReferences()
	{
		if (playerPrefab == null)
			Debug.Log("Player prefab isn't assigned");
	}
}

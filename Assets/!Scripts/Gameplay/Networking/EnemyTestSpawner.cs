using FishNet.Object;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay
{
	public class EnemyTestSpawner : NetworkBehaviour
	{
		[SerializeField] private GameObject enemy;
		[SerializeField] private List<Transform> spawnPoints;

		private bool isSpawned = false;

		private void OnTriggerEnter(Collider other)
		{
			if (!isSpawned && other is CharacterController)
			{
				for (var i = 0; i < spawnPoints.Count; i++)
				{
					var currEnemy = Instantiate(enemy, spawnPoints[i].position, Quaternion.identity);
					Spawn(currEnemy);
				}

				isSpawned = true;
			}
		}
	}
}
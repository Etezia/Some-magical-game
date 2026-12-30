using FishNet;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Transporting;
using System.Collections;
using UnityEngine;

namespace Game.Gameplay
{
	public class PlayerDepartureZone : NetworkBehaviour
	{
		[SerializeField] private string levelSceneName;

		[SerializeField] private LayerMask playerLayer;
		[SerializeField] private Vector3 departureZoneSize;
		[SerializeField, Min(0)] private float playerChecingInterval = 0.02f;

		private void Awake()
		{
			
		}

		private void Update()
		{
			var colliders = Physics.OverlapBox(transform.position, departureZoneSize / 2, Quaternion.identity, playerLayer);
			var length = colliders.Length;

			if (length > 0 && length == InstanceFinder.ClientManager.Clients.Count)
				LoadLevel(levelSceneName);

			print(length);
		}

		private void OnDrawGizmos()
		{
			//Gizmos.color = Color.red;
			//Gizmos.DrawCube(transform.position, departureZoneSize);
		}

		private void LoadLevel(string levelName)
		{
			var sceneData = new SceneLoadData(levelName);
			sceneData.ReplaceScenes = ReplaceOption.All;

			InstanceFinder.SceneManager.LoadGlobalScenes(sceneData);
		}
	}
}
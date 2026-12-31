using FishNet;
using FishNet.Managing.Scened;
using FishNet.Object;
using ManagedLifecycle;
using UnityEngine;

namespace Game.Gameplay
{
	public class PlayerDepartureZone : NetworkBehaviour, IBaseTickable
	{
		[SerializeField] private Vector3 departureZoneSize;
		[SerializeField] private LayerMask playerLayer;
		[SerializeField] private string levelSceneName;

		private void Awake()
		{
			
		}

		private void OnEnable()
		{
			UpdateManager.Register(this);
		}

		private void OnDisable()
		{
			UpdateManager.Unregister(this);
		}

		public void Tick(float dt)
		{
			var colliders = Physics.OverlapBox(transform.position, departureZoneSize / 2, Quaternion.identity, playerLayer);
			var collidersCount = colliders.Length;

			if (collidersCount > 0 && collidersCount == InstanceFinder.ClientManager.Clients.Count)
				LoadLevel(levelSceneName);

			print(collidersCount);
		}

		private void LoadLevel(string levelName)
		{
			var sceneData = new SceneLoadData(levelName);
			sceneData.ReplaceScenes = ReplaceOption.All;

			InstanceFinder.SceneManager.LoadGlobalScenes(sceneData);
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.rebeccaPurple;
			Gizmos.DrawCube(transform.position, departureZoneSize);
		}
	}
}
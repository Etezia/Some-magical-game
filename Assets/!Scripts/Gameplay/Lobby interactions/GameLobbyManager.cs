using FishNet.Managing.Client;
using FishNet.Object;
using FishNet.Transporting;
using UnityEngine;

namespace Game.Gameplay
{
	public class GameLobbyMnager : NetworkBehaviour
	{
		[SerializeField] private string menuSceneName;

		private void OnEnable()
		{
			ClientManager.OnClientConnectionState += OnClientConnectionState;
		}

		private void OnDisable()
		{
			ClientManager.OnClientConnectionState -= OnClientConnectionState;
		}

		private void OnClientConnectionState(ClientConnectionStateArgs args)
		{
			var state = args.ConnectionState;

			if (state == LocalConnectionState.Stopped)
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(menuSceneName);
			}
		}
	}
}

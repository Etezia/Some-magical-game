using UnityEngine;

namespace Networking
{
	[DefaultExecutionOrder(int.MinValue)]
	public class NetworkInstanceHolder : MonoBehaviour
	{
		private static NetworkInstanceHolder instance;

		[SerializeField] private SteamLobbyManager m_steamLobbyManager;
		[SerializeField] private LobbyConnectionManager m_lobbyConnectionManager;

		public static SteamLobbyManager steamLobbyManager
		{
			get
			{
				if (instance == null)
				{
					Debug.LogError("NetworkInstanceManager is not inintialized");
					return null;
				}

				if (instance.m_steamLobbyManager == null)
					Debug.LogError("SteamLobbyManager is not inintialized");

				return instance.m_steamLobbyManager;
			}
		}

		public static LobbyConnectionManager lobbyConnectionManager
		{
			get
			{
				if (instance == null)
				{
					Debug.LogError("NetworkInstanceManager is not inintialized");
					return null;
				}

				if (instance.m_lobbyConnectionManager == null)
					Debug.LogError("LobbyConnectionManager is not inintialized");

				return instance.m_lobbyConnectionManager;
			}
		}

		private void Awake()
		{
			if (instance != null)
			{
				Destroy(gameObject);
				return;
			}

			instance = this;

			CheckAndSetupComponents();

			DontDestroyOnLoad(gameObject);
		}

		private void OnEnable()
		{
			if (instance == null)
				instance = this;
		}

		private void OnDestroy()
		{
			if (instance == this)
				instance = null;
		}

		private void Reset() => CheckAndSetupComponents();

		private void CheckAndSetupComponents()
		{
			if (m_steamLobbyManager == null)
			{
				var slobbyManager = gameObject.GetComponentInChildren<SteamLobbyManager>();

				if (slobbyManager == null)
					Debug.LogError("SteamLobbyManager doesn't exist on scene", this);
				else
					m_steamLobbyManager = slobbyManager;
			}

			if (m_lobbyConnectionManager == null)
			{
				var lConnectionManager = gameObject.GetComponentInChildren<LobbyConnectionManager>();

				if (lConnectionManager == null)
					Debug.LogError("LobbyConnectionManager doesn't exist on scene", this);
				else
					m_lobbyConnectionManager = lConnectionManager;
			}
		}
	}
}
using FishNet.Managing;
using FishNet.Managing.Transporting;
using FishySteamworks;
using Unity.VisualScripting;
using UnityEngine;

[DefaultExecutionOrder(int.MinValue)]
public class NetworkInstanceHolder : MonoBehaviour
{
	private static NetworkInstanceHolder instance;

	[SerializeField] private SteamLobbyManager m_steamLobbyManager;

	public static SteamLobbyManager steamLobbyManager { get
		{
			if (instance == null)
			{
				Debug.LogError("NetworkInstanceManager is not inintialized");
				return null;
			}

			if (instance.m_steamLobbyManager == null)
				Debug.LogError("SteamLobbyManager is not inintialized");

			return instance.m_steamLobbyManager;
		}}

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
		if (instance  == null)
			instance = this;
	}

	private void OnDestroy()
	{
		if (instance == this)
			instance = null;
	}

	private void Reset()
	{
		m_steamLobbyManager = GetComponentInChildren<SteamLobbyManager>(true);
		var networkManager = GetComponentInChildren<NetworkManager>(true);

		if (steamLobbyManager == null)
		{
			m_steamLobbyManager = new GameObject("Steam lobby manager").AddComponent<SteamLobbyManager>();
			steamLobbyManager.transform.SetParent(this.transform);
		}
		if (networkManager == null)
		{
			var manager = new GameObject("Network manager").AddComponent<NetworkManager>().AddComponent<TransportManager>().AddComponent<FishySteamworks.FishySteamworks>();
			manager.transform.SetParent(this.transform);
		}
	}

	private void CheckAndSetupComponents()
	{
		if (m_steamLobbyManager == null)
		{
			var manager = gameObject.GetComponentInChildren<SteamLobbyManager>();

			if (manager == null)
				m_steamLobbyManager = new GameObject("Steam lobby manager").AddComponent<SteamLobbyManager>();
			else
				m_steamLobbyManager = manager;
		}
	}
}

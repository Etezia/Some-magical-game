using FishNet.Transporting;
using Steamworks;
using System;
using UnityEngine;

using FishNet;

public class LobbyConnectionManager : MonoBehaviour
{
	private CSteamID currLobbyId;
	private bool isHost = false;
	private bool isAuthenticated = false;
		
	private SteamLobbyManager steamLobbyManager;
	private FishNet.Managing.Server.ServerManager serverManager;
	private FishNet.Managing.Client.ClientManager clientManager;
	private Transport transport;
	private bool isShuttingDown;

	public static event Action<CSteamID> AuthenticationSucceeded;
	public static event Action AuthenticationFailed;
	public static event Action ConnectionDropped;
	public static event Action ServerConnectionFailed;
	public static event Action ClientConnectionFailed;

	private void Awake()
	{
		currLobbyId = CSteamID.Nil;
	}

	private void Start()
	{
		steamLobbyManager = NetworkInstanceHolder.steamLobbyManager;
		serverManager = InstanceFinder.ServerManager;
		clientManager = InstanceFinder.ClientManager;
		transport = InstanceFinder.TransportManager.Transport;

		SteamBootstrap.BeforeShutdown += ShutdownNetwork;
		serverManager.OnServerConnectionState += OnServerConnectionState;
		clientManager.OnClientConnectionState += OnClientConnectionState;
		clientManager.OnAuthenticated += OnAuthenticated;

		SteamLobbyManager.JoinLobbySuccess += OnJoinLobby;
		SteamLobbyManager.LobbyLeft += OnLeaveLobby;
	}

	private void OnApplicationQuit() => ShutdownNetwork();

	private void ShutdownNetwork()
	{
		if (isShuttingDown)
			return;

		isShuttingDown = true;
		try
		{
			// LeaveLobby raises LobbyLeft synchronously and runs the normal stop path.
			if (currLobbyId != CSteamID.Nil && steamLobbyManager != null)
				steamLobbyManager.LeaveLobby();
		}
		finally
		{
			if (transport != null)
				transport.Shutdown();
		}
	}

	private void OnDestroy()
	{
		SteamBootstrap.BeforeShutdown -= ShutdownNetwork;
		if (serverManager != null)
			serverManager.OnServerConnectionState -= OnServerConnectionState;
		if (clientManager != null)
		{
			clientManager.OnClientConnectionState -= OnClientConnectionState;
			clientManager.OnAuthenticated -= OnAuthenticated;
		}

		SteamLobbyManager.JoinLobbySuccess -= OnJoinLobby;
		SteamLobbyManager.LobbyLeft -= OnLeaveLobby;
	}

	private void OnJoinLobby(CSteamID lobbyId)
	{
		if (isShuttingDown)
			return;

		var lobbyOwnerId = SteamMatchmaking.GetLobbyOwner(lobbyId);
		var currUserId = SteamUser.GetSteamID();
		currLobbyId = lobbyId;

		if (lobbyOwnerId == currUserId)
		{
			isHost = true;

			SteamMatchmaking.SetLobbyJoinable(lobbyId, false);
			var isStartServer = serverManager.StartConnection();

			if (!isStartServer)
			{
				isHost = false;

				steamLobbyManager.LeaveLobby();
				Debug.LogError("Server connection failed");
				ServerConnectionFailed?.Invoke();
			}
		}
		else
		{
			var isStartClient = clientManager.StartConnection(lobbyOwnerId.ToString());

			if (!isStartClient)
			{
				steamLobbyManager.LeaveLobby();
				Debug.LogError("Client connection failed");
				ClientConnectionFailed?.Invoke();
			}
		}
	}

	private void OnLeaveLobby()
	{
		currLobbyId = CSteamID.Nil;
		if (transport == null)
			return;

		var clientState = transport.GetConnectionState(false);
		var serverState = transport.GetConnectionState(true);

		if (clientManager != null && (clientState == LocalConnectionState.Starting ||
			clientState == LocalConnectionState.Started))
		{
			var isClientStopped = clientManager.StopConnection();

			if (isClientStopped)
				Debug.Log("Client connection stopped");
			else
				Debug.LogWarning("Client connection isn't stopped");
		}

		if (serverManager != null && isHost && (serverState == LocalConnectionState.Starting ||
			serverState == LocalConnectionState.Started))
		{
			var isServerStopped = serverManager.StopConnection(true);

			if (isServerStopped)
				Debug.Log("Host left the session");
			else
				Debug.LogWarning("Server isn't stopped");
		}
	}

	private void OnServerConnectionState(ServerConnectionStateArgs args)
	{
		if (isShuttingDown)
			return;

		var state = args.ConnectionState;

		if (state == LocalConnectionState.Started && isHost && currLobbyId != CSteamID.Nil)
		{
			var isStartClient = clientManager.StartConnection();

			if (!isStartClient)
			{
				steamLobbyManager.LeaveLobby();
				Debug.LogError("Client connection failed");
				ClientConnectionFailed?.Invoke();
			}
		}
		else if (state == LocalConnectionState.Stopped)
		{
			if (isHost)
				isHost = false;

			if (currLobbyId != CSteamID.Nil)
				steamLobbyManager.LeaveLobby();
		}
	}

	private void OnClientConnectionState(ClientConnectionStateArgs args)
	{
		if (isShuttingDown)
			return;

		var state = args.ConnectionState;

		if (state == LocalConnectionState.Stopped)
		{
			if (currLobbyId != CSteamID.Nil)
				steamLobbyManager.LeaveLobby();

			if (isAuthenticated)
			{
				isAuthenticated = false;
				ConnectionDropped?.Invoke();

				Debug.Log("Client connection dropped", this);
			}
			else
			{
				AuthenticationFailed?.Invoke();

				Debug.LogError("Authentication failed", this);
			}
		}
	}

	private void OnAuthenticated()
	{
		if (isShuttingDown || currLobbyId == CSteamID.Nil)
			return;

		if (isHost)
			SteamMatchmaking.SetLobbyJoinable(currLobbyId, true);

		isAuthenticated = true;
		AuthenticationSucceeded?.Invoke(currLobbyId);
	}
}
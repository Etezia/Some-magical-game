using FishNet.Transporting;
using Steamworks;
using System;
using UnityEngine;

namespace Networking
{
	using static ConditionalLogger;
	using static FishNet.InstanceFinder;

	public class LobbyConnectionManager : MonoBehaviour
	{
		private CSteamID currLobbyId;
		private bool isHost = false;
		private bool isAuthenticated = false;

		private SteamLobbyManager steamLobbyManager => NetworkInstanceHolder.steamLobbyManager;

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
			ServerManager.OnServerConnectionState += OnServerConnectionState;
			ClientManager.OnClientConnectionState += OnClientConnectionState;
			ClientManager.OnAuthenticated += OnAuthenticated;

			SteamLobbyManager.JoinLobbySuccess += OnJoinLobby;
			SteamLobbyManager.LobbyLeft += OnLeaveLobby;
		}

		private void OnDestroy()
		{
			ServerManager.OnServerConnectionState -= OnServerConnectionState;
			ClientManager.OnClientConnectionState -= OnClientConnectionState;
			ClientManager.OnAuthenticated -= OnAuthenticated;

			SteamLobbyManager.JoinLobbySuccess -= OnJoinLobby;
			SteamLobbyManager.LobbyLeft -= OnLeaveLobby;
		}

		private void OnJoinLobby(CSteamID lobbyId)
		{
			var lobbyOwnerId = SteamMatchmaking.GetLobbyOwner(lobbyId);
			var currUserId = SteamUser.GetSteamID();
			currLobbyId = lobbyId;

			if (lobbyOwnerId == currUserId)
			{
				isHost = true;

				SteamMatchmaking.SetLobbyJoinable(lobbyId, false);
				var isStartServer = ServerManager.StartConnection();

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
				var isStartClient = ClientManager.StartConnection(lobbyOwnerId.ToString());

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
			var clientState = TransportManager.Transport.GetConnectionState(false);
			var serverState = TransportManager.Transport.GetConnectionState(true);

			if (clientState == LocalConnectionState.Starting ||
				clientState == LocalConnectionState.Started)
			{
				var isClientStopped = ClientManager.StopConnection();

				if (isClientStopped)
					MsgLog("Client connection stopped");
				else
					Debug.LogWarning("Client connection isn't stopped");
			}

			if (isHost && (serverState == LocalConnectionState.Starting ||
				serverState == LocalConnectionState.Started))
			{
				var isServerStopped = ServerManager.StopConnection(true);

				if (isServerStopped)
					MsgLog("Host left the session");
				else
					Debug.LogWarning("Server isn't stopped");
			}
		}

		private void OnServerConnectionState(ServerConnectionStateArgs args)
		{
			var state = args.ConnectionState;

			if (state == LocalConnectionState.Started && isHost && currLobbyId != CSteamID.Nil)
			{
				var isStartClient = ClientManager.StartConnection();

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
			var state = args.ConnectionState;

			if (state == LocalConnectionState.Stopped)
			{
				if (currLobbyId != CSteamID.Nil)
					steamLobbyManager.LeaveLobby();

				if (isAuthenticated)
				{
					isAuthenticated = false;
					ConnectionDropped?.Invoke();

					MsgLog("Client connection dropped", this);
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
			if (currLobbyId == CSteamID.Nil)
				return;

			if (isHost)
				SteamMatchmaking.SetLobbyJoinable(currLobbyId, true);

			isAuthenticated = true;
			AuthenticationSucceeded?.Invoke(currLobbyId);
		}
	}
}
using FishNet;
using FishNet.Managing.Client;
using FishNet.Managing.Server;
using FishNet.Transporting;
using Steamworks;
using UnityEngine;

public class LobbyConnectionManager : MonoBehaviour
{
    private SteamLobbyManager steamLobbyManager => NetworkInstanceHolder.steamLobbyManager;

	private CSteamID currLobbyId;

	private void Awake()
	{
		currLobbyId = CSteamID.Nil;
	}

	private void OnEnable()
	{
		InstanceFinder.ServerManager.OnServerConnectionState += OnServerConnectionState;
		SteamLobbyManager.JoinLobbySuccess += OnJoinLobby;
	}

	private void OnDisable()
	{
		InstanceFinder.ServerManager.OnServerConnectionState -= OnServerConnectionState;
		SteamLobbyManager.JoinLobbySuccess -= OnJoinLobby;
	}

	private void OnJoinLobby(CSteamID lobbyId)
	{
		var lobbyOwnerId = SteamMatchmaking.GetLobbyOwner(lobbyId);
		var currUserId = SteamUser.GetSteamID();
		currLobbyId = lobbyId;

		if (lobbyOwnerId == currUserId)
		{
			SteamMatchmaking.SetLobbyJoinable(lobbyId, false);
			InstanceFinder.ServerManager.StartConnection();
		}

		InstanceFinder.ClientManager.StartConnection(lobbyOwnerId.ToString());
	}

	private void OnServerConnectionState(ServerConnectionStateArgs args)
	{
		if (args.ConnectionState == LocalConnectionState.Started)
		{
			SteamMatchmaking.SetLobbyJoinable(currLobbyId, true);
		}
	}
}
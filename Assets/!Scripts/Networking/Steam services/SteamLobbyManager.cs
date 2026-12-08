using Steamworks;
using System;
using UnityEngine;

public class SteamLobbyManager : MonoBehaviour
{
	private CallResult<LobbyCreated_t> lobbyCreated;
	private CallResult<LobbyMatchList_t> lobbyListRequested;

	private CSteamID currLobbyId;

	public static event Action<LobbyCreated_t> JoinLobbySuccess;
	public static event Action<LobbyCreated_t> JoinLobbyFailed;

	private void Awake()
	{
		if (SteamBootstrap.IsInitialized)
		{
			lobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
			lobbyListRequested = CallResult<LobbyMatchList_t>.Create(OnLobbyListRequested);
			print("meow");
		}
	}

	public void CreateTestLobby()
	{
		CreateLobby(ELobbyType.k_ELobbyTypePublic, 4);
	}

	public void GetTestLobbiesList()
	{
		GetLobbyList();
	}

	public void CreateLobby(ELobbyType lobbyType, int maxMemebers)
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}
		
		var createLobbyCall = SteamMatchmaking.CreateLobby(lobbyType, maxMemebers);

		lobbyCreated.Set(createLobbyCall);
		print("meow1");
	}

	public void GetLobbyList()
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}



		var getLobbiesCall = SteamMatchmaking.RequestLobbyList();

		lobbyListRequested.Set(getLobbiesCall);
		print("meow request lobby");
	}

	public void JoinLobby()
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}
	}

	private void OnLobbyCreated(LobbyCreated_t callResult, bool ioFailure)
	{
		if (callResult.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Lobby creation failed.\n{callResult.m_eResult}");
			JoinLobbyFailed?.Invoke(callResult);
			return;
		}

		JoinLobbySuccess?.Invoke(callResult);
		currLobbyId = new(callResult.m_ulSteamIDLobby);
		print(callResult.m_ulSteamIDLobby);
	}

	private void OnLobbyListRequested(LobbyMatchList_t lobbyList, bool ioFailure)
	{
		for (var i = 0; i < lobbyList.m_nLobbiesMatching; i++)
		{
			print(SteamMatchmaking.GetLobbyByIndex(i).m_SteamID);
		}
	}

	private void OnLobbyJoin()
	{

	}
}
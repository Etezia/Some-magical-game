using Steamworks;
using System;
using UnityEngine;

using static SteamAPIConstants;

public class SteamLobbyManager : MonoBehaviour
{
	private CallResult<LobbyCreated_t> lobbyCreated;
	private CallResult<LobbyMatchList_t> lobbyListRequested;

	private CSteamID currLobbySteamId;

	private string currLobbyName = null;

	public static event Action<LobbyCreated_t> JoinLobbySuccess;
	public static event Action<LobbyCreated_t> JoinLobbyFailed;
	public static event Action<LobbyMatchList_t> LobbyListRecieved;

	private void Awake()
	{
		if (SteamBootstrap.IsInitialized)
		{
			lobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
			lobbyListRequested = CallResult<LobbyMatchList_t>.Create(OnLobbyListRequested);
			print("meow");
		}
	}

	private void OnDestroy()
	{
		lobbyCreated?.Dispose();
		lobbyListRequested?.Dispose();
	}

	public void GetTestLobbiesList()
	{
		GetLobbyList();
	}

	public void CreateLobby(ELobbyType lobbyType = ELobbyType.k_ELobbyTypePublic, int maxMemebers = MaxLobbyMembers, string lobbyName = "")
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}

		lobbyName = lobbyName.Trim();

		if (lobbyName == "")
			lobbyName = SteamFriends.GetPersonaName();

		var createLobbyCall = SteamMatchmaking.CreateLobby(lobbyType, maxMemebers);
		currLobbyName = lobbyName;

		lobbyCreated.Set(createLobbyCall);
	}

	public void GetLobbyList(string name = "", bool hasPassword = false)
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}

		name = name.Trim();

		SteamMatchmaking.AddRequestLobbyListStringFilter(GameNameKey, GameNameValue, ELobbyComparison.k_ELobbyComparisonEqual);

		if (name != "")
			SteamMatchmaking.AddRequestLobbyListStringFilter(LobbyNameKey, name, ELobbyComparison.k_ELobbyComparisonEqual);

		var getLobbiesCall = SteamMatchmaking.RequestLobbyList();

		lobbyListRequested.Set(getLobbiesCall);
		Debug.Log("Lobbies list requested");
	}

	public void JoinLobby()
	{
		if (!SteamBootstrap.IsInitialized)
		{
			Debug.LogError("SteamBootstrap is not initialized.");
			return;
		}
	}

	public void LeaveLobby()
	{

	}

	private void OnLobbyCreated(LobbyCreated_t callResult, bool ioFailure)
	{
		if (callResult.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Lobby creation failed.\n{callResult.m_eResult}", this);
			JoinLobbyFailed?.Invoke(callResult);
			return;
		}

		if (currLobbyName == null)
			Debug.LogError("Lobby name not assigned", this);

		currLobbySteamId = new(callResult.m_ulSteamIDLobby);
		SteamMatchmaking.SetLobbyData(currLobbySteamId, GameNameKey, GameNameValue);
		SteamMatchmaking.SetLobbyData(currLobbySteamId, LobbyNameKey, currLobbyName);

		JoinLobbySuccess?.Invoke(callResult);

		print($"Created lobby with id: {callResult.m_ulSteamIDLobby}");
	}

	private void OnLobbyListRequested(LobbyMatchList_t lobbyList, bool ioFailure)
	{
		for (var i = 0; i < lobbyList.m_nLobbiesMatching; i++)
		{
			print($"Exisiting lobby: {SteamMatchmaking.GetLobbyData(SteamMatchmaking.GetLobbyByIndex(i), LobbyNameKey)}");
		}
	}

	private void OnLobbyJoin()
	{

	}

	private void OnLobbyLeave()
	{

	}
}
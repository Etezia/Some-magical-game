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
		print("meow1");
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
			Debug.LogError($"Lobby creation failed.\n{callResult.m_eResult}", this);
			JoinLobbyFailed?.Invoke(callResult);
			return;
		}

		if (currLobbyName == null)
			Debug.LogError("Lobby name not assigned", this);

		JoinLobbySuccess?.Invoke(callResult);
		currLobbySteamId = new(callResult.m_ulSteamIDLobby);
		SteamMatchmaking.SetLobbyData(currLobbySteamId, GameNameKey, GameNameValue);
		SteamMatchmaking.SetLobbyData(currLobbySteamId, LobbyNameKey, currLobbyName);

		print(callResult.m_ulSteamIDLobby);
	}

	private void OnLobbyListRequested(LobbyMatchList_t lobbyList, bool ioFailure)
	{
		for (var i = 0; i < lobbyList.m_nLobbiesMatching; i++)
		{
			print(SteamMatchmaking.GetLobbyData(SteamMatchmaking.GetLobbyByIndex(i), LobbyNameKey));
		}
	}

	private void OnLobbyJoin()
	{

	}
}
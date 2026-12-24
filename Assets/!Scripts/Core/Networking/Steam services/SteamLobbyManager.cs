using Steamworks;
using System;
using UnityEngine;

namespace Networking
{
	using static SteamAPIConstants;

	public class SteamLobbyManager : MonoBehaviour
	{
		private CSteamID currLobbySteamId;
		private string currLobbyName = null;

		private CallResult<LobbyCreated_t> lobbyCreated;
		private CallResult<LobbyEnter_t> lobbyJoined;
		private CallResult<LobbyMatchList_t> lobbyListRecieved;

		#region static events

		public static event Action<CSteamID> CreateLobbySuccess;
		public static event Action CreateLobbyFailed;
		public static event Action<CSteamID> JoinLobbySuccess;
		public static event Action JoinLobbyFailed;
		public static event Action<LobbyMatchList_t> LobbyListRecieved;
		public static event Action LobbyLeft;

		#endregion

		private void Awake()
		{
			if (SteamBootstrap.IsInitialized)
			{
				lobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
				lobbyJoined = CallResult<LobbyEnter_t>.Create(OnLobbyJoin);
				lobbyListRecieved = CallResult<LobbyMatchList_t>.Create(OnLobbyListRecieved);
				print("meow");
			}

			currLobbySteamId = CSteamID.Nil;
		}

		private void OnDestroy()
		{
			lobbyCreated?.Dispose();
			lobbyJoined?.Dispose();
			lobbyListRecieved?.Dispose();
		}

		public void GetTestLobbiesList()
		{
			GetLobbyList();
		}

		public void CreateLobby(ELobbyType lobbyType = ELobbyType.k_ELobbyTypePublic, int maxMemebers = MaxLobbyMembers, string lobbyName = "")
		{
			if (!SteamBootstrap.IsInitialized)
			{
				Debug.LogError("SteamBootstrap is not initialized.", this);
				return;
			}

			if (lobbyCreated.IsActive() || lobbyJoined.IsActive() || currLobbySteamId != CSteamID.Nil)
			{
				Debug.Log("Creation already in process or player joined lobby", this);
				return;
			}

			lobbyName = lobbyName.Trim();

			if (lobbyName == "")
				lobbyName = SteamFriends.GetPersonaName();

			var createLobbyCall = SteamMatchmaking.CreateLobby(lobbyType, maxMemebers);
			currLobbyName = lobbyName;

			lobbyCreated.Set(createLobbyCall);
		}

		private void OnLobbyCreated(LobbyCreated_t callResult, bool ioFailure)
		{
			if (ioFailure || callResult.m_eResult != EResult.k_EResultOK)
			{
				Debug.LogError($"Lobby creation failed.\n{callResult.m_eResult}", this);
				CreateLobbyFailed?.Invoke();
				return;
			}

			if (currLobbyName == null)
				Debug.LogError("Lobby name not assigned", this);

			currLobbySteamId = new(callResult.m_ulSteamIDLobby);
			SteamMatchmaking.SetLobbyData(currLobbySteamId, GameNameKey, GameNameValue);
			SteamMatchmaking.SetLobbyData(currLobbySteamId, LobbyNameKey, currLobbyName);

			CreateLobbySuccess?.Invoke(currLobbySteamId);
			JoinLobbySuccess?.Invoke(currLobbySteamId);

			print($"Created lobby with id: {callResult.m_ulSteamIDLobby}");
		}

		public void GetLobbyList(string name = "", bool hasPassword = false) // not fully completed
		{
			if (!SteamBootstrap.IsInitialized)
			{
				Debug.LogError("SteamBootstrap is not initialized.");
				return;
			}

			if (lobbyListRecieved.IsActive())
				return;

			name = name.Trim();

			SteamMatchmaking.AddRequestLobbyListStringFilter(GameNameKey, GameNameValue, ELobbyComparison.k_ELobbyComparisonEqual);

			if (name != "")
				SteamMatchmaking.AddRequestLobbyListStringFilter(LobbyNameKey, name, ELobbyComparison.k_ELobbyComparisonEqual);

			var getLobbiesCall = SteamMatchmaking.RequestLobbyList();

			lobbyListRecieved.Set(getLobbiesCall);
			Debug.Log("Lobbies list requested");
		}

		private void OnLobbyListRecieved(LobbyMatchList_t lobbyList, bool ioFailure) // not fully completed
		{
			for (var i = 0; i < lobbyList.m_nLobbiesMatching; i++)
			{
				print($"Exisiting lobby: {SteamMatchmaking.GetLobbyData(SteamMatchmaking.GetLobbyByIndex(i), LobbyNameKey)}");
			}
		}

		public void JoinLobby(CSteamID lobbySteamId)
		{
			if (!SteamBootstrap.IsInitialized)
			{
				Debug.LogError("SteamBootstrap is not initialized.");
				return;
			}

			if (lobbyJoined.IsActive() || lobbyCreated.IsActive() || currLobbySteamId != CSteamID.Nil)
			{
				Debug.Log("Joining already in process or player joined lobby", this);
				return;
			}

			var joinLobbyCall = SteamMatchmaking.JoinLobby(lobbySteamId);

			lobbyJoined.Set(joinLobbyCall);
		}

		private void OnLobbyJoin(LobbyEnter_t callResult, bool ioFailure)
		{
			var enterResponse = (EChatRoomEnterResponse)callResult.m_EChatRoomEnterResponse;

			if (ioFailure || enterResponse != EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
			{
				Debug.LogError($"Lobby joining failed.\n{enterResponse}", this);
				JoinLobbyFailed?.Invoke();
				return;
			}

			currLobbySteamId = new(callResult.m_ulSteamIDLobby);

			JoinLobbySuccess?.Invoke(currLobbySteamId);
		}

		public void LeaveLobby()
		{
			if (currLobbySteamId == CSteamID.Nil)
			{
				Debug.LogError("Player already not in lobby", this);
				return;
			}

			SteamMatchmaking.SetLobbyJoinable(currLobbySteamId, false);

			SteamMatchmaking.LeaveLobby(currLobbySteamId);
			currLobbySteamId = CSteamID.Nil;

			LobbyLeft?.Invoke();
		}
	}
}
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Networking;

namespace Game.UI
{
	using static Networking.SteamAPIConstants;
	using static ConditionalLogger;

	[DefaultExecutionOrder(1)]
	public class LobbyManagerUI : MonoBehaviour
	{
		#region private fields

		[SerializeField] private GameObject menuButtonsPanel;
		[SerializeField] private GameObject createLobbyPanel;
		[SerializeField] private GameObject joinLobbyPanel;
		[SerializeField] private GameObject currentLobbyPanel;

		[SerializeField] private Button createLobbyButton;
		[SerializeField] private Button joinLobbyButton;

		[SerializeField] private Button cancelLobbyCreationButton;
		[SerializeField] private Button exitLobbiesListButton;
		[SerializeField] private Button exitLobbyButton;

		[SerializeField] private TMP_InputField createLobbyNameField;
		[SerializeField] private TMP_InputField requiredLobbyIdField; //only for debug

		[SerializeField] private TMP_Text currLobbyName;

		#endregion

		private SteamLobbyManager steamLobbyManager => NetworkInstanceHolder.steamLobbyManager;

		private void Awake()
		{
			CheckReferences();
		}

		private void OnEnable()
		{
			createLobbyButton.onClick.AddListener(OnCreateLobbyClick);
			joinLobbyButton.onClick.AddListener(OnJoinLobbyClick);

			cancelLobbyCreationButton.onClick.AddListener(OnLobbyCreateCancelClicked);
			exitLobbiesListButton.onClick.AddListener(OnLobbyListExitClicked);
			exitLobbyButton.onClick.AddListener(OnLeaveLobbyClicked);

			SteamLobbyManager.CreateLobbySuccess += OnCreateLobbySuccess;
			SteamLobbyManager.CreateLobbyFailed += OnCreateLobbyFailed;
			SteamLobbyManager.JoinLobbyFailed += OnJoinLobbyFailed;
			LobbyConnectionManager.AuthenticationSucceeded += OnJoinLobbySuccess;
			LobbyConnectionManager.AuthenticationFailed += OnAuthentificationFailed;
			LobbyConnectionManager.ConnectionDropped += OnLobbyLeft;
		}

		private void OnDisable()
		{
			createLobbyButton.onClick.RemoveListener(OnCreateLobbyClick);
			joinLobbyButton.onClick.RemoveListener(OnJoinLobbyClick);

			cancelLobbyCreationButton.onClick.RemoveListener(OnLobbyCreateCancelClicked);
			exitLobbiesListButton.onClick.RemoveListener(OnLobbyListExitClicked);
			exitLobbyButton.onClick.RemoveListener(OnLeaveLobbyClicked);

			SteamLobbyManager.CreateLobbySuccess -= OnCreateLobbySuccess;
			SteamLobbyManager.CreateLobbyFailed -= OnCreateLobbyFailed;
			SteamLobbyManager.JoinLobbyFailed += OnJoinLobbyFailed;
			LobbyConnectionManager.AuthenticationSucceeded -= OnJoinLobbySuccess;
			LobbyConnectionManager.AuthenticationFailed -= OnAuthentificationFailed;
			LobbyConnectionManager.ConnectionDropped -= OnLobbyLeft;
		}

		#region UI buttons event handlers

		private void OnCreateLobbyClick()
		{
			cancelLobbyCreationButton.interactable = false;
			steamLobbyManager.CreateLobby(lobbyName: createLobbyNameField.text);
		}

		private void OnJoinLobbyClick()
		{
			exitLobbiesListButton.interactable = false;
			steamLobbyManager.JoinLobby(new(ulong.Parse(requiredLobbyIdField.text)));
		}

		private void OnLobbyCreateCancelClicked() => ExitToMenu();

		private void OnLobbyListExitClicked() => ExitToMenu();

		private void OnLeaveLobbyClicked()
		{
			steamLobbyManager.LeaveLobby();
		}

		#endregion

		#region SteamLobbyManager event handlers

		private void OnCreateLobbySuccess(CSteamID lobbySteamId)
		{
			cancelLobbyCreationButton.interactable = true;
		}

		private void OnCreateLobbyFailed()
		{
			cancelLobbyCreationButton.interactable = true;
			ErrorLog("Create lobby failed", this);
		}

		private void OnJoinLobbySuccess(CSteamID lobbySteamId)
		{
			exitLobbiesListButton.interactable = true;

			createLobbyPanel.SetActive(false);
			joinLobbyPanel.SetActive(false);
			currentLobbyPanel.SetActive(true);
			menuButtonsPanel.SetActive(false);

			currLobbyName.text = $"{SteamMatchmaking.GetLobbyData(lobbySteamId, LobbyNameKey)}: {lobbySteamId}";
		}

		private void OnJoinLobbyFailed()
		{
			exitLobbiesListButton.interactable = true;

			ErrorLog("Join lobby failed", this);
		}

		private void OnAuthentificationFailed()
		{
			exitLobbiesListButton.interactable = true;

			ErrorLog("Authentification failed", this);
		}

		private void OnLobbyLeft()
		{
			ExitToMenu();
		}

		#endregion

		private void ExitToMenu()
		{
			createLobbyPanel.SetActive(false);
			joinLobbyPanel.SetActive(false);
			currentLobbyPanel.SetActive(false);
			menuButtonsPanel.SetActive(true);
		}

		private void CheckReferences()
		{
			if (steamLobbyManager == null)
				ErrorLog("SteamLobbyManager not assigned", this);

			if (menuButtonsPanel == null)
				WarningLog("MenuButtonsPanel not assigned", this);
			if (createLobbyPanel == null)
				WarningLog("CreateLobbyPanel not assigned", this);
			if (joinLobbyPanel == null)
				WarningLog("JoinLobbyPanel not assigned", this);
			if (currentLobbyPanel == null)
				WarningLog("LobbyPanel not assigned", this);

			if (createLobbyButton == null)
				WarningLog("CreateLobbyButton not assigned", this);
			if (joinLobbyButton == null)
				WarningLog("JoinLobbyButton not assigned", this);

			if (cancelLobbyCreationButton == null)
				WarningLog("CancelLobbyCreationButton not assigned", this);
			if (exitLobbiesListButton == null)
				WarningLog("ExitLobbiesListButton not assigned", this);
			if (exitLobbyButton == null)
				WarningLog("ExitLobbyButton not assigned", this);

			if (createLobbyNameField == null)
				WarningLog("CreateLobbyNameField not assigned", this);
			if (requiredLobbyIdField == null)
				WarningLog("RequiredLobbyIdField not assigned", this);

			if (currLobbyName == null)
				WarningLog("CurrLobbyNameText not assigned", this);
		}
	}
}
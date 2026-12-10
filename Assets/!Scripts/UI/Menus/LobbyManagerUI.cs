using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static SteamAPIConstants;

[DefaultExecutionOrder(1)]
public class LobbyManagerUI : MonoBehaviour
{
	#region private_fields
	[SerializeField] private GameObject menuButtonsPanel;
	[SerializeField] private GameObject createLobbyPanel;
	[SerializeField] private GameObject joinLobbyPanel;
	[SerializeField] private GameObject currentLobbyPanel;

	[SerializeField] private Button createLobbyButton;

	[SerializeField] private Button cancelLobbyCreationButton;
	[SerializeField] private Button exitLobbiesListButton;
	[SerializeField] private Button exitLobbyButton;

	[SerializeField] private TMP_InputField createLobbyNameField;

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

		cancelLobbyCreationButton.onClick.AddListener(OnLobbyCreateCancelClicked);
		exitLobbiesListButton.onClick.AddListener(OnLobbyListExitClicked);
		exitLobbyButton.onClick.AddListener(OnLobbyExitClicked);

		SteamLobbyManager.JoinLobbySuccess += OnJoinLobbySuccess;
		SteamLobbyManager.JoinLobbyFailed += OnJoinLobbyFailed;
	}

	private void OnDisable()
	{
		createLobbyButton.onClick.RemoveAllListeners();

		cancelLobbyCreationButton.onClick.RemoveAllListeners();
		exitLobbiesListButton.onClick.RemoveAllListeners();
		exitLobbyButton.onClick.RemoveAllListeners();

		SteamLobbyManager.JoinLobbySuccess -= OnJoinLobbySuccess;
		SteamLobbyManager.JoinLobbyFailed -= OnJoinLobbyFailed;
	}

	private void OnLobbyCreateCancelClicked() => ExitToMenu();

	private void OnLobbyListExitClicked() => ExitToMenu();

	private void OnLobbyExitClicked()
	{
		steamLobbyManager.LeaveLobby();
		ExitToMenu();
	}

	private void OnCreateLobbyClick()
	{
		steamLobbyManager.CreateLobby(lobbyName: createLobbyNameField.text);
	}

	private void OnJoinLobbySuccess(LobbyCreated_t lobby)
	{
		createLobbyPanel.SetActive(false);
		joinLobbyPanel.SetActive(false);
		currentLobbyPanel.SetActive(true);
		menuButtonsPanel.SetActive(false);

		currLobbyName.text = SteamMatchmaking.GetLobbyData(new(lobby.m_ulSteamIDLobby), LobbyNameKey);
	}

	private void OnJoinLobbyFailed(LobbyCreated_t lobby)
	{
		Debug.LogError("Join lobby failed", this);
	}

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
			Debug.LogError("SteamLobbyManager not assigned", this);		 

		if (menuButtonsPanel == null)
			Debug.LogWarning("MenuButtonsPanel not assigned", this);
		if (createLobbyPanel == null)
			Debug.LogWarning("CreateLobbyPanel not assigned", this);
		if (joinLobbyPanel == null)
			Debug.LogWarning("JoinLobbyPanel not assigned", this);
		if (currentLobbyPanel == null)
			Debug.LogWarning("LobbyPanel not assigned", this);

		if (createLobbyButton == null)
			Debug.LogWarning("CreateLobbyButton not assigned", this);

		if (cancelLobbyCreationButton == null)
			Debug.LogWarning("CancelLobbyCreationButton not assigned", this);
		if (exitLobbiesListButton == null)
			Debug.LogWarning("ExitLobbiesListButton not assigned", this);
		if (exitLobbyButton == null)
			Debug.LogWarning("ExitLobbyButton not assigned", this);

		if (createLobbyNameField == null)
			Debug.LogWarning("CreateLobbyNameField not assigned", this);
	}
}
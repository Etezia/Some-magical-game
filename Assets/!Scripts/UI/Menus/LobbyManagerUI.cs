using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static SteamAPIConstants;

[DefaultExecutionOrder(1)]
public class LobbyManagerUI : MonoBehaviour
{
	#region private fields

	[SerializeField] private GameObject menuButtonsPanel;
	[SerializeField] private GameObject createLobbyPanel;
	[SerializeField] private GameObject joinLobbyPanel;
	[SerializeField] private GameObject currentLobbyPanel;

	[SerializeField] private Button createLobbyButton;
	[SerializeField] private Button joinLobbyButton; //only for debug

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
		Debug.LogError("Create lobby failed", this);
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

		Debug.LogError("Join lobby failed", this);
	}

	private void OnAuthentificationFailed()
	{
		exitLobbiesListButton.interactable = true;

		Debug.LogError("Authentification failed", this);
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
		if (joinLobbyButton == null)
			Debug.LogWarning("JoinLobbyButton not assigned", this);

		if (cancelLobbyCreationButton == null)
			Debug.LogWarning("CancelLobbyCreationButton not assigned", this);
		if (exitLobbiesListButton == null)
			Debug.LogWarning("ExitLobbiesListButton not assigned", this);
		if (exitLobbyButton == null)
			Debug.LogWarning("ExitLobbyButton not assigned", this);

		if (createLobbyNameField == null)
			Debug.LogWarning("CreateLobbyNameField not assigned", this);
		if (requiredLobbyIdField == null)
			Debug.LogWarning("RequiredLobbyIdField not assigned", this);

		if (currLobbyName == null)
			Debug.LogWarning("CurrLobbyNameText not assigned", this);
	}
}
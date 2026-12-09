using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(1)]
public class LobbyManagerUI : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuButtons;

	[SerializeField] private Button createLobbyButton;

	[SerializeField] private Button cancelLobbyCreationButton;

	[SerializeField] private TMP_InputField createLobbyNameField;

	private SteamLobbyManager steamLobbyManager => NetworkInstanceHolder.steamLobbyManager;

	private void Awake()
	{
		CheckReferences();
	}

	private void OnEnable()
	{
		createLobbyButton.onClick.AddListener(OnCreateLobbyClick);
	}

	private void OnDisable()
	{
		createLobbyButton.onClick.RemoveAllListeners();
	}

	private void OnCreateLobbyClick()
	{
		steamLobbyManager.CreateLobby(lobbyName: createLobbyNameField.text);
	}

	private void CheckReferences()
	{
		if (steamLobbyManager == null)
			Debug.LogError("SteamLobbyManager not assigned", this);		 

		if (mainMenuButtons == null)
			Debug.LogWarning("MenuButtonsPanel not assigned", this);

		if (createLobbyButton == null)
			Debug.LogWarning("CreateLobbyButton not assigned", this);

		if (cancelLobbyCreationButton == null)
			Debug.LogWarning("CancelLobbyCreationButton not assigned", this);

		if (createLobbyNameField == null)
			Debug.LogWarning("CreateLobbyNameField not assigned", this);
	}
}

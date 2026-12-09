using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
	[SerializeField] private GameObject createLobbyPanel;
	[SerializeField] private GameObject joinLobbyPanel;
	[SerializeField] private GameObject currentLobbyPanel;

	[SerializeField] private GameMenuManager gameMenuManager;
	[SerializeField] private MusicPlayer musicPlayer;

	[SerializeField] private Button startCreateLobbyButton;
	[SerializeField] private Button joinLobbyButton;
	[SerializeField] private Button exitGameButton;
	[SerializeField] private Button nextTrackButton;

	[SerializeField] private Slider musicVolumeSlider;

	private void Awake()
	{
		CheckReferences();

		exitGameButton.onClick.AddListener(gameMenuManager.Exit);
	}

	private void CheckReferences()
	{
		if (createLobbyPanel == null)
			Debug.LogWarning("CreateLobbyPanel not assigned", this);
		if (joinLobbyPanel == null)
			Debug.LogWarning("JoinLobbyPanel not assigned", this);
		if (currentLobbyPanel == null)
			Debug.LogWarning("LobbyPanel not assigned", this);

		if (gameMenuManager == null)
			Debug.LogError("GameMenuManager not assigned", this);
		if (musicPlayer == null)
			Debug.LogError("MusicPlayer not assigned", this);
	}
}
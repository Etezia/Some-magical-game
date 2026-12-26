using FishNet;
using FishNet.Managing.Scened;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Gameplay;

namespace Game.UI
{
	using static ConditionalLogger;

	public class MainMenuUI : MonoBehaviour
	{
		[SerializeField] private GameObject menuButtonsPanel;
		[SerializeField] private GameObject createLobbyPanel;
		[SerializeField] private GameObject joinLobbyPanel;

		[SerializeField] private GameMenuManager gameMenuManager;
		[SerializeField] private MusicPlayer musicPlayer;

		[SerializeField] private Button startGameButton;

		[SerializeField] private Button startCreateLobbyButton;
		[SerializeField] private Button joinLobbyButton;
		[SerializeField] private Button exitGameButton;
		[SerializeField] private Button nextTrackButton;

		[SerializeField] private Slider musicVolumeSlider;

		[SerializeField] private string mainLobbySceneName;

		private SceneLoadData mainSceneData;

		private void Awake()
		{
			CheckReferences();

			mainSceneData = new SceneLoadData(mainLobbySceneName);
			mainSceneData.ReplaceScenes = ReplaceOption.All;
		}

		private void OnEnable()
		{
			startGameButton.onClick.AddListener(OnStartButtonClick);
			startCreateLobbyButton.onClick.AddListener(OnCreateLobbyButtonClick);
			joinLobbyButton.onClick.AddListener(OnJoinLobbyButtonClick);
			exitGameButton.onClick.AddListener(OnExitButtonClick);
		}

		private void OnDisable()
		{
			startGameButton.onClick.RemoveListener(OnStartButtonClick);
			startCreateLobbyButton.onClick.RemoveAllListeners();
			joinLobbyButton.onClick.RemoveAllListeners();
			exitGameButton.onClick.RemoveAllListeners();
		}

		private void OnStartButtonClick()
		{
			InstanceFinder.SceneManager.LoadGlobalScenes(mainSceneData);
		}

		private void OnCreateLobbyButtonClick()
		{
			menuButtonsPanel.SetActive(false);
			createLobbyPanel.SetActive(true);
		}

		private void OnJoinLobbyButtonClick()
		{
			menuButtonsPanel.SetActive(false);
			joinLobbyPanel.SetActive(true);
		}

		private void OnExitButtonClick() => gameMenuManager.Exit();

		private void CheckReferences()
		{
			if (createLobbyPanel == null)
				WarningLog("CreateLobbyPanel not assigned", this);
			if (joinLobbyPanel == null)
				WarningLog("JoinLobbyPanel not assigned", this);

			if (gameMenuManager == null)
				ErrorLog("GameMenuManager not assigned", this);
		}
	}
}
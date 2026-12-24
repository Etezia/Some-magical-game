using System.Collections.Generic;
using FishNet;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using static ConditionalLogger;

/// <summary>
/// Локальное игровое меню владельца персонажа.
/// Находится в префабе игрока внутри Player canvas, поэтому существует только
/// у владельца и удаляется вместе с персонажем. Не является объектом сцены.
/// Меню не останавливает мир для других игроков: отключается только локальный ввод.
/// </summary>
public sealed class InGameMenu : MonoBehaviour
{
    private const string ToggleActionName = "Toggle Menu";

    [Header("Input")]

    [Tooltip("PlayerInput владельца. Находится на корне префаба игрока.")]
    [SerializeField] private PlayerInput playerInput;

    [Header("UI")]

    [Tooltip("Корень панели меню. Выключен по умолчанию.")]
    [SerializeField] private GameObject menuRoot;

    [Tooltip("Игровой HUD, который скрывается при открытом меню. Можно оставить пустым.")]
    [SerializeField] private GameObject gameHud;

    [SerializeField] private Button resumeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;

    [Tooltip("Строка статуса: результат сохранения или загрузки. Можно оставить пустым.")]
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private GameObject menuBox;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Button settingsButton;
    [SerializeField] private Button backButton;

    private InputAction toggleAction;
    private readonly List<InputAction> disabledActions = new List<InputAction>();
    private CursorLockMode previousCursorLockState;
    private bool previousCursorVisible;
    private bool isOpen;

    private void Awake()
    {
        toggleAction = playerInput.actions.FindAction(ToggleActionName, false);
        if (toggleAction == null)
        {
            Debug.LogError($"Action not found '{ToggleActionName}'.", this);
        }

        menuRoot.SetActive(false);

        resumeButton.onClick.AddListener(Close);
        saveButton.onClick.AddListener(OnSaveClicked);
        loadButton.onClick.AddListener(OnLoadClicked);
        settingsButton.onClick.AddListener(OpenSettings);
        backButton.onClick.AddListener(CloseSettings);
    }

    private void OnEnable()
    {
        if (toggleAction != null)
        {
            toggleAction.performed += OnTogglePerformed;
            toggleAction.Enable();
        }
    }

    private void Start()
    {
        if (SaveManager.Instance == null)
        {
            ErrorLog("SaveManager not found.", this);
            return;
        }

        SaveManager.Instance.SaveCompleted += SaveCompleted;
        SaveManager.Instance.SaveFailed += SaveFailed;
        SaveManager.Instance.LoadCompleted += LoadCompleted;
        SaveManager.Instance.LoadFailed += LoadFailed;
    }

    private void OnDisable()
    {
        if (toggleAction != null)
            toggleAction.performed -= OnTogglePerformed;

        if (isOpen)
            Close();
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance == null)
            return;

        SaveManager.Instance.SaveCompleted -= SaveCompleted;
        SaveManager.Instance.SaveFailed -= SaveFailed;
        SaveManager.Instance.LoadCompleted -= LoadCompleted;
        SaveManager.Instance.LoadFailed -= LoadFailed;
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        if (!playerInput.enabled)
            return;

        if (isOpen)
            Close();
        else
            Open();
    }

    private void Open()
    {
        if (isOpen)
            return;

        isOpen = true;

        previousCursorLockState = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        var canUseSaves = InstanceFinder.IsServerStarted;
        saveButton.gameObject.SetActive(canUseSaves);
        loadButton.gameObject.SetActive(canUseSaves);

        SetStatus(string.Empty);

        DisableLocalInput();

        if (gameHud != null)
            gameHud.SetActive(false);

        menuBox.SetActive(true);
        settingsPanel.SetActive(false);

        menuRoot.SetActive(true);
    }

    private void Close()
    {
        if (!isOpen)
            return;

        isOpen = false;

        menuRoot.SetActive(false);

        if (gameHud != null)
            gameHud.SetActive(true);

        EnableLocalInput();

        Cursor.lockState = previousCursorLockState;
        Cursor.visible = previousCursorVisible;
    }

    private void DisableLocalInput()
    {
        foreach (var actionMap in playerInput.actions.actionMaps)
        {
            foreach (var action in actionMap.actions)
            {
                if (action == toggleAction || !action.enabled)
                    continue;

                action.Disable();
                disabledActions.Add(action);
            }
        }
    }

    private void EnableLocalInput()
    {
        foreach (var action in disabledActions)
            action.Enable();

        disabledActions.Clear();
    }

    private void OnSaveClicked()
    {
        SaveManager.Instance.SaveGame();
    }

    private void OnLoadClicked()
    {
        SaveManager.Instance.LoadGame();
    }

    private void SaveCompleted() => SetStatus("Saved.");

    private void SaveFailed(string message) => SetStatus(message);

    private void LoadCompleted() => SetStatus("Loaded.");

    private void LoadFailed(string message) => SetStatus(message);

    private void SetStatus(string text)
    {
        if (statusText != null)
            statusText.text = text;
    }

    private void OpenSettings()
    {
        menuBox.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        menuBox.SetActive(true);
    }
}
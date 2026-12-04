using System.Collections.Generic;
using FishNet;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
            Debug.LogError($"[InGameMenu] Не найдено действие '{ToggleActionName}'.", this);
        }

        menuRoot.SetActive(false);

        resumeButton.onClick.AddListener(Close);
        saveButton.onClick.AddListener(OnSaveClicked);
        loadButton.onClick.AddListener(OnLoadClicked);
    }

    private void OnEnable()
    {
        if (toggleAction != null)
        {
            toggleAction.performed += OnTogglePerformed;
            toggleAction.Enable();
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnSaveSucceeded += OnSaveSucceeded;
            SaveManager.Instance.OnSaveFailed += OnSaveFailed;
            SaveManager.Instance.OnLoadSucceeded += OnLoadSucceeded;
            SaveManager.Instance.OnLoadFailed += OnLoadFailed;
        }
    }

    private void OnDisable()
    {
        if (toggleAction != null)
            toggleAction.performed -= OnTogglePerformed;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnSaveSucceeded -= OnSaveSucceeded;
            SaveManager.Instance.OnSaveFailed -= OnSaveFailed;
            SaveManager.Instance.OnLoadSucceeded -= OnLoadSucceeded;
            SaveManager.Instance.OnLoadFailed -= OnLoadFailed;
        }

        // Если объект отключился при открытом меню, возвращаем ввод и курсор.
        if (isOpen)
            Close();
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        // PlayerInput включён только у владельца (см. MovementController.OnStartClient).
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

        // Сохранение и загрузка доступны только Host.
        var canUseSaves = InstanceFinder.IsServerStarted;
        saveButton.gameObject.SetActive(canUseSaves);
        loadButton.gameObject.SetActive(canUseSaves);

        SetStatus(string.Empty);

        DisableLocalInput();

        if (gameHud != null)
            gameHud.SetActive(false);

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
                // Клавиша меню должна продолжать работать, иначе меню нельзя закрыть.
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

    private void OnSaveSucceeded() => SetStatus("Сохранено.");

    private void OnSaveFailed(string message) => SetStatus(message);

    private void OnLoadSucceeded() => SetStatus("Загружено.");

    private void OnLoadFailed(string message) => SetStatus(message);

    private void SetStatus(string text)
    {
        if (statusText != null)
            statusText.text = text;
    }
}

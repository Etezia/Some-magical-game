using System;
using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

/// <summary>
/// Сохранение и загрузка сессии на стороне Host. Лежит на отдельном объекте сцены.
/// Хранит последнее известное состояние каждого слота, в том числе отключившегося игрока.
/// </summary>
public sealed class SaveManager : NetworkBehaviour
{
    private readonly Dictionary<string, PlayerSaveAdapter> activePlayers =
        new Dictionary<string, PlayerSaveAdapter>();

    private readonly Dictionary<string, PlayerSaveData> lastKnownStates =
        new Dictionary<string, PlayerSaveData>();

    public static SaveManager Instance { get; private set; }

    public event Action OnSaveSucceeded;
    public event Action<string> OnSaveFailed;
    public event Action OnLoadSucceeded;
    public event Action<string> OnLoadFailed;

    private void Awake()
    {
        // Второй SaveManager не должен молча заменить первый.
        if (Instance != null && Instance != this)
        {
            Debug.LogError(
                "[SaveManager] В сцене должен быть только один SaveManager. " +
                "Этот экземпляр не будет использоваться.",
                this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        // Новая серверная сессия: состояния прошлой сессии к ней не относятся.
        lastKnownStates.Clear();
    }

    public void SaveGame()
    {
        if (!IsServerInitialized)
        {
            ReportSaveFailure("Сохранять может только Host.");
            return;
        }

        var host = GetCurrentState(PlayerSlotIds.Host);
        if (host == null)
        {
            ReportSaveFailure("Нет данных игрока Host.");
            return;
        }

        var data = new SessionSaveData
        {
            scenePath = gameObject.scene.path,
            savedAtUtc = DateTime.UtcNow.ToString("O")
        };

        data.players.Add(host);

        var guest = GetCurrentState(PlayerSlotIds.Guest);
        if (guest != null)
            data.players.Add(guest);

        if (!SessionSaveValidator.TryValidate(data, out var error))
        {
            ReportSaveFailure(error);
            return;
        }

        try
        {
            SaveSystem.Write(data);
        }
        catch (Exception exception)
        {
            ReportSaveFailure($"Не удалось записать сохранение: {exception.Message}");
            return;
        }

        OnSaveSucceeded?.Invoke();
    }

    public void LoadGame()
    {
        if (!IsServerInitialized)
        {
            ReportLoadFailure("Загружать может только Host.");
            return;
        }

        if (!SaveSystem.TryLoad(out var data, out var error))
        {
            ReportLoadFailure(error);
            return;
        }

        if (data.scenePath != gameObject.scene.path)
        {
            ReportLoadFailure(
                $"Сохранение от сцены '{data.scenePath}', сейчас открыта '{gameObject.scene.path}'.");
            return;
        }

        // Файл заменяет всю память о неактивных слотах: старые состояния не должны
        // попасть в следующее сохранение. Активные игроки получат своё состояние ниже.
        lastKnownStates.Clear();

        foreach (var state in data.players)
        {
            lastKnownStates[state.playerId] = state;

            if (activePlayers.TryGetValue(state.playerId, out var player))
                player.RestoreFromSave(state);
        }

        OnLoadSucceeded?.Invoke();
    }

    /// <summary>
    /// Вызывается адаптером в OnStartServer.
    /// Возвращает false, если слот уже занят другим игроком: такой адаптер не сохраняется.
    /// savedState — сохранённое состояние слота или null, если его нет.
    /// </summary>
    internal bool TryRegisterPlayer(PlayerSaveAdapter player, out PlayerSaveData savedState)
    {
        savedState = null;

        if (activePlayers.ContainsKey(player.PlayerId))
        {
            Debug.LogError(
                $"[SaveManager] Слот '{player.PlayerId}' уже занят. Игрок не будет сохраняться.",
                player);
            return false;
        }

        activePlayers.Add(player.PlayerId, player);
        lastKnownStates.TryGetValue(player.PlayerId, out savedState);
        return true;
    }

    /// <summary>
    /// Вызывается адаптером в OnStopServer. Сохраняет финальное состояние слота в памяти.
    /// </summary>
    internal void UnregisterPlayer(PlayerSaveAdapter player, PlayerSaveData finalState)
    {
        // Адаптер уже не владеет слотом (его место занял новый игрок).
        // Его снимок устарел, поэтому не записываем ничего.
        if (!activePlayers.TryGetValue(player.PlayerId, out var current) || current != player)
        {
            Debug.LogWarning(
                $"[SaveManager] Адаптер слота '{player.PlayerId}' больше не владеет слотом. " +
                "Снимок проигнорирован.",
                this);
            return;
        }

        activePlayers.Remove(player.PlayerId);

        if (finalState != null)
            lastKnownStates[player.PlayerId] = finalState;
    }

    private PlayerSaveData GetCurrentState(string playerId)
    {
        if (activePlayers.TryGetValue(playerId, out var player))
            return player.Capture();

        return lastKnownStates.TryGetValue(playerId, out var lastState) ? lastState : null;
    }

    private void ReportSaveFailure(string message)
    {
        Debug.LogError($"[SaveManager] {message}", this);
        OnSaveFailed?.Invoke(message);
    }

    private void ReportLoadFailure(string message)
    {
        Debug.LogError($"[SaveManager] {message}", this);
        OnLoadFailed?.Invoke(message);
    }
}

using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

using static ConditionalLogger;

/// <summary>
/// Состояние одного игрока для системы сохранений.
/// Регистрируется в SaveManager на сервере и передаёт финальный снимок при остановке.
/// </summary>
[RequireComponent(typeof(CharacterController), typeof(MovementController))]
public sealed class PlayerSaveAdapter : NetworkBehaviour
{
    private CharacterController characterController;
    private MovementController movementController;

    // Состояние, которое удалённому владельцу нужно передать после появления объекта.
    private PlayerSaveData pendingOwnerState;

    public string PlayerId { get; private set; }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        movementController = GetComponent<MovementController>();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        if (SaveManager.Instance == null)
        {
            ErrorLog("SaveManager is not initialized", this);
            return;
        }

        PlayerId = Owner.IsLocalClient ? PlayerSlotIds.Host : PlayerSlotIds.Guest;

        if (!SaveManager.Instance.TryRegisterPlayer(this, out var savedState))
        {
            // Слот занят: адаптер не участвует в сохранениях и не пишет снимков.
            PlayerId = null;
            return;
        }

        if (savedState == null)
            return;

        ApplyTransform(savedState.position, savedState.rotation);

        // Для Host объект на сервере и есть его клиентская копия, отдельный RPC не нужен.
        if (!Owner.IsLocalClient)
            pendingOwnerState = savedState;
    }

    public override void OnSpawnServer(NetworkConnection connection)
    {
        base.OnSpawnServer(connection);

        if (pendingOwnerState == null || connection.ClientId != Owner.ClientId)
            return;

        TargetRestoreTransform(Owner, pendingOwnerState.position, pendingOwnerState.rotation);
        pendingOwnerState = null;
    }

    public override void OnStopServer()
    {
        if (PlayerId != null && SaveManager.Instance != null)
            SaveManager.Instance.UnregisterPlayer(this, Capture());

        PlayerId = null;
        base.OnStopServer();
    }

    /// <summary>
    /// Текущее серверное состояние. Вызывать только при назначенном PlayerId.
    /// </summary>
    public PlayerSaveData Capture()
    {
        return new PlayerSaveData
        {
            playerId = PlayerId,
            position = transform.position,
            rotation = transform.rotation
        };
    }

    /// <summary>
    /// Восстановление уже подключённого игрока во время сессии.
    /// </summary>
    public void RestoreFromSave(PlayerSaveData state)
    {
        ApplyTransform(state.position, state.rotation);

        if (!Owner.IsLocalClient)
            TargetRestoreTransform(Owner, state.position, state.rotation);
    }

    [TargetRpc]
    private void TargetRestoreTransform(NetworkConnection connection, Vector3 position, Quaternion rotation)
    {
        ApplyTransform(position, rotation);
    }

    private void ApplyTransform(Vector3 position, Quaternion rotation)
    {
        movementController.ResetMovementState();

        // Пока CharacterController включён, он может вернуть персонажа назад при переносе.
        characterController.enabled = false;
        transform.SetPositionAndRotation(position, rotation.normalized);
        characterController.enabled = true;
    }
}

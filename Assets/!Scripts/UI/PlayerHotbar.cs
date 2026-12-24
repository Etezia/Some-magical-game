using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public struct HotbarItem
{
    public int ItemID;      
}

public class PlayerHotbar : NetworkBehaviour
{
    public event Action<HotbarItem[]> OnHotbarChanged;
    public event Action<int> OnActiveSlotChanged;

    private readonly SyncList<HotbarItem> slots = new SyncList<HotbarItem>();
    private readonly SyncVar<int> activeSlotIndex = new();
    private InputSystem_Actions inputActions;

    private void Awake()
    {
        slots.OnChange += HotbarChanged;
        activeSlotIndex.OnChange += (prev, next, asServer) => 
        {
            OnActiveSlotChanged?.Invoke(next);
        };

        inputActions = new InputSystem_Actions();
    }

    private void OnDisable()
    {
        slots.OnChange -= HotbarChanged;
        
        if (inputActions != null)
        {
            inputActions.Player.SelectHotbarSlot1.performed -= OnSelectSlot1;
            inputActions.Player.SelectHotbarSlot2.performed -= OnSelectSlot2;
            inputActions.Player.SelectHotbarSlot3.performed -= OnSelectSlot3;
            inputActions.Player.Disable();
            inputActions.Dispose();
        }
    }

    public override void OnStartServer()
    {
        for (int i = 0; i < 3; i++)
        {
            slots.Add(new HotbarItem { ItemID = -1});
        }
        activeSlotIndex.Value = 0; 
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (IsOwner)
        {
            // Включаем инпут только для нашего игрока
            inputActions.Player.Enable();
            inputActions.Player.SelectHotbarSlot1.performed += OnSelectSlot1;
            inputActions.Player.SelectHotbarSlot2.performed += OnSelectSlot2;
            inputActions.Player.SelectHotbarSlot3.performed += OnSelectSlot3;
        }
    }
    private void OnSelectSlot1(InputAction.CallbackContext context) => SetActiveSlotServerRpc(0);
    private void OnSelectSlot2(InputAction.CallbackContext context) => SetActiveSlotServerRpc(1);
    private void OnSelectSlot3(InputAction.CallbackContext context) => SetActiveSlotServerRpc(2);

    private void HotbarChanged(SyncListOperation op, int index, HotbarItem oldItem, HotbarItem newItem, bool asServer)
    {
        HotbarItem[] currentItems = new HotbarItem[slots.Count];
        for (int i = 0; i < slots.Count; i++)
        {
            currentItems[i] = slots[i];
        }
        
        OnHotbarChanged?.Invoke(currentItems);
    }

    [Server]
    public void SetSlot(int slotIndex, int itemID, int amount)
    {
        if (slotIndex >= 0 && slotIndex < slots.Count)
        {
            slots[slotIndex] = new HotbarItem { ItemID = itemID};
        }
    }

    [ServerRpc]
    public void SetActiveSlotServerRpc(int index)
    {
        if (index >= 0 && index < slots.Count)
        {
            activeSlotIndex.Value = index;
        }
    }
}
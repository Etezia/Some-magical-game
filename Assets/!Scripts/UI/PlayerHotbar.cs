using FishNet.Connection;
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

[RequireComponent(typeof(PlayerInput))]
public class PlayerHotbar : NetworkBehaviour
{
    public event Action<HotbarItem[]> OnHotbarChanged;
    public event Action<int> OnActiveSlotChanged;

    private readonly SyncList<HotbarItem> slots = new SyncList<HotbarItem>();
    private readonly SyncVar<int> activeSlotIndex = new();
    private PlayerInput playerInput;
    private InputAction selectSlot1;
    private InputAction selectSlot2;
    private InputAction selectSlot3;
    private bool clientStarted;
    private bool inputSubscribed;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        slots.OnChange += HotbarChanged;
        activeSlotIndex.OnChange += ActiveSlotChanged;
        RefreshInputSubscriptions();
    }

    private void OnDisable()
    {
        slots.OnChange -= HotbarChanged;
        activeSlotIndex.OnChange -= ActiveSlotChanged;
        UnsubscribeInput();
    }

    private void ActiveSlotChanged(int previous, int next, bool asServer)
    {
        OnActiveSlotChanged?.Invoke(next);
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
        clientStarted = true;
        RefreshInputSubscriptions();
    }

    public override void OnOwnershipClient(NetworkConnection prevOwner)
    {
        base.OnOwnershipClient(prevOwner);
        RefreshInputSubscriptions();
    }

    public override void OnStopClient()
    {
        clientStarted = false;
        UnsubscribeInput();
        base.OnStopClient();
    }

    private void RefreshInputSubscriptions()
    {
        if (!clientStarted || !isActiveAndEnabled || !IsOwner)
        {
            UnsubscribeInput();
            return;
        }

        if (inputSubscribed)
            return;

        var actions = playerInput.actions;
        selectSlot1 = actions.FindAction("Player/SelectHotbarSlot1", true);
        selectSlot2 = actions.FindAction("Player/SelectHotbarSlot2", true);
        selectSlot3 = actions.FindAction("Player/SelectHotbarSlot3", true);

        selectSlot1.performed += OnSelectSlot1;
        selectSlot2.performed += OnSelectSlot2;
        selectSlot3.performed += OnSelectSlot3;
        inputSubscribed = true;
    }

    private void UnsubscribeInput()
    {
        if (!inputSubscribed)
            return;

        selectSlot1.performed -= OnSelectSlot1;
        selectSlot2.performed -= OnSelectSlot2;
        selectSlot3.performed -= OnSelectSlot3;
        inputSubscribed = false;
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
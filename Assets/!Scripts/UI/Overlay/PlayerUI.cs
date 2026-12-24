using FishNet.Example.ColliderRollbacks;
using FishNet.Object;
using UnityEngine;
using UnityEngine.UI;

using static ConditionalLogger;

public class PlayerUI : NetworkBehaviour
{
    [SerializeField] private GameObject playerCanvas;
	[SerializeField] private Image healthFill;
	[SerializeField] private EntityHealth entityHealth;

	[SerializeField] private PlayerHotbar playerHotbar;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private Sprite[] itemSprites;

	[SerializeField] private Image[] slotHighlights; 
    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private Color inactiveColor = new Color(1, 1, 1, 0);

	private void Awake()
	{
		CheckForComponentReferences();
	}

	public override void OnStartClient()
	{
		base.OnStartClient();

		if (IsOwner)
		{
			playerCanvas.SetActive(true);

			entityHealth.HealthChanged += OnHealthChanged;
            OnHealthChanged(entityHealth.CurrHealth);

			playerHotbar.OnHotbarChanged += UpdateHotbarUI;
            playerHotbar.OnActiveSlotChanged += UpdateActiveSlotUI;

			enabled = true;
		}
	}
	private void OnDisable()
	{
    entityHealth.HealthChanged -= OnHealthChanged;
    
    playerHotbar.OnHotbarChanged -= UpdateHotbarUI;
    playerHotbar.OnActiveSlotChanged -= UpdateActiveSlotUI;
	}
	
	private void UpdateHotbarUI(HotbarItem[] items)
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (i < items.Length)
            {
                if (items[i].ItemID == -1)
                {
                    slotIcons[i].sprite = null;
                    slotIcons[i].color = new Color(1, 1, 1, 0); 
                }
                else
                {
                    slotIcons[i].sprite = itemSprites[items[i].ItemID];
                    slotIcons[i].color = Color.white; 
                }
            }
        }
	}

    private void UpdateActiveSlotUI(int activeIndex)
    {
        for (int i = 0; i < slotHighlights.Length; i++)
        {
            slotHighlights[i].color = (i == activeIndex) ? activeColor : inactiveColor;
        }
    }

	private void OnHealthChanged(float currHealth)
	{
		healthFill.fillAmount = currHealth / entityHealth.MaxHealth;
	}
	private void CheckForComponentReferences()
	{
		if (playerCanvas == null)
			MsgLog($"Playr canvas is null in PlayerUI at player {this.OwnerId}");
	}
}

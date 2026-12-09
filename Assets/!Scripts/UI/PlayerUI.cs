using FishNet.Example.ColliderRollbacks;
using FishNet.Object;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerUI : NetworkBehaviour
{
    [SerializeField] private GameObject playerCanvas;
	[SerializeField] private Image healthFill;
	[SerializeField] private EntityHealth entityHealth;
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
			enabled = true;
		}
	}

	private void OnHealthChanged(float currHealth)
	{
		healthFill.fillAmount = currHealth / entityHealth.MaxHealth;
	}
	private void CheckForComponentReferences()
	{
		if (playerCanvas == null)
			Debug.Log($"Playr canvas is null in PlayerUI at player {this.OwnerId}");
	}
}

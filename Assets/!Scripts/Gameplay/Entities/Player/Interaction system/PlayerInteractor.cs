using FishNet.Object;
using ManagedLifecycle;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay
{
	[RequireComponent(typeof(PlayerInput))]
	public class PlayerInteractor : NetworkBehaviour, IFixedTickable
	{
		[SerializeField] private float maxInteractionDistance = 10f;
		[SerializeField] private LayerMask raycastableLayers;
		[SerializeField] private LayerMask interactableLayers;

		private IHighlightable lastHighlightable;

		private PlayerInput inputSystem;
		private InputAction interactAction;
		private InputAction pickupAction;

		private void Awake()
		{
			inputSystem = GetComponent<PlayerInput>();

			interactAction = inputSystem.actions.FindAction("Interact", throwIfNotFound: true);
			pickupAction = inputSystem.actions.FindAction("Pickup", throwIfNotFound: true);
		}

		private void OnEnable()
		{
			UpdateManager.Register(this);

			inputSystem.enabled = true;
			interactAction.performed += OnInteractPerformed;
			pickupAction.performed += OnPickUpPerformed;
		}

		private void OnDisable()
		{
			UpdateManager.Unregister(this);

			interactAction.performed -= OnInteractPerformed;
			pickupAction.performed -= OnPickUpPerformed;
			inputSystem.enabled = false;

			TryHideInteraction();
		}


		public override void OnStartClient()
		{
			base.OnStartClient();

			if (!IsOwner)
			{
				enabled = false;
				return;
			}
		}

		public void FixedTick(float dt)
		{
			var isHitTarget = IsRaycastHitInteractable(out var hitInfo);

			if (isHitTarget && hitInfo.collider.gameObject.TryGetComponent<IHighlightable>(out var interactable))
			{
				if (lastHighlightable != interactable)
				{
					if (lastHighlightable != null)
						lastHighlightable.HideInteraction();

					lastHighlightable = interactable;
					interactable.HighlightInteraction();
				}
			}
			else
			{
				TryHideInteraction();
			}
		}

		private void TryHideInteraction()
		{
			if (lastHighlightable != null)
			{
				lastHighlightable.HideInteraction();
				lastHighlightable = null;
			}
		}

		private void OnInteractPerformed(InputAction.CallbackContext context)
		{
			if (IsRaycastHitInteractable(out var hitInfo))
				if (hitInfo.collider.gameObject.TryGetComponent<IInteractable>(out var component))
					component.Interact();
		}

		private void OnPickUpPerformed(InputAction.CallbackContext context)
		{
			if (IsRaycastHitInteractable(out var hitInfo))
				if (hitInfo.collider.gameObject.TryGetComponent<IPickupable>(out var component))
					component.PickUp();
		}

		private bool IsRaycastHitInteractable(out RaycastHit hitInfo)
		{
			var isHitTarget = Physics.Raycast(
				transform.position, transform.forward, out hitInfo, maxInteractionDistance, raycastableLayers, QueryTriggerInteraction.Ignore);

			return (hitInfo.collider.gameObject.layer & interactableLayers) != 0 && isHitTarget;
		}
	}
}
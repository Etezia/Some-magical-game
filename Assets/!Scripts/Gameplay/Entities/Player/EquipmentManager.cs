using FishNet.Object;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Gameplay
{
	using static ConditionalLogger;

	[RequireComponent(typeof(PlayerInput))]
	public class EquipmentManager : NetworkBehaviour
	{
		[field: SerializeReference] public WandBase CurrWand { get; private set; }

		private PlayerInput inputSystem;
		private InputAction mainCastAction;

		private void Awake()
		{
			inputSystem = GetComponent<PlayerInput>();

			mainCastAction = inputSystem.actions.FindAction("Attack");
			mainCastAction.performed += TryCastMainSpell;

			CheckForComponentReferences();
		}

		private void OnDestroy()
		{
			mainCastAction.performed -= TryCastMainSpell;
		}

		public override void OnStartClient()
		{
			base.OnStartClient();
			
			if (IsOwner)
				enabled = true;
		}

		private void TryCastMainSpell(InputAction.CallbackContext context)
		{
			if (CurrWand != null)
				CurrWand.CastMainSpell();
		}

		private void CheckForComponentReferences()
		{
			if (mainCastAction == null)
				MsgLog("No input action for main cast");
		}
	}
}
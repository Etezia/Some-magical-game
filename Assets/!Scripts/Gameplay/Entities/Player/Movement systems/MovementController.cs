using System;
using UnityEngine;
using UnityEngine.InputSystem;
using FishNet.Object;
using FishNet.Component.Transforming;
using FishNet.Connection;
using ManagedLifecycle;
using Game.DataObjects;

namespace Game.Gameplay
{
	using static ConditionalLogger;

	[RequireComponent(typeof(CharacterController), typeof(NetworkTransform), typeof(PlayerInput))]
	public class MovementController : NetworkBehaviour, IBaseTickable
	{
		[SerializeField] private CharacterController charController;
		[SerializeField] private CharacterMovementData movementData;
		[SerializeField] private float gravityForce;
		[SerializeField] private float crouchCharacterHeight = 0.8f;
		private float normalCharacterHeight;
		private float currHorizontalSpeed;
		private float currVerticalSpeed;

		private Vector3 currVelocity = new Vector3();

		[SerializeField] private bool isHoldToRun = true;
		[SerializeField] private bool isHoldToCrouch = true;
		private bool isRunning = false;
		private bool isCrouching = false;

		private ControllerColliderHit lastControllerHit;

		private PlayerInput inputSystem;
		private InputAction moveAction;
		private InputAction runAction;
		private InputAction crouchAction;
		private InputAction jumpAction;

		public event Action PlayerJump;

		private void Awake()
		{
			charController = GetComponent<CharacterController>();
			inputSystem = GetComponent<PlayerInput>();

			normalCharacterHeight = charController.height;

			moveAction = inputSystem.actions.FindAction("Move");
			runAction = inputSystem.actions.FindAction("Run");
			crouchAction = inputSystem.actions.FindAction("Crouch");
			jumpAction = inputSystem.actions.FindAction("Jump");

			CheckForComponentReferences();

			ApplyDefaultMovementValues();
			SubscribeOnInputActions();
		}

		public override void OnStartClient()
		{
			base.OnStartClient();

			inputSystem.enabled = IsOwner;
		}

		private void OnDestroy()
		{
			UnsubscribeFromInputActions();
		}

		private void OnEnable() => UpdateManager.Register(this);

		private void OnDisable() => UpdateManager.Unregister(this);

		public void Tick(float deltaTime)
		{
			if (!IsOwner)
				return;

			ApplyGravityForce();
			var inputMoveVector = moveAction.ReadValue<Vector2>();
			var initialVelocity = currVelocity;

			if (charController.isGrounded)
			{
				if (inputMoveVector.y < 0)
					inputMoveVector.y *= movementData.BackwardsSpeedCoeff;

				currVelocity = transform.rotation * new Vector3(
					inputMoveVector.x * currHorizontalSpeed * movementData.SideSpeedCoeff, currVerticalSpeed, inputMoveVector.y * currHorizontalSpeed);

				if (lastControllerHit != null && Vector3.Angle(transform.up, lastControllerHit.normal) > charController.slopeLimit)
				{
					currVelocity /= 3;
					currVelocity += movementData.SlopeSlidingCoeff * movementData.BasicSpeed * lastControllerHit.normal;
					currVelocity.y -= gravityForce * 10;
				}
			}
			else
			{
				currVelocity += transform.rotation * new Vector3(
					inputMoveVector.x * currHorizontalSpeed, 0f, inputMoveVector.y * movementData.SideSpeedCoeff * currHorizontalSpeed) * movementData.InAirControlCoeff;
				currVelocity.y = currVerticalSpeed;
				initialVelocity.y = currVerticalSpeed;
			}

			charController.Move(currVelocity * Time.deltaTime);

			if (!charController.isGrounded)
				currVelocity = initialVelocity;
		}

		private void OnControllerColliderHit(ControllerColliderHit hit) => lastControllerHit = hit;

		private void ApplyGravityForce()
		{
			if (charController.isGrounded && currVerticalSpeed < 0)
				currVerticalSpeed = -2f;
			else
				currVerticalSpeed -= gravityForce * Time.deltaTime;
		}

		private void Jump(InputAction.CallbackContext context)
		{
			charController.height = normalCharacterHeight;

			if (charController.isGrounded)
				currVerticalSpeed += movementData.JumpForce;
			PlayerJump?.Invoke();
		}

		private void SubscribeOnInputActions()
		{
			if (isHoldToRun)
			{
				runAction.performed += SwitchToRun;
				runAction.canceled += SwitchToWalk;
			}
			else
			{
				runAction.performed += ToggleRun;
			}

			if (isHoldToCrouch)
			{
				crouchAction.performed += SwitchToCrouch;
				crouchAction.canceled += SwitchToWalk;
			}
			else
			{
				crouchAction.performed += ToggleCrouch;
			}

			jumpAction.performed += Jump;
		}

		private void UnsubscribeFromInputActions()
		{
			if (isHoldToRun)
			{
				runAction.performed -= SwitchToRun;
				runAction.canceled -= SwitchToWalk;
			}
			else
			{
				runAction.performed -= ToggleRun;
			}

			if (isHoldToCrouch)
			{
				crouchAction.performed -= SwitchToCrouch;
				crouchAction.canceled -= SwitchToWalk;
			}
			else
			{
				crouchAction.performed -= ToggleCrouch;
			}

			jumpAction.performed -= Jump;
		}

		private void ApplyDefaultMovementValues()
		{
			charController.height = normalCharacterHeight;

			currHorizontalSpeed = movementData.BasicSpeed;
			isRunning = false;
			isCrouching = false;
		}

		private void SwitchToRun(InputAction.CallbackContext context)
		{
			charController.height = normalCharacterHeight;

			currHorizontalSpeed = movementData.RunSpeed;
			isRunning = true;
			isCrouching = false;
		}

		private void SwitchToCrouch(InputAction.CallbackContext context)
		{
			charController.height = crouchCharacterHeight;

			currHorizontalSpeed = movementData.CrouchSpeed;
			isRunning = false;
			isCrouching = true;
		}

		private void SwitchToWalk(InputAction.CallbackContext context)
		{
			ApplyDefaultMovementValues();
		}

		private void ToggleRun(InputAction.CallbackContext context)
		{
			if (isRunning)
				SwitchToWalk(context);
			else
				SwitchToRun(context);
		}

		private void ToggleCrouch(InputAction.CallbackContext context)
		{
			if (isCrouching)
				SwitchToWalk(context);
			else
				SwitchToCrouch(context);
		}

		private void CheckForComponentReferences()
		{
			if (moveAction == null)
				MsgLog("No input action for move");
			if (runAction == null)
				MsgLog("No input action for run");
			if (crouchAction == null)
				MsgLog("No input action for crouch");
			if (jumpAction == null)
				MsgLog("No input action for jump");
		}


		/// <summary>
		/// Сбрасывает накопленную скорость. Вызывается перед переносом персонажа.
		/// Режимы бега и приседания не сбрасываются: их задают зажатые клавиши.
		/// </summary>
		public void ResetMovementState()
		{
			currVelocity = Vector3.zero;
			currVerticalSpeed = 0f;
			lastControllerHit = null;
		}
	}
}
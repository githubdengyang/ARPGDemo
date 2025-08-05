using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

namespace Invector.vCharacterController
{
	[RequireComponent(typeof(ThirdPersonMotor))]
	[RequireComponent(typeof(ThirdPersonAnimator))]
	public class ThirdPersonController : MonoBehaviour
	{
		public bool useRootMotion = false;


		public ThirdPersonState state = new ThirdPersonState();

		private ThirdPersonMotor tpMotor;
		private ThirdPersonAnimator tpAnimator;
		private ThirdPersonCamera tpCamera;
		private Animator animator;
		private Camera cameraMain;
		private Transform rotateTarget;
		private Rigidbody rigidbody;

		protected virtual void Awake()
		{
			tpMotor = GetComponent<ThirdPersonMotor>();
			tpAnimator = GetComponent<ThirdPersonAnimator>();
			tpCamera = FindObjectOfType<ThirdPersonCamera>();
			rigidbody = GetComponent<Rigidbody>();
			animator = GetComponent<Animator>();
		}


		protected virtual void Start()
		{
			tpCamera?.SetMainTarget(transform);
			tpMotor.Init(state);
			tpAnimator.Init(state);
			rotateTarget = Camera.main?.transform;
		}


		protected virtual void Update() 
		{
			tpMotor.UpdateMoveDirection(tpCamera?.transform);
		}

		protected virtual void FixedUpdate()
		{
		
			tpMotor.UpdateMotor();
			ControlMoveSpeed();
			ControlMove();
			ControlRotationType(); 
		}

		public virtual void OnAnimatorMove()
		{
			ControlAnimatorRootMotion(); 
		}

	
		public virtual void ControlAnimatorRootMotion()
		{
			if (!this.enabled) return;

			if (state.input == Vector3.zero)
			{
				transform.position = animator.rootPosition;
				transform.rotation = animator.rootRotation;
			}

			if (useRootMotion)
				tpMotor.MoveCharacter(state.moveDirection, animator.rootPosition);
		}

		public virtual void ControlMoveSpeed()
		{
			if (!state.isStrafing)
			{
				tpMotor.SetControllerMoveSpeed(state.freeSpeed);
				tpAnimator.SetAnimatorMoveSpeed(state.freeSpeed);
			}
			else if (state.isStrafing)
			{
				tpMotor.SetControllerMoveSpeed(state.strafeSpeed);
				tpAnimator.SetAnimatorMoveSpeed(state.strafeSpeed);
			}
		}

		public virtual void ControlMove() 
		{
			if (!useRootMotion)
				tpMotor.MoveCharacter(state.moveDirection, rigidbody.position);
		}

		public virtual void ControlRotationType()
		{
			bool validInput = state.input != Vector3.zero || (state.isStrafing ? state.strafeSpeed.rotateWithCamera : state.freeSpeed.rotateWithCamera);
			if (validInput)
			{
				Vector3 dir = (state.isStrafing && (!state.isSprinting || state.sprintOnlyFree == false) || (state.freeSpeed.rotateWithCamera && state.input == Vector3.zero)) && rotateTarget ? rotateTarget.forward : state.moveDirection;
				tpMotor.RotateToDirection(dir);
			}
		}

		

		public virtual void Sprint(bool value)
		{
			var sprintConditions = (state.input.sqrMagnitude > 0.1f 
				&& state.isGrounded 
				&& !(state.isStrafing 
				&& !state.strafeSpeed.walkByDefault 
				&& (state.horizontalSpeed >= 0.5 || state.horizontalSpeed <= -0.5 || state.verticalSpeed <= 0.1f)));

			if (value && sprintConditions)
			{
				if (state.input.sqrMagnitude > 0.1f)
				{
					if (state.isGrounded && state.useContinuousSprint)
					{
						state.isSprinting = !state.isSprinting;
					}
					else if (!state.isSprinting)
					{
						state.isSprinting = true;
					}
				}
				else if (!state.useContinuousSprint && state.isSprinting)
				{
					state.isSprinting = false;
				}
			}
			else if (state.isSprinting)
			{
				state.isSprinting = false;
			}
		}

		public virtual void Strafe()
		{
			state.isStrafing = !state.isStrafing;
		}

		public virtual void Jump()
		{
			if (tpMotor.CanJump())
			{
				state.jumpCounter = state.jumpTimer;
				state.isJumping = true;

				tpAnimator.PlayJumpAnimation(state.input.sqrMagnitude);
			}
		}
	}
}
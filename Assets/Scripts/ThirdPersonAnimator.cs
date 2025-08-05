
using UnityEngine;
using UnityEngine.EventSystems;

namespace Invector.vCharacterController
{
	public class ThirdPersonAnimator : MonoBehaviour
	{

		private Animator animator;

		public const float walkSpeed = 0.5f;
		public const float runningSpeed = 1f;
		public const float sprintSpeed = 1.5f;

		protected ThirdPersonState state;
		protected virtual void Awake()
		{
			animator = GetComponent<Animator>();
		}

		protected virtual void Update()
		{
			UpdateAnimator();
		}

		public void Init(ThirdPersonState state) 
		{
			this.state = state;
		}

		public virtual void UpdateAnimator()
		{
			if (animator == null || !animator.enabled) return;

			animator.SetBool(vAnimatorParameters.IsStrafing, state.isStrafing);
			animator.SetBool(vAnimatorParameters.IsSprinting, state.isSprinting);
			animator.SetBool(vAnimatorParameters.IsGrounded, state.isGrounded);

			animator.SetFloat(vAnimatorParameters.GroundDistance, state.groundDistance);

			float hSpeed = state.stopMove ? 0f : state.horizontalSpeed;
			float vSpeed = state.stopMove ? 0f : state.verticalSpeed;
			float inputMag = state.stopMove ? 0f : state.inputMagnitude;

			var animSmooth = state.isStrafing ? state.strafeSpeed.animationSmooth : state.freeSpeed.animationSmooth;

			if (state.isStrafing)
			{
				animator.SetFloat(vAnimatorParameters.InputHorizontal, hSpeed, animSmooth, Time.deltaTime);
				animator.SetFloat(vAnimatorParameters.InputVertical, vSpeed, animSmooth, Time.deltaTime);
			}
			else
			{
				animator.SetFloat(vAnimatorParameters.InputVertical, vSpeed, animSmooth, Time.deltaTime);
			}

			animator.SetFloat(vAnimatorParameters.InputMagnitude, inputMag, animSmooth, Time.deltaTime);

		}

		public virtual void SetAnimatorMoveSpeed(MovementSpeed speed)
		{
			Vector3 relativeInput = transform.InverseTransformDirection(state.moveDirection);
			state.verticalSpeed = relativeInput.z;
			state.horizontalSpeed = relativeInput.x;

			var newInput = new Vector2(state.verticalSpeed, state.horizontalSpeed);

			if (speed.walkByDefault)
				state.inputMagnitude = Mathf.Clamp(newInput.magnitude, 0, state.isSprinting ? runningSpeed : walkSpeed);
			else
				state.inputMagnitude = Mathf.Clamp(state.isSprinting ? newInput.magnitude + 0.5f : newInput.magnitude, 0, state.isSprinting ? sprintSpeed : runningSpeed);
		}

		

		public virtual void PlayJumpAnimation(float inputqrMagnitude)
		{
			if (animator == null) return;

			if (inputqrMagnitude < 0.1f)
				animator.CrossFadeInFixedTime(vAnimatorParameters.Jump, 0.1f);
			else
				animator.CrossFadeInFixedTime(vAnimatorParameters.JumpMove, 0.2f);
		}

	}

	public static partial class vAnimatorParameters
	{
		public static int InputHorizontal = Animator.StringToHash("InputHorizontal");
		public static int InputVertical = Animator.StringToHash("InputVertical");
		public static int InputMagnitude = Animator.StringToHash("InputMagnitude");
		public static int IsGrounded = Animator.StringToHash("IsGrounded");
		public static int IsStrafing = Animator.StringToHash("IsStrafing");
		public static int IsSprinting = Animator.StringToHash("IsSprinting");
		public static int GroundDistance = Animator.StringToHash("GroundDistance");
		public static int Jump = Animator.StringToHash("Jump");
		public static int JumpMove = Animator.StringToHash("JumpMove");
	}
}
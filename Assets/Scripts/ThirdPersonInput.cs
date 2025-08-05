using UnityEngine;

namespace Invector.vCharacterController
{
	[RequireComponent(typeof(ThirdPersonController))]
	public class ThirdPersonInput : MonoBehaviour
	{
		#region Variables       

		[Header("Controller Input")]
		public string horizontalInput = "Horizontal";
		public string verticallInput = "Vertical";
		public KeyCode jumpInput = KeyCode.Space;
		public KeyCode strafeInput = KeyCode.Tab;
		public KeyCode sprintInput = KeyCode.LeftShift;

		[Header("Camera Input")]
		public string rotateCameraXInput = "Mouse X";
		public string rotateCameraYInput = "Mouse Y";

		protected ThirdPersonController controller;
		protected ThirdPersonMotor motor;
		protected ThirdPersonAnimator animator;
		protected ThirdPersonCamera cam;
		#endregion
		protected virtual void Awake()
		{
			controller = GetComponent<ThirdPersonController>();
			motor = GetComponent<ThirdPersonMotor>();
			animator = GetComponent<ThirdPersonAnimator>();
			cam = FindObjectOfType<ThirdPersonCamera>();
		}

		protected virtual void Update()
		{
			InputHandle();
		}

		protected virtual void InputHandle()
		{
			controller.state.input.x = Input.GetAxis(horizontalInput);
			controller.state.input.z = Input.GetAxis(verticallInput);

			if (Input.GetKeyDown(sprintInput))
				controller.Sprint(true);
			else if (Input.GetKeyUp(sprintInput))
				controller.Sprint(false);

			if (Input.GetKeyDown(strafeInput))
				controller.Strafe();

			if (Input.GetKeyDown(jumpInput))
				controller.Jump();

			var Y = Input.GetAxis(rotateCameraYInput);
			var X = Input.GetAxis(rotateCameraXInput);
			if (cam != null)
				cam.RotateCamera(X, Y);

		}
	}
}
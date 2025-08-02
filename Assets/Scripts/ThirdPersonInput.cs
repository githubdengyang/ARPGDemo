using UnityEngine;

namespace Invector.vCharacterController
{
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

		[HideInInspector] public ThirdPersonController cc;
		[HideInInspector] public ThirdPersonCamera tpCamera;
		[HideInInspector] public Camera cameraMain;

		#endregion

		protected virtual void Start()
		{
			InitilizeController();
			InitializeTpCamera();
		}

		//物理更新
		protected virtual void FixedUpdate()
		{
			cc.UpdateMotor();               // 更新角色的运动状态（例如是否在地面、是否跳跃、空中控制等）
			cc.ControlLocomotionType();     // 控制移动类型（自由移动/侧移）以及移动速度
			cc.ControlRotationType();       // 控制角色旋转方式（根据相机方向或输入方向）
		}

		protected virtual void Update()
		{
			InputHandle();                  // update the input methods
			cc.UpdateAnimator();            // updates the Animator Parameters
		}

		//当动画中启用了 Root Motion（即动画自带位移），这个方法会在动画驱动物体移动时被调用。
		public virtual void OnAnimatorMove()
		{
			cc.ControlAnimatorRootMotion(); //  使用动画的 Root Motion 来驱动角色移动
		}

		#region Basic Locomotion Inputs

		protected virtual void InitilizeController()
		{
			cc = GetComponent<ThirdPersonController>();

			if (cc != null)
				cc.Init();
		}

		protected virtual void InitializeTpCamera()
		{
			if (tpCamera == null)
			{
				tpCamera = FindObjectOfType<ThirdPersonCamera>();
				if (tpCamera == null)
					return;
				if (tpCamera)
				{
					tpCamera.SetMainTarget(this.transform);
					tpCamera.Init();
				}
			}
		}

		protected virtual void InputHandle()
		{
			MoveInput();
			CameraInput();
			SprintInput();
			StrafeInput();
			JumpInput();
		}

		public virtual void MoveInput()
		{
			cc.input.x = Input.GetAxis(horizontalInput);
			cc.input.z = Input.GetAxis(verticallInput);
		}

		protected virtual void CameraInput()
		{
			if (!cameraMain)
			{
				if (!Camera.main) Debug.Log("Missing a Camera with the tag MainCamera, please add one.");
				else
				{
					cameraMain = Camera.main;
					cc.rotateTarget = cameraMain.transform;
				}
			}

			if (cameraMain)
			{
				cc.UpdateMoveDirection(cameraMain.transform);
			}

			if (tpCamera == null)
				return;

			var Y = Input.GetAxis(rotateCameraYInput);
			var X = Input.GetAxis(rotateCameraXInput);

			tpCamera.RotateCamera(X, Y);
		}

		
		protected virtual void SprintInput()
		{
			if (Input.GetKeyDown(sprintInput))
				cc.Sprint(true);
			else if (Input.GetKeyUp(sprintInput))
				cc.Sprint(false);
		}

		protected virtual void StrafeInput()
		{
			if (Input.GetKeyDown(strafeInput))
				cc.Strafe();
		}

		/// <summary>
		/// Conditions to trigger the Jump animation & behavior
		/// </summary>
		/// <returns></returns>
		protected virtual bool JumpConditions()
		{
			return cc.isGrounded                        // 角色在地面上
				&& cc.GroundAngle() < cc.slopeLimit     // 当前地面坡度小于最大坡度限制
				&& !cc.isJumping                        // 角色当前没有处于跳跃状态
				&& !cc.stopMove;                        // 没有被强制停止移动（比如在陡坡等）
		}

		/// <summary>
		/// Input to trigger the Jump 
		/// </summary>
		protected virtual void JumpInput()
		{
			if (Input.GetKeyDown(jumpInput) && JumpConditions())
				cc.Jump();
		}

		#endregion
	}
}
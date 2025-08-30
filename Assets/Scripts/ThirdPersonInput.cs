using UnityEngine;

[RequireComponent(typeof(ThirdPersonController))]
[RequireComponent(typeof(ThirdPersonMotor))]
[RequireComponent(typeof(ThirdPersonAnimator))]
public class ThirdPersonInput : MonoBehaviour
{
	[Header("Controller Input")]
	public string horizontalInput = "Horizontal";
	public string verticallInput = "Vertical";
	public KeyCode jumpInput = KeyCode.Space;
	public KeyCode strafeInput = KeyCode.Tab;
	public KeyCode sprintInput = KeyCode.LeftShift;

	[Header("Camera Input")]
	public string rotateCameraXInput = "Mouse X";
	public string rotateCameraYInput = "Mouse Y";

	
	public bool AttackLeft => Input.GetButtonDown("Fire1");
	public bool AttackRight => Input.GetButtonDown("Fire2");


	protected ThirdPersonController controller;
	protected ThirdPersonMotor motor;
	protected ThirdPersonAnimator animator;
	protected ThirdPersonCamera cam;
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
		controller.input.x = UnityEngine.Input.GetAxis(horizontalInput);
		controller.input.y = UnityEngine.Input.GetAxis(verticallInput);

		controller.jumpPressed = UnityEngine.Input.GetKeyDown(jumpInput);
		controller.isSprinting = UnityEngine.Input.GetKey(sprintInput);

		var Y = UnityEngine.Input.GetAxis(rotateCameraYInput);
		var X = UnityEngine.Input.GetAxis(rotateCameraXInput);
		if (cam != null)
			cam.RotateCamera(X, Y);

		if (Input.GetButtonDown("Fire1"))
			controller.Attack(HandType.Left);
		if (Input.GetButtonDown("Fire2"))
			controller.Attack(HandType.Right);
	}
}
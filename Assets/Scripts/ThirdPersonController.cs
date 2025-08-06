using UnityEngine;

[RequireComponent(typeof(ThirdPersonMotor))]
[RequireComponent(typeof(ThirdPersonAnimator))]
public class ThirdPersonController : MonoBehaviour
{
	[HideInInspector]
	public Vector3 input;  // 供 ThirdPersonInput 直接写入
	public bool jumpPressed = false; // 新增字段
	public bool isSprinting = false; // 新增字段
	
	private ThirdPersonMotor motor;
	private ThirdPersonAnimator animator;

	private void Awake()
	{
		motor = GetComponent<ThirdPersonMotor>();
		animator = GetComponent<ThirdPersonAnimator>();
	}

	private void FixedUpdate()
	{
		Vector2 movementInput = new Vector2(input.x, input.z);

		motor.Move(movementInput);
		animator.UpdateMovement(movementInput);

	}
}

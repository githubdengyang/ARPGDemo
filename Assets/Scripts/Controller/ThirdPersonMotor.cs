using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonMotor : MonoBehaviour
{
	public Transform orientation; // 通常是摄像机
	public float currentSpeed;
	public float speedSmooth = 10f;

	[Header("Speed")]
	public bool walkByDefault = false;
	public float walkSpeed = 2f;
	public float runningSpeed = 4f;
	public float sprintSpeed = 6f;

	private Vector3 moveDirection;
	private Rigidbody rb;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		rb.constraints = RigidbodyConstraints.FreezeRotation;
	}

	public void UpdateMoveDirection(Vector2 input)
	{
		moveDirection = orientation.forward * input.y + orientation.right * input.x;
		moveDirection.y = 0f;
	}

	public void UpdateSpeed(Vector2 input, bool isSprinting)
	{
		float inputMagnitude = Mathf.Clamp01(input.magnitude);
		float targetSpeed = 0f;
		if (walkByDefault)
			targetSpeed = (isSprinting ? runningSpeed : walkSpeed) * inputMagnitude;
		else
			targetSpeed = (isSprinting ? sprintSpeed : runningSpeed) * inputMagnitude;

		currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * speedSmooth);
	}

	public void Move() 
	{
		Vector3 targetVelocity = moveDirection.normalized * currentSpeed;
		rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);
	}

	public void RotateCharacter()
	{
		if (moveDirection.sqrMagnitude > 0.01f)
		{
			Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
			transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
		}
	}
}

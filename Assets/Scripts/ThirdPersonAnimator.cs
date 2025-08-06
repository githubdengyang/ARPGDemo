using UnityEngine;
using UnityEngine.EventSystems;

public class ThirdPersonAnimator : MonoBehaviour
{
	public const float walkSpeed = 0.5f;
	public const float runningSpeed = 1f;
	public const float sprintSpeed = 1.5f;
	private float speed;
	private Animator _anim;
	private ThirdPersonMotor _motor;
	private ThirdPersonController _controller;

	private void Awake()
	{
		_anim = GetComponent<Animator>();
		_motor = GetComponent<ThirdPersonMotor>();
		_controller = GetComponent<ThirdPersonController>();
	}



	public void UpdateAnimator()
	{
		_anim.SetFloat("Speed", speed);
	}

	public void UpdateAnimatorMoveSpeed(Vector2 input, bool isSprinting)
	{
		if (_motor.walkByDefault)
			speed = Mathf.Clamp(input.magnitude, 0, isSprinting ? runningSpeed : walkSpeed);
		else
			speed = Mathf.Clamp(isSprinting ? input.magnitude + 0.5f : input.magnitude, 0, isSprinting ? sprintSpeed : runningSpeed);
	}
}

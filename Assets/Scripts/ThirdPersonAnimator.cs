using UnityEngine;

public class ThirdPersonAnimator : MonoBehaviour
{
	private Animator _anim;
	private ThirdPersonMotor _motor;
	private ThirdPersonController _controller;

	private void Awake()
	{
		_anim = GetComponent<Animator>();
		_motor = GetComponent<ThirdPersonMotor>();
		_controller = GetComponent<ThirdPersonController>();
	}

	public void UpdateMovement(Vector2 input)
	{
		float speed = input.magnitude;
		_anim.SetFloat("Speed", speed);
	}
}

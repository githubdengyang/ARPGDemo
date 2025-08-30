using UnityEngine;
public enum HandType { Left, Right }

[RequireComponent(typeof(ThirdPersonMotor))]
[RequireComponent(typeof(ThirdPersonAnimator))]
public class ThirdPersonController : MonoBehaviour
{
	public Vector2 input; 
	public bool jumpPressed = false; 
	public bool isSprinting = false; 
	
	private ThirdPersonMotor motor;
	private ThirdPersonAnimator animator;

	private void Awake()
	{
		motor = GetComponent<ThirdPersonMotor>();
		animator = GetComponent<ThirdPersonAnimator>();
	}

	private void FixedUpdate()
	{
		motor.UpdateMoveDirection(input);
		motor.UpdateSpeed(input, isSprinting);
		motor.RotateCharacter();
		motor.Move();

		animator.UpdateAnimatorMoveSpeed(input, isSprinting);
		animator.UpdateAnimator();
	}

	public PlayerAttack playerAttack;

	public void Attack(HandType hand)
	{
		playerAttack.TryAttack(hand);
	}
	public void Sprint(bool value)
	{
		//todo:³å´ÌÌõ¼þ
	}


}

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonMotor : MonoBehaviour
{
	public float moveSpeed = 5f;
	public Transform orientation; // 通常是摄像机或者玩家朝向参考

	private Rigidbody rb;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		rb.constraints = RigidbodyConstraints.FreezeRotation;
	}



	public void Move(Vector2 input)
	{
		Vector3 moveDirection = orientation.forward * input.y + orientation.right * input.x;
		moveDirection.y = 0;

		Vector3 targetVelocity = moveDirection.normalized * moveSpeed;
		rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);

		if (moveDirection.sqrMagnitude > 0.01f)
		{
			Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
			transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
		}
	}
}

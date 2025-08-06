using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
	[Header("Main Settings")]
	public float distance = 4f;
	public float height = 2f;
	public Transform target;
	public LayerMask collisionLayers;

	[Header("Pitch Clamp Settings")]
	public float minPitch = -30f;
	public float maxPitch = 60f;

	[Header("Sensitivity Settings")]
	public float xSensitivity = 2f;
	public float ySensitivity = 1.5f;

	[Header("Other Settings")]
	public Vector3 lootAtOffset;

	private float _yaw;
	private float _pitch;
	private Vector3 _followTargetPos;
	private Vector3 _lootAtPos;
	private Vector3 _desiredPosition;

	private void Start()
	{
		if (target == null)
		{
			Debug.LogWarning("Camera target not assigned.");
		}
	}

	private void LateUpdate()
	{
		if (!target) return;

		//todo : 跟随和旋转避免抖动
		CalculatePosition();

		transform.position = _desiredPosition;
		transform.LookAt(_lootAtPos);
	}

	public void RotateCamera(float mouseX, float mouseY)
	{
		_yaw += mouseX * xSensitivity;
		_pitch -= mouseY * ySensitivity;
		_pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
	}

	private void CalculatePosition()
	{
		Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
		Vector3 direction = rotation * Vector3.forward;
		
		// 跟随位置
		_followTargetPos = target.position + Vector3.up * height;

		// 目标相机位置
		_desiredPosition = _followTargetPos - direction * distance;

		// 计算视点（look at）偏移
		_lootAtPos = target.position
				   + lootAtOffset.z * transform.forward
				   + lootAtOffset.x * target.right
				   + lootAtOffset.y * Vector3.up;
		

		// 避障检测：从视点到相机
		Vector3 toCamera = _desiredPosition - _lootAtPos;
		Ray ray = new Ray(_lootAtPos, toCamera.normalized);
		float rayDistance = toCamera.magnitude;
		if (Physics.SphereCast(ray, 0.3f, out RaycastHit hit, rayDistance, collisionLayers))
		{
			_desiredPosition = hit.point - ray.direction * 0.1f;
		}

	}
}

using Invector;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
	[Header("Target & Control")]
	public Transform target;
	public float rightOffset = 0f;
	public float defaultDistance = 2.5f;
	public float height = 1.4f;
	public float offSetPlayerPivot = 1.5f;

	[Header("Camera Smoothing")]
	public float smoothCameraRotation = 12f;
	public float smoothFollow = 10f;

	[Header("Mouse Sensitivity")]
	public float xMouseSensitivity = 3f;
	public float yMouseSensitivity = 3f;
	public float yMinLimit = -40f;
	public float yMaxLimit = 80f;

	private float mouseX = 0f;
	private float mouseY = 0f;
	private float distance;
	private float currentHeight;

	private Transform targetLookAt;
	private Vector3 currentTargetPos;
	private Vector3 current_cPos;
	private Vector3 desired_cPos;
	private Camera _camera;

	void Start()
	{
		Init();
		
	}

	public void Init()
	{
		if (target == null) return;

		_camera = GetComponent<Camera>();
		currentTargetPos = target.position + Vector3.up * offSetPlayerPivot;
		targetLookAt = new GameObject("targetLookAt").transform;
		targetLookAt.position = currentTargetPos;
		targetLookAt.rotation = target.rotation;
		targetLookAt.hideFlags = HideFlags.HideInHierarchy;

		mouseX = target.rotation.eulerAngles.y;
		mouseY = target.rotation.eulerAngles.x;

		distance = defaultDistance;
		currentHeight = height;
	}

	void FixedUpdate()
	{
		if (target == null || targetLookAt == null) return;
		CameraMovement();
	}

	public void SetMainTarget(Transform newTarget)
	{
		target = newTarget;
		Init();
	}

	public void RotateCamera(float x, float y)
	{
		mouseX += x * xMouseSensitivity;
		mouseY -= y * yMouseSensitivity;

		mouseY = Mathf.Clamp(mouseY, yMinLimit, yMaxLimit);
	}

	void CameraMovement()
	{
		// 1. 插值调整距离（可用于未来切换视角或缩放）
		distance = Mathf.Lerp(distance, defaultDistance, smoothFollow * Time.deltaTime);

		// 2. 计算相机的方向（朝向目标的后方 + 横向偏移）
		Vector3 camDir = (-1f * targetLookAt.forward) + (rightOffset * targetLookAt.right);
		camDir = camDir.normalized;

		// 3. 确定目标的视觉中心点（角色脚底 + 胸口偏移）
		currentTargetPos = target.position + Vector3.up * offSetPlayerPivot;

		// 4. 基于目标点计算相机的理想位置（高度偏移）
		desired_cPos = currentTargetPos + Vector3.up * height;

		// 5. 当前相机位置即目标高度（未来可用于平滑调整）
		current_cPos = desired_cPos;

		// TODO:避障

		// 6. 计算相机注视点（lookPoint），使注视点略向前、向右偏移，视角更自然
		Vector3 lookPoint = current_cPos + targetLookAt.forward * 2f;
		lookPoint += targetLookAt.right * Vector3.Dot(camDir * distance, targetLookAt.right);

		// 7. 更新辅助锚点的位置（供相机旋转使用）
		targetLookAt.position = current_cPos;

		// 8. 计算目标旋转角（基于鼠标输入），插值旋转更平滑
		Quaternion newRot = Quaternion.Euler(mouseY, mouseX, 0f);
		targetLookAt.rotation = Quaternion.Slerp(
			targetLookAt.rotation,
			newRot,
			smoothCameraRotation * Time.deltaTime
		);

		// 9. 设置相机的最终位置（相对于目标点和方向）
		transform.position = current_cPos + camDir * distance;

		// 10. 设置相机的朝向（看向 lookPoint）
		transform.rotation = Quaternion.LookRotation(lookPoint - transform.position);
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	public static PlayerCamera instance;
	public PlayerManager player;
	public Camera cameraObject;
	[SerializeField] Transform cameraPivotTransform;

	[Header("Camera Settings")]
	private float cameraSmoothSpeed = 1;    // THE BIGGER THIS NUMBER, THE LONGER FOR THE CAMERA TO REACH ITS POSITION DURING MOVEMENT
	[SerializeField] float leftAndRightRotationSpeed = 220;
	[SerializeField] float upAndDownRotationSpeed = 220;
	[SerializeField] float minimumPivot = -30;  //  THE LOWEST POINT YOU ARE ABLE TO LOOK DOWN
	[SerializeField] float maximumPivot = 60;   //  THE HIGHEST POINT YOU ARE ABLE TO LOOK UP
	[SerializeField] float cameraCollisionRadius = 0.2f;
	[SerializeField] LayerMask collideWithLayers;

	[Header("Camera Values")]
	private Vector3 cameraVelocity;
	private Vector3 cameraObjectPosition; 
	[SerializeField] float leftAndRightLookAngle;
	[SerializeField] float upAndDownLookAngle;
	[SerializeField] float cameraZPosition = 3.0f;
	private float targetCameraZPosition;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	private void Start()
	{
		DontDestroyOnLoad(gameObject);
	}

	public void HandleAllCameraActions()
	{
		if (player != null)
		{
			HandleFollowTarget();
			HandleRotations();
			HandleCollisions();
		}
	}

	private void HandleFollowTarget()
	{

	}

	private void HandleRotations()
	{

	}

	private void HandleCollisions()
	{

	}

}

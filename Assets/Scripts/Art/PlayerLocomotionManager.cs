using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerLocomotionManager : MonoBehaviour
{
	PlayerManager player;

	[HideInInspector] public float verticalMovement;
	[HideInInspector] public float horizontalMovement;

	[Header("Movement Settings")]
	[SerializeField] float walkingSpeed = 2;
	[SerializeField] float runningSpeed = 5;
	[SerializeField] float sprintingSpeed = 6.5f;
	[SerializeField] float rotationSpeed = 15;

	protected void Awake()
	{
		player = GetComponent<PlayerManager>();
	}



	public void HandleAllMovement()
	{
		HandleMovementValue();
		HandleGroundedMovement();
		HandleRotation();
	}

	private void HandleMovementValue()
	{
		verticalMovement = PlayerInputManager.instance.verticalInput;
		horizontalMovement = PlayerInputManager.instance.horizontalInput;
	}

	private void HandleGroundedMovement()
	{
		//todo
		//
	}

	private void HandleRotation()
	{
		//todo
	}
}

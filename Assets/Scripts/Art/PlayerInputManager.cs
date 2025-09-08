using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
	public static PlayerInputManager instance;

	[Header("CAMERA MOVEMENT INPUT")]
	[SerializeField] Vector2 cameraInput;
	public float cameraVerticalInput;
	public float cameraHorizontalInput;

	[Header("PLAYER MOVEMENT INPUT")]
	[SerializeField] Vector2 movementInput;
	public float verticalInput;
	public float horizontalInput;
	// 控制动画表现
	public float moveAmount;

	[Header("PLAYER ACTION INPUT")]
	[SerializeField] bool dodgeInput = false;
	[SerializeField] bool sprintInput = false;

	private PlayerControls playerControls;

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

	private void OnEnable()
	{
		if (playerControls == null)
		{
			playerControls = new PlayerControls();

			playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();
			playerControls.PlayerCamera.Movement.performed += i => cameraInput = i.ReadValue<Vector2>();
			playerControls.PlayerActions.Dodge.performed += i => dodgeInput = true;
			playerControls.PlayerActions.Sprint.performed += i => sprintInput = true;
			playerControls.PlayerActions.Sprint.canceled += i => sprintInput = false;
		}

		playerControls.Enable();
	}

	private void Update()
	{
		HandleAllInputs();
	}

	private void HandleAllInputs()
	{
		HandlePlayerMovementInput();
		HandleCameraMovementInput();
		HandleDodgeInput();
		HandleSprinting();
	}

	private void HandlePlayerMovementInput()
	{
		verticalInput = movementInput.y;
		horizontalInput = movementInput.x;

		moveAmount = Mathf.Clamp01(Mathf.Abs(verticalInput) + Mathf.Abs(horizontalInput));
		if (moveAmount <= 0.5 && moveAmount > 0)
		{
			moveAmount = 0.5f;
		}
		else if (moveAmount > 0.5 && moveAmount <= 1)
		{
			moveAmount = 1;
		}
	}

	private void HandleCameraMovementInput()
	{
		cameraVerticalInput = cameraInput.y;
		cameraHorizontalInput = cameraInput.x;
	}

	//  ACTION

	private void HandleDodgeInput()
	{
		if (dodgeInput)
		{
			dodgeInput = false;
		}
	}

	private void HandleSprinting()
	{
		if (sprintInput)
		{
			
		}
		else
		{
			
		}
	}
}

using System;
using UnityEngine;

namespace Invector.vCharacterController
{
	[Serializable]
	public class ThirdPersonState 
	{
		public Vector3 input;

		public bool rotateByWorld = false;
		public bool useContinuousSprint = true;
		public bool sprintOnlyFree = true;
		public MovementSpeed freeSpeed, strafeSpeed;


		public bool isJumping;
		public bool isSprinting;
		public bool stopMove;
		
		public float inputMagnitude;
		public float verticalSpeed;
		public float horizontalSpeed;
		public float groundDistance;
		public bool isGrounded;
		
		public Vector3 moveDirection;


		public bool isStrafing;
		public Transform rotateTarget;

		public Vector3 inputSmooth;

		public float jumpCounter;
		public float jumpTimer = 3.0f;
	}


}
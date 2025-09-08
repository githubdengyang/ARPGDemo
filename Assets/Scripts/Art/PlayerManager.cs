using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	[HideInInspector] public PlayerLocomotionManager playerLocomotionManager;

	protected void Awake()
    {
		playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
	}

	protected void Update()
	{
		playerLocomotionManager.HandleAllMovement();
	}
}

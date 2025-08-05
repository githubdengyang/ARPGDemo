using UnityEngine;
using UnityEngine.Windows;

namespace Invector.vCharacterController
{
	public partial  class ThirdPersonMotor : MonoBehaviour
	{
		[Header("- Airborne")]
		public bool jumpWithRigidbodyForce = false;
		public bool jumpAndRotate = true;
		public float jumpHeight = 4f;
		public float airSpeed = 5f;

		public float airSmooth = 6f;
		public float extraGravity = -10f;

		[Header("- Ground")]
		public LayerMask groundLayer = 1 << 0;
		public float groundMinDistance = 0.25f;
		public float groundMaxDistance = 0.5f;
		[Range(30, 80)] public float slopeLimit = 75f;

		protected float moveSpeed;

		
		protected RaycastHit groundHit;

		protected Vector3 colliderCenter;
		protected float colliderRadius, colliderHeight;



		protected Animator animator;
		protected Rigidbody _rigidbody;
		protected CapsuleCollider _capsuleCollider;
		protected PhysicMaterial frictionPhysics, maxFrictionPhysics, slippyPhysics;

		protected ThirdPersonState state;



		#region Init
		protected virtual void Awake() 
		{
			_rigidbody = GetComponent<Rigidbody>();
			_capsuleCollider = GetComponent<CapsuleCollider>();
			animator = GetComponent<Animator>();
		}

		public void Init(ThirdPersonState state)
		{
			animator.updateMode = AnimatorUpdateMode.AnimatePhysics;

			colliderCenter = _capsuleCollider.center;
			colliderRadius = _capsuleCollider.radius;
			colliderHeight = _capsuleCollider.height;

			state.isGrounded = true;

			CreatePhysicsMaterials();

			this.state = state;
		}

		protected void CreatePhysicsMaterials()
		{
			frictionPhysics = new PhysicMaterial("frictionPhysics")
			{
				staticFriction = 0.25f,
				dynamicFriction = 0.25f,
				frictionCombine = PhysicMaterialCombine.Multiply
			};

			maxFrictionPhysics = new PhysicMaterial("maxFrictionPhysics")
			{
				staticFriction = 1f,
				dynamicFriction = 1f,
				frictionCombine = PhysicMaterialCombine.Maximum
			};

			slippyPhysics = new PhysicMaterial("slippyPhysics")
			{
				staticFriction = 0f,
				dynamicFriction = 0f,
				frictionCombine = PhysicMaterialCombine.Minimum
			};
		}
		#endregion


		#region UpdateMotor 
		public virtual void UpdateMotor()
		{
			CheckGround();
			CheckSlopeLimit();
			ControlJumpBehaviour();
			AirControl();
		}

		/// <summary>
		/// 坡度检测
		/// </summary>
		public virtual void CheckSlopeLimit()
		{
			if (state.input.sqrMagnitude < 0.1) return;

			RaycastHit hitinfo;
			var hitAngle = 0f;

			if (Physics.Linecast(transform.position + Vector3.up * (colliderHeight * 0.5f), transform.position + state.moveDirection.normalized * (colliderRadius + 0.2f), out hitinfo, groundLayer))
			{
				hitAngle = Vector3.Angle(Vector3.up, hitinfo.normal);

				var targetPoint = hitinfo.point + state.moveDirection.normalized * colliderRadius;
				if ((hitAngle > slopeLimit) && Physics.Linecast(transform.position + Vector3.up * (colliderHeight * 0.5f), targetPoint, out hitinfo, groundLayer))
				{
					hitAngle = Vector3.Angle(Vector3.up, hitinfo.normal);

					if (hitAngle > slopeLimit && hitAngle < 85f)
					{
						state.stopMove = true;
						return;
					}
				}
			}
			state.stopMove = false;
		}

		/// <summary>
		/// 起跳
		/// </summary>
		protected virtual void ControlJumpBehaviour()
		{
			if (!state.isJumping) return;

			state.jumpCounter -= Time.deltaTime;
			if (state.jumpCounter <= 0)
			{
				state.jumpCounter = 0;
				state.isJumping = false;
			}

			var vel = _rigidbody.velocity;
			vel.y = jumpHeight;
			_rigidbody.velocity = vel;
		}

		#region Ground Check 
		/// <summary>
		/// 地面检测
		/// </summary>
		protected virtual void CheckGround()
		{
			CheckGroundDistance();
			ControlMaterialPhysics();

			if (state.groundDistance <= groundMinDistance)
			{
				state.isGrounded = true;
				if (!state.isJumping && state.groundDistance > 0.05f)
					_rigidbody.AddForce(transform.up * (extraGravity * 2 * Time.deltaTime), ForceMode.VelocityChange);
			}
			else
			{
				if (state.groundDistance >= groundMaxDistance)
				{
					// set IsGrounded to false 
					state.isGrounded = false;
				}

				if (!state.isJumping)
				{
					_rigidbody.AddForce(transform.up * (extraGravity * 2 * Time.deltaTime), ForceMode.VelocityChange);
				}
			}
		}


		protected virtual void CheckGroundDistance()
		{
			if (_capsuleCollider != null)
			{
				// radius of the SphereCast
				float radius = colliderRadius * 0.9f;
				var dist = 10f;
				// ray for RayCast
				Ray ray2 = new Ray(transform.position + new Vector3(0, colliderHeight / 2, 0), Vector3.down);
				// raycast for check the ground distance
				if (Physics.Raycast(ray2, out groundHit, (colliderHeight / 2) + dist, groundLayer) && !groundHit.collider.isTrigger)
					dist = transform.position.y - groundHit.point.y;
				// sphere cast around the base of the capsule to check the ground distance
				if (dist >= groundMinDistance)
				{
					Vector3 pos = transform.position + Vector3.up * (colliderRadius);
					Ray ray = new Ray(pos, -Vector3.up);
					if (Physics.SphereCast(ray, radius, out groundHit, colliderRadius + groundMaxDistance, groundLayer) && !groundHit.collider.isTrigger)
					{
						Physics.Linecast(groundHit.point + (Vector3.up * 0.1f), groundHit.point + Vector3.down * 0.15f, out groundHit, groundLayer);
						float newDist = transform.position.y - groundHit.point.y;
						if (dist > newDist) dist = newDist;
					}
				}
				state.groundDistance = (float)System.Math.Round(dist, 2);
			}
		}

		/// <summary>
		/// 根据角色的移动状态和是否贴地，动态切换摩擦材质，控制滑动/停止行为：
		/// </summary>
		protected virtual void ControlMaterialPhysics()
		{
			// change the physics material to very slip when not grounded
			_capsuleCollider.material = (state.isGrounded && GroundAngle() <= slopeLimit + 1) ? frictionPhysics : slippyPhysics;

			if (state.isGrounded && state.input == Vector3.zero)
				_capsuleCollider.material = maxFrictionPhysics;
			else if (state.isGrounded && state.input != Vector3.zero)
				_capsuleCollider.material = frictionPhysics;
			else
				_capsuleCollider.material = slippyPhysics;
		}

		public virtual float GroundAngle()
		{
			var groundAngle = Vector3.Angle(groundHit.normal, Vector3.up);
			return groundAngle;
		}
		#endregion Ground Check              

		/// <summary>
		/// 空中控制
		/// </summary>
		public virtual void AirControl()
		{
			if ((state.isGrounded && !state.isJumping)) return;
			if (jumpWithRigidbodyForce && !state.isGrounded)
			{
				//施加前进力
				_rigidbody.AddForce(state.moveDirection * airSpeed * Time.deltaTime, ForceMode.VelocityChange);
			}
			else
			{
				//改变速度
				state.moveDirection.y = 0;
				state.moveDirection.x = Mathf.Clamp(state.moveDirection.x, -1f, 1f);
				state.moveDirection.z = Mathf.Clamp(state.moveDirection.z, -1f, 1f);

				Vector3 targetPosition = _rigidbody.position + (state.moveDirection * airSpeed) * Time.deltaTime;
				Vector3 targetVelocity = (targetPosition - transform.position) / Time.deltaTime;

				targetVelocity.y = _rigidbody.velocity.y;
				_rigidbody.velocity = Vector3.Lerp(_rigidbody.velocity, targetVelocity, airSmooth * Time.deltaTime);
			}
		}


		#endregion


		public virtual void MoveCharacter(Vector3 _direction, Vector3 currPos)
		{
			if (!state.isGrounded || state.isJumping) return;

			_direction.y = 0;
			_direction.x = Mathf.Clamp(_direction.x, -1f, 1f);
			_direction.z = Mathf.Clamp(_direction.z, -1f, 1f);
			// limit the state.input
			if (_direction.magnitude > 1f)
				_direction.Normalize();

			Vector3 targetPosition = (currPos) + _direction * (state.stopMove ? 0 : moveSpeed) * Time.deltaTime;
			Vector3 targetVelocity = (targetPosition - transform.position) / Time.deltaTime;

			bool useVerticalVelocity = true;
			if (useVerticalVelocity) targetVelocity.y = _rigidbody.velocity.y;
			_rigidbody.velocity = targetVelocity;
		}

		public virtual void UpdateMoveDirection(Transform referenceTransform = null)
		{
			state.inputSmooth = Vector3.Lerp(state.inputSmooth, state.input, (state.isStrafing ? state.strafeSpeed.movementSmooth : state.freeSpeed.movementSmooth) * Time.deltaTime);

			if (state.input.magnitude <= 0.01)
			{
				state.moveDirection = Vector3.Lerp(state.moveDirection, Vector3.zero, (state.isStrafing ? state.strafeSpeed.movementSmooth : state.freeSpeed.movementSmooth) * Time.deltaTime);
				return;
			}
			if (referenceTransform && !state.rotateByWorld)
			{
				//get the right-facing direction of the referenceTransform
				var right = referenceTransform.right;
				right.y = 0;
				//get the forward direction relative to referenceTransform Right
				var forward = Quaternion.AngleAxis(-90, Vector3.up) * right;
				// determine the direction the player will face based on input and the referenceTransform's right and forward directions
				state.moveDirection = (state.inputSmooth.x * right) + (state.inputSmooth.z * forward);
			}
			else
			{
				state.moveDirection = new Vector3(state.inputSmooth.x, 0, state.inputSmooth.z);
			}
		}

		public virtual void RotateToDirection(Vector3 direction)
		{
			RotateToDirection(direction, state.isStrafing ? state.strafeSpeed.rotationSpeed : state.freeSpeed.rotationSpeed);
		}

		public virtual void RotateToDirection(Vector3 direction, float rotationSpeed)
		{
			if (!jumpAndRotate && !state.isGrounded) return;
			direction.y = 0f;
			Vector3 desiredForward = Vector3.RotateTowards(transform.forward, direction.normalized, rotationSpeed * Time.deltaTime, .1f);
			Quaternion _newRotation = Quaternion.LookRotation(desiredForward);
			transform.rotation = _newRotation;
		}


		public virtual bool CanJump()
		{
			return state.isGrounded                        // 角色在地面上
				&& GroundAngle() < slopeLimit     // 当前地面坡度小于最大坡度限制
				&& !state.isJumping                        // 角色当前没有处于跳跃状态
				&& !state.stopMove;                        // 没有被强制停止移动（比如在陡坡等）
		}

		public virtual void SetControllerMoveSpeed(MovementSpeed speed)
		{
			if (speed.walkByDefault)
				moveSpeed = Mathf.Lerp(moveSpeed, state.isSprinting ? speed.runningSpeed : speed.walkSpeed, speed.movementSmooth * Time.deltaTime);
			else
				moveSpeed = Mathf.Lerp(moveSpeed, state.isSprinting ? speed.sprintSpeed : speed.runningSpeed, speed.movementSmooth * Time.deltaTime);
		}
		
	}

	[System.Serializable]
	public class MovementSpeed
	{
		public float movementSmooth = 6f;
		public float animationSmooth = 0.2f;
		public float rotationSpeed = 16f;
		public bool walkByDefault = false;
		public bool rotateWithCamera = false;
		public float walkSpeed = 2f;
		public float runningSpeed = 4f;
		public float sprintSpeed = 6f;
	}
}
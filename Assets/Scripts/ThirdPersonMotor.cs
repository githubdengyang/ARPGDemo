using UnityEngine;

namespace Invector.vCharacterController
{
	public class ThirdPersonMotor : MonoBehaviour
	{
		#region Inspector Variables
		[Header("- Movement")]

		[Tooltip("关闭此选项可以使用上面的速度值移动角色，适用于非RootMotion动画；如果使用RootMotion，此值可以作为额外速度叠加")]
		public bool useRootMotion = false;

		[Tooltip("设置为 true 使用世界坐标旋转角色；设置为 false 则使用相机方向进行旋转 - 适用于等距视角相机")]
		public bool rotateByWorld = false;

		[Tooltip("启用后，按下冲刺键角色会持续奔跑直到体力耗尽或停止移动\n如果关闭，角色只会在按住冲刺键时奔跑")]
		public bool useContinuousSprint = true;

		[Tooltip("启用后，只在自由模式下可以冲刺")]
		public bool sprintOnlyFree = true;

		public enum LocomotionType
		{
			FreeWithStrafe,
			OnlyStrafe,
			OnlyFree,
		}
		public LocomotionType locomotionType = LocomotionType.FreeWithStrafe;

		public MovementSpeed freeSpeed, strafeSpeed;

		[Header("- Airborne")]

		[Tooltip("使用刚体的当前速度来影响跳跃的远度")]
		public bool jumpWithRigidbodyForce = false;

		[Tooltip("空中时是否允许旋转")]
		public bool jumpAndRotate = true;

		[Tooltip("角色跳跃持续的时间")]
		public float jumpTimer = 0.3f;

		[Tooltip("增加跳跃高度；如果你只想用RootMotion跳跃，请将此值设为0")]
		public float jumpHeight = 4f;

		[Tooltip("角色空中移动时的速度")]
		public float airSpeed = 5f;

		[Tooltip("角色在空中移动方向的平滑度")]
		public float airSmooth = 6f;

		[Tooltip("当角色离地时施加额外重力")]
		public float extraGravity = -10f;

		[HideInInspector]
		public float limitFallVelocity = -15f;

		[Header("- Ground")]

		[Tooltip("角色可以行走的地面层级")]
		public LayerMask groundLayer = 1 << 0;

		[Tooltip("距离地面超过此距离将视为不在地面上")]
		public float groundMinDistance = 0.25f;

		[Tooltip("最大地面检测距离")]
		public float groundMaxDistance = 0.5f;

		[Tooltip("角色能行走的最大坡度角度")]
		[Range(30, 80)] public float slopeLimit = 75f;
		#endregion

		#region Components

		internal Animator animator;
		internal Rigidbody _rigidbody;                                                      // access the Rigidbody component
		internal PhysicMaterial frictionPhysics, maxFrictionPhysics, slippyPhysics;         // create PhysicMaterial for the Rigidbody
		internal CapsuleCollider _capsuleCollider;                                          // access CapsuleCollider information

		#endregion

		#region Internal Variables

		// movement bools
		internal bool isJumping;
		internal bool isStrafing
		{
			get
			{
				return _isStrafing;
			}
			set
			{
				_isStrafing = value;
			}
		}
		internal bool isGrounded { get; set; }
		internal bool isSprinting { get; set; }
		public bool stopMove { get; protected set; }

		internal float inputMagnitude;                      // 设置输入强度，用于更新动画控制器中的动画
		internal float verticalSpeed;                       // 根据垂直输入设置垂直速度
		internal float horizontalSpeed;                     // 根据水平输入设置水平速度       
		internal float moveSpeed;                           // 设置当前的移动速度，用于 MoveCharacter 方法
		internal float verticalVelocity;                    // 设置刚体的垂直速度
		internal float colliderRadius, colliderHeight;      // 存储胶囊体碰撞器的额外信息        
		internal float heightReached;                       // 角色在空中达到的最大高度
		internal float jumpCounter;                         // 用于跳跃计时，重置跳跃状态
		internal float groundDistance;                      // 用于检测角色与地面的距离
		internal RaycastHit groundHit;                      // 射线检测命中地面的信息 
		internal bool lockMovement = false;                 // 是否锁定角色移动（不影响动画）
		internal bool lockRotation = false;                 // 是否锁定角色旋转（不影响动画）        
		internal bool _isStrafing;                          // 内部用于标记角色是否处于侧移状态                
		internal Transform rotateTarget;                    // 通常为相机 Transform，用作旋转参考目标
		internal Vector3 input;                             // 原始输入向量（来自玩家输入）
		internal Vector3 colliderCenter;                    // 存储胶囊体碰撞器的中心点信息                
		internal Vector3 inputSmooth;                       // 根据平滑参数生成平滑后的输入       
		internal Vector3 moveDirection;                     // 记录角色的移动方向


		#endregion

		public void Init()
		{
			animator = GetComponent<Animator>();
			animator.updateMode = AnimatorUpdateMode.AnimatePhysics;

			// slides the character through walls and edges
			frictionPhysics = new PhysicMaterial();
			frictionPhysics.name = "frictionPhysics";
			frictionPhysics.staticFriction = .25f;
			frictionPhysics.dynamicFriction = .25f;
			frictionPhysics.frictionCombine = PhysicMaterialCombine.Multiply;

			// prevents the collider from slipping on ramps
			maxFrictionPhysics = new PhysicMaterial();
			maxFrictionPhysics.name = "maxFrictionPhysics";
			maxFrictionPhysics.staticFriction = 1f;
			maxFrictionPhysics.dynamicFriction = 1f;
			maxFrictionPhysics.frictionCombine = PhysicMaterialCombine.Maximum;

			// air physics 
			slippyPhysics = new PhysicMaterial();
			slippyPhysics.name = "slippyPhysics";
			slippyPhysics.staticFriction = 0f;
			slippyPhysics.dynamicFriction = 0f;
			slippyPhysics.frictionCombine = PhysicMaterialCombine.Minimum;

			// rigidbody info
			_rigidbody = GetComponent<Rigidbody>();

			// capsule collider info
			_capsuleCollider = GetComponent<CapsuleCollider>();

			// save your collider preferences 
			colliderCenter = GetComponent<CapsuleCollider>().center;
			colliderRadius = GetComponent<CapsuleCollider>().radius;
			colliderHeight = GetComponent<CapsuleCollider>().height;

			isGrounded = true;
		}

		public virtual void UpdateMotor()
		{
			CheckGround();
			CheckSlopeLimit();
			ControlJumpBehaviour();
			AirControl();
		}

		#region Locomotion

		public virtual void SetControllerMoveSpeed(MovementSpeed speed)
		{
			if (speed.walkByDefault)
				moveSpeed = Mathf.Lerp(moveSpeed, isSprinting ? speed.runningSpeed : speed.walkSpeed, speed.movementSmooth * Time.deltaTime);
			else
				moveSpeed = Mathf.Lerp(moveSpeed, isSprinting ? speed.sprintSpeed : speed.runningSpeed, speed.movementSmooth * Time.deltaTime);
		}

		public virtual void MoveCharacter(Vector3 _direction)
		{
			// calculate input smooth
			inputSmooth = Vector3.Lerp(inputSmooth, input, (isStrafing ? strafeSpeed.movementSmooth : freeSpeed.movementSmooth) * Time.deltaTime);

			if (!isGrounded || isJumping) return;

			_direction.y = 0;
			_direction.x = Mathf.Clamp(_direction.x, -1f, 1f);
			_direction.z = Mathf.Clamp(_direction.z, -1f, 1f);
			// limit the input
			if (_direction.magnitude > 1f)
				_direction.Normalize();

			Vector3 targetPosition = (useRootMotion ? animator.rootPosition : _rigidbody.position) + _direction * (stopMove ? 0 : moveSpeed) * Time.deltaTime;
			Vector3 targetVelocity = (targetPosition - transform.position) / Time.deltaTime;

			bool useVerticalVelocity = true;
			if (useVerticalVelocity) targetVelocity.y = _rigidbody.velocity.y;
			_rigidbody.velocity = targetVelocity;
		}

		public virtual void CheckSlopeLimit()
		{
			if (input.sqrMagnitude < 0.1) return;

			RaycastHit hitinfo;
			var hitAngle = 0f;

			if (Physics.Linecast(transform.position + Vector3.up * (_capsuleCollider.height * 0.5f), transform.position + moveDirection.normalized * (_capsuleCollider.radius + 0.2f), out hitinfo, groundLayer))
			{
				hitAngle = Vector3.Angle(Vector3.up, hitinfo.normal);

				var targetPoint = hitinfo.point + moveDirection.normalized * _capsuleCollider.radius;
				if ((hitAngle > slopeLimit) && Physics.Linecast(transform.position + Vector3.up * (_capsuleCollider.height * 0.5f), targetPoint, out hitinfo, groundLayer))
				{
					hitAngle = Vector3.Angle(Vector3.up, hitinfo.normal);

					if (hitAngle > slopeLimit && hitAngle < 85f)
					{
						stopMove = true;
						return;
					}
				}
			}
			stopMove = false;
		}

		public virtual void RotateToPosition(Vector3 position)
		{
			Vector3 desiredDirection = position - transform.position;
			RotateToDirection(desiredDirection.normalized);
		}

		public virtual void RotateToDirection(Vector3 direction)
		{
			RotateToDirection(direction, isStrafing ? strafeSpeed.rotationSpeed : freeSpeed.rotationSpeed);
		}

		public virtual void RotateToDirection(Vector3 direction, float rotationSpeed)
		{
			if (!jumpAndRotate && !isGrounded) return;
			direction.y = 0f;
			Vector3 desiredForward = Vector3.RotateTowards(transform.forward, direction.normalized, rotationSpeed * Time.deltaTime, .1f);
			Quaternion _newRotation = Quaternion.LookRotation(desiredForward);
			transform.rotation = _newRotation;
		}

		#endregion

		#region Jump Methods

		protected virtual void ControlJumpBehaviour()
		{
			if (!isJumping) return;

			jumpCounter -= Time.deltaTime;
			if (jumpCounter <= 0)
			{
				jumpCounter = 0;
				isJumping = false;
			}
			// apply extra force to the jump height   
			var vel = _rigidbody.velocity;
			vel.y = jumpHeight;
			_rigidbody.velocity = vel;
		}

		public virtual void AirControl()
		{
			if ((isGrounded && !isJumping)) return;
			if (transform.position.y > heightReached) heightReached = transform.position.y;
			inputSmooth = Vector3.Lerp(inputSmooth, input, airSmooth * Time.deltaTime);

			if (jumpWithRigidbodyForce && !isGrounded)
			{
				_rigidbody.AddForce(moveDirection * airSpeed * Time.deltaTime, ForceMode.VelocityChange);
				return;
			}

			moveDirection.y = 0;
			moveDirection.x = Mathf.Clamp(moveDirection.x, -1f, 1f);
			moveDirection.z = Mathf.Clamp(moveDirection.z, -1f, 1f);

			Vector3 targetPosition = _rigidbody.position + (moveDirection * airSpeed) * Time.deltaTime;
			Vector3 targetVelocity = (targetPosition - transform.position) / Time.deltaTime;

			targetVelocity.y = _rigidbody.velocity.y;
			_rigidbody.velocity = Vector3.Lerp(_rigidbody.velocity, targetVelocity, airSmooth * Time.deltaTime);
		}

		protected virtual bool jumpFwdCondition
		{
			get
			{
				Vector3 p1 = transform.position + _capsuleCollider.center + Vector3.up * -_capsuleCollider.height * 0.5F;
				Vector3 p2 = p1 + Vector3.up * _capsuleCollider.height;
				return Physics.CapsuleCastAll(p1, p2, _capsuleCollider.radius * 0.5f, transform.forward, 0.6f, groundLayer).Length == 0;
			}
		}

		#endregion

		#region Ground Check                

		protected virtual void CheckGround()
		{
			CheckGroundDistance();
			ControlMaterialPhysics();

			if (groundDistance <= groundMinDistance)
			{
				isGrounded = true;
				if (!isJumping && groundDistance > 0.05f)
					_rigidbody.AddForce(transform.up * (extraGravity * 2 * Time.deltaTime), ForceMode.VelocityChange);

				heightReached = transform.position.y;
			}
			else
			{
				if (groundDistance >= groundMaxDistance)
				{
					// set IsGrounded to false 
					isGrounded = false;
					// check vertical velocity
					verticalVelocity = _rigidbody.velocity.y;
					// apply extra gravity when falling
					if (!isJumping)
					{
						_rigidbody.AddForce(transform.up * extraGravity * Time.deltaTime, ForceMode.VelocityChange);
					}
				}
				else if (!isJumping)
				{
					_rigidbody.AddForce(transform.up * (extraGravity * 2 * Time.deltaTime), ForceMode.VelocityChange);
				}
			}
		}

		protected virtual void ControlMaterialPhysics()
		{
			// change the physics material to very slip when not grounded
			_capsuleCollider.material = (isGrounded && GroundAngle() <= slopeLimit + 1) ? frictionPhysics : slippyPhysics;

			if (isGrounded && input == Vector3.zero)
				_capsuleCollider.material = maxFrictionPhysics;
			else if (isGrounded && input != Vector3.zero)
				_capsuleCollider.material = frictionPhysics;
			else
				_capsuleCollider.material = slippyPhysics;
		}

		protected virtual void CheckGroundDistance()
		{
			if (_capsuleCollider != null)
			{
				// radius of the SphereCast
				float radius = _capsuleCollider.radius * 0.9f;
				var dist = 10f;
				// ray for RayCast
				Ray ray2 = new Ray(transform.position + new Vector3(0, colliderHeight / 2, 0), Vector3.down);
				// raycast for check the ground distance
				if (Physics.Raycast(ray2, out groundHit, (colliderHeight / 2) + dist, groundLayer) && !groundHit.collider.isTrigger)
					dist = transform.position.y - groundHit.point.y;
				// sphere cast around the base of the capsule to check the ground distance
				if (dist >= groundMinDistance)
				{
					Vector3 pos = transform.position + Vector3.up * (_capsuleCollider.radius);
					Ray ray = new Ray(pos, -Vector3.up);
					if (Physics.SphereCast(ray, radius, out groundHit, _capsuleCollider.radius + groundMaxDistance, groundLayer) && !groundHit.collider.isTrigger)
					{
						Physics.Linecast(groundHit.point + (Vector3.up * 0.1f), groundHit.point + Vector3.down * 0.15f, out groundHit, groundLayer);
						float newDist = transform.position.y - groundHit.point.y;
						if (dist > newDist) dist = newDist;
					}
				}
				groundDistance = (float)System.Math.Round(dist, 2);
			}
		}

		public virtual float GroundAngle()
		{
			var groundAngle = Vector3.Angle(groundHit.normal, Vector3.up);
			return groundAngle;
		}

		public virtual float GroundAngleFromDirection()
		{
			var dir = isStrafing && input.magnitude > 0 ? (transform.right * input.x + transform.forward * input.z).normalized : transform.forward;
			var movementAngle = Vector3.Angle(dir, groundHit.normal) - 90;
			return movementAngle;
		}

		#endregion

		[System.Serializable]
		public class MovementSpeed
		{
			[Range(1f, 20f)]
			public float movementSmooth = 6f;

			[Range(0f, 1f)]
			public float animationSmooth = 0.2f;

			[Tooltip("角色的旋转速度")]
			public float rotationSpeed = 16f;

			[Tooltip("启用后默认使用走路而不是奔跑")]
			public bool walkByDefault = false;

			[Tooltip("站立时是否跟随相机方向旋转")]
			public bool rotateWithCamera = false;

			[Tooltip("使用刚体或在使用RootMotion时的额外行走速度")]
			public float walkSpeed = 2f;

			[Tooltip("使用刚体或在使用RootMotion时的额外奔跑速度")]
			public float runningSpeed = 4f;

			[Tooltip("使用刚体或在使用RootMotion时的额外冲刺速度")]
			public float sprintSpeed = 6f;
		}
	}
}
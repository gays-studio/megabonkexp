using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Movement;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Splines;

public class PlayerMovement : MonoBehaviour
{
	public enum CrouchState
	{
		None = 0,
		Crouching = 1,
		Sliding = 2
	}

	public Transform playerCam;

	public Transform orientation;

	public Transform feet;

	public Transform head;

	public LayerMask whatIsGround;

	public LayerMask whatIsGroundOnly;

	private Rigidbody rb;

	private float currentMoveSpeed;

	private float currentMaxSpeed;

	private float counterMovement = 0.25f;

	private float defaultCounterMovement = 0.25f;

	private float threshold = 0.01f;

	private int readyToCounterX;

	private int readyToCounterY;

	private float slowDownSpeed = 0.01f;

	private float pushMultiplier = 1f;

	private float pushResetSpeed = 1f;

	private float resetPushCounter;

	private float resetPushCounterValue = 25f;

	private float maxSlopeAngle = 45f;

	private float slideAngle = 30f;

	private float minBreakFallAngle = 12f;

	private float maxBreakFallAngle = 85f;

	private int surfaceDelay = 5;

	private int groundCancel;

	private int surfCancel;

	private int climbCancel;

	private Vector3 ladderNormal;

	private Transform ladder;

	private float ladderSpeed = 11f;

	private bool onLadderLastFrame;

	private float ladderRefreshTime = 0.1f;

	private Vector3 ladderWishDir;

	private Vector3 ladderWallVec;

	public bool onRamp;

	public bool onLadder;

	private bool pushed;

	public bool grounded;

	private bool isUnderwater;

	private bool onGround;

	private bool surfing;

	private bool cancellingGrounded;

	private bool cancellingSurf;

	private Vector3 playerScale;

	private Vector3 crouchScale;

	private float slideCounterMovement = 0.1f;

	public const float crouchRatio = 1f;

	private float playerHeight;

	private float slideThresholdSpeed = 8f;

	private bool readyToCrouch = true;

	private bool readyToSlide = true;

	private bool justLanded;

	private bool justUncrouched;

	private bool readyToJump = true;

	private int aerialJumps = 1;

	private float x;

	private float y;

	private float mouseDeltaX;

	private float mouseDeltaY;

	private bool jumping;

	private bool crouching;

	private Vector3 normalVector;

	private CapsuleCollider playerCollider;

	private float fallSpeed;

	private Vector3 lastVelocity;

	private int ladderRefreshCount;

	private int ladderRefreshCountMax = 5;

	private int resetJumpCounter = 12;

	private int jumpCounterResetTime = 12;

	private int crouchCooldownCounter;

	private int crouchCooldownCounterMax = 20;

	private int slideCooldownCounter;

	private int slideCooldownCounterMax = 25;

	private int justLandedCounter;

	private int justLandedCounterMax = 15;

	private int justUncrouchedCounter;

	private int justUncrouchedCounterMax = 5;

	private Vector3 headHeight;

	private Vector3 crouchHeadHeight;

	private Vector3 feetHeight;

	public static Action<PlayerMovement> A_Jumped;

	public static Action<PlayerMovement> A_Crouched;

	public static Action<PlayerMovement> A_MovementState;

	public static PlayerMovement Instance;

	public PlayerMovementValues movementValues;

	private ECharacter currentCharacter;

	private EMovementState lastMovementState;

	public InputState inputState;

	private bool frozen;

	public bool isDashing;

	private float leftGroundAtTime;

	private Rail rail;

	private float railSpeed;

	private float progress;

	private float railDirectionMultiplier;

	private float canJumpOffRailTime;

	private float canJumpOffRailAtTime;

	private Vector3 railOffsetPosition;

	private Vector3 railOffsetPositionStart;

	private float railOffsetPositionTimer;

	private float railLerpTime = 0.15f;

	public static Action<bool> A_ToggleGrind;

	public PlayerSfxs playerSfx;

	public static Action A_StartedWallClimb;

	private float minWallClimbSpeed = 10f;

	private float wallClimbCooldown = 0.4f;

	private float canWallClimbAtTime;

	private float wallrunAttachAngle = 60f;

	private bool isNoclipping;

	private FrictionModifier.EFrictionSurface surface;

	private GameObject groundedObject;

	private float unstuckForce = 2000f;

	private float stuckTimer;

	private float stuckTimerMax = 1f;

	private float lastFallSpeed;

	private float lastTouchedWallTime;

	public static Action<Vector3> CameraBob;

	public static Action<float> A_Landed;

	public static Action<Vector3, float> A_LandedSmoke;

	public static Action<float> Shake;

	private bool wallClimbing;

	public static Action<bool> A_Grounded;

	public static Action<PlayerMovement> A_SlideStart;

	public static Action<PlayerMovement> A_Wallrun;

	private float jumpAnimationCooldownSlide = 0.4f;

	private int usedJumps;

	private float jumpedTime;

	private float landedAtTime;

	private float landingJumpCooldownPegeMode = 0.15f;

	private int climbCancelTicks = 5;

	private float avgVelocity;

	private Vector3 standingFeetOffset;

	private Vector3 crouchingFeetOffset;

	private float lastTouchedTornadoTime;

	public CrouchState crouchState { get; private set; }

	public float playerRadius { get; private set; }

	public Vector3 wallNormal { get; private set; }

	public Vector3 lastGroundedPosition { get; private set; }

	public bool isTouchingTornado { get; private set; }

	private void UpdateTickRate(int tickRate)
	{
		float num = (float)tickRate * 0.02f;
		jumpCounterResetTime = Mathf.RoundToInt(10f * num);
		surfaceDelay = Mathf.RoundToInt(5f * num);
		pushResetSpeed = num;
		crouchCooldownCounterMax = Mathf.RoundToInt(20f * num);
		slideCooldownCounterMax = Mathf.RoundToInt(25f * num);
		justLandedCounterMax = Mathf.RoundToInt(15f * num);
	}

	private void Awake()
	{
		Water.A_PlayerEnterWater = (Action<Water>)Delegate.Combine(Water.A_PlayerEnterWater, new Action<Water>(OnWaterEnter));
		Water.A_PlayerExitWater = (Action<Water>)Delegate.Combine(Water.A_PlayerExitWater, new Action<Water>(OnWaterExit));
		Lava.A_PlayerEnterWater = (Action)Delegate.Combine(Lava.A_PlayerEnterWater, new Action(OnLavaEnter));
		Lava.A_PlayerExitWater = (Action)Delegate.Combine(Lava.A_PlayerExitWater, new Action(OnLavaExit));
	}

	private void OnDestroy()
	{
		Water.A_PlayerEnterWater = (Action<Water>)Delegate.Remove(Water.A_PlayerEnterWater, new Action<Water>(OnWaterEnter));
		Water.A_PlayerExitWater = (Action<Water>)Delegate.Remove(Water.A_PlayerExitWater, new Action<Water>(OnWaterExit));
		Lava.A_PlayerEnterWater = (Action)Delegate.Remove(Lava.A_PlayerEnterWater, new Action(OnLavaEnter));
		Lava.A_PlayerExitWater = (Action)Delegate.Remove(Lava.A_PlayerExitWater, new Action(OnLavaExit));
	}

	private void OnLavaEnter()
	{
		isUnderwater = true;
		if (rb.velocity.y < 0f)
		{
			rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y * 0.9f, rb.velocity.z);
		}
	}

	private void OnLavaExit()
	{
		isUnderwater = false;
	}

	private void OnWaterEnter(Water water)
	{
		isUnderwater = true;
		if (rb.velocity.y < 0f)
		{
			rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y * 0.75f, rb.velocity.z);
		}
	}

	private void OnWaterExit(Water water)
	{
		isUnderwater = false;
	}

	private bool IsInitialized()
	{
		return Instance != null;
	}

	private void Initialize()
	{
		if (!IsInitialized())
		{
			Instance = this;
			movementValues = new PlayerMovementValues();
			UpdateTickRate(Mathf.RoundToInt(1f / Time.fixedDeltaTime));
			rb = GetComponent<Rigidbody>();
			playerScale = base.transform.localScale;
			crouchScale = new Vector3(playerScale.x, playerScale.y * crouchRatio, playerScale.z);
			playerCollider = GetComponent<CapsuleCollider>();
			playerHeight = playerCollider.height;
			playerRadius = playerCollider.radius;
			rb.sleepThreshold = 0f;
			inputState = default(InputState);
			headHeight = head.position - rb.position;
			crouchHeadHeight = headHeight * crouchRatio;
			feetHeight = rb.position - feet.position;
			standingFeetOffset = rb.position - feet.position;
			crouchingFeetOffset = standingFeetOffset * crouchRatio;
		}
	}

	public void ResetState(ECharacter character, Vector3 dir)
	{
		Initialize();
		currentCharacter = character;
		surface = FrictionModifier.EFrictionSurface.Normal;
		isUnderwater = false;
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		crouchState = CrouchState.None;
		base.transform.localScale = playerScale;
		fallSpeed = 0f;
		resetJumpCounter = jumpCounterResetTime;
		readyToJump = true;
		pushMultiplier = 1f;
		resetPushCounter = resetPushCounterValue;
		slideCooldownCounter = slideCooldownCounterMax;
		readyToCrouch = true;
		readyToSlide = true;
		justLanded = false;
		justUncrouched = false;
		crouchCooldownCounter = crouchCooldownCounterMax;
		justLandedCounter = justLandedCounterMax;
		justUncrouchedCounter = justUncrouchedCounterMax;
		onLadder = false;
		pushed = false;
		onLadderLastFrame = false;
		climbCancel = climbCancelTicks;
		inputState = default(InputState);
		inputState.rotationHorizontal = 0f;
		inputState.rotationVertical = 0f;
		x = 0f;
		y = 0f;
		jumping = false;
		crouching = false;
		movementValues.CreateMovement(rb, character);
		orientation.rotation = Quaternion.LookRotation(dir);
	}

	public void SetBetterInput(InputState input)
	{
		inputState = input;
		x = input.moveHorizontal;
		y = input.moveVertical;
		jumping = input.jumping;
		crouching = input.crouching;
	}

	public void Freeze(bool b)
	{
		frozen = b;
		rb.isKinematic = b;
	}

	public void MovementTick()
	{
		if (MyTime.paused)
		{
			return;
		}
		if (frozen)
		{
			x = 0f;
			y = 0f;
			jumping = false;
			return;
		}
		orientation.transform.localRotation = Quaternion.Euler(0f, inputState.rotationHorizontal, 0f);
		if (isNoclipping)
		{
			NoclipMovement();
			return;
		}
		UpdateCooldowns();
		CheckInput();
		fallSpeed = rb.velocity.y;
		lastVelocity = rb.velocity;
		currentMoveSpeed = movementValues.GetMoveSpeed(surface, grounded) * pushMultiplier;
		Vector2 vector = VelRelativeToLook();
		if (isDashing)
		{
			return;
		}
		if (IsGrinding())
		{
			RailMovement();
			return;
		}
		if (isUnderwater)
		{
			float num = (inputState.holdingJump ? 2.25f : 1f);
			rb.AddForce(Vector3.up * rb.mass * (0f - Physics.gravity.y) * 0.85f * num);
		}
		if (rb.drag > 0f)
		{
			rb.drag = 0f;
		}
		if (!grounded && !rb.isKinematic && !isUnderwater)
		{
			rb.AddForce(Vector3.down * movementValues.extraGravity);
		}
		CounterMovement(x, y, vector);
		UpdateCrouchState();
		RampMovement(vector);
		if (jumping)
		{
			Jump();
		}
		if (!onLadder && onLadderLastFrame)
		{
			onLadder = true;
		}
		if (TryLadderMovement())
		{
			return;
		}
		if (IsSliding() && grounded && readyToJump && rb.velocity.y < 0f)
		{
			rb.AddForce(Vector3.down * 50f * rb.mass);
		}
		float num2 = x;
		float num3 = y;
		float num4 = currentMaxSpeed;
		if (num2 > 0f && vector.x > num4)
		{
			num2 = 0f;
		}
		if (num2 < 0f && vector.x < 0f - num4)
		{
			num2 = 0f;
		}
		if (num3 > 0f && vector.y > num4)
		{
			num3 = 0f;
		}
		if (num3 < 0f && vector.y < 0f - num4)
		{
			num3 = 0f;
		}
		float num5 = 1f;
		float num6 = 1f;
		if (!grounded)
		{
			num5 = 0.45f;
			num6 = 0.45f;
			if (IsHoldingAgainstVerticalVel(vector))
			{
				num5 = Mathf.Max(0.5f, Mathf.Abs(vector.y * 0.025f));
			}
		}
		else if (IsSliding())
		{
			num5 = 0f;
			num6 = 0.15f;
			if (IsHoldingAgainstVerticalVel(vector))
			{
				num5 = 0.25f;
			}
		}
		rb.AddForce(orientation.forward * num3 * currentMoveSpeed * 0.02f * num5);
		rb.AddForce(orientation.right * num2 * currentMoveSpeed * 0.02f * num6);
		if (!grounded && GetAirDeceleration() > 0f)
		{
			if (num2 != 0f)
			{
				rb.AddForce(orientation.forward * vector.y * currentMoveSpeed * -0.02f * GetAirDeceleration());
			}
			if (num3 != 0f)
			{
				rb.AddForce(orientation.right * vector.x * currentMoveSpeed * -0.02f * GetAirDeceleration());
			}
		}
		if (GetMovementState() != lastMovementState)
		{
			lastMovementState = GetMovementState();
			A_MovementState?.Invoke(this);
		}
		avgVelocity = (avgVelocity + rb.velocity.magnitude) * 0.5f;
		VerifyPosition();
		CheckStuck();
		CheckFallDamageBug();
	}

	private float GetAirDeceleration()
	{
		if (GameManager.Instance != null && GameManager.Instance.isCrypt)
		{
			return 0f;
		}
		return movementValues.airDeceleration;
	}

	public void StartRail(Rail rail)
	{
		this.rail = rail;
		canJumpOffRailTime = MyTime.time + Time.fixedDeltaTime;
		railSpeed = Mathf.Max(rb.velocity.magnitude, currentMaxSpeed * 1.5f);
		progress = FindClosestPointOnSpline(rail.splineContainer, base.transform.position);
		Vector3 lhs = rail.splineContainer.EvaluateTangent(progress);
		railDirectionMultiplier = ((Vector3.Dot(lhs, rb.velocity) < 0f) ? (-1f) : 1f);
		railOffsetPosition = rb.position - GetRailPosition();
		railOffsetPositionStart = railOffsetPosition;
		railOffsetPositionTimer = 0f;
		rb.isKinematic = true;
		playerSfx.StartGrind();
		A_ToggleGrind?.Invoke(obj: true);
	}

	public void StopRail()
	{
		if (!IsGrinding())
		{
			return;
		}
		rb.isKinematic = false;
		rail.Cooldown(playerCollider);
		StopGrounded();
		float t = progress;
		if (t >= 1f)
		{
			t = 0.99f;
		}
		else if (t <= 0f)
		{
			t = 0.01f;
		}
		Vector3 normalized = ((Vector3)rail.splineContainer.EvaluateTangent(t) * railDirectionMultiplier).normalized;
		rb.velocity = normalized * railSpeed;
		rb.velocity += Vector3.up * 5f;
		rail = null;
		playerSfx.StopGrind();
		A_ToggleGrind?.Invoke(obj: false);
	}

	private void RailMovement()
	{
		float num = rail.splineContainer.CalculateLength();
		progress += railSpeed / num * railDirectionMultiplier * Time.fixedDeltaTime;
		progress = Mathf.Clamp01(progress);
		if ((progress >= 1f && railDirectionMultiplier > 0f) || (progress <= 0f && railDirectionMultiplier < 0f))
		{
			StopRail();
			return;
		}
		if (railOffsetPositionTimer < 1f)
		{
			railOffsetPositionTimer = Mathf.Clamp01(railOffsetPositionTimer + MyTime.fixedDeltaTime / railLerpTime);
			railOffsetPosition = Vector3.Lerp(railOffsetPositionStart, Vector3.zero, railOffsetPositionTimer);
		}
		Vector3 position = GetRailPosition() + railOffsetPosition;
		rb.MovePosition(position);
		if (MyTime.time > canJumpOffRailTime && jumping)
		{
			Jump();
		}
	}

	private Vector3 GetRailPosition()
	{
		Vector3 vector = rail.splineContainer.EvaluatePosition(progress);
		_ = (Vector3)rail.splineContainer.EvaluateUpVector(progress);
		return vector + Vector3.up * feetHeight.y;
	}

	public bool CanStartGrind()
	{
		return !IsGrinding();
	}

	public bool IsGrinding()
	{
		return rail != null;
	}

	public Vector3 GetGrindNormal()
	{
		return rail.splineContainer.EvaluateUpVector(progress);
	}

	public Vector3 GetGrindDirection()
	{
		return (Vector3)rail.splineContainer.EvaluateTangent(progress) * railDirectionMultiplier;
	}

	private float FindClosestPointOnSpline(SplineContainer spline, Vector3 position)
	{
		float result = 0f;
		float num = float.MaxValue;
		int num2 = 100;
		for (int i = 0; i <= num2; i++)
		{
			float num3 = (float)i / (float)num2;
			Vector3 b = spline.EvaluatePosition(num3);
			float num4 = Vector3.Distance(position, b);
			if (num4 < num)
			{
				num = num4;
				result = num3;
			}
		}
		return result;
	}

	private void WallClimbing()
	{
		if (!IsWallClimbing())
		{
			A_StartedWallClimb?.Invoke();
		}
		climbCancel = 0;
		if (rb.velocity.y < GetWallClimbSpeed())
		{
			rb.velocity = new Vector3(rb.velocity.x, GetWallClimbSpeed(), rb.velocity.z) - wallNormal * 4f;
		}
		if (!inputState.holdingWallrun)
		{
			StopWallClimbing();
		}
	}

	private bool CanWallClimb(Vector3 normal, Collision other)
	{
		if (MyTime.time < canWallClimbAtTime)
		{
			return false;
		}
		if (other.gameObject.CompareTag("Ignore"))
		{
			return false;
		}
		wallNormal = normal;
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
		{
			return false;
		}
		if (!MyPlayer.Instance.inventory.HasPassive(EPassive.WallClimb))
		{
			return false;
		}
		return CheckIfPlayerWantsToWallClimb(normal);
	}

	private void StopWallClimbing()
	{
		canWallClimbAtTime = MyTime.time + wallClimbCooldown;
	}

	public bool IsWallClimbing()
	{
		return climbCancel < climbCancelTicks;
	}

	private bool CheckIfPlayerWantsToWallClimb(Vector3 normal)
	{
		if (Mathf.Abs(RelativeToLook(normal)) > wallrunAttachAngle)
		{
			return inputState.holdingWallrun;
		}
		return false;
	}

	private float RelativeToLook(Vector3 normal)
	{
		Vector3 vector = InputVectorRelativeToLook();
		Vector3 vector2 = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		if (vector.magnitude > 0.1f && vector2.magnitude > 3f)
		{
			vector += vector2.normalized * 0.2f;
		}
		return Vector3.SignedAngle(vector, normal, Vector3.up);
	}

	private Vector3 InputVectorRelativeToLook()
	{
		return orientation.transform.forward * y + orientation.transform.right * x;
	}

	private float GetWallClimbSpeed()
	{
		return Mathf.Max(minWallClimbSpeed, currentMaxSpeed * 1.5f);
	}

	private void VerifyPosition()
	{
		if (grounded)
		{
			if (groundedObject != null && !groundedObject.CompareTag("Ignore"))
			{
				lastGroundedPosition = rb.position;
			}
		}
		else if (rb.position.y < MapInfo.mapBoundsLower.y - 10f)
		{
			rb.MovePosition(lastGroundedPosition);
			rb.velocity = Vector3.zero;
			CheckLanding(lastGroundedPosition - Vector3.up * playerHeight, Vector3.up);
		}
	}

	public void TeleportPlayerBackToBounds(Vector3 pos)
	{
		rb.MovePosition(pos + Vector3.up * 4f);
		rb.velocity = Vector3.zero;
		CheckLanding(pos - Vector3.up * playerHeight, Vector3.up);
		ResetAerialJumps();
	}

	public void TeleportPlayer(Vector3 pos)
	{
		rb.MovePosition(pos + Vector3.up * (playerHeight * 0.5f));
		rb.velocity = Vector3.zero;
	}

	private void Update()
	{
	}

	private void NoclipMovement()
	{
		Vector3 forward = PlayerCamera.Instance.transform.forward;
		float num = (jumping ? 1f : 0f);
		rb.velocity = forward * y + PlayerCamera.Instance.transform.right * x + Vector3.up * num;
		rb.velocity *= 100f;
	}

	public Vector2 GetLocalVelocity()
	{
		Vector3 vector = orientation.InverseTransformVector(rb.velocity);
		return new Vector2(vector.x, vector.z);
	}

	public static Vector3 AirAccelerate(Vector3 velocity, Vector3 wishdir, float wishspeed, float accel, float airCap, float deltaTime, float gainMultiplier = 1f)
	{
		float num = Mathf.Min(wishspeed, airCap);
		float num2 = Vector3.Dot(velocity, wishdir);
		float num3 = (num - num2) * gainMultiplier;
		if (num3 <= 0f)
		{
			return Vector3.zero;
		}
		float num4 = Mathf.Min(accel * wishspeed * deltaTime, num3);
		return wishdir * num4;
	}

	public Vector3 GetWishDir()
	{
		return (orientation.forward * y + orientation.right * x).normalized;
	}

	public Vector2 VelRelativeToLook()
	{
		Vector3 vector = orientation.InverseTransformVector(rb.velocity);
		return new Vector2(vector.x, vector.z);
	}

	private void OnCollisionEnter(Collision other)
	{
		int layer = other.gameObject.layer;
		Vector3 normal = other.contacts[0].normal;
		if ((int)whatIsGround != ((int)whatIsGround | (1 << layer)) || !IsFloor(normal))
		{
			return;
		}
		FrictionModifier component = other.gameObject.GetComponent<FrictionModifier>();
		surface = ((component != null) ? component.frictionSurface : FrictionModifier.EFrictionSurface.Normal);
		if (!grounded)
		{
			onRamp = Vector3.Angle(Vector3.up, normal) > 1f;
			groundedObject = other.gameObject;
			StartGrounded();
			normalVector = normal;
			if (IsCrouching() && onRamp && GetSpeedHorizontal() > slideThresholdSpeed && !IsSliding())
			{
				StartSlide();
			}
			justLanded = true;
			justLandedCounter = 0;
			landedAtTime = MyTime.time;
		}
		CheckLanding(other.contacts[0].point, other.contacts[0].normal);
		fallSpeed = 0f;
	}

	private void CheckLanding(Vector3 point, Vector3 normal)
	{
		float num = Vector3.Dot(lastVelocity, normal);
		if (!(MyTime.time < leftGroundAtTime + 0.55f))
		{
			if (num < -3f)
			{
				A_Landed?.Invoke(Mathf.Abs(fallSpeed));
				CameraBob?.Invoke(new Vector3(0f, fallSpeed, 0f));
			}
			if (num < -12f)
			{
				A_LandedSmoke?.Invoke(point, fallSpeed);
			}
		}
	}

	private void CheckStuck()
	{
		if (rb.velocity.magnitude > 0.5f || IsTouchingGround() || rb.isKinematic || !rb.useGravity)
		{
			stuckTimer = 0f;
			return;
		}
		stuckTimer += MyTime.fixedDeltaTime;
		if (stuckTimer > stuckTimerMax)
		{
			stuckTimer = 0f;
			rb.AddForce(Vector3.up * unstuckForce * rb.mass);
		}
	}

	private void CheckFallDamageBug()
	{
		if (lastFallSpeed < -25f && fallSpeed > -5f)
		{
			bool flag = IsCrouching() && onRamp;
			bool flag2 = MyTime.time - lastTouchedWallTime < 0.1f;
			if (!flag && flag2 && MyTime.time - MyPlayer.Instance.inventory.playerHealth.fallDamageTakenAtTime > 0.15f)
			{
				MyStats.AddValue(EMyStat.wallhugs, 1f);
			}
		}
		lastFallSpeed = fallSpeed;
	}

	public bool CanTakeFallDamage(Vector3 normal)
	{
		if (!IsBreakingFall(normal))
		{
			return !surfing;
		}
		return false;
	}

	private void OnCollisionStay(Collision other)
	{
		int layer = other.gameObject.layer;
		if ((int)whatIsGround != ((int)whatIsGround | (1 << layer)))
		{
			return;
		}
		for (int i = 0; i < other.contactCount; i++)
		{
			Vector3 normal = other.contacts[i].normal;
			normal.y = Mathf.Abs(normal.y);
			if (IsWall(normal))
			{
				lastTouchedWallTime = MyTime.time;
			}
			if (IsFloor(normal))
			{
				if (!(other.contacts[i].point.y > base.transform.position.y))
				{
					onRamp = Vector3.Angle(Vector3.up, normal) > 1f;
					groundedObject = other.gameObject;
					StartGrounded();
					normalVector = normal;
					if (IsCrouching() && GetSpeedHorizontal() > slideThresholdSpeed && !IsSliding())
					{
						StartSlide();
					}
				}
			}
			else if (CanWallClimb(normal, other) && (IsWall(normal) || IsSurf(normal)))
			{
				WallClimbing();
			}
			else if (IsSurf(normal))
			{
				if (IsCrouching() && !IsSliding() && Mathf.Abs(fallSpeed) > 4f)
				{
					StartSlide();
				}
				surfing = true;
				cancellingSurf = false;
				normalVector = normal;
				surfCancel = 0;
			}
		}
	}

	private void StartGrounded()
	{
		grounded = true;
		groundCancel = 0;
		cancellingGrounded = false;
		ResetAerialJumps();
		A_Grounded?.Invoke(obj: true);
	}

	private void UpdateCooldowns()
	{
		if (!readyToJump)
		{
			resetJumpCounter++;
			if (resetJumpCounter >= jumpCounterResetTime)
			{
				readyToJump = true;
			}
		}
		if (pushMultiplier < 1f)
		{
			pushMultiplier = Mathf.Min(1f, pushMultiplier + pushResetSpeed * 0.02f);
		}
		if (pushed)
		{
			resetPushCounter += 1f;
			if (resetPushCounter >= resetPushCounterValue)
			{
				pushed = false;
			}
		}
		if (onLadder || onLadderLastFrame)
		{
			ladderRefreshCount++;
			if (ladderRefreshCount >= ladderRefreshCountMax)
			{
				StopLadder();
			}
		}
		if (!readyToSlide)
		{
			slideCooldownCounter++;
			if (slideCooldownCounter >= slideCooldownCounterMax)
			{
				readyToSlide = true;
			}
		}
		if (!readyToCrouch)
		{
			crouchCooldownCounter++;
			if (crouchCooldownCounter >= crouchCooldownCounterMax)
			{
				readyToCrouch = true;
			}
		}
		if (justLanded)
		{
			justLandedCounter++;
			if (justLandedCounter >= justLandedCounterMax)
			{
				justLanded = false;
			}
		}
		if (justUncrouched)
		{
			justUncrouchedCounter++;
			if (justUncrouchedCounter >= justUncrouchedCounterMax)
			{
				justUncrouched = false;
			}
		}
		if (isTouchingTornado && MyTime.time >= lastTouchedTornadoTime + 3f)
		{
			isTouchingTornado = false;
		}
		UpdateCollisionChecks();
	}

	private void CheckInput()
	{
		if (crouching && crouchState == CrouchState.None)
		{
			StartCrouch();
		}
		if (!crouching && crouchState != CrouchState.None)
		{
			StopCrouch();
		}
		currentMaxSpeed = movementValues.GetMaxSpeed();
		if (crouchState == CrouchState.Crouching)
		{
			currentMaxSpeed *= 0.5f;
		}
	}

	private void StartCrouch()
	{
		if (!UseLimitedMovement() && crouchState == CrouchState.None && readyToCrouch)
		{
			readyToCrouch = false;
			crouchState = CrouchState.Crouching;
			crouchCooldownCounter = 0;
			A_Crouched?.Invoke(this);
			if ((rb.velocity.magnitude > slideThresholdSpeed || IsSlideable(normalVector)) && (grounded || surfing))
			{
				StartSlide();
			}
		}
	}

	private void StopCrouch()
	{
		if (CanStopCrouching())
		{
			if (crouchState == CrouchState.Sliding)
			{
				StopSlide();
			}
			crouchState = CrouchState.None;
			justUncrouched = true;
			justUncrouchedCounter = 0;
		}
	}

	private bool CanStopCrouching()
	{
		Ray ray = new Ray(GetRbHeadPosition(), Vector3.up);
		RaycastHit[] array = Physics.SphereCastAll(ray, playerCollider.bounds.size.x * 0.5f * 0.9f, headHeight.y - crouchHeadHeight.y, whatIsGround);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!raycastHit.transform.root.gameObject.CompareTag("Water") && !raycastHit.transform.CompareTag("MainCamera"))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCrouching()
	{
		return crouchState != CrouchState.None;
	}

	private bool UseLimitedMovement()
	{
		return SaveManager.Instance.config.cfGameSettings.pege_mode == 1;
	}

	private void StartSlide()
	{
		if (UseLimitedMovement() || !readyToSlide)
		{
			return;
		}
		float num = fallSpeed;
		Vector3 velocity = rb.velocity;
		float f = Vector3.Angle(Vector3.up, normalVector);
		if (!(justLanded && Mathf.Abs(f) < 2f))
		{
			Vector3 vector;
			if (Mathf.Abs(x) < 0.05f && Mathf.Abs(y) < 0.05f)
			{
				Vector3 velocity2 = rb.velocity;
				vector = new Vector3(velocity2.x, 0f, velocity2.z).normalized;
			}
			else
			{
				Vector3 normalized = (orientation.right * x + orientation.forward * y).normalized;
				Vector3 velocity3 = rb.velocity;
				Vector3 normalized2 = new Vector3(velocity3.x, 0f, velocity3.z).normalized;
				vector = normalized + normalized2;
			}
			float num2 = Mathf.Abs(Mathf.Clamp(Mathf.Abs(num) - 10f, 0f, int.MaxValue) * 1000f);
			if (velocity.y > 0f)
			{
				num2 *= 0.5f;
			}
			rb.AddForce(vector.normalized * (movementValues.slideForce + num2));
		}
		crouchState = CrouchState.Sliding;
		readyToSlide = false;
		A_SlideStart?.Invoke(this);
	}

	private void StopSlide()
	{
		readyToSlide = false;
		slideCooldownCounter = 0;
	}

	public bool IsSliding()
	{
		return crouchState == CrouchState.Sliding;
	}

	public bool IsSlidingAnimation()
	{
		if (IsCrouching() && MyTime.time > jumpedTime + jumpAnimationCooldownSlide)
		{
			return resetJumpCounter > 3;
		}
		return false;
	}

	private void UpdateCrouchState()
	{
		if (crouchState != CrouchState.None && rb.velocity.magnitude < slideThresholdSpeed)
		{
			if (crouchState == CrouchState.Sliding)
			{
				StopSlide();
			}
			crouchState = CrouchState.Crouching;
		}
	}

	private void WaterMovement()
	{
		float num = (inputState.holdingJump ? 2f : 1f);
		rb.AddForce(Vector3.up * rb.mass * (0f - Physics.gravity.y) * num);
		rb.AddForce(playerCam.transform.forward * y * movementValues.swimSpeed);
		rb.AddForce(orientation.transform.right * x * movementValues.swimSpeed);
	}

	private bool IsUnderwater()
	{
		return isUnderwater;
	}

	private void RampMovement(Vector2 mag)
	{
		if (!grounded || !onRamp || surfing || crouching || jumping || resetJumpCounter < jumpCounterResetTime || Mathf.Abs(x) >= 0.05f || Mathf.Abs(y) >= 0.05f || pushed || !HasFooting())
		{
			rb.useGravity = true;
			return;
		}
		rb.useGravity = false;
		if (rb.velocity.y > 0f)
		{
			rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		}
		else if (rb.velocity.y <= 0f && Mathf.Abs(mag.magnitude) < 1f)
		{
			rb.velocity = Vector3.zero;
		}
	}

	private bool TryLadderMovement()
	{
		if (!onLadder || ladder == null)
		{
			return false;
		}
		if (IsTouchingGround() && feet.transform.position.y > ladder.position.y && Mathf.Abs(rb.velocity.y) < 0.1f)
		{
			onLadderLastFrame = true;
			return false;
		}
		LadderMovementTick(x, y);
		onLadderLastFrame = false;
		return true;
	}

	public void RefreshLadder(Transform ladder)
	{
		onLadder = true;
		ladderNormal = ladder.forward;
		this.ladder = ladder;
		ladderWishDir = orientation.right * x + orientation.forward * y;
		if (ladder.position.y > feet.position.y && grounded && Vector3.Angle(ladderWishDir, ladderNormal) < 50f)
		{
			StopLadder();
		}
		else if (resetJumpCounter <= 1)
		{
			StopLadder();
		}
		else
		{
			ladderRefreshCount = 0;
		}
	}

	private void StopLadder()
	{
		onLadder = false;
		onLadderLastFrame = false;
	}

	private void LadderMovementTick(float x, float y)
	{
		ladderWishDir = orientation.right * x + orientation.forward * y;
		ladderWallVec = Quaternion.AngleAxis(90f, ladder.right) * ladderWishDir;
		float num = (IsCrouching() ? 0.5f : 1f);
		rb.velocity = ladderWallVec * ladderSpeed * num;
		if (grounded && Vector3.Angle(ladderWishDir, ladderNormal) < 50f)
		{
			onLadder = false;
		}
	}

	public void JumpPad(JumpPad pad)
	{
		PushPlayerButKeepMovement();
		Vector3 velocity = rb.velocity;
		if (velocity.y < 0f)
		{
			velocity.y = 0f;
		}
		rb.velocity = velocity + pad.GetForce();
	}

	public void RocketJump(Vector3 pushForce)
	{
		PushPlayer(pushForce);
	}

	public void PushPlayer(Vector3 pushForce)
	{
		rb.velocity += pushForce;
		pushed = true;
		resetPushCounter = 0f;
		rb.useGravity = true;
		pushMultiplier = 0f;
		Shake?.Invoke(1f);
	}

	public void PushPlayerButKeepMovement()
	{
		pushed = true;
		resetPushCounter = 0f;
		rb.useGravity = true;
	}

	public void BouncePlayer(Vector3 pushForce)
	{
		rb.velocity = Vector3.zero;
		rb.velocity += pushForce;
		rb.useGravity = true;
		Shake?.Invoke(1f);
	}

	public bool RecentlyJumped()
	{
		return resetJumpCounter < 4;
	}

	public bool IsTouchingGround()
	{
		float num = playerHeight * 0.5f + playerRadius;
		Ray ray = new Ray(base.transform.position, Vector3.down);
		if (Physics.SphereCast(ray, playerRadius, out RaycastHit _, num + 0.1f, whatIsGroundOnly))
		{
			return true;
		}
		return Physics.Raycast(ray, num, whatIsGround);
	}

	public bool HasFooting()
	{
		return Physics.Raycast(feet.position, Vector3.down, 1f, whatIsGround);
	}

	private bool AreFeetTouchingFloor()
	{
		return Physics.Raycast(feet.position, Vector3.down, 0.1f, whatIsGround);
	}

	private void SetKinematic(bool b)
	{
		if (b)
		{
			rb.velocity = Vector3.zero;
		}
		rb.useGravity = !b;
	}

	private bool IsBreakingFall(Vector3 normal)
	{
		float num = Vector3.Angle(Vector3.up, normal);
		if (IsCrouching() && num > minBreakFallAngle)
		{
			return num < maxBreakFallAngle;
		}
		return false;
	}

	private bool CanJump(bool ignoreAerialJumps = false)
	{
		if (UseLimitedMovement() && MyTime.time < landedAtTime + landingJumpCooldownPegeMode)
		{
			return false;
		}
		if (!readyToJump)
		{
			return false;
		}
		if (aerialJumps > 0 && !ignoreAerialJumps)
		{
			return true;
		}
		if (!grounded && !IsGrinding() && !IsWallClimbing())
		{
			return onLadder;
		}
		return true;
	}

	private void ResetAerialJumps()
	{
		usedJumps = 0;
		if (PlayerStats.HasStats())
		{
			aerialJumps = Mathf.FloorToInt(PlayerStats.GetStat(EStat.ExtraJumps));
		}
		else
		{
			aerialJumps = 0;
		}
	}

	public bool CanBhopJump()
	{
		return CanJump(ignoreAerialJumps: true);
	}

	public void Jump()
	{
		if (!CanJump())
		{
			return;
		}
		rb.useGravity = true;
		readyToJump = false;
		resetJumpCounter = 0;
		usedJumps++;
		if ((!grounded || surfing) && !IsGrinding() && !IsWallClimbing())
		{
			aerialJumps--;
		}
		float jumpForce = GetJumpForce();
		if (onLadder)
		{
			rb.AddForce(ladderNormal * jumpForce * 2f, ForceMode.Impulse);
			onLadder = false;
		}
		else if (onRamp && !IsGrinding())
		{
			if (jumpForce > 0f)
			{
				rb.AddForce(Vector3.up * jumpForce * 1.5f, ForceMode.Impulse);
				Vector3 normalized = Vector3.Cross(Vector3.right, normalVector).normalized;
				Vector3 normalized2 = rb.velocity.normalized;
				float num = Vector3.Dot(normalized, normalized2);
				if (num > 0f)
				{
					rb.AddForce(Vector3.up * jumpForce * 0.25f, ForceMode.Impulse);
				}
				else if (num < 0f)
				{
					rb.AddForce(normalVector * jumpForce * 0.5f, ForceMode.Impulse);
				}
			}
		}
		else
		{
			if (IsGrinding())
			{
				StopRail();
			}
			if (rb.velocity.y < 0f)
			{
				rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
			}
			rb.AddForce(Vector3.up * jumpForce * 1.5f, ForceMode.Impulse);
			rb.AddForce(normalVector * jumpForce * 0.5f, ForceMode.Impulse);
		}
		if (IsWallClimbing())
		{
			StopWallClimbing();
			rb.AddForce(wallNormal * jumpForce * 1.5f, ForceMode.Impulse);
		}
		if (currentCharacter == ECharacter.Ninja)
		{
			Vector2 vel = VelRelativeToLook();
			if (IsHoldingAgainstHorizontalVel(vel) || IsHoldingAgainstVerticalVel(vel))
			{
				rb.velocity = GetWishDir() * rb.velocity.magnitude;
			}
		}
		else if (currentCharacter == ECharacter.Monke)
		{
			float maxSpeed = movementValues.GetMaxSpeed();
			Vector2 vel2 = VelRelativeToLook();
			if (IsHoldingAgainstHorizontalVel(vel2) || IsHoldingAgainstVerticalVel(vel2))
			{
				rb.velocity = GetWishDir() * rb.velocity.magnitude;
			}
			else
			{
				float a = ((GetSpeedHorizontal() <= maxSpeed) ? 10f : (maxSpeed - GetSpeedHorizontal() + 10f));
				Vector3 wishDir = GetWishDir();
				Vector3 normalized3 = new Vector3(wishDir.x, 0f, wishDir.z).normalized;
				a = Mathf.Max(a, 5f);
				rb.velocity += normalized3 * a;
			}
		}
		jumpedTime = MyTime.time;
		A_Jumped?.Invoke(this);
	}

	private float GetJumpForce()
	{
		float num = (isUnderwater ? 1.4f : 1f);
		return PlayerStats.GetStat(EStat.JumpHeight) * rb.mass * num;
	}

	private void CounterMovement(float x, float y, Vector2 mag)
	{
		if (Mathf.Abs(x) < 0.05f && Mathf.Abs(y) < 0.05f && rb.velocity.magnitude < 1f && grounded && !jumping && !pushed && resetJumpCounter >= 3 && HasFooting())
		{
			rb.velocity = Vector3.zero;
			groundCancel = 0;
			if (!rb.isKinematic)
			{
				SetKinematic(b: true);
			}
			return;
		}
		if (rb.isKinematic)
		{
			SetKinematic(b: false);
		}
		if (!grounded || !readyToJump || pushed)
		{
			return;
		}
		counterMovement = defaultCounterMovement * movementValues.GetCounterMovementMultiplier(surface);
		if (IsSliding())
		{
			rb.AddForce(currentMoveSpeed * 0.02f * -rb.velocity.normalized * slideCounterMovement);
			return;
		}
		if (justLandedCounter < 3)
		{
			return;
		}
		float magnitude = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude;
		if (magnitude > currentMaxSpeed)
		{
			slowDownSpeed = ((pushMultiplier < 1f) ? 0.01f : 0.1f);
			float a = (magnitude - currentMaxSpeed) / Time.fixedDeltaTime * rb.mass;
			float num = slowDownSpeed * currentMoveSpeed;
			float num2 = Mathf.Clamp(a, 0f, num);
			float slowdownMultiplier = PlayerMovementValues.GetSlowdownMultiplier(surface, currentCharacter);
			Vector3 normalized = rb.velocity.normalized;
			rb.AddForce(new Vector3(0f - normalized.x, 0f, 0f - normalized.z) * (num2 * slowdownMultiplier));
		}
		if (Mathf.Abs(mag.x) > threshold && Mathf.Abs(x) < 0.05f && readyToCounterX >= 2)
		{
			rb.AddForce(currentMoveSpeed * orientation.transform.right * 0.02f * (0f - mag.x) * counterMovement);
		}
		if (Mathf.Abs(mag.y) > threshold && Mathf.Abs(y) < 0.05f && readyToCounterY >= 2)
		{
			rb.AddForce(currentMoveSpeed * orientation.transform.forward * 0.02f * (0f - mag.y) * counterMovement);
		}
		if (IsHoldingAgainstHorizontalVel(mag))
		{
			rb.AddForce(currentMoveSpeed * orientation.transform.right * 0.02f * (0f - mag.x) * counterMovement * 2f);
		}
		if (IsHoldingAgainstVerticalVel(mag))
		{
			rb.AddForce(currentMoveSpeed * orientation.transform.forward * 0.02f * (0f - mag.y) * counterMovement * 2f);
		}
		if (Mathf.Abs(x) < 0.05f)
		{
			readyToCounterX++;
		}
		else
		{
			readyToCounterX = 0;
		}
		if (Mathf.Abs(y) < 0.05f)
		{
			readyToCounterY++;
		}
		else
		{
			readyToCounterY = 0;
		}
	}

	private bool IsHoldingAgainstHorizontalVel(Vector2 vel)
	{
		if (!(vel.x < 0f - threshold) || !(x > 0f))
		{
			if (vel.x > threshold)
			{
				return x < 0f;
			}
			return false;
		}
		return true;
	}

	private bool IsHoldingAgainstVerticalVel(Vector2 vel)
	{
		if (!(vel.y < 0f - threshold) || !(y > 0f))
		{
			if (vel.y > threshold)
			{
				return y < 0f;
			}
			return false;
		}
		return true;
	}

	private bool IsFloor(Vector3 v)
	{
		return Vector3.Angle(Vector3.up, v) < maxSlopeAngle;
	}

	private bool IsSlideable(Vector3 v)
	{
		return Vector3.Angle(Vector3.up, v) > slideAngle;
	}

	private bool IsSurf(Vector3 v)
	{
		float num = Vector3.Angle(Vector3.up, v);
		if (num < 89f)
		{
			return num > maxSlopeAngle;
		}
		return false;
	}

	private bool IsWall(Vector3 v)
	{
		return Mathf.Abs(90f - Vector3.Angle(Vector3.up, v)) < 0.1f;
	}

	private bool IsRoof(Vector3 v)
	{
		return Mathf.Abs(v.y + 1f) < 0.075f;
	}

	private void UpdateCollisionChecks()
	{
		if (!cancellingGrounded)
		{
			cancellingGrounded = true;
		}
		else
		{
			groundCancel++;
			if (groundCancel > surfaceDelay)
			{
				StopGrounded();
			}
		}
		if (climbCancel < climbCancelTicks)
		{
			climbCancel++;
		}
		if (!cancellingSurf)
		{
			cancellingSurf = true;
			surfCancel = 1;
			return;
		}
		surfCancel++;
		if (surfCancel > surfaceDelay)
		{
			StopSurf();
		}
	}

	private void StopGrounded()
	{
		if (grounded)
		{
			leftGroundAtTime = MyTime.time;
		}
		grounded = false;
		groundedObject = null;
		A_Grounded?.Invoke(obj: false);
	}

	private void StopSurf()
	{
		surfing = false;
	}

	public Vector3 GetVelocity()
	{
		return rb.velocity;
	}

	public float GetAverageVelocity()
	{
		return avgVelocity;
	}

	public float GetSpeedHorizontal()
	{
		return new Vector2(rb.velocity.x, rb.velocity.z).magnitude;
	}

	public float GetSpeed()
	{
		return rb.velocity.magnitude;
	}

	public float GetFallSpeed()
	{
		return fallSpeed;
	}

	public Collider GetPlayerCollider()
	{
		return playerCollider;
	}

	public Transform GetPlayerCamTransform()
	{
		return playerCam.transform;
	}

	public Rigidbody GetRb()
	{
		return rb;
	}

	public void StopFallVelocity()
	{
		if (rb.velocity.y < 0f)
		{
			rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		}
	}

	public Vector3 GetRbFeetPosition()
	{
		Vector3 vector = rb.position;
		if (!base.gameObject.activeInHierarchy)
		{
			vector = base.transform.position;
		}
		return vector - (IsCrouching() ? crouchingFeetOffset : standingFeetOffset);
	}

	public Vector3 GetRbHeadPosition()
	{
		return rb.position + (IsCrouching() ? crouchHeadHeight : headHeight);
	}

	public Vector3 FeetPositionToRb(Vector3 feetPos, bool wasCrouching = false)
	{
		return feetPos + feetHeight;
	}

	public bool CanFloat()
	{
		if (IsTouchingGround())
		{
			return false;
		}
		if (rb.velocity.y < -0.5f && !RecentlyJumped())
		{
			return !jumping;
		}
		return false;
	}

	public float GetFeetOffset()
	{
		return feetHeight.y;
	}

	public EMovementState GetMovementState()
	{
		if (grounded)
		{
			if (crouchState == CrouchState.Crouching)
			{
				return EMovementState.Crouching;
			}
			if (crouchState == CrouchState.Sliding)
			{
				return EMovementState.Sliding;
			}
			if (inputState.moveHorizontal == 0f && inputState.moveVertical == 0f && GetSpeedHorizontal() < 3f)
			{
				return EMovementState.Idle;
			}
			return EMovementState.Walking;
		}
		if (crouchState == CrouchState.Crouching)
		{
			return EMovementState.Crouching | EMovementState.Airborne;
		}
		if (crouchState == CrouchState.Sliding)
		{
			return EMovementState.Sliding | EMovementState.Airborne;
		}
		return EMovementState.Airborne;
	}

	public float GetPlayerRadius()
	{
		return playerRadius;
	}

	public Vector3 GetNormal()
	{
		return normalVector;
	}

	public bool IsHoldingMovement()
	{
		if (x == 0f)
		{
			return y != 0f;
		}
		return true;
	}

	public void TouchingTornado()
	{
		lastTouchedTornadoTime = MyTime.time;
		isTouchingTornado = true;
	}
}

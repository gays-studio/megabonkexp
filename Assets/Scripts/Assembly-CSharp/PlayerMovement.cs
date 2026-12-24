using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Movement;
using Assets.Scripts.Player.Movement;
using Cpp2IlInjected;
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

	private float counterMovement;

	private float defaultCounterMovement;

	private float threshold;

	private int readyToCounterX;

	private int readyToCounterY;

	private float slowDownSpeed;

	private float pushMultiplier;

	private float pushResetSpeed;

	private float resetPushCounter;

	private float resetPushCounterValue;

	private float maxSlopeAngle;

	private float slideAngle;

	private float minBreakFallAngle;

	private float maxBreakFallAngle;

	private int surfaceDelay;

	private int groundCancel;

	private int surfCancel;

	private int climbCancel;

	private Vector3 ladderNormal;

	private Transform ladder;

	private float ladderSpeed;

	private bool onLadderLastFrame;

	private float ladderRefreshTime;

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

	private float slideCounterMovement;

	public const float crouchRatio = 1f;

	private float playerHeight;

	private float slideThresholdSpeed;

	private bool readyToCrouch;

	private bool readyToSlide;

	private bool justLanded;

	private bool justUncrouched;

	private bool readyToJump;

	private int aerialJumps;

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

	private int ladderRefreshCountMax;

	private int resetJumpCounter;

	private int jumpCounterResetTime;

	private int crouchCooldownCounter;

	private int crouchCooldownCounterMax;

	private int slideCooldownCounter;

	private int slideCooldownCounterMax;

	private int justLandedCounter;

	private int justLandedCounterMax;

	private int justUncrouchedCounter;

	private int justUncrouchedCounterMax;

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

	private float railLerpTime;

	public static Action<bool> A_ToggleGrind;

	public PlayerSfxs playerSfx;

	public static Action A_StartedWallClimb;

	private float minWallClimbSpeed;

	private float wallClimbCooldown;

	private float canWallClimbAtTime;

	private float wallrunAttachAngle;

	private bool isNoclipping;

	private FrictionModifier.EFrictionSurface surface;

	private GameObject groundedObject;

	private float unstuckForce;

	private float stuckTimer;

	private float stuckTimerMax;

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

	private float jumpAnimationCooldownSlide;

	private int usedJumps;

	private float jumpedTime;

	private float landedAtTime;

	private float landingJumpCooldownPegeMode;

	private int climbCancelTicks;

	private float avgVelocity;

	private Vector3 standingFeetOffset;

	private Vector3 crouchingFeetOffset;

	private float lastTouchedTornadoTime;

	public CrouchState crouchState
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2169266) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public float playerRadius
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2169288) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public Vector3 wallNormal
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x216E940) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public Vector3 lastGroundedPosition
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x216F3B0) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool isTouchingTornado
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2173056) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void UpdateTickRate(int tickRate)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x21692AE) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x216993F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2169C6F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLavaEnter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2169F0A) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnLavaExit()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2169FB0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnWaterEnter(Water water)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2169FCA) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnWaterExit(Water water)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216A070) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private bool IsInitialized()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216A0DE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Initialize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216A198) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ResetState(ECharacter character, Vector3 dir)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216A557) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetBetterInput(InputState input)
	{
	}

	public void Freeze(bool b)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216A7AF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void MovementTick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216A7FA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetAirDeceleration()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216D9B3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StartRail(Rail rail)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216836F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StopRail()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167A1F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void RailMovement()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216B8D0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetRailPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E28F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool CanStartGrind()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2168236) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool IsGrinding()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21681E7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Vector3 GetGrindNormal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E43B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetGrindDirection()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E47B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float FindClosestPointOnSpline(SplineContainer spline, Vector3 position)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E12C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void WallClimbing()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216E519) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private bool CanWallClimb(Vector3 normal, Collision other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E738) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StopWallClimbing()
	{
	}

	public bool IsWallClimbing()
	{
		throw new AnalysisFailedException("An action of type LessThanRegisterSetAction at (0x216E66C) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	private bool CheckIfPlayerWantsToWallClimb(Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216E904) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float RelativeToLook(Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E97D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 InputVectorRelativeToLook()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216ED9F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetWallClimbSpeed()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x216E67D) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void VerifyPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216DAC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void TeleportPlayerBackToBounds(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F05D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void TeleportPlayer(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F2FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
	}

	private void NoclipMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216B4A5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Vector2 GetLocalVelocity()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F3EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static Vector3 AirAccelerate(Vector3 velocity, Vector3 wishdir, float wishspeed, float accel, float airCap, float deltaTime, float gainMultiplier = 1f)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x216F443) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	public Vector3 GetWishDir()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F4CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector2 VelRelativeToLook()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F65B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnCollisionEnter(Collision other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216F6D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckLanding(Vector3 point, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x216EEA9) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private void CheckStuck()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216DD05) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type PlayerMovement)}) and cannot be created as IL.");
	}

	private void CheckFallDamageBug()
	{
		throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x216DFE6) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public bool CanTakeFallDamage(Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2170A04) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnCollisionStay(Collision other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2170C66) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartGrounded()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216FD43) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void UpdateCooldowns()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x216B63A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckInput()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216B7F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartCrouch()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2171724) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void StopCrouch()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2171894) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool CanStopCrouching()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2171C4A) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type PlayerMovement)}) and cannot be created as IL.");
	}

	public bool IsCrouching()
	{
		throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x216FE37) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	private bool UseLimitedMovement()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21718FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartSlide()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216FF4D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void StopSlide()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2171FD0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool IsSliding()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x216FF17) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public bool IsSlidingAnimation()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217208A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateCrouchState()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216C75C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void WaterMovement()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2172133) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	private bool IsUnderwater()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172316) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void RampMovement(Vector2 mag)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216C8B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool TryLadderMovement()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216D800) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void RefreshLadder(Transform ladder)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2168F57) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void StopLadder()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216A740) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void LadderMovementTick(float x, float y)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217241A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void JumpPad(JumpPad pad)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2168ABC) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void RocketJump(Vector3 pushForce)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172778) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PushPlayer(Vector3 pushForce)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172848) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PushPlayerButKeepMovement()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2172711) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void BouncePlayer(Vector3 pushForce)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x217298E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool RecentlyJumped()
	{
		throw new AnalysisFailedException("An action of type LessThanRegisterSetAction at (0x21720F7) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public bool IsTouchingGround()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2170778) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool HasFooting()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172353) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Transform, actually {'this' (function parameter, type PlayerMovement)}) and cannot be created as IL.");
	}

	private bool AreFeetTouchingFloor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172AB3) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Transform, actually {'this' (function parameter, type PlayerMovement)}) and cannot be created as IL.");
	}

	private void SetKinematic(bool b)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21728EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsBreakingFall(Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2170B21) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool CanJump(bool ignoreAerialJumps = false)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172B85) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void ResetAerialJumps()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x216F207) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool CanBhopJump()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172C75) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Jump()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216CB8C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetJumpForce()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172C94) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void CounterMovement(float x, float y, Vector2 mag)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216BC1C) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type PlayerMovement)}) and cannot be created as IL.");
	}

	private bool IsHoldingAgainstHorizontalVel(Vector2 vel)
	{
		return true;
	}

	private bool IsHoldingAgainstVerticalVel(Vector2 vel)
	{
		return true;
	}

	private bool IsFloor(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x216FC80) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private bool IsSlideable(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2171B20) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private bool IsSurf(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2171500) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private bool IsWall(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21712B7) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	private bool IsRoof(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172D8D) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	private void UpdateCollisionChecks()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21715BE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StopGrounded()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216E396) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StopSurf()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2172D90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public Vector3 GetVelocity()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172DA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetAverageVelocity()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172DC8) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public float GetSpeedHorizontal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216FE4F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetSpeed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172DDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetFallSpeed()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172EA8) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public Collider GetPlayerCollider()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172EB7) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public Transform GetPlayerCamTransform()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172EC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Rigidbody GetRb()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172EE4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void StopFallVelocity()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2172F01) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetRbFeetPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216824F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetRbHeadPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2171FFF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 FeetPositionToRb(Vector3 feetPos, bool wasCrouching = false)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172F83) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public bool CanFloat()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2172F97) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public float GetFeetOffset()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x216E428) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public EMovementState GetMovementState()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216DA0E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetPlayerRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2172FF8) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public Vector3 GetNormal()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2173010) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public bool IsHoldingMovement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2173042) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void TouchingTornado()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21730BE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public PlayerMovement()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21730DE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

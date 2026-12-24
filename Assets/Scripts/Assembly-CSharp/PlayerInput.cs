using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Player.Movement;
using Cpp2IlInjected;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
	public DetectInteractables detectInteractables;

	private float moveHorizontal;

	private float moveVertical;

	private bool jumping;

	private bool interacting;

	private bool sliding;

	private bool aiming;

	private bool holdingJump;

	private bool holdingWallrun;

	public Vector3 cameraRotation;

	private Vector3 desiredCameraRotation;

	private float cameraSmoothingMin;

	private float cameraSmoothingMax;

	private bool hasWallrunActionBound;

	private string stringMouseX;

	private string stringMouseY;

	private int jumpBufferTicks;

	private int currentJumpBufferTick;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2173B4B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2173CEB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2173E4B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2173E83) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static bool IsConsoleOpen()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217406F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public Vector3 GetWishDir()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x217469F) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void TestInput()
	{
	}

	private void MovementInput()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2174106) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void AbilityInput()
	{
	}

	public void SetSpawnDirection(Vector3 direction, float pitch = 0f)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21748C0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public bool IsHoldingJump()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2174966) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void RotationInput()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2174602) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void AutoRotation()
	{
	}

	private void ManualRotation()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217499A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetCameraSmoothing()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217511B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217529E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPlayerDied()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21755FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private InputState GetInputState()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21755BF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private bool CanInput()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2173F78) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type PlayerInput)}) and cannot be created as IL.");
	}

	private bool IsMovementDisabled()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217557E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public bool IsAiming()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2175693) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void OnInputMappingChanged()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21756EB) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public PlayerInput()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2175768) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

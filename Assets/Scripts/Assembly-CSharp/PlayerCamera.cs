using System;
using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	public enum ECameraState
	{
		Portal = 0,
		Player3rd = 1,
		Player1st = 2,
		Death = 3
	}

	public Vector3 offset3rdPerson;

	private float currentBob;

	private float desiredBob;

	public Shaker shaker;

	private ECameraState cameraState;

	public CameraOutlines cameraOutlines;

	public Camera camera;

	private bool inited;

	public static PlayerCamera Instance;

	private float defaultZ;

	private Transform portal;

	public bool isPortalCameraFocusingPlayer;

	private float currentZ;

	private float maxExtraZoomoutDistance;

	public bool useCenter;

	public Transform testingTarget;

	public Camera deathCamera;

	public RenderTexture deathRenderTexture;

	private float deathOffset;

	public static Action<GameObject> A_CameraFadeObjectEnter;

	private float cameraRadius;

	public float testDist;

	private void Awake()
	{
		TryInit();
	}

	public void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2182AD1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2183110) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		AdjustCameraFar();
	}

	private void AdjustCameraFar()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218334D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ECameraState GetCameraState()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21833C3) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21833E5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateBob()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21834C5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetCameraState(ECameraState state)
	{
	}

	public void CameraInput(Vector3 playerRotation)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2183C89) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartPortalCamera(Transform portal)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2183DDB) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void StopPortalCamera()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2183F00) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void PortalCamera()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21838DC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetPortalOffsetPosition(Vector3 portalForward)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2183F89) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private void PlayerCam(Vector3 playerRotation)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x2183D2F) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	public void MovePositionOnly()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2184838) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void DeathCam()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2183588) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetPlayerHeadPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21848B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetCameraPosition()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218402A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckFadeObjects(Ray ray, float distance, float radius)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2184C8F) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	public void DeathCamera()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2184F68) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void HideDeathCamera()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218505B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPlayerLanded(float fallSpeed)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218508D) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void BobOnce(float strength = 0.5f)
	{
	}

	private Vector3 GetBobOffset()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2184F35) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private float Get3rdPersonOffset()
	{
		throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
	}

	private Vector3 Get3rdPersonOffset(float zValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2184E6B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21850F9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void SetFov(int fov)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2182E4F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetZoom(float ratio)
	{
		UpdateZoom();
	}

	private void UpdateZoom()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2182EB6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PlayerCamera()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21851EE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using Cpp2IlInjected;
using UnityEngine;

public class HoverAnimations : MonoBehaviour
{
	public Transform player;

	public AudioSource audioHoverLoop;

	public AudioSource audioSpin;

	public Animator animator;

	private Vector3 defaultPos;

	private Vector3 defaultRotation;

	private float currentPitch;

	private float nextLandingReadyTime;

	private float landingInterval;

	private float minLandingSpeed;

	private float maxLandingSpeed;

	public float sinSpeed;

	public float height;

	private float currentLandingOffset;

	private float landingOffset;

	private float minLandingOffset;

	private float maxLandingOffset;

	public float landingResetSpeed;

	public float landingSpeed;

	private float lastVelY;

	private float currentLean;

	private float targetLean;

	public float maxLeanAngle;

	public float leanSpeed;

	public float maxSpeedForLean;

	private float newLean;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218879B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2188877) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnLanded(float speed)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x2188C04) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2188C83) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private void LeanRotation()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2188EC5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2189275) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public HoverAnimations()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218936B) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using Cpp2IlInjected;
using UnityEngine;

public class PlayerEffects : MonoBehaviour
{
	public GameObject mirrorFx;

	public GameObject flexFx;

	public PlayerRenderer playerRenderer;

	public ParticleSystem dashPs;

	public ParticleSystem dashCloudPs;

	private ParticleSystem.EmissionModule dashEmission;

	private float dangerValue;

	private float dangerTarget;

	private float lastHp;

	private float timeLowHp;

	private const float dangerIncreaseSpeed = 4f;

	private const float dangerDecaySpeed = 0.02f;

	private const float sustainedLowThreshold = 15f;

	private const float lerpSpeed = 1.5f;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217ACD4) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.ParticleSystem, actually {'this' (function parameter, type PlayerEffects)}) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217AFB2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnCharacterSet(CharacterData characterData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217B1E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217B34A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DashFx()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217B812) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.ParticleSystem, actually {'this' (function parameter, type PlayerEffects)}) and cannot be created as IL.");
	}

	private float RemapHpRatio(float hpRatio, float min, float max)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x217B928) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public float GetDangerRatio()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x217B945) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public float GetDangerRatioMusic()
	{
		throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
	}

	private void OnMirrorReady(bool isReady)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217B988) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnFlexReady(bool isReady)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217B9A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PlayerEffects()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217B9C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

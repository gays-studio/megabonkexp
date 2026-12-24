using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class DungeonPressurePlate : MonoBehaviour
{
	private bool opened;

	public GameObject blocker;

	public AudioSource sfxPlate;

	public AudioSource sfxBlocker;

	public ShakePreset shakePreset;

	private Vector3 startPos;

	private Vector3 endPos;

	private float progressTimer;

	private float progressDuration;

	private void OnTriggerEnter(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2301F3E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Move()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2302058) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FinishMove()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2302145) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.AudioSource, actually {'this' (function parameter, type DungeonPressurePlate)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230221B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DungeonPressurePlate()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2302340) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

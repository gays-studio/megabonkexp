using Cpp2IlInjected;
using UnityEngine;

public class TestDeleteMe : MonoBehaviour
{
	private Material[] activeMaterials;

	public Color colorFreeze;

	public Color poisonColor;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235DC63) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
	}

	private void SetColorBleed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DD7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetNothing()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DEBE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetColorFreeze()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DF7F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetPoison()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235E0BF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

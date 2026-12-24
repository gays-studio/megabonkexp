using Cpp2IlInjected;
using UnityEngine;

public class WorldColliderTrigger : MonoBehaviour
{
	private float maxSlopeAngle;

	private void OnCollisionStay(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FE167) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsFloor(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22FE5CD) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	private bool IsCeiling(Vector3 v)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22FE720) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	public WorldColliderTrigger()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FE7B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

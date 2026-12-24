using Cpp2IlInjected;
using UnityEngine;

public class AnimationFootstepFx : MonoBehaviour
{
	public Transform leftFoot;

	public Transform rightFoot;

	public void RightFoot()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185DFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void LeftFoot()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185F9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Spawn(Vector3 position)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185E3F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

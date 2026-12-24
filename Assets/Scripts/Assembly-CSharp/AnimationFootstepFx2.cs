using Cpp2IlInjected;
using UnityEngine;

public class AnimationFootstepFx2 : MonoBehaviour
{
	public Transform leftFoot;

	public Transform rightFoot;

	public void RightFoot2()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185FDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void LeftFoot2()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218617B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Spawn(Vector3 position)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218601F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

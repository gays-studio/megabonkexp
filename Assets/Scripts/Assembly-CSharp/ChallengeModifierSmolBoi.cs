using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Smol boi", order = 1)]
public class ChallengeModifierSmolBoi : ChallengeModifier
{
	public override void Init(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BCAF4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void Cleanup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BCC14) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPlayerInit(PlayerInventory obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BCCDE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

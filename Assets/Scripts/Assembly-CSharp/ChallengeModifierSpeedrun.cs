using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Speedrun", order = 1)]
public class ChallengeModifierSpeedrun : ChallengeModifier
{
	public float timeLimitMinutes;

	private bool isFinalBossKilled;

	public float timeLeftOnStage
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BD3A5) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public override void Init(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BCE5F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void Cleanup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BD10F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnFinalBossDefeated(bool obj)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BD320) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnStageBossDied(bool obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BD34E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStageStarted()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BD3E6) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void Tick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BD5CF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

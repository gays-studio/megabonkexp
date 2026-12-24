using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Me/Progression/Challenge/", order = 1)]
public abstract class ChallengeWinCondition : ScriptableObject
{
	public LocalizedString localizedString;

	public bool completed
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BD7B3) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public abstract void Init(ChallengeData challengeData);

	public abstract void Cleanup();

	public void ChallengeCompleted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BD7F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public string GetDescription()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BD838) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

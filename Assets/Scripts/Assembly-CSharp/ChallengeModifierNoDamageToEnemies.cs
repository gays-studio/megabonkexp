using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/No damage to enemies", order = 1)]
public class ChallengeModifierNoDamageToEnemies : ChallengeModifier
{
	public override void Init(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BC793) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void Cleanup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BC8C3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDamageEnemy(Enemy arg1, DamageContainer arg2)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BC99B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

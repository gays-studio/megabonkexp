using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemyGroundSlam : EnemySpecialAttackPrefab
{
	public GameObject hitEffect;

	public AudioSource hitSfx;

	private float finalRadius;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C71E1) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type EnemyGroundSlam)}) and cannot be created as IL.");
	}

	private void SpawnHitEffect()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C744B) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type EnemyGroundSlam)}) and cannot be created as IL.");
	}
}

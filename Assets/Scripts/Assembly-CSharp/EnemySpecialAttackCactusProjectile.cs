using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackCactusProjectile : EnemySpecialAttackPrefab
{
	public bool grounded;

	public bool predictive;

	private float timer;

	private Vector3 impactPos;

	private Vector3 startPos;

	public TrailRenderer trailRenderer;

	private float arcHeight;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C77D1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C7BE5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnHitEffect()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C7D81) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EnemySpecialAttackCactusProjectile()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C7F20) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

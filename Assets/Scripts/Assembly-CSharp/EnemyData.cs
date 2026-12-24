using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Me/Enemy", order = 1)]
public class EnemyData : ScriptableObject
{
	[Header("Meta")]
	public EEnemy enemyName;

	[Header("Rendering")]
	public Material material;

	public AnimatedMeshScriptableObject animation;

	public Vector3 rendererOffset;

	public Vector3 rendererRotationOffset;

	public float rendererScale;

	public float colliderRadius;

	public float overrideHeight;

	public Vector3 colliderCenter;

	[Header("Stats")]
	public int hp;

	public int damage;

	public int shield;

	public bool isPoison;

	public float knockbackResistance;

	public bool nukeProtection;

	[Header("Movement")]
	public float mass;

	public float speed;

	public bool isFlying;

	public float teleportCooldown;

	public bool isRunningFromPlayer;

	public float minStayAtDistance;

	public float maxStayAtDistance;

	[Header("Other")]
	public int xp;

	public float despawnTime;

	public bool canBeElite;

	public bool canBeExecuted;

	public float maxSuckTime;

	[Header("Special Attacks")]
	public EnemySpecialAttack[] specialAttacks;

	[Header("Spawning")]
	public EMap maps;

	public int minStage;

	public float creditCost;

	public float canSpawnAfterTime;

	public LocalizedString forceName;

	public string GetName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB48E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetGold()
	{
		return 1;
	}

	public int GetXp()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB4D6) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public int GetEliteXp()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x21BB532) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	public float GetKnockback()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB648) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public float GetDamage()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB655) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public EnemyData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BB6C8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

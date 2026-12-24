using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.MapsAndStages;
using Inventory__Items__Pickups;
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

	public float rendererScale = 1f;

	public float colliderRadius = 0.5f;

	public float overrideHeight;

	public Vector3 colliderCenter = Vector3.zero;

	[Header("Stats")]
	public int hp = 20;

	public int damage = 5;

	public int shield;

	public bool isPoison;

	public float knockbackResistance;

	public bool nukeProtection;

	[Header("Movement")]
	public float mass = 40f;

	public float speed = 5f;

	public bool isFlying;

	public float teleportCooldown = 20f;

	public bool isRunningFromPlayer;

	public float minStayAtDistance;

	public float maxStayAtDistance;

	[Header("Other")]
	public int xp = 1;

	public float despawnTime;

	public bool canBeElite = true;

	public bool canBeExecuted = true;

	public float maxSuckTime = 15f;

	[Header("Special Attacks")]
	public EnemySpecialAttack[] specialAttacks;

	[Header("Spawning")]
	public EMap maps;

	public int minStage;

	public float creditCost = 1f;

	public float canSpawnAfterTime;

	public LocalizedString forceName;

	public string GetName()
	{
		if (forceName.IsEmpty)
		{
			return LocalizationUtility.GetEnemyName(enemyName);
		}
		return forceName.GetLocalizedString();
	}

	public int GetGold()
	{
		return 1;
	}

	public int GetXp()
	{
		return xp;
	}

	public int GetEliteXp()
	{
		return Mathf.RoundToInt((float)xp * XpUtility.eliteEnemyXpMultiplier);
	}

	public float GetKnockback()
	{
		return 3f;
	}

	public float GetDamage()
	{
		return damage;
	}
}

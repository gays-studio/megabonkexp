using System.Collections.Generic;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class CoolGhostsAttack : ConstantAttack
{
	public GameObject projectilePrefab;

	private List<GameObject> projectiles;

	private int maxProjectiles;

	private List<float> angles;

	private float radius;

	protected override void Init()
	{
		RefreshProjectiles();
	}

	private void RefreshProjectiles()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x219284F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2192B38) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void EnsureAngles(int count)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x2192D59) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2193068) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2193093) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	public GameObject GetNewProjectile()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2192A86) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void RemoveProjectile(GameObject projectile)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21929FE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public CoolGhostsAttack()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21930DF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using System;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileDice : ProjectileBasic
{
	public float explosionRadius;

	public GameObject diceFx;

	public GameObject diceFx6;

	public RotateObjectRandomly rotator;

	private float fxCooldown;

	private float maxScale;

	private int diceRoll;

	public static Action A_RollSix;

	private string explosionFxName;

	private string explosionFxName6;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23258E1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2325C59) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Hitscan(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2325DB8) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponBase, actually {'this' (function parameter, type ProjectileDice)}) and cannot be created as IL.");
	}

	public ProjectileDice()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23264EC) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

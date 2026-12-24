using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class IceAura : ConstantAttack
{
	private float defaultRadius;

	public AttackMuzzle attackMuzzle;

	private float radius;

	private float cooldown;

	private float oldRadius;

	private float scaleTimer;

	private float scaleOverTime;

	private float minCooldown;

	public ParticleSystem psRing;

	public ParticleSystem psSmoke;

	public ParticleSystem psSnow;

	private ParticleSystem.EmissionModule emissionSmoke;

	private ParticleSystem.EmissionModule emissionSnow;

	private bool inited;

	private float nextCheckDamageTime;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2193146) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21932B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21932F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override float GetAuraRotationSpeed()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2193318) is corrupt (ConstantDefinition: TypeSignature loading not supported for generic types because it's a mess.) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21931A9) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21933BC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2193264) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void RefreshParticles()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2193462) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void InitParticles()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2193885) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetFreezeTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21938E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21939F5) is corrupt (Mismatched instance parameter. Expecting an instance of AttackMuzzle, actually {'this' (function parameter, type IceAura)}) and cannot be created as IL.");
	}
}

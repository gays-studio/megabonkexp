using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class CombatAura : ConstantAttack
{
	private float defaultRadius;

	public ParticleSystem[] particles;

	private Color[] defaultColors;

	private float radius;

	private float cooldown;

	private float oldRadius;

	private float scaleTimer;

	private float scaleOverTime;

	private float fadeMultiplier;

	private float minSizeMultiplier;

	private float maxSizeMultiplier;

	private float minCooldown;

	private float nextCheckDamageTime;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2191E3E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2192088) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21920CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override float GetAuraRotationSpeed()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2192148) is corrupt (ConstantDefinition: TypeSignature loading not supported for generic types because it's a mess.) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2191F99) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21921EC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2192054) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219234B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public CombatAura()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21927BB) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

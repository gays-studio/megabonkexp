using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

public class ChunkersAttack : ConstantAttack
{
	public RandomSfx regenSfx;

	public RotatingProjectiles rotatingProjectiles;

	private int currentAmount;

	private float shieldReadyAtTime;

	private float rotationSpeed;

	private float cooldown;

	private float minCooldown;

	private float duration;

	private int amount;

	private float startTime;

	private float stopTime;

	private float nextStartTime;

	private bool isAttacking;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218FFB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FindNewTimes()
	{
	}

	public void StartAttack()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21903B7) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void StopAttack()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2190511) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2190587) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21906C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2190704) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void SetDuration()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2190BA4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void SetProjectiles()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2190A24) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void SetSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219094B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void SetProjectileSpeed()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2190B28) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void SetCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2190A94) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}

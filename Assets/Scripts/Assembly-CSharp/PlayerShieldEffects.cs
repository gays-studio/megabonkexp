using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class PlayerShieldEffects : MonoBehaviour
{
	public ParticleSystem shieldBreakFx;

	public ParticleSystem shieldChargeFx;

	public AudioSource shieldBreakSfx;

	public AudioSource shieldChargeSfx;

	private bool shieldBroken;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217BCBB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217BECB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217C058) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnHeal(PlayerHealth ph, float amount, bool isShield)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217C0A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PlayerShieldEffects()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217C0F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

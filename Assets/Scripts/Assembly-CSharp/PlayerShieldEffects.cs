using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using UnityEngine;

public class PlayerShieldEffects : MonoBehaviour
{
	public ParticleSystem shieldBreakFx;

	public ParticleSystem shieldChargeFx;

	public AudioSource shieldBreakSfx;

	public AudioSource shieldChargeSfx;

	private bool shieldBroken = true;

	private void Awake()
	{
		PlayerHealth.A_TakeDamage += OnDamage;
		PlayerHealth.A_Heal += OnHeal;
	}

	private void OnDestroy()
	{
		PlayerHealth.A_TakeDamage -= OnDamage;
		PlayerHealth.A_Heal -= OnHeal;
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		if (shieldDamage && !(ph.shield > 0f))
		{
			shieldBreakFx.Play();
			shieldBreakSfx.Play();
			shieldBroken = true;
		}
	}

	private void OnHeal(PlayerHealth ph, float amount, bool isShield)
	{
		if (shieldBroken && !(ph.shield <= 0f))
		{
			shieldChargeFx.Play();
			shieldChargeSfx.Play();
			shieldBroken = false;
		}
	}
}

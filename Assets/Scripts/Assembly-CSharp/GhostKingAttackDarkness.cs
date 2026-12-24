using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Utility;
using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class GhostKingAttackDarkness : EnemySpecialAttackPrefab
{
	public GameObject blastSphere;

	public AudioSource audioStart;

	public AudioSource audioCharge;

	public AudioSource audioBlast;

	public AudioSource audioLampSave;

	public ParticleSystem[] chargeParticles;

	public ParticleSystem blastParticles;

	public ShakePreset shakePreset;

	public static Action<float> A_LightIntensity;

	public static Action A_DarknessAttackSetEnemyTarget;

	public static Action A_Explode;

	private float timer;

	private float explodeAtTime;

	private float unchargeTime = 1.5f;

	private float sphereScaleBeforeBlast = 10f;

	private bool hasBlasted;

	private bool hasDamaged;

	private float blastToDamageDelay = 0.1f;

	private bool enemyDied;

	protected override void Init()
	{
		timer = 0f;
		explodeAtTime = base.specialAttack.attackChargeTime;
		hasBlasted = false;
		hasDamaged = false;
		enemyDied = false;
		ParticleSystem[] array = chargeParticles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enableEmission = true;
		}
		audioStart.Play();
		audioCharge.Play();
		A_DarknessAttackSetEnemyTarget?.Invoke();
	}

	private void FixedUpdate()
	{
		base.transform.position = enemy.transform.position;
		ParticleSystem[] array = chargeParticles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.position = enemy.GetFeetPosition();
		}
		if (enemy.state == EEnemyState.Idle)
		{
			A_DarknessAttackSetEnemyTarget?.Invoke();
		}
		if (!enemyDied)
		{
			timer += MyTime.fixedDeltaTime;
		}
		else
		{
			timer -= MyTime.fixedDeltaTime;
		}
		if (!hasBlasted)
		{
			float num = Mathf.Clamp01(timer / base.specialAttack.attackChargeTime);
			float obj = Easing.InSine(1f - num);
			A_LightIntensity?.Invoke(obj);
			audioCharge.pitch = 0.75f + num * 1.25f;
			audioCharge.volume = 0.3f + Easing.OutCubic(num) * 0.3f;
			if (timer >= explodeAtTime && !hasBlasted)
			{
				Blast();
			}
			if (enemyDied && timer <= 0f)
			{
				FinishAttack();
			}
		}
		else
		{
			float num2 = Mathf.Clamp01(timer / unchargeTime);
			float obj2 = Easing.InCubic(num2);
			A_LightIntensity?.Invoke(obj2);
			blastSphere.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 500f, Mathf.Clamp01(num2 * 2f));
			if (timer >= blastToDamageDelay && !hasDamaged)
			{
				BlastDamage();
			}
			if (timer >= unchargeTime)
			{
				FinishAttack();
			}
		}
	}

	private void Blast()
	{
		hasBlasted = true;
		timer = 0f;
		ParticleSystem[] array = chargeParticles;
		foreach (ParticleSystem obj in array)
		{
			obj.enableEmission = false;
			obj.Stop();
		}
		blastParticles.Play();
		blastSphere.gameObject.SetActive(value: true);
		audioCharge.Stop();
		audioBlast.Play();
		PlayerCamera.Instance.shaker.Shake(shakePreset);
	}

	private void BlastDamage()
	{
		A_Explode?.Invoke();
		hasDamaged = true;
		if (GraveyardBossRoom.isPlayerInsideLight)
		{
			audioLampSave.Play();
			return;
		}
		float damage = (float)MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp() * 0.75f;
		if (enemy.GetHpRatio() < 0.75f)
		{
			damage = MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp() * 2;
		}
		Vector3 normalized = (VectorExtensions.XZVector(MyPlayer.Instance.transform.position - enemy.transform.position).normalized + Vector3.up).normalized;
		MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 10f, normalized, ignoreShield: true, "Enemy", DcFlags.BypassAll);
	}

	private void FinishAttack()
	{
		A_LightIntensity?.Invoke(1f);
		blastSphere.SetActive(value: false);
		base.gameObject.SetActive(value: false);
		ReturnToPool();
	}

	protected override void OnEnemyDied(Enemy enemy)
	{
		if (!(enemy != base.enemy))
		{
			ParticleSystem[] array = chargeParticles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enableEmission = false;
			}
			enemyDied = true;
		}
	}
}

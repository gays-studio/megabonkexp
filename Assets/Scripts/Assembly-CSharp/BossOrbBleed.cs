using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class BossOrbBleed : MonoBehaviour
{
	public Rigidbody rb;

	public SphereCollider collider;

	public GameObject explosion;

	public GameObject trail;

	public RandomSfx randomSfx;

	private Enemy boss;

	private float acceleration;

	private bool isFired;

	private float speed;

	private float moveAtTime;

	private float destroyAtTime;

	private Vector3 offset;

	private Vector3 velocity;

	private float moveTimer;

	private float moveOverSeconds;

	public float spinSpeed;

	private float currentAngle;

	protected void Start()
	{
		trail.transform.SetParent(null);
	}

	public void Set(Enemy boss, int currentPhase, int numOrbs, int orbIndex)
	{
		this.boss = boss;
		acceleration = 3000f + 300f * (float)currentPhase;
		destroyAtTime = MyTime.time + 8f + (float)currentPhase;
		moveAtTime = MyTime.time + moveOverSeconds + 1.5f + 0.5f * (float)orbIndex;
		if (numOrbs > 1)
		{
			float f = 360f / (float)numOrbs * (float)orbIndex * ((float)Math.PI / 180f);
			offset = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * 15f;
			offset += Vector3.down * 15f;
		}
	}

	private void FixedUpdate()
	{
		if (isFired)
		{
			Movement();
			return;
		}
		FloatMovement();
		if (MyTime.time > moveAtTime)
		{
			ShootOrb();
		}
	}

	private void Update()
	{
		trail.transform.position = rb.position;
		if (MyTime.time > destroyAtTime)
		{
			Explode();
		}
	}

	private void ShootOrb()
	{
		isFired = true;
		randomSfx.Play();
		rb.drag = 0.7f;
	}

	private void Movement()
	{
		Vector3 normalized = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
		rb.AddForce(normalized * acceleration * MyTime.fixedDeltaTime);
	}

	private void FloatMovement()
	{
		if (moveTimer < 1f)
		{
			moveTimer += MyTime.fixedDeltaTime / moveOverSeconds;
			moveTimer = Mathf.Clamp01(moveTimer);
		}
		float num = Easing.InOutCirc(moveTimer);
		currentAngle += spinSpeed * MyTime.fixedDeltaTime;
		Vector3 vector = Quaternion.Euler(0f, currentAngle, 0f) * offset;
		Vector3 position = boss.GetCenterPosition() + (vector + Vector3.up * (boss.GetHeight() * 0.5f)) * num;
		rb.MovePosition(position);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
		{
			return;
		}
		Explode();
		Collider[] array = Physics.OverlapSphere(rb.transform.position, collider.radius * base.transform.localScale.x * 1.2f, GameManager.Instance.whatIsPlayer);
		if (collision.gameObject.layer == LayerMask.NameToLayer("Player") || array.Length != 0)
		{
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(GetDamage(), 20f, (MyPlayer.Instance.transform.position - base.transform.position).normalized, ignoreShield: false, "Enemy", DcFlags.BypassEvade | DcFlags.BossDamage | DcFlags.FinalBossDamage);
			MyPlayer.Instance.inventory.statusEffects.BleedPlayer(5f);
		}
	}

	private void Explode()
	{
		explosion.gameObject.SetActive(true);
		explosion.transform.SetParent(null);
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(trail);
	}

	private float GetDamage()
	{
		float baseAddition;
		float swarmAddition;
		float stageAddition;
		return (1f + CombatScaling.GetDamageMultiplierAddition(out baseAddition, out swarmAddition, out stageAddition)) * 18f;
	}

	public BossOrbBleed()
	{
		acceleration = 90f;
		speed = 20f;
		moveOverSeconds = 1.5f;
		spinSpeed = 90f;
	}
}

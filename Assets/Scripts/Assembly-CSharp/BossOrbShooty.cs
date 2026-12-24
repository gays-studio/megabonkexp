using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

public class BossOrbShooty : MonoBehaviour
{
	public Rigidbody rb;

	public SphereCollider collider;

	public GameObject explosion;

	public GameObject trail;

	public RandomSfx randomSfx;

	private Enemy boss;

	private bool isFired;

	private float speed = 20f;

	private float moveAtTime;

	private float destroyAtTime;

	private Vector3 offset;

	private float moveTimer;

	private float moveOverSeconds = 1.5f;

	public float spinSpeed = 90f;

	private float currentAngle;

	protected void Start()
	{
		trail.transform.SetParent(null);
	}

	public void Set(Enemy boss, int currentPhase, int numOrbs, int orbIndex)
	{
		this.boss = boss;
		speed = 75f + (float)currentPhase * 10f;
		moveAtTime = MyTime.time + moveOverSeconds + 1.5f + 0.5f * (float)orbIndex;
		destroyAtTime = MyTime.time + 10f;
		if (numOrbs > 1)
		{
			float f = 360f / (float)numOrbs * (float)orbIndex * Mathf.Deg2Rad;
			offset = new Vector3(Mathf.Cos(f) * 15f, 0f, Mathf.Sin(f) * 15f);
			offset += Vector3.down * 10f;
		}
	}

	private void FixedUpdate()
	{
		if (!isFired)
		{
			FloatMovement();
			if (MyTime.time > moveAtTime)
			{
				ShootOrb();
			}
		}
	}

	private void Update()
	{
		trail.transform.position = rb.position;
		if (MyTime.time > destroyAtTime)
		{
			UnityEngine.Object.Destroy(trail);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void ShootOrb()
	{
		isFired = true;
		randomSfx.Play();
		Vector3 vector = MyPlayer.Instance.transform.position;
		float time = Vector3.Distance(vector, base.transform.position) / speed;
		if (MyRandom.random.NextDouble() < 0.33000001311302185)
		{
			vector = SpawnPositions.PredictPlayerPosition(time);
		}
		Vector3 normalized = (vector + UnityEngine.Random.insideUnitSphere * 2f - base.transform.position).normalized;
		rb.velocity = normalized * speed;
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
		Vector3 position = boss.GetCenterPosition() + (vector + Vector3.up * boss.GetHeight() * 0.5f) * num;
		rb.MovePosition(position);
	}

	private void OnCollisionEnter(Collision collision)
	{
		explosion.gameObject.SetActive(true);
		explosion.transform.SetParent(null);
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(trail);
		Collider[] array = Physics.OverlapSphere(rb.transform.position, collider.radius * base.transform.localScale.x * 1.2f, GameManager.Instance.whatIsPlayer);
		if (collision.gameObject.layer == LayerMask.NameToLayer("Player") || array.Length != 0)
		{
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(GetDamage(), 20f, (MyPlayer.Instance.transform.position - base.transform.position).normalized, ignoreShield: false, "Enemy", DcFlags.BypassEvade | DcFlags.BossDamage | DcFlags.FinalBossDamage);
			MyPlayer.Instance.inventory.statusEffects.BossPoisonPlayer(8f);
		}
	}

	private float GetDamage()
	{
		float baseAddition;
		float swarmAddition;
		float stageAddition;
		return (CombatScaling.GetDamageMultiplierAddition(out baseAddition, out swarmAddition, out stageAddition) + 1f) * 18f;
	}
}

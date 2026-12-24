using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class BossOrb : MonoBehaviour
{
	public Rigidbody rb;

	public SphereCollider collider;

	public GameObject explosion;

	public GameObject trail;

	public RandomSfx randomSfx;

	private Vector3 offset;

	private Enemy boss;

	private int iterationsBeforeExplode;

	private float overshootDistance;

	private float moveInterval;

	private float nextMoveTime;

	private float moveTimer;

	private float moveOverSeconds;

	private float maxMoveDistance;

	private Vector3 fromPosition;

	private Vector3 toPosition;

	private bool isFired;

	public float spinSpeed;

	private float currentAngle;

	private float moveDist;

	private Vector3 moveDirection;

	private float moveSpeed;

	private int numMoves;

	protected void Start()
	{
		trail.transform.SetParent(null);
	}

	public void Set(float startDelay, int currentPhase, Enemy ignoreCollisionEnemy, int numOrbs, int orbIndex)
	{
		boss = ignoreCollisionEnemy;
		if (ignoreCollisionEnemy != null)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), ignoreCollisionEnemy.collider, ignore: true);
		}
		nextMoveTime = MyTime.time + moveOverSeconds + 1.5f + (float)orbIndex * 0.5f;
		moveInterval = 1.5f - 0.1f * (float)currentPhase;
		overshootDistance = (float)currentPhase + 0.5f;
		maxMoveDistance = (float)(10 * currentPhase) + 30f;
		iterationsBeforeExplode = currentPhase + 6;
		if (numOrbs > 1)
		{
			float f = 360f / (float)numOrbs * (float)orbIndex * Mathf.Deg2Rad;
			offset = new Vector3(Mathf.Cos(f) * 15f, 0f, Mathf.Sin(f) * 15f);
			offset += Vector3.down * 20f;
		}
	}

	private void FixedUpdate()
	{
		if (isFired)
		{
			UpdateMoving();
			if (!(nextMoveTime > MyTime.time))
			{
				StartMoving();
			}
		}
		else
		{
			FloatMovement();
			if (MyTime.time > nextMoveTime)
			{
				isFired = true;
			}
		}
	}

	private void Update()
	{
		trail.transform.position = base.transform.position;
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

	private void UpdateMoving()
	{
		if (moveTimer >= 1f)
		{
			return;
		}
		float num = Easing.InOutQuad(moveTimer);
		moveTimer += MyTime.fixedDeltaTime / moveOverSeconds;
		if (moveTimer <= 0f || MyTime.fixedDeltaTime <= 0f)
		{
			return;
		}
		float num2 = (Easing.InOutQuad(moveTimer) - num) * moveDist;
		Vector3 vector = (toPosition - fromPosition).normalized;
		if (Physics.SphereCast(new Ray(rb.position, vector), collider.radius, out var _, num2, GameManager.Instance.whatIsGroundAndObjects))
		{
			vector = Vector3.up;
		}
		rb.velocity = vector * (num2 / MyTime.fixedDeltaTime);
		if (moveTimer >= 1f)
		{
			rb.velocity = Vector3.zero;
			if (numMoves >= iterationsBeforeExplode)
			{
				Explode();
			}
		}
	}

	private void StartMoving()
	{
		nextMoveTime = MyTime.time + moveInterval + moveOverSeconds;
		moveTimer = 0f;
		fromPosition = rb.position;
		toPosition = MyPlayer.Instance.transform.position;
		moveDist = Vector3.Distance(fromPosition, toPosition);
		if (moveDist > maxMoveDistance)
		{
			Vector3 normalized = (toPosition - fromPosition).normalized;
			toPosition = fromPosition + normalized * maxMoveDistance;
			moveDist = maxMoveDistance;
		}
		moveDist += overshootDistance;
		randomSfx.Play();
		numMoves++;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			MyPlayer.Instance.inventory.statusEffects.FreezePlayer(1f);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(GetDamage(), 20f, (MyPlayer.Instance.transform.position - base.transform.position).normalized, ignoreShield: false, "Enemy", DcFlags.BypassEvade | DcFlags.BossDamage | DcFlags.FinalBossDamage);
			Explode();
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
		return (CombatScaling.GetDamageMultiplierAddition(out var _, out var _, out var _) + 1f) * 18f;
	}

	public BossOrb()
	{
		overshootDistance = 1.5f;
		moveInterval = 1.5f;
		moveTimer = 1f;
		moveOverSeconds = 0.5f;
		maxMoveDistance = 30f;
		spinSpeed = 90f;
	}
}

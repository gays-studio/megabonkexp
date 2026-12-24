using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Actors.Enemies
{
	public class EnemyMovementRb : MonoBehaviour
	{
		public enum State
		{
			Normal = 0,
			Sucked = 1,
			Charmed = 2
		}

		public Enemy enemy;

		public Rigidbody rb;

		private float nextStepTime;

		private Vector3 offsetBias;

		private Vector3 desiredVelocity;

		private Quaternion desiredRotation;

		private float knockbackResetSpeed = 2.5f;

		private Vector3 knockbackVelocity;

		private float randomOffset;

		private float randomGroundedCheckOffset;

		public State state;

		private float flyingKnockupVel;

		private bool canRotate = true;

		private string ignoreTag = "Ignore";

		private bool isClimbing;

		private float nextClimbCheckTime;

		private float nextGroundedCheckTime;

		private float groundCheckInterval = 0.25f;

		private bool dashing;

		private float dashStopTime;

		private Vector3 dashDirection;

		private float dashSpeed;

		private bool isDashingWall;

		private HashSet<EDebuff> debuffs = new HashSet<EDebuff>();

		private Vector3 baseVelocity;

		private const float baseRotationSpeed = 10f;

		private float rotationSpeed = 10f;

		private Vector3 flyingOffset = Vector3.up * 1.6f;

		public float distanceToTarget;

		private bool isStationary;

		private float nextGetSpeedTime;

		private float getSpeedCooldown = 2f;

		private float storedSpeed;

		private static float knockbackConstant = 10f;

		private const float maxKnockback = 5f;

		private const float maxBossKnockback = 2.25f;

		private float maxKnockbackVelSqrBoss = 10.125f;

		private bool isBoss;

		private float knockbackResistance;

		private float lastFoundKnockbackResTime;

		private Transform suckTarget;

		private float totalSuckTime;

		private float totalSuckTimeMax = 15f;

		private float nextCheckDamageTime;

		public bool grounded { get; private set; } = true;

		private void Awake()
		{
			MyTime.A_TimeScaleChange += TimescaleVelocity;
		}

		private void OnDestroy()
		{
			MyTime.A_TimeScaleChange -= TimescaleVelocity;
		}

		public void Init()
		{
			nextGetSpeedTime = 0f;
			grounded = true;
			state = State.Normal;
			totalSuckTime = 0f;
			if (enemy.IsImportantEnemy())
			{
				offsetBias = Vector3.zero;
			}
			else
			{
				offsetBias = VectorExtensions.XZVector(Random.insideUnitSphere).normalized * Random.Range(0.5f, 1f);
			}
			knockbackVelocity = Vector3.zero;
			rb.useGravity = !enemy.enemyData.isFlying;
			randomOffset = Random.Range(0f, 1f);
			randomGroundedCheckOffset = Random.Range(0f, 0.35f);
			nextGroundedCheckTime = MyTime.time + randomGroundedCheckOffset;
			distanceToTarget = 100f;
			dashing = false;
			debuffs.Clear();
			isBoss = enemy.IsBoss();
			maxKnockbackVelSqrBoss = enemy.GetSpeed() * enemy.GetSpeed() + 5.0625f;
			totalSuckTimeMax = enemy.enemyData.maxSuckTime;
		}

		public void MyFixedUpdate()
		{
			if (state == State.Sucked)
			{
				totalSuckTime += MyTime.fixedDeltaTime;
				if (totalSuckTime > totalSuckTimeMax)
				{
					state = State.Normal;
				}
			}
			if (!enemy.CanMove())
			{
				return;
			}
			if (CanFindNextPosition())
			{
				FindNextPosition();
			}
			Vector3 velocity = rb.velocity;
			float y;
			if (enemy.enemyData.isFlying)
			{
				y = desiredVelocity.y;
				if (flyingKnockupVel > 0f)
				{
					y += flyingKnockupVel;
					flyingKnockupVel += Physics.gravity.y * MyTime.fixedDeltaTime;
				}
				float num = TryClimbWall();
				if (isClimbing)
				{
					y = num;
				}
			}
			else
			{
				y = velocity.y;
				float num2 = TryClimbWall();
				if (isClimbing)
				{
					y = num2;
				}
			}
			CheckGrounded();
			if (knockbackVelocity != Vector3.zero)
			{
				knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, MyTime.fixedDeltaTime * knockbackResetSpeed);
				if (knockbackVelocity.sqrMagnitude <= 1f)
				{
					knockbackVelocity = Vector3.zero;
				}
			}
			rb.velocity = new Vector3(desiredVelocity.x + knockbackVelocity.x, y, desiredVelocity.z + knockbackVelocity.z);
			if ((state == State.Normal || state == State.Charmed) && canRotate && Mathf.Abs(desiredRotation.eulerAngles.y - rb.rotation.eulerAngles.y) > 8f)
			{
				rb.MoveRotation(Quaternion.Lerp(rb.rotation, desiredRotation, Time.deltaTime * rotationSpeed));
			}
		}

		private float TryClimbWall()
		{
			if (!isClimbing)
			{
				if (MyTime.time < nextClimbCheckTime)
				{
					return 0f;
				}
				nextClimbCheckTime = MyTime.time + 1f + randomOffset;
			}
			if (enemy.IsImportantEnemy())
			{
				float num = enemy.collider.radius * 0.75f;
				Vector3 origin = enemy.GetBottomPosition() + Vector3.up * (num + 0.1f);
				Vector3 direction = VectorExtensions.XZVector(GetTargetPosition() - enemy.GetCenterPosition());
				if (Physics.SphereCast(origin, num, direction, out var hitInfo, enemy.collider.radius + 1f, GameManager.Instance.whatIsGround) && !hitInfo.collider.gameObject.CompareTag(ignoreTag))
				{
					isClimbing = true;
					return 8f;
				}
				isClimbing = false;
				return 0f;
			}
			Vector3 origin2 = enemy.GetBottomPosition() + Vector3.up * 0.1f;
			Vector3 direction2 = VectorExtensions.XZVector(GetTargetPosition() - enemy.GetCenterPosition());
			if (Physics.Raycast(origin2, direction2, out var hitInfo2, enemy.collider.radius + 1f, GameManager.Instance.whatIsGroundAndObjects) && !hitInfo2.collider.gameObject.CompareTag(ignoreTag))
			{
				isClimbing = true;
				return 8f;
			}
			isClimbing = false;
			return 0f;
		}

		private void CheckGrounded()
		{
			if (MyTime.time < nextGroundedCheckTime)
			{
				return;
			}
			if (enemy.enemyData.isFlying)
			{
				grounded = false;
				return;
			}
			nextGroundedCheckTime = MyTime.time + randomGroundedCheckOffset + groundCheckInterval;
			if (Physics.Raycast(enemy.GetGroundCheckPosition(), Vector3.down, 1.5f, GameManager.Instance.whatIsGroundAndObjects))
			{
				grounded = true;
			}
			else
			{
				grounded = false;
			}
		}

		private Vector3 GetTargetPosition()
		{
			if (state == State.Sucked)
			{
				return suckTarget.position;
			}
			if (enemy.IsRunningFromPlayer())
			{
				Vector3 vector = base.transform.position - enemy.target.position;
				return base.transform.position + vector;
			}
			if (enemy.state == EEnemyState.FollowTarget)
			{
				return enemy.followTarget.position;
			}
			return enemy.target.position;
		}

		public void DashStart(Vector3 dir, float dashTime, float dashSpeed)
		{
			rb.isKinematic = false;
			this.dashSpeed = dashSpeed;
			dashDirection = VectorExtensions.XZVector(dir).normalized;
			dashing = true;
			dashStopTime = MyTime.time + dashTime;
			rb.MoveRotation(Quaternion.LookRotation(dir));
			isDashingWall = false;
		}

		public void SetDashDirection(Vector3 dir)
		{
			rb.MoveRotation(Quaternion.LookRotation(dir));
		}

		private void Dashing()
		{
			Vector3 velocity = rb.velocity;
			float num = enemy.collider.radius * 0.75f;
			Vector3 origin = enemy.GetBottomPosition() + Vector3.up * (num + 0.1f);
			Vector3 normalized = VectorExtensions.XZVector(GetTargetPosition() - enemy.GetCenterPosition()).normalized;
			float y;
			if (Physics.SphereCast(new Ray(origin, normalized), num, enemy.collider.radius + 1f, GameManager.Instance.whatIsGround))
			{
				isDashingWall = true;
				y = 15f;
			}
			else
			{
				y = (isDashingWall ? 10f : velocity.y);
				isDashingWall = false;
				if (Physics.Raycast(new Ray(base.transform.position, Vector3.down.normalized), out var hitInfo, 1000f, GameManager.Instance.whatIsGround))
				{
					dashDirection = Vector3.ProjectOnPlane(dashDirection, hitInfo.normal).normalized;
				}
			}
			rb.velocity = new Vector3(dashDirection.x * dashSpeed, y, dashDirection.z * dashSpeed);
		}

		public void StopDash()
		{
			dashing = false;
		}

		public void StopMovement()
		{
			rb.isKinematic = true;
		}

		public void StartMovement()
		{
			rb.isKinematic = false;
		}

		private void SetVelocity(Vector3 vel)
		{
			if (enemy.debuffs.ContainsKey(EDebuff.Stun))
			{
				desiredVelocity = Vector3.zero;
			}
			else if (enemy.debuffs.ContainsKey(EDebuff.Freeze))
			{
				desiredVelocity = vel * DebuffIce.slowMultiplier;
			}
			else
			{
				desiredVelocity = vel;
			}
			baseVelocity = desiredVelocity;
			TimescaleVelocity();
		}

		private void TimescaleVelocity()
		{
			desiredVelocity = baseVelocity * MyTime.timeScale;
			rotationSpeed = 10f * MyTime.timeScale;
		}

		public void FindNextPosition()
		{
			distanceToTarget = Vector3.Distance(GetTargetPosition(), base.transform.position);
			nextStepTime = GetNextStepTime(distanceToTarget);
			groundCheckInterval = GetNextGroundCheckOffset(distanceToTarget);
			float num = ((distanceToTarget < 20f) ? 0f : Mathf.Min(distanceToTarget * 0.4f, 50f));
			Vector3 vector = GetTargetPosition() + offsetBias * num;
			Vector3 normalized;
			if (enemy.enemyData.isFlying)
			{
				vector += flyingOffset;
				normalized = (vector + Vector3.up - rb.position).normalized;
			}
			else
			{
				normalized = VectorExtensions.XZVector(vector - rb.position).normalized;
			}
			SetVelocity(normalized * GetSpeed());
			Vector3 vector2 = VectorExtensions.XZVector(vector - enemy.GetCenterPosition());
			if (vector2 != Vector3.zero)
			{
				desiredRotation = Quaternion.LookRotation(vector2);
			}
			else
			{
				desiredRotation = Quaternion.identity;
			}
			canRotate = !enemy.debuffs.ContainsKey(EDebuff.Stun);
		}

		public void SetDesiredRotation(Vector3 targetPos)
		{
			Vector3 forward = VectorExtensions.XZVector(targetPos - enemy.GetCenterPosition());
			desiredRotation = Quaternion.LookRotation(forward);
			rb.MoveRotation(desiredRotation);
		}

		private float GetSpeed()
		{
			if (MyTime.time < nextGetSpeedTime)
			{
				if (state == State.Sucked)
				{
					return Mathf.Min(storedSpeed, 20f);
				}
				return storedSpeed;
			}
			nextGetSpeedTime = MyTime.time + getSpeedCooldown;
			storedSpeed = enemy.GetSpeed();
			if (state == State.Sucked)
			{
				return Mathf.Min(storedSpeed, 20f);
			}
			return storedSpeed;
		}

		public void MyUpdate()
		{
		}

		public void Pause(bool isPaused)
		{
			rb.constraints = (isPaused ? RigidbodyConstraints.FreezeAll : RigidbodyConstraints.FreezeRotation);
		}

		public void KnockUp(float knockbackForce)
		{
			if (rb.isKinematic || enemy.enemyData.nukeProtection)
			{
				return;
			}
			float num = knockbackForce + 1f - EnemyStats.GetKnockbackResistance(enemy) * 0.5f;
			if (!(num < 0f) && (num > 10f || num > 0f))
			{
				float num2 = Mathf.Min(20f, knockbackForce * knockbackConstant * 0.5f);
				if (enemy.enemyData.isFlying)
				{
					flyingKnockupVel = num2;
				}
				else if (!rb.isKinematic)
				{
					rb.velocity = new Vector3(rb.velocity.x, num2, rb.velocity.z);
				}
			}
		}

		public void Knockback(DamageContainer dc)
		{
			if (!rb.isKinematic && dc.knockback > 0f)
			{
				Knockback(dc.direction, dc.knockback);
			}
		}

		public void Knockback(Vector3 dir, float knockback)
		{
			float num = knockback + 1f;
			if (num <= 0f)
			{
				return;
			}
			if (MyTime.time > lastFoundKnockbackResTime)
			{
				lastFoundKnockbackResTime = MyTime.fixedDeltaTime;
				knockbackResistance = EnemyStats.GetKnockbackResistance(enemy);
			}
			float num2 = num - knockbackResistance;
			if (num2 < 0f)
			{
				return;
			}
			float num3 = Mathf.Min(isBoss ? 2.25f : 5f, num2);
			if (!(num3 <= 0f) && (!isBoss || !(knockbackVelocity.sqrMagnitude > maxKnockbackVelSqrBoss)))
			{
				knockbackVelocity += dir.normalized * num3 * knockbackConstant;
			}
		}

		public void Suck(Transform target)
		{
			if (state != State.Sucked && totalSuckTime < totalSuckTimeMax)
			{
				suckTarget = target;
				state = State.Sucked;
				FindNextPosition();
			}
		}

		public void StopSuck()
		{
			state = State.Normal;
		}

		private bool CanFindNextPosition()
		{
			return MyTime.time >= nextStepTime;
		}

		private float GetNextStepTime(float distanceToTarget)
		{
			if (distanceToTarget < 20f || MyTime.finalSwarmTimer > 60f)
			{
				return MyTime.time;
			}
			if (distanceToTarget < 40f)
			{
				return MyTime.time + 0.2f;
			}
			if (distanceToTarget < 80f)
			{
				return MyTime.time + 0.5f;
			}
			if (distanceToTarget < 150f)
			{
				return MyTime.time + 1f;
			}
			if (distanceToTarget < 300f)
			{
				return MyTime.time + 3f;
			}
			return MyTime.time + 5f;
		}

		private float GetNextGroundCheckOffset(float distanceToTarget)
		{
			if (distanceToTarget < 20f)
			{
				return 0.5f;
			}
			if (distanceToTarget < 40f)
			{
				return 0.8f;
			}
			if (distanceToTarget < 80f)
			{
				return 1.5f;
			}
			if (distanceToTarget < 150f)
			{
				return 2.5f;
			}
			if (distanceToTarget < 300f)
			{
				return 4f;
			}
			return MyTime.time + 5f;
		}
	}
}

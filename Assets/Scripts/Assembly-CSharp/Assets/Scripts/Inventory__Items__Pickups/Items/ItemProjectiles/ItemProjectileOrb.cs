using System;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles
{
	public class ItemProjectileOrb : ItemProjectile
	{
		private float startTime;

		private float hoverTime;

		private float offsetTime;

		private float spinSpeed;

		private float currentAngle;

		private float moveTimer;

		private Vector3 offset;

		private Transform orbitTarget;

		private Vector3 defaultScale;

		private bool fired;

		public GameObject fireSfx;

		private Vector3 movementDirection;

		protected override void Init()
		{
			fireSfx.SetActive(false);
			if (defaultScale == Vector3.zero)
			{
				defaultScale = base.transform.localScale;
			}
			currentAngle = 0f;
			moveTimer = 0f;
			fired = false;
			orbitTarget = MyPlayer.Instance.transform;
			float f = (float)projectileIndex * (360f / (float)projectilesCount) * ((float)Math.PI / 180f);
			offset = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * 4f;
			offset += Vector3.up * 1.5f;
			offsetTime = (float)projectileIndex * (Mathf.Min(0.2f * (float)projectilesCount, 1.5f) / (float)projectilesCount);
			expirationTime = spawnedAtTime + startTime + hoverTime + offsetTime + 2.5f;
		}

		private void FireOrb()
		{
			fired = true;
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, 70f, projectileIndex, useVision: false, null);
			if ((UnityEngine.Object)enemy != (UnityEngine.Object)null)
			{
				movementDirection = (enemy.GetCenterPosition() - base.transform.position).normalized;
			}
			else
			{
				movementDirection = Vector3.Cross(Vector3.up, (base.transform.position - orbitTarget.position).normalized).normalized;
				if (spinSpeed < 0f)
				{
					movementDirection = -movementDirection;
				}
			}
			fireSfx.SetActive(true);
		}

		protected override void Step()
		{
			if (MyTime.time >= spawnedAtTime + startTime + hoverTime + offsetTime)
			{
				if (!fired)
				{
					FireOrb();
				}
				StepAttackMovement();
			}
			else
			{
				StepHoverMovement();
			}
		}

		protected override Vector3 GetMovementDirection()
		{
			return movementDirection;
		}

		protected void StepHoverMovement()
		{
			float num = MyTime.time - spawnedAtTime;
			currentAngle += spinSpeed * MyTime.fixedDeltaTime;
			Vector3 vector = Quaternion.Euler(0f, currentAngle, 0f) * offset;
			if (num < startTime)
			{
				float num2 = Easing.OutBack(Mathf.Clamp01(num / startTime));
				if ((UnityEngine.Object)orbitTarget != (UnityEngine.Object)null)
				{
					base.transform.position = orbitTarget.position + vector * num2;
					base.transform.localScale = defaultScale * num2;
				}
			}
			else if ((UnityEngine.Object)orbitTarget != (UnityEngine.Object)null)
			{
				base.transform.position = orbitTarget.position + vector;
				base.transform.localScale = defaultScale;
			}
		}

		protected override void ProjectileDone()
		{
			base.ProjectileDone();
			if ((UnityEngine.Object)fireSfx != (UnityEngine.Object)null)
			{
				fireSfx.SetActive(false);
			}
		}

		public ItemProjectileOrb()
		{
			startTime = 0.5f;
			hoverTime = 0.5f;
			spinSpeed = 90f;
			defaultScale = Vector3.zero;
			movementDirection = Vector3.zero;
		}
	}
}

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou
{
	public class AbilityDash : ActiveAbility
	{
		private float dashDuration;

		private float dashOverAtTime;

		private bool isDashing;

		private Vector3 dashDir;

		private Vector3 preDashVel;

		private float dashSpeed;

		private float dashSpeedToUse;

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void UseImplementation()
		{
			isDashing = true;
			dashOverAtTime = MyTime.time + dashDuration;
			MyPlayer.Instance.playerMovement.isDashing = true;
			MyPlayer.Instance.playerMovement.GetRb().useGravity = false;
			dashDir = MyPlayer.Instance.playerMovement.GetWishDir();
			if (MyPlayer.Instance.playerMovement.IsTouchingGround())
			{
				dashDir = Vector3.ProjectOnPlane(dashDir, MyPlayer.Instance.playerMovement.GetNormal()).normalized;
			}
			preDashVel = MyPlayer.Instance.playerMovement.GetVelocity();
			preDashVel.y = 0f;
			dashSpeedToUse = dashSpeed;
			if (preDashVel.magnitude > dashSpeed)
			{
				dashSpeedToUse = preDashVel.magnitude + dashSpeed * 0.5f;
			}
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), true);
		}

		private void DashFinished()
		{
			isDashing = false;
			MyPlayer.Instance.playerMovement.isDashing = false;
			MyPlayer.Instance.playerMovement.GetRb().useGravity = false;
			MyPlayer.Instance.playerMovement.GetRb().velocity = dashDir * preDashVel.magnitude;
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), false);
		}

		public override void Tick()
		{
			if (isDashing)
			{
				MyPlayer.Instance.playerMovement.GetRb().velocity = dashDir * dashSpeedToUse;
				if (isDashing && MyTime.time >= dashOverAtTime)
				{
					DashFinished();
				}
			}
		}

		public override float GetCooldown()
		{
			return 1.5f;
		}

		public AbilityDash()
		{
			dashDuration = 0.2f;
			dashSpeed = 40f;
		}
	}
}

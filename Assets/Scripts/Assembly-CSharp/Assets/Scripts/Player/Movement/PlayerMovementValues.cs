using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Player.Movement
{
	public class PlayerMovementValues
	{
		private const float defaultMoveSpeed = 2700f;

		private const float defaultSwimSpeed = 10f;

		public const float defaultMaxSpeed = 10f;

		private const float defaultSlideForce = 200f;

		private const float defaultAirDeceleration = 0.003f;

		private const float defaultExtraGravity = 11f;

		private bool inited;

		private ECharacter currentCharacter;

		private float counterMovement;

		public float moveSpeed { get; private set; }

		public float maxRunSpeed { get; private set; }

		public float airDeceleration { get; private set; }

		public float slideForce { get; private set; } = 200f;

		public float extraGravity { get; private set; } = 11f;

		public float swimSpeed { get; private set; } = 10f;

		private void Init(Rigidbody rb)
		{
			slideForce *= rb.mass;
			inited = true;
		}

		public void CreateMovement(Rigidbody rb, ECharacter character)
		{
			if (!inited)
			{
				Init(rb);
			}
			else if (currentCharacter == character)
			{
				return;
			}
			currentCharacter = character;
			moveSpeed = 2700f * rb.mass * GetMoveSpeedMultiplier(character);
			slideForce = 200f * rb.mass;
			maxRunSpeed = 10f;
			airDeceleration = 0.003f;
			counterMovement = GetCounterMovementMultiplier(character);
			swimSpeed = 10f * rb.mass;
			extraGravity = GetGravity(rb, character);
		}

		private static float GetCounterMovementMultiplier(ECharacter character)
		{
			if (character == ECharacter.Calcium)
			{
				return 0.2f;
			}
			if (character == ECharacter.TonyMcZoom)
			{
				return 0.15f;
			}
			return 1f;
		}

		private static float GetMoveSpeedMultiplier(ECharacter character)
		{
			return 1f;
		}

		public float GetCounterMovementMultiplier(FrictionModifier.EFrictionSurface surface)
		{
			if (surface == FrictionModifier.EFrictionSurface.Normal)
			{
				return counterMovement;
			}
			if (surface == FrictionModifier.EFrictionSurface.Ice)
			{
				return counterMovement * 0.75f;
			}
			return counterMovement;
		}

		public static float GetSlowdownMultiplier(FrictionModifier.EFrictionSurface surface, ECharacter character)
		{
			if (character == ECharacter.Calcium)
			{
				return 0.06f;
			}
			if (character == ECharacter.TonyMcZoom)
			{
				return 0f;
			}
			if (surface == FrictionModifier.EFrictionSurface.Normal)
			{
				return 1f;
			}
			if (surface == FrictionModifier.EFrictionSurface.Ice)
			{
				return 0.4f;
			}
			return 1f;
		}

		public float GetMoveSpeed(FrictionModifier.EFrictionSurface surface, bool grounded)
		{
			float num = Mathf.Clamp((PlayerStats.GetStat(EStat.MoveSpeedMultiplier) - 1.5f) * 0.25f + 1f, 1f, 4f);
			float num2 = moveSpeed;
			if (surface == FrictionModifier.EFrictionSurface.Ice)
			{
				num2 *= 0.4f;
			}
			return num2 * num;
		}

		public float GetGravity(Rigidbody rb, ECharacter character)
		{
			if (character == ECharacter.Vlad)
			{
				return 0f;
			}
			if (character == ECharacter.Spaceman)
			{
				return -11f * rb.mass * 0.75f;
			}
			return 11f * rb.mass;
		}

		public float GetMaxSpeed()
		{
			return maxRunSpeed * PlayerStats.GetStat(EStat.MoveSpeedMultiplier);
		}

		public float GetMaxSpeedNoMultiplier()
		{
			return maxRunSpeed;
		}
	}
}

using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCactus : ItemBase
	{
		private float damagePerAmount = 5f;

		private int numProjectilesPerAmount = 2;

		private float damage;

		private int numProjectiles;

		public static string damageSource;

		private List<Vector3> projectileDirections = new List<Vector3>();

		protected static readonly RaycastHit[] raycastBuffer;

		protected override void OnInitOrAmountChanged()
		{
			damage = (float)amount * damagePerAmount;
			numProjectiles = 1 + numProjectilesPerAmount * amount;
		}

		public override void Init()
		{
			PlayerHealth.A_TakeDamage += OnTakeDamage;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage -= OnTakeDamage;
		}

		private void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShieldDamage)
		{
			float num = damage + PlayerStats.GetStat(EStat.Thorns);
			GameObject gameObject = PoolManager.Instance.cactusPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = MyPlayer.Instance.transform.position;
				gameObject.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
				ParticleSystem.EmissionModule emission = gameObject.GetComponent<ParticleSystem>().emission;
				int num2 = Mathf.Clamp(numProjectiles, 3, 40);
				ParticleSystem.Burst burst = emission.GetBurst(0);
				burst.count = (float)num2;
				emission.SetBurst(0, burst);
			}
			projectileDirections.Clear();
			Transform transform = MyPlayer.Instance.playerRenderer.transform;
			Vector3 forward = transform.forward;
			Vector3 up = transform.up;
			int num3 = Mathf.Clamp(numProjectiles, 2, 50);
			float num4 = 360f / (float)num3;
			for (int i = 0; i < num3; i++)
			{
				Vector3 item = Quaternion.AngleAxis((float)i * num4, up) * forward;
				projectileDirections.Add(item);
			}
			foreach (Vector3 projectileDirection in projectileDirections)
			{
				int num5 = Physics.SphereCastNonAlloc(MyPlayer.Instance.transform.position, 0.5f, projectileDirection, raycastBuffer, 15f, GameManager.Instance.whatIsEnemy);
				for (int j = 0; j < num5; j++)
				{
					RaycastHit raycastHit = raycastBuffer[j];
					if (EnemyManager.Instance.GetEnemy(raycastHit.collider, out var enemy))
					{
						DamageContainer damageContainer = WeaponUtility.GetDamageContainer(null, num, 0.5f, damageSource, projectileDirection, enemy);
						enemy.DamageFromPlayerOther(damageContainer);
						EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, true, damageSource, null, true);
					}
				}
			}
		}

		public ItemCactus(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"stat1",
					EnumUtility.EnumToReadable(EStat.Thorns) ?? ""
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}

		static ItemCactus()
		{
			damageSource = EItem.Cactus.ToString();
			raycastBuffer = new RaycastHit[1];
		}
	}
}

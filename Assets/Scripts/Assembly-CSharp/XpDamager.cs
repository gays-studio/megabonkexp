using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

public class XpDamager : MonoBehaviour
{
	public Pickup pickup;

	private bool isEnabled;

	private float damage;

	private float radius = 0.4f;

	private Vector3 dir;

	private static readonly RaycastHit[] _hits = new RaycastHit[EnemyManager.maxNumEnemiesPooled];

	private Vector3 lastPos;

	private Dictionary<Collider, float> enemyHitCooldowns = new Dictionary<Collider, float>(256);

	private float hitCooldown = 0.2f;

	private static string damageSource = EItem.ShatteredWisdom.ToString();

	private static DamageContainer reuseDc = new DamageContainer(1f, damageSource);

	private void OnEnable()
	{
		isEnabled = MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.ShatteredWisdom);
		OnValueUpdated(0);
	}

	private void Awake()
	{
		pickup.A_ValueUpdated += OnValueUpdated;
	}

	private void OnDestroy()
	{
		pickup.A_ValueUpdated -= OnValueUpdated;
	}

	private void OnValueUpdated(int value)
	{
		damage = (float)pickup.GetValue() * ItemShatteredWisdom.GetDamage();
	}

	private void FixedUpdate()
	{
		if (isEnabled)
		{
			StepMovement();
		}
	}

	protected virtual void StepMovement()
	{
		dir = base.transform.position - lastPos;
		int num = Physics.SphereCastNonAlloc(new Ray(base.transform.position, dir.normalized), radius, _hits, dir.magnitude, GameManager.Instance.whatIsEnemy);
		for (int i = 0; i < num; i++)
		{
			HitEnemy(_hits[i].collider);
		}
		lastPos = base.transform.position;
	}

	private void HitEnemy(Collider collider)
	{
		if ((!enemyHitCooldowns.TryGetValue(collider, out var value) || !(MyTime.time - value < hitCooldown)) && EnemyManager.Instance.GetEnemy(collider, out var enemy) && !enemy.IsDead())
		{
			enemyHitCooldowns[collider] = MyTime.time;
			reuseDc = WeaponUtility.GetDamageContainer(reuseDc, damage, ItemShatteredWisdom.procCoefficient, damageSource, dir, enemy);
			enemy.DamageFromPlayerOther(reuseDc);
			EffectManager.Instance.EnemyHitEffect(base.transform.position, dir, enemy, EWeapon.None, null, useSfx: true);
		}
	}
}

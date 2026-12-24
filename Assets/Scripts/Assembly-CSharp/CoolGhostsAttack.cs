using System.Collections.Generic;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

public class CoolGhostsAttack : ConstantAttack
{
	public GameObject projectilePrefab;

	private List<GameObject> projectiles;

	private int maxProjectiles = 50;

	private List<float> angles = new List<float>();

	private float radius = 5f;

	protected override void Init()
	{
		RefreshProjectiles();
	}

	private void RefreshProjectiles()
	{
		if (projectiles == null)
		{
			projectiles = new List<GameObject>();
		}
		int num = Mathf.Clamp(WeaponUtility.GetAttackQuantity(weaponBase), 1, maxProjectiles);
		if (projectiles.Count > num)
		{
			for (int i = projectiles.Count; i > num; i++)
			{
				RemoveProjectile(projectiles[i]);
			}
		}
		else if (projectiles.Count < num)
		{
			for (int j = projectiles.Count; j < num; j++)
			{
				projectiles.Add(GetNewProjectile());
			}
		}
	}

	private void FixedUpdate()
	{
		if (projectiles == null || projectiles.Count == 0)
		{
			return;
		}
		EnsureAngles(projectiles.Count);
		for (int i = 0; i < projectiles.Count; i++)
		{
			if (!(projectiles[i] == null))
			{
				Vector3 vector = Quaternion.Euler(0f, angles[i], 0f) * Vector3.forward;
				projectiles[i].transform.position = base.transform.position + vector * radius;
			}
		}
	}

	private void EnsureAngles(int count)
	{
		if (angles.Count >= count)
		{
			return;
		}
		if (angles.Count == 0 && count > 0)
		{
			angles.Add(0f);
			if (count >= 2)
			{
				angles.Add(180f);
			}
		}
		while (angles.Count < count)
		{
			angles.Sort();
			float num = -1f;
			int num2 = -1;
			for (int i = 0; i < angles.Count; i++)
			{
				float num3 = angles[i];
				float num4 = ((i + 1 < angles.Count) ? angles[i + 1] : (angles[0] + 360f)) - num3;
				if (num4 > num)
				{
					num = num4;
					num2 = i;
				}
			}
			float num5 = angles[num2];
			float num6 = ((num2 + 1 < angles.Count) ? angles[num2 + 1] : (angles[0] + 360f)) - num5;
			float item = Mathf.Repeat(num5 + num6 * 0.5f, 360f);
			angles.Add(item);
			angles.Sort();
		}
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		if (stat == EStat.Projectiles && weaponBase.weaponData.eWeapon == weapon)
		{
			RefreshProjectiles();
		}
	}

	protected override void OnStatUpdate(EStat stat)
	{
		if (stat == EStat.Projectiles)
		{
			RefreshProjectiles();
		}
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	public GameObject GetNewProjectile()
	{
		return UnityEngine.Object.Instantiate(projectilePrefab, projectilePrefab.transform.parent);
	}

	public void RemoveProjectile(GameObject projectile)
	{
		UnityEngine.Object.Destroy(projectile);
	}
}

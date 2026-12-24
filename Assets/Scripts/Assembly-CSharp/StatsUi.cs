using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using UnityEngine;

public class StatsUi : MonoBehaviour
{
	public Transform rootTransformToRefresh;

	public GameObject entryPrefab;

	public GameObject spacerPrefab;

	private List<StatEntry> entries;

	private int[] spacers = new int[4] { 7, 13, 19, 23 };

	private List<EStat> statsToShow = new List<EStat>
	{
		EStat.MaxHealth,
		EStat.HealthRegen,
		EStat.Overheal,
		EStat.Shield,
		EStat.Armor,
		EStat.Evasion,
		EStat.Lifesteal,
		EStat.Thorns,
		EStat.DamageMultiplier,
		EStat.CritChance,
		EStat.CritDamage,
		EStat.AttackSpeed,
		EStat.Projectiles,
		EStat.ProjectileBounces,
		EStat.SizeMultiplier,
		EStat.ProjectileSpeedMultiplier,
		EStat.DurationMultiplier,
		EStat.EliteDamageMultiplier,
		EStat.KnockbackMultiplier,
		EStat.MoveSpeedMultiplier,
		EStat.ExtraJumps,
		EStat.JumpHeight,
		EStat.Luck,
		EStat.Difficulty,
		EStat.PickupRange,
		EStat.XpIncreaseMultiplier,
		EStat.GoldIncreaseMultiplier,
		EStat.SilverIncreaseMultiplier,
		EStat.EliteSpawnIncrease,
		EStat.PowerupBoostMultiplier,
		EStat.PowerupChance
	};

	private void Awake()
	{
		PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Combine(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
	}

	private void OnDestroy()
	{
		PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Remove(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void OnStatUpdate(EStat stat)
	{
		if (base.gameObject.activeInHierarchy)
		{
			Refresh();
		}
	}

	private void TryInit()
	{
		if (entries != null)
		{
			return;
		}
		entries = new List<StatEntry>();
		int num = 0;
		int num2 = 0;
		foreach (EStat item in statsToShow)
		{
			_ = item;
			StatEntry component = UnityEngine.Object.Instantiate(entryPrefab, entryPrefab.transform.parent).GetComponent<StatEntry>();
			entries.Add(component);
			if (num < spacers.Length && num2 >= spacers[num])
			{
				UnityEngine.Object.Instantiate(spacerPrefab, entryPrefab.transform.parent);
				num++;
			}
			num2++;
		}
		entryPrefab.SetActive(false);
		spacerPrefab.SetActive(false);
	}

	private void Refresh()
	{
		TryInit();
		for (int i = 0; i < statsToShow.Count; i++)
		{
			entries[i].Set(statsToShow[i]);
		}
		StartCoroutine(DelayedRebuild());
	}

	private IEnumerator DelayedRebuild()
	{
		yield return null;
		if (rootTransformToRefresh != null)
		{
			UiUtility.RebuildUi(rootTransformToRefresh);
		}
	}

	public static string FormatStat(EStat stat, float value)
	{
		switch (stat)
		{
		case EStat.Armor:
		case EStat.Evasion:
		case EStat.AttackSpeed:
		case EStat.Lifesteal:
		case EStat.CritChance:
		case EStat.FallDamageReduction:
		case EStat.Luck:
		case EStat.Difficulty:
			return $"{value * 100f:N0}%";
		case EStat.SizeMultiplier:
		case EStat.DurationMultiplier:
		case EStat.ProjectileSpeedMultiplier:
		case EStat.DamageMultiplier:
		case EStat.EliteDamageMultiplier:
		case EStat.KnockbackMultiplier:
		case EStat.GoldIncreaseMultiplier:
		case EStat.EliteSpawnIncrease:
		case EStat.PowerupBoostMultiplier:
		case EStat.PowerupChance:
		case EStat.SilverIncreaseMultiplier:
			return $"{value:N1}x";
		case EStat.CritDamage:
			return $"{value * 2f:N1}x";
		case EStat.MoveSpeedMultiplier:
			return $"{value:N2}x";
		case EStat.XpIncreaseMultiplier:
			return $"{Mathf.Min(value, 10f):N1}x";
		default:
			return $"{value:N0}";
		}
	}
}

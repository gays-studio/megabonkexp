using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.UI.Localization;
using UnityEngine;
using Utility;

public class InteractableShrineChallenge : BaseInteractable
{
	public GameObject minimapIcon;

	public GameObject alertIcon;

	private bool done;

	public GameObject fx;

	private HashSet<Enemy> enemies;

	public static Action A_Completed;

	private bool hasGivenReward;

	public static string debugName = "Challenges";

	private void Awake()
	{
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(EnemyDied));
	}

	private new void OnDestroy()
	{
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(EnemyDied));
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		ChallengeSummoner challengeSummoner = new ChallengeSummoner(0, new List<EEnemy>());
		bool onlyElites = UnityEngine.Random.Range(0f, 1f) < 0.5f;
		enemies = new HashSet<Enemy>();
		Vector3 position = base.transform.position;
		Vector3 normalized = VectorExtensions.XZVector(base.transform.position - MyPlayer.Instance.transform.position).normalized;
		Vector3 vector = base.transform.position + normalized * 10f + Vector3.up * 100f;
		Vector3 vector2 = RaycastUtility.RayToGround(vector, 9999f);
		if (vector2 != vector)
		{
			position = vector2;
		}
		foreach (Enemy item in challengeSummoner.SpawnEnemies(onlyElites, position))
		{
			enemies.Add(item);
		}
		foreach (Enemy enemy in enemies)
		{
			enemy.MakeChallenge();
		}
		fx.SetActive(value: true);
		UnityEngine.Object.Destroy(minimapIcon);
		UnityEngine.Object.Destroy(alertIcon);
		base.OnDestroy();
		return true;
	}

	public override bool CanInteract()
	{
		return !done;
	}

	private void EnemyDied(Enemy enemy)
	{
		if (!done || hasGivenReward)
		{
			return;
		}
		if (enemies.Contains(enemy))
		{
			enemies.Remove(enemy);
		}
		if (enemies.Count <= 0)
		{
			hasGivenReward = true;
			EffectManager.Instance.SpawnChest(EffectManager.Instance.openChestNormal, enemy.GetCenterPosition());
			UnityEngine.Object.Destroy(this);
			A_Completed?.Invoke();
		}
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_CHALLENGE");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		return debugName;
	}
}

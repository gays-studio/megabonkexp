using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableGravestone : BaseInteractable
{
	public LocalizedString localizationName;

	private bool done;

	public GameObject fx;

	public EffectStat[] statEffects;

	private static int numInteractions;

	public static string debugName;

	private void Awake()
	{
		numInteractions = 0;
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		base.gameObject.SetActive(false);
		fx.SetActive(true);
		fx.transform.SetParent(null);
		EffectStat[] array = statEffects;
		foreach (EffectStat effectStat in array)
		{
			effectStat.ApplyEffect();
			string effectName = effectStat.GetEffectName();
			string effectNumber = effectStat.GetEffectNumber();
			if (!string.IsNullOrEmpty(effectNumber) && !string.IsNullOrEmpty(effectName))
			{
				UiManager.Instance.scoreUi.AddScore(effectName, effectNumber);
			}
		}
		EEnemy eEnemy;
		switch (numInteractions)
		{
		case 0:
			eEnemy = EEnemy.Ghost;
			break;
		case 1:
			eEnemy = EEnemy.GreaterGhost;
			break;
		case 2:
			eEnemy = EEnemy.GhostPurple;
			break;
		default:
			eEnemy = EEnemy.GhostRed;
			break;
		}
		EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
		EnemyManager.Instance.SpawnEnemy(enemyData, base.transform.position, 0, forceSpawn: false, EEnemyFlag.None, canBeElite: true, 1f);
		numInteractions++;
		return true;
	}

	public override bool CanInteract()
	{
		return !done;
	}

	public override string GetInteractString()
	{
		return localizationName.GetLocalizedString();
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		return debugName;
	}

	public InteractableGravestone()
	{
	}

	static InteractableGravestone()
	{
		numInteractions = 0;
		debugName = "Gravestones";
	}
}

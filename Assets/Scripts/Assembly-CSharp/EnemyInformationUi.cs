using System;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyInformationUi : MonoBehaviour
{
	public GameObject parent;

	public TextMeshProUGUI t_enemies;

	public RawImage i_enemies;

	public ScalingEntry scalingEntryHp;

	public ScalingEntry scalingEntryDmg;

	public ScalingEntry scalingEntrySpeed;

	private float updateInterval = 0.5f;

	private float nextUpdateTime;

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdate));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdate));
	}

	private void Start()
	{
		Refresh();
	}

	private void OnSettingUpdate(string name, object oldVal, object newVal)
	{
		if (!(name != "debug_enemy_scaling"))
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (!(SaveManager.Instance == null))
		{
			parent.gameObject.SetActive(SaveManager.Instance.config.cfGameSettings.debug_enemy_scaling == 1);
		}
	}

	private void FixedUpdate()
	{
		if ((bool)GameManager.Instance && GameManager.Instance.IsPlaying() && PlayerStats.HasStats() && parent.gameObject.activeInHierarchy && !(MyTime.time < nextUpdateTime) && EnemyManager.Instance != null && EnemyManager.Instance.summonerController != null && EnemyManager.Instance.summonerController.stageSummoner != null)
		{
			nextUpdateTime = MyTime.time + updateInterval;
			int numEnemies = EnemyManager.Instance.numEnemies;
			int numTargetEnemies = EnemyManager.Instance.summonerController.stageSummoner.GetNumTargetEnemies();
			t_enemies.text = $"{numEnemies} / {numTargetEnemies}";
			i_enemies.transform.localScale = new Vector3(Mathf.Clamp01((float)numEnemies / (float)numTargetEnemies), 1f, 0f);
			float hpMultiplierAddition = CombatScaling.GetHpMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition);
			scalingEntryHp.Set($"{hpMultiplierAddition:N1}x", baseAddition, stageAddition, swarmAddition);
			float damageMultiplierAddition = CombatScaling.GetDamageMultiplierAddition(out float baseAddition2, out float swarmAddition2, out float stageAddition2);
			scalingEntryDmg.Set($"{damageMultiplierAddition:N1}x", baseAddition2, stageAddition2, swarmAddition2);
			float speedMultiplierAddition = CombatScaling.GetSpeedMultiplierAddition(out float baseAddition3, out float swarmAddition3, out float stageAddition3);
			scalingEntrySpeed.Set($"{speedMultiplierAddition:N1}x", baseAddition3, stageAddition3, swarmAddition3);
		}
	}
}

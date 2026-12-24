using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalSwarmSilverUi : MonoBehaviour
{
	public Transform coin;

	public TextMeshProUGUI t_silverMultiplier;

	public TextMeshProUGUI t_difficulty;

	public RawImage progressBar;

	public Image outlineGlow;

	private Material outlineGlowMat;

	private string modifierName = "Swarm Silver Multiplier";

	public GameObject contentParent;

	private float maxTime = 240f;

	private float maxMultiplier = 8f;

	private float lastMultiplier;

	private float nextCheckTime;

	private float checkInterval = 1f;

	public Gradient colorGradient;

	public float testTime;

	private void Start()
	{
		outlineGlowMat = outlineGlow.material;
		RemoveSilverMultiplier();
		MyPlayer.A_PlayerInventoryInitialized += OnPlayerInventoryInitialized;
		SummonerController.A_FinalSwarmStarted += OnFinalSwarmStarted;
		SummonerController.A_FinalSwarmStopped += OnFinalSwarmStopped;
	}

	private void OnDestroy()
	{
		RemoveSilverMultiplier();
		MyPlayer.A_PlayerInventoryInitialized -= OnPlayerInventoryInitialized;
		SummonerController.A_FinalSwarmStarted -= OnFinalSwarmStarted;
		SummonerController.A_FinalSwarmStopped -= OnFinalSwarmStopped;
	}

	private void RemoveSilverMultiplier()
	{
		if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
		{
			MyPlayer.Instance.inventory.statInventory.RemoveMovingStat(modifierName);
		}
	}

	private void OnFinalSwarmStarted()
	{
		contentParent.SetActive(value: true);
		contentParent.transform.localScale = Vector3.zero;
	}

	private void OnFinalSwarmStopped()
	{
		contentParent.SetActive(value: false);
	}

	private void Update()
	{
		if (contentParent.activeInHierarchy)
		{
			UpdateMultiplier();
			contentParent.transform.localScale = Vector3.Lerp(contentParent.transform.localScale, Vector3.one, Time.deltaTime * 10f);
			coin.transform.localScale = Vector3.Lerp(coin.transform.localScale, Vector3.one, Time.deltaTime * 8f);
			progressBar.transform.localScale = new Vector3(GetTimerLerp(), 1f, 1f);
		}
	}

	private void UpdateMultiplier()
	{
		if (MyTime.time < nextCheckTime)
		{
			return;
		}
		nextCheckTime = MyTime.time + checkInterval;
		float timerLerp = GetTimerLerp();
		float num = (float)Math.Round(1f + (maxMultiplier - 1f) * Mathf.Max(0f, timerLerp), 2);
		if (num > lastMultiplier)
		{
			MyPlayer.Instance.inventory.statInventory.ChangeMovingStat(modifierName, new StatModifier
			{
				modification = num,
				stat = EStat.SilverIncreaseMultiplier,
				modifyType = EStatModifyType.Multiplication
			});
			coin.transform.localScale = Vector3.one * 1.5f;
			t_silverMultiplier.text = "x" + MyStringUtil.ShowOnlyDecimals(num);
			t_difficulty.text = GetDifficultyText(timerLerp);
			outlineGlowMat.SetColor("_Color", Color.Lerp(GetColor(timerLerp), Color.white, 0.5f));
			t_difficulty.color = Color.Lerp(GetColor(timerLerp), Color.white, 0.5f);
			progressBar.color = GetColor(timerLerp);
		}
		lastMultiplier = num;
	}

	private Color GetColor(float lerpValue)
	{
		return colorGradient.Evaluate(lerpValue);
	}

	private float GetSwarmTime()
	{
		return MyTime.finalSwarmTimer;
	}

	private float GetTimerLerp()
	{
		return Mathf.Clamp01(GetSwarmTime() / maxTime);
	}

	private string GetDifficultyText(float lerpValue)
	{
		string key = ((lerpValue < 0.25f) ? "DIFFICULTY_EASY" : ((lerpValue < 0.5f) ? "DIFFICULTY_NORMAL" : ((!(lerpValue < 0.75f)) ? "DIFFICULTY_COOKED" : "DIFFICULTY_HARD")));
		return LocalizationUtility.GetLocalizedString("Other", key);
	}

	private void OnPlayerInventoryInitialized(PlayerInventory pInv)
	{
		RemoveSilverMultiplier();
	}
}

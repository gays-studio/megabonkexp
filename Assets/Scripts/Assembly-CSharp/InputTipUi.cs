using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class InputTipUi : MonoBehaviour
{
	public MyGlyphDisplay glyphContainer;

	public TextMeshProUGUI t_tip;

	public CanvasGroup group;

	public AudioSource audio;

	private Vector3 defaultPosition;

	private string currentAction;

	private float timeout = 5f;

	private float fadeTime = 0.6f;

	private float delay = 0.5f;

	private bool isShowingTip;

	private bool skipping;

	private Queue<InputTip> tipQueue = new Queue<InputTip>();

	private void Awake()
	{
		defaultPosition = base.transform.localPosition;
		WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAdded));
		GameManager.A_RunStarted = (Action)Delegate.Combine(GameManager.A_RunStarted, new Action(OnRunStarted));
	}

	private void OnDestroy()
	{
		WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAdded));
		GameManager.A_RunStarted = (Action)Delegate.Remove(GameManager.A_RunStarted, new Action(OnRunStarted));
	}

	public void SetTip(string tip, string action, float extraDelay = 0f)
	{
		if (SaveManager.Instance.config.cfGameSettings.show_tips != 0)
		{
			tipQueue.Enqueue(new InputTip(tip, action, extraDelay));
		}
	}

	private void Update()
	{
		if (MyTime.paused)
		{
			return;
		}
		if (!isShowingTip && tipQueue.Count > 0)
		{
			StartCoroutine(ShowTip(tipQueue.Dequeue()));
		}
		if (!skipping && isShowingTip)
		{
			if (MyInputManager.GetButtonDown(currentAction))
			{
				SkipTip();
			}
			if (Mathf.Abs(MyInputManager.GetAxis(currentAction)) > 0.1f)
			{
				SkipTip();
			}
		}
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.one, Time.deltaTime * 3f);
	}

	private void SkipTip()
	{
		skipping = true;
		base.transform.localScale = Vector3.one * 1.25f;
	}

	private IEnumerator ShowTip(InputTip inputTip)
	{
		if (SaveManager.Instance.config.cfGameSettings.show_tips == 0)
		{
			yield break;
		}
		group.alpha = 0f;
		isShowingTip = true;
		skipping = false;
		float t = 0f;
		while (t < delay + inputTip.extraDelay)
		{
			t += MyTime.deltaTime;
			yield return null;
		}
		glyphContainer.SetAction(inputTip.action);
		t_tip.text = inputTip.tip;
		t_tip.color = Color.white;
		UiUtility.RebuildUi(base.transform);
		base.transform.localScale = Vector3.one * 0.4f;
		audio.Play();
		t = 0f;
		while (t < fadeTime)
		{
			t += MyTime.deltaTime;
			group.alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
			base.transform.localPosition = defaultPosition + new Vector3(0f, Mathf.Lerp(-100f, 0f, Easing.OutCirc(t / fadeTime)), 0f);
			yield return null;
		}
		group.alpha = 1f;
		currentAction = inputTip.action;
		t = 0f;
		while (t < timeout)
		{
			t += MyTime.deltaTime;
			if (skipping)
			{
				t_tip.color = Color.green;
				break;
			}
			yield return null;
		}
		t = 0f;
		while (t < delay)
		{
			t += MyTime.deltaTime;
			yield return null;
		}
		t = 0f;
		while (t < fadeTime)
		{
			t += MyTime.deltaTime;
			group.alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
			yield return null;
		}
		currentAction = "";
		isShowingTip = false;
	}

	private void OnWeaponAdded(WeaponBase weaponBase)
	{
		if (weaponBase.weaponData.hasCrosshair && weaponBase.level == 1)
		{
			SetTip(ConfigSettingsUtility.SettingNameToReadable("aim", SaveManager.Instance.config.cfControlSettings), "Aim", 1f);
		}
	}

	private void OnRunStarted()
	{
		if (!(SaveManager.Instance.stats.stats[EMyStat.runs.ToString()].value >= 3f))
		{
			SetTip(ConfigSettingsUtility.SettingNameToReadable("jump", SaveManager.Instance.config.cfControlSettings), "Jump", 10f);
			SetTip(ConfigSettingsUtility.SettingNameToReadable("slide", SaveManager.Instance.config.cfControlSettings), "Slide", 15f);
		}
	}
}

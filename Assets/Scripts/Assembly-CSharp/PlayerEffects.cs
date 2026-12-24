using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Utility;
using UnityEngine;

public class PlayerEffects : MonoBehaviour
{
	public GameObject mirrorFx;

	public GameObject flexFx;

	public PlayerRenderer playerRenderer;

	public ParticleSystem dashPs;

	public ParticleSystem dashCloudPs;

	private ParticleSystem.EmissionModule dashEmission;

	private float dangerValue;

	private float dangerTarget;

	private float lastHp = -1f;

	private float timeLowHp;

	private const float dangerIncreaseSpeed = 4f;

	private const float dangerDecaySpeed = 0.02f;

	private const float sustainedLowThreshold = 15f;

	private const float lerpSpeed = 1.5f;

	private void Awake()
	{
		dashEmission = dashPs.emission;
		ItemMirror.A_MirrorReady = (Action<bool>)Delegate.Combine(ItemMirror.A_MirrorReady, new Action<bool>(OnMirrorReady));
		PassiveAbilityFlex.A_FlexReady = (Action<bool>)Delegate.Combine(PassiveAbilityFlex.A_FlexReady, new Action<bool>(OnFlexReady));
		PlayerRenderer obj = playerRenderer;
		obj.A_CharacterSet = (Action<CharacterData>)Delegate.Combine(obj.A_CharacterSet, new Action<CharacterData>(OnCharacterSet));
	}

	private void OnDestroy()
	{
		ItemMirror.A_MirrorReady = (Action<bool>)Delegate.Remove(ItemMirror.A_MirrorReady, new Action<bool>(OnMirrorReady));
		PassiveAbilityFlex.A_FlexReady = (Action<bool>)Delegate.Remove(PassiveAbilityFlex.A_FlexReady, new Action<bool>(OnFlexReady));
		PlayerRenderer obj = playerRenderer;
		obj.A_CharacterSet = (Action<CharacterData>)Delegate.Remove(obj.A_CharacterSet, new Action<CharacterData>(OnCharacterSet));
	}

	private void OnCharacterSet(CharacterData characterData)
	{
		Vector3 position = flexFx.transform.position;
		position.y = playerRenderer.transform.position.y + characterData.colliderHeight * 0.75f;
		flexFx.transform.position = position;
		Vector3 position2 = mirrorFx.transform.position;
		position2.y = playerRenderer.transform.position.y + characterData.colliderHeight * 0.75f;
		mirrorFx.transform.position = position;
	}

	private void Update()
	{
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null || MyPlayer.Instance.inventory.playerHealth == null)
		{
			return;
		}
		DashFx();
		if (SaveManager.Instance.config.cfVisualsSettings.low_hp_effects == 0)
		{
			dangerValue = 0f;
			dangerTarget = 0f;
			return;
		}
		if (MyPlayer.Instance.inventory.playerHealth.IsDead())
		{
			dangerTarget = 0f;
			dangerValue = Mathf.Lerp(dangerValue, 0f, MyTime.deltaTime * lerpSpeed);
			return;
		}
		float num = MyPlayer.Instance.inventory.playerHealth.GetCombinedHp();
		float num2 = MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp();
		if (num / num2 < 0.25f)
		{
			timeLowHp += MyTime.deltaTime;
			if (lastHp > 0f)
			{
				float num3 = lastHp - num;
				if (num3 > 0f)
				{
					dangerTarget += num3 / num2 * dangerIncreaseSpeed;
				}
			}
			if (timeLowHp > sustainedLowThreshold)
			{
				dangerTarget -= dangerDecaySpeed * MyTime.deltaTime;
			}
			dangerTarget = Mathf.Clamp01(dangerTarget);
		}
		else
		{
			dangerTarget = 0f;
			timeLowHp = 0f;
		}
		lastHp = num;
		dangerValue = Mathf.Lerp(dangerValue, dangerTarget, MyTime.deltaTime * lerpSpeed);
	}

	private void DashFx()
	{
		if (!dashPs.isPlaying && MyPlayer.Instance.playerMovement.isDashing)
		{
			dashCloudPs.Play();
			dashPs.Play();
		}
		else if (dashPs.isPlaying && !MyPlayer.Instance.playerMovement.isDashing)
		{
			dashPs.Stop();
		}
	}

	private float RemapHpRatio(float hpRatio, float min, float max)
	{
		if (hpRatio >= max)
		{
			return 0f;
		}
		if (hpRatio <= min)
		{
			return 1f;
		}
		return 1f - (hpRatio - min) / (max - min);
	}

	public float GetDangerRatio()
	{
		return dangerValue;
	}

	public float GetDangerRatioMusic()
	{
		return Mathf.Clamp01((dangerValue - 0.6f) / (1f - 0.6f));
	}

	private void OnMirrorReady(bool isReady)
	{
		mirrorFx.SetActive(isReady);
	}

	private void OnFlexReady(bool isReady)
	{
		flexFx.SetActive(isReady);
	}
}

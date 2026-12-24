using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;

public class InteractableCoffin : BaseInteractable
{
	public const int numCoffins = 4;

	public GameObject rayFx;

	public Animator coffinAnimator;

	public LocalizedString interactString;

	public Transform bossSpawnPos;

	public GameObject zone;

	public GameObject minimapIcon;

	public GameObject keyPickup;

	public AudioSource ambience;

	private static int currentGhostIndex;

	private HashSet<Enemy> minibossEnemies;

	private static bool hasActiveFight;

	private bool interacted;

	[Header("Animating and FX")]
	public AudioSource audio;

	public ParticleSystem[] stormParticles;

	public MeshRenderer fogOfWarRenderer;

	public GameObject zoneCollider;

	public GameObject zoneRenderer;

	private Material fogOfWarMaterial;

	private float fogIntensityDefault;

	private float fogIntensityNew;

	private Color fogColorDefault;

	private Color fogColorNew;

	private float audioVolume;

	private float fadeOverTime;

	private float fadeZoneTime;

	private float fadeTime;

	private bool isActive;

	private bool startedAnimating;

	private void Awake()
	{
		hasActiveFight = false;
		currentGhostIndex = 0;
		audioVolume = audio.volume;
		fogOfWarMaterial = fogOfWarRenderer.material;
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyDied));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Combine(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
	}

	private new void Start()
	{
		base.Start();
		fogColorDefault = MapController.currentStage.fogColor;
		fogIntensityDefault = MapController.currentStage.fogIntensity;
	}

	private new void OnDestroy()
	{
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyDied));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Remove(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
	}

	public override bool Interact()
	{
		if (interacted)
		{
			return false;
		}
		interacted = true;
		hasActiveFight = true;
		coffinAnimator.Play("CoffinOpen");
		zoneCollider.SetActive(true);
		rayFx.SetActive(false);
		Invoke("FadeIn", 0.3f);
		minimapIcon.SetActive(false);
		int num = 1 + GameManager.Instance.bossCurses;
		for (int i = 0; i < num; i++)
		{
			Enemy enemy = EnemyManager.Instance.SpawnBoss(GetEnemyData().enemyName, 0, EEnemyFlag.Boss, bossSpawnPos.position);
			if (enemy == null)
			{
				Debug.LogError("Failed to spawn miniboss from coffin");
			}
			else
			{
				minibossEnemies.Add(enemy);
			}
		}
		currentGhostIndex++;
		return true;
	}

	private void OnEnemyDied(Enemy enemy)
	{
		if (minibossEnemies.Contains(enemy))
		{
			minibossEnemies.Remove(enemy);
			if (minibossEnemies.Count <= 0)
			{
				keyPickup.SetActive(true);
				UiManager.Instance.objectiveArrow.SetTarget(keyPickup.transform, Vector3.up * 4.5f, 0f, 999999f);
			}
		}
	}

	private void OnKeyPickedUp()
	{
	}

	private void OnZoneCharged()
	{
	}

	private void OnInteracted(BaseInteractable interactable, bool succeess)
	{
		if (interactable.gameObject == keyPickup && succeess)
		{
			zone.SetActive(false);
			fogOfWarRenderer.gameObject.SetActive(false);
			hasActiveFight = false;
			FadeOut();
			UiManager.Instance.objectiveArrow.ClearTarget();
		}
	}

	public override string GetInteractString()
	{
		return interactString.GetLocalizedString();
	}

	public override bool CanInteract()
	{
		if (!interacted)
		{
			return !hasActiveFight;
		}
		return false;
	}

	public EnemyData GetEnemyData()
	{
		switch (currentGhostIndex)
		{
		case 1:
			return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave2);
		case 2:
			return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave3);
		case 3:
			return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave4);
		default:
			return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave1);
		}
	}

	public void FadeIn()
	{
		isActive = true;
		startedAnimating = true;
		fogOfWarRenderer.enabled = true;
		fogIntensityDefault = MapController.currentStage.fogIntensity;
		fogColorDefault = MapController.currentStage.fogColor;
		fogColorNew = Color.Lerp(fogColorDefault, Color.black, 0.65f);
		Vector3 normalized = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
		normalized = (normalized + Vector3.up * 0.5f).normalized;
		MyPlayer.Instance.playerMovement.PushPlayer(normalized * 22f);
		fadeTime = 0f;
		audio.volume = 0f;
		audio.Play();
		ParticleSystem[] array = stormParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.EmissionModule emission = array[i].emission;
			emission.enabled = true;
		}
	}

	public void FadeOut()
	{
		fadeTime = 0f;
		isActive = false;
		ParticleSystem[] array = stormParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.EmissionModule emission = array[i].emission;
			emission.enabled = false;
		}
	}

	private void Update()
	{
		if (!startedAnimating)
		{
			return;
		}
		if (fadeTime < fadeOverTime)
		{
			fadeTime = Mathf.Clamp(fadeTime + MyTime.deltaTime, 0f, fadeOverTime);
			float num = fadeTime / fadeOverTime;
			fogOfWarMaterial.SetColor("_Color", new Color(0f, 0f, 0f, isActive ? num : (1f - num)));
			audio.volume = (isActive ? num : (1f - num)) * audioVolume;
			if (isActive)
			{
				RenderSettings.fogDensity = Mathf.Lerp(fogIntensityDefault, fogIntensityNew, num);
				RenderSettings.fogColor = Color.Lerp(fogColorDefault, fogColorNew, num);
			}
			else
			{
				RenderSettings.fogDensity = Mathf.Lerp(fogIntensityNew, fogIntensityDefault, num);
				RenderSettings.fogColor = Color.Lerp(fogColorNew, fogColorDefault, num);
			}
			if (fadeTime >= fadeOverTime && !isActive)
			{
				audio.Stop();
			}
			float t = Mathf.Clamp01(fadeTime / fadeZoneTime);
			zoneRenderer.transform.localScale = Vector3.one * Easing.OutCirc(t);
		}
		if (fadeTime >= fadeOverTime && !isActive && interacted)
		{
			base.enabled = false;
		}
	}

	public InteractableCoffin()
	{
		minibossEnemies = new HashSet<Enemy>();
		fogIntensityNew = 0.015f;
		fadeOverTime = 3f;
		fadeZoneTime = 3f;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using Utility;

public class ChestOpening : MonoBehaviour
{
	public SkinnedMeshRenderer chestRenderer;

	public Animator chestAnimator;

	public AudioSource sfxOpen;

	public AudioSource sfxBuildup;

	public AudioSource sfxBuildupIntro;

	private bool spinning;

	private bool opened;

	public AudioClip buildupCommon;

	public AudioClip buildupRare;

	public AudioClip buildupEpic;

	public AudioClip buildupLegendary;

	public AudioClip skipCommon;

	public AudioClip skipRare;

	public AudioClip skipEpic;

	public AudioClip skipLegendary;

	public GameObject backgroundParticles;

	public ParticleSystem itemShine;

	public ParticleSystem backgroundGlow;

	public ParticleSystem[] psChestEmission;

	public GameObject particlesCoinsParent;

	public Mesh meshNormal;

	public Mesh meshFree;

	public Mesh meshEvil;

	public Material matNormal;

	public Material matFree;

	public Material matEvil;

	public Material matFreeCrypt;

	public Material matGhost;

	public UnityEngine.Camera cam;

	public static Action<ItemData> A_ChestFinished;

	private ItemData itemData;

	private List<ItemData> rollingItems;

	public RawImage itemIcon;

	private int index;

	private const float updateRate = 0.06f;

	private float nextIconUpdate;

	private Vector3 desiredPosition = new Vector3(0f, 2.5f, 0f);

	public GameObject fxCommon;

	public GameObject fxRare;

	public GameObject fxEpic;

	public GameObject fxLegendary;

	public GameObject fxCorrupted;

	public GameObject fxFinal;

	public Texture[] testSpinTextures;

	private bool canSkip;

	private bool skipped;

	private float desiredFov = 40f;

	private float defaultFov = 40f;

	private float timeBetweenTiers = 0.32f;

	public void SetChest(EChest chestType)
	{
		base.gameObject.SetActive(value: true);
		SetRender(chestType);
		spinning = false;
		opened = false;
		itemIcon.transform.localPosition = Vector3.zero;
		itemIcon.transform.localScale = Vector3.zero;
		fxFinal.SetActive(value: false);
		backgroundParticles.SetActive(value: false);
		itemShine.gameObject.SetActive(value: false);
		chestAnimator.Play("Intro", 0, 0f);
	}

	private void SetRender(EChest chest)
	{
		switch (chest)
		{
		case EChest.Normal:
			chestRenderer.sharedMesh = meshNormal;
			chestRenderer.sharedMaterial = matNormal;
			break;
		case EChest.Corrupt:
			chestRenderer.sharedMesh = meshEvil;
			chestRenderer.sharedMaterial = matEvil;
			break;
		case EChest.Free:
			chestRenderer.sharedMesh = meshFree;
			chestRenderer.sharedMaterial = matFree;
			break;
		case EChest.FreeCrypt:
			chestRenderer.sharedMesh = meshFree;
			chestRenderer.sharedMaterial = matFreeCrypt;
			break;
		case EChest.Ghost:
			chestRenderer.sharedMesh = meshNormal;
			chestRenderer.sharedMaterial = matGhost;
			break;
		}
	}

	public void OpenChest(ItemData itemData)
	{
		canSkip = false;
		skipped = false;
		this.itemData = itemData;
		chestAnimator.Play("Open");
		StartCoroutine(AnimateOpening(itemData));
		rollingItems = RunUnlockables.availableItems[itemData.rarity].ToList();
		if (rollingItems.Count >= 3)
		{
			rollingItems.Remove(itemData);
		}
		rollingItems = rollingItems.OrderBy((ItemData x) => MyRandom.random.Next()).ToList();
	}

	private void Update()
	{
		if (canSkip && SaveManager.Instance?.config != null && (MyInputManager.GetButtonDown(MyInputManager.Interact) || Input.GetMouseButtonDown(0)))
		{
			skipped = true;
		}
		if (opened)
		{
			float num = 1f;
			if (itemData.rarity == EItemRarity.Common)
			{
				num = 2f;
			}
			else if (itemData.rarity == EItemRarity.Rare)
			{
				num = 1.4f;
			}
			itemIcon.transform.localPosition = Vector3.Lerp(itemIcon.transform.localPosition, desiredPosition, Time.deltaTime * num);
			itemIcon.transform.localScale = Vector3.Lerp(itemIcon.transform.localScale, Vector3.one, Time.deltaTime * num);
		}
		if (spinning && Time.time > nextIconUpdate)
		{
			if (rollingItems.Count == 1)
			{
				itemIcon.texture = rollingItems[0].GetIcon();
			}
			else
			{
				nextIconUpdate = Time.time + 0.06f;
				itemIcon.texture = rollingItems[index++ % rollingItems.Count].GetIcon();
			}
		}
		desiredFov = Mathf.Lerp(desiredFov, defaultFov, Time.deltaTime * 14f);
		cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, desiredFov, Time.deltaTime * 15f);
	}

	private IEnumerator AnimateOpening(ItemData itemData)
	{
		yield return AnimateEffects(itemData);
		particlesCoinsParent.SetActive(value: true);
		ParticleSystem[] array = psChestEmission;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enableEmission = true;
		}
		if (SaveManager.Instance?.progression != null && MyStats.GetStat(EMyStat.chestsOpened.ToString()) > 10f)
		{
			canSkip = true;
		}
		float timer = 0f;
		float waitTime = 1.5f;
		switch (itemData.rarity)
		{
		case EItemRarity.Common:
			waitTime = 1.5f;
			break;
		case EItemRarity.Rare:
			waitTime = 2.26f;
			break;
		case EItemRarity.Epic:
			waitTime = 3.005f;
			break;
		case EItemRarity.Legendary:
			waitTime = 3.005f;
			break;
		case EItemRarity.Corrupted:
			waitTime = 3.005f;
			break;
		}
		ControllerShaker.Shake(1, 0.15f, waitTime);
		while (timer < waitTime)
		{
			if (skipped)
			{
				sfxBuildup.Stop();
				switch (itemData.rarity)
				{
				case EItemRarity.Common:
					sfxBuildup.clip = skipCommon;
					break;
				case EItemRarity.Rare:
					sfxBuildup.clip = skipRare;
					break;
				case EItemRarity.Epic:
					sfxBuildup.clip = skipEpic;
					break;
				case EItemRarity.Legendary:
					sfxBuildup.clip = skipLegendary;
					break;
				}
				sfxBuildup.Play();
				break;
			}
			timer += Time.deltaTime;
			yield return null;
		}
		canSkip = false;
		fxFinal.SetActive(value: true);
		spinning = false;
		itemShine.startColor = MyColorUtility.GetItemRarityColor(itemData.rarity);
		itemShine.gameObject.SetActive(value: true);
		fxCommon.SetActive(value: false);
		itemIcon.texture = itemData.icon;
		array = psChestEmission;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enableEmission = false;
		}
		yield return new WaitForSeconds(0.1f);
		itemIcon.transform.localScale = Vector3.one * 1.75f;
		fxCommon.SetActive(value: false);
		fxRare.SetActive(value: false);
		fxEpic.SetActive(value: false);
		fxLegendary.SetActive(value: false);
		fxCorrupted.SetActive(value: false);
		chestAnimator.Play("OpenedBounce", 0, 0f);
		backgroundGlow.enableEmission = false;
		desiredFov = 10f;
		A_ChestFinished?.Invoke(itemData);
		yield return new WaitForSeconds(1f);
	}

	private IEnumerator AnimateEffects(ItemData itemData)
	{
		sfxOpen.Play();
		yield return new WaitForSeconds(0.4f);
		if (itemData.rarity == EItemRarity.Corrupted)
		{
			fxCorrupted.SetActive(value: true);
			chestAnimator.Play("OpenedBounce", 0, 0f);
			desiredFov = 35f;
		}
		else
		{
			fxCommon.SetActive(value: true);
			chestAnimator.Play("OpenedBounce", 0, 0f);
			desiredFov = 35f;
			if (itemData.rarity != EItemRarity.Common)
			{
				yield return new WaitForSeconds(timeBetweenTiers);
			}
			if (itemData.rarity >= EItemRarity.Rare)
			{
				fxCommon.SetActive(value: false);
				fxRare.SetActive(value: true);
				chestAnimator.Play("OpenedBounce", 0, 0f);
				desiredFov = 35f;
				if (itemData.rarity != EItemRarity.Rare)
				{
					yield return new WaitForSeconds(timeBetweenTiers);
				}
			}
			if (itemData.rarity >= EItemRarity.Epic)
			{
				fxRare.SetActive(value: false);
				fxEpic.SetActive(value: true);
				chestAnimator.Play("OpenedBounce", 0, 0f);
				desiredFov = 35f;
				if (itemData.rarity != EItemRarity.Epic)
				{
					yield return new WaitForSeconds(timeBetweenTiers);
				}
			}
			if (itemData.rarity >= EItemRarity.Legendary)
			{
				fxEpic.SetActive(value: false);
				fxLegendary.SetActive(value: true);
				desiredFov = 35f;
				chestAnimator.Play("OpenedBounce", 0, 0f);
			}
		}
		if (itemData.rarity == EItemRarity.Common)
		{
			sfxBuildup.clip = buildupCommon;
		}
		else if (itemData.rarity == EItemRarity.Rare)
		{
			sfxBuildup.clip = buildupRare;
		}
		else if (itemData.rarity == EItemRarity.Epic)
		{
			sfxBuildup.clip = buildupEpic;
		}
		else
		{
			sfxBuildup.clip = buildupLegendary;
		}
		if (itemData.rarity == EItemRarity.Corrupted)
		{
			sfxBuildup.clip = buildupLegendary;
		}
		sfxBuildup.Play();
		spinning = true;
		opened = true;
		backgroundParticles.SetActive(value: true);
		backgroundGlow.enableEmission = true;
		yield return null;
	}
}

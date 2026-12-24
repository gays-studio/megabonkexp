using System;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class BossPylon : MonoBehaviour
{
	private Vector3 startPosition;

	private float chargeTime = 5f;

	private float chargeProgress;

	private MaterialPropertyBlock zonePropertyBlock;

	public Renderer zoneRenderer;

	private Color zoneColor;

	private Color startColor;

	public GameObject minimapIcon;

	public Image circleProgress;

	public CanvasGroup circleParent;

	public AudioSource audioStart;

	public AudioSource audioLoop;

	public AudioSource audioComplete;

	public AudioSource audioAbort;

	public GameObject finishParticles;

	public GameObject altarIcon;

	public static Action<BossPylon> A_Charged;

	private Enemy boss;

	public LineRenderer laser;

	private int arcPointCount = 10;

	private float arcHeight = 15f;

	private float moveTime;

	private Vector3 fromPos;

	private Vector3 toPos;

	public ParticleSystem moveFx;

	private float height = 14f;

	private float moveOverSeconds = 2f;

	private bool burying;

	private float currentChargeTime;

	private bool wasLoopAudioPlayingWhenPaused;

	private float pitchStart = 0.5f;

	private float pitchEnd = 1.5f;

	private bool completed;

	private bool charging;

	private float volumeWhenExit;

	public void Set(Enemy enemy)
	{
		base.gameObject.SetActive(value: true);
		if (startPosition == Vector3.zero)
		{
			startPosition = base.transform.position;
		}
		moveFx.transform.SetParent(null);
		moveFx.transform.position = startPosition;
		boss = enemy;
		completed = false;
		laser.gameObject.SetActive(value: true);
		minimapIcon.SetActive(value: true);
		altarIcon.SetActive(value: true);
		burying = false;
		Reset();
		Surface();
	}

	private void Update()
	{
		ChargeUpdate();
		MoveUpdate();
		DrawLaser();
	}

	private void DrawLaser()
	{
		if (boss == null || !laser.gameObject.activeInHierarchy)
		{
			return;
		}
		Vector3 position = laser.transform.position;
		Vector3 centerPosition = boss.GetCenterPosition();
		laser.positionCount = arcPointCount;
		for (int i = 0; i < arcPointCount; i++)
		{
			float num = (float)i / (float)(arcPointCount - 1);
			Vector3 vector = Vector3.Lerp(position, centerPosition, num);
			vector.y += Mathf.Sin(num * Mathf.PI) * arcHeight;
			laser.SetPosition(i, vector);
		}
	}

	private void Surface()
	{
		moveTime = 0f;
		base.transform.position = startPosition + Vector3.down * height;
		fromPos = base.transform.position;
		toPos = startPosition;
		moveFx.gameObject.SetActive(value: true);
		moveFx.Play();
	}

	private void Bury()
	{
		moveTime = 0f;
		fromPos = startPosition;
		toPos = startPosition + Vector3.down * height;
		moveFx.gameObject.SetActive(value: true);
		moveFx.Play();
		burying = true;
	}

	private void MoveUpdate()
	{
		if (!(moveTime < 1f))
		{
			return;
		}
		moveTime += MyTime.deltaTime / moveOverSeconds;
		moveTime = Mathf.Clamp01(moveTime);
		float t = Easing.InOutQuad(moveTime);
		base.transform.position = Vector3.Lerp(fromPos, toPos, t);
		if (moveTime >= 1f)
		{
			moveFx.gameObject.SetActive(value: false);
			if (burying)
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	public void Despawn()
	{
		laser.gameObject.SetActive(value: false);
		Bury();
	}

	private void Awake()
	{
		MyTime.A_Pause = (Action<bool>)Delegate.Combine(MyTime.A_Pause, new Action<bool>(OnPause));
	}

	private void OnDestroy()
	{
		MyTime.A_Pause = (Action<bool>)Delegate.Remove(MyTime.A_Pause, new Action<bool>(OnPause));
	}

	private void Start()
	{
		minimapIcon.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		circleParent.alpha = 0f;
		zonePropertyBlock = new MaterialPropertyBlock();
		zoneRenderer.GetPropertyBlock(zonePropertyBlock);
		zoneColor = Color.cyan;
		startColor = new Color(0f, 1f, 1f, 0f);
		zonePropertyBlock.SetColor("_MainColor", Color.clear);
		zoneRenderer.SetPropertyBlock(zonePropertyBlock);
		zoneRenderer.enabled = false;
	}

	private void Reset()
	{
		circleParent.alpha = 0f;
		zonePropertyBlock = new MaterialPropertyBlock();
		zoneRenderer.GetPropertyBlock(zonePropertyBlock);
		zoneColor = Color.cyan;
		startColor = new Color(0f, 1f, 1f, 0f);
		zonePropertyBlock.SetColor("_MainColor", Color.clear);
		zoneRenderer.SetPropertyBlock(zonePropertyBlock);
		zoneRenderer.enabled = false;
		chargeProgress = 0f;
		completed = false;
		charging = false;
	}

	private void FindChargeTime()
	{
		if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench itemWrench)
		{
			float num = chargeTime * 0.9f;
			float num2 = (chargeTime - num) / -10f;
			int num3 = Mathf.Clamp(itemWrench.amount, 0, 10);
			currentChargeTime = Mathf.Clamp(chargeTime + (float)num3 * num2, num, chargeTime);
		}
		else
		{
			currentChargeTime = chargeTime;
		}
	}

	private void ChargeUpdate()
	{
		if (chargeProgress >= 1f || (chargeProgress <= 0f && !charging))
		{
			return;
		}
		float num = (charging ? currentChargeTime : (currentChargeTime * -0.25f));
		chargeProgress += MyTime.deltaTime / num;
		if (chargeProgress >= 1f)
		{
			chargeProgress = 1f;
			Complete();
		}
		else if (chargeProgress <= 0f)
		{
			chargeProgress = 0f;
		}
		audioLoop.pitch = pitchStart + (pitchEnd - pitchStart) * chargeProgress;
		circleProgress.fillAmount = chargeProgress;
		zonePropertyBlock.SetColor("_MainColor", Color.Lerp(startColor, zoneColor, chargeProgress));
		zoneRenderer.SetPropertyBlock(zonePropertyBlock);
		if (chargeProgress <= 0f)
		{
			chargeProgress = 0f;
			zoneRenderer.enabled = false;
		}
	}

	private void OnPause(bool paused)
	{
		if (paused)
		{
			wasLoopAudioPlayingWhenPaused = audioLoop.isPlaying;
			audioLoop.Pause();
		}
		else if (wasLoopAudioPlayingWhenPaused)
		{
			audioLoop.Play();
		}
	}

	private void Complete()
	{
		completed = true;
		audioLoop.Stop();
		audioComplete.Play();
		zoneRenderer.enabled = false;
		circleParent.alpha = 0f;
		UnityEngine.Object.Instantiate(finishParticles, base.transform.position, Quaternion.identity).GetComponent<ParticleSystem>().startColor = zoneColor;
		Invoke("ScorePopup", 0.2f);
		minimapIcon.SetActive(value: false);
		altarIcon.SetActive(value: false);
		laser.gameObject.SetActive(value: false);
		Bury();
		A_Charged?.Invoke(this);
	}

	private void ScorePopup()
	{
		UiManager.Instance.scoreUi.AddScore(LocalizationUtility.GetLocalizedString("Game_ScoreUi", "POPUP_PYLON"), "+1");
	}

	private void OnTriggerEnter()
	{
		if (!completed && !charging)
		{
			circleParent.alpha = 1f;
			zoneRenderer.enabled = true;
			charging = true;
			audioLoop.pitch = 1f;
			audioLoop.volume = 1f;
			audioStart.Play();
			audioLoop.Play();
			FindChargeTime();
		}
	}

	private void OnTriggerExit()
	{
		if (!completed)
		{
			circleParent.alpha = 0f;
			charging = false;
			audioAbort.Play();
			audioLoop.Stop();
		}
	}
}

using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class SpawnPlayerPortal : MonoBehaviour
{
	public AudioSource audioOpen;

	public AudioSource audioLoop;

	public AudioSource audioClose;

	public AudioSource audioPassing;

	public GameObject blockObjectSpawns;

	public Transform portalRender;

	private Vector3 portalScale;

	public ParticleSystem passingFx;

	public static Action A_PortalOpen;

	public static Action A_PortalClosed;

	private bool movePlayer;

	private float moveTime;

	private float moveTimer;

	private Vector3 playerStartPosition;

	private Vector3 desiredPosition;

	private float openTime;

	private float scaleTimer;

	private bool open;

	public void StartPortal()
	{
		if (CanSkipPortalAnimation() && SaveManager.Instance.config.cfGameSettings.skip_portal_animation == 1)
		{
			MyPlayer.Instance.Spawn(transform.position, transform.forward);
			MyPlayer.Instance.playerInput.SetSpawnDirection(VectorExtensions.XZVector(-transform.forward));
			PlayerCamera.Instance.transform.position = transform.position - transform.forward * 5f + Vector3.up * 5f;
			PlayerCamera.Instance.transform.LookAt(transform);
			GameManager.Instance.StartPlaying();
			UiManager.Instance?.mapTile.StartAnimation();
			PlayerCamera.Instance.StopPortalCamera();
			blockObjectSpawns.transform.parent = null;
			blockObjectSpawns.AddComponent<DestroyObject>().time = 1f;
			A_PortalClosed?.Invoke();
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			StartCoroutine(DoPortal());
		}
	}

	private bool CanSkipPortalAnimation()
	{
		return MapController.index == 0;
	}

	private IEnumerator DoPortal()
	{
		A_PortalOpen?.Invoke();
		MyPlayer.Instance.Spawn(transform.position - transform.forward * 3f, transform.forward);
		playerStartPosition = MyPlayer.Instance.transform.position;
		desiredPosition = playerStartPosition + transform.forward * 6f;
		PlayerCamera.Instance.StartPortalCamera(portalRender);
		MyPlayer.Instance.gameObject.SetActive(false);
		GameManager.Instance.cutscene = true;
		UiManager.Instance?.cinematicBars.InstaShow();
		portalScale = portalRender.localScale;
		open = true;
		audioLoop.Play();
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(1f);
		yield return new WaitForSeconds(openTime);
		MyPlayer.Instance.gameObject.SetActive(true);
		movePlayer = true;
		MyPlayer.Instance.playerRenderer.ForceMoving(true);
		MyPlayer.Instance.PauseInventory(true);
		float num = moveTime * 0.2f;
		audioPassing.PlayDelayed(num);
		Invoke("PassShake", num + 0.1f);
		passingFx.gameObject.SetActive(true);
		passingFx.Play();
		yield return new WaitForSeconds(moveTime);
		movePlayer = false;
		MyPlayer.Instance.playerRenderer.ForceMoving(false);
		PlayerCamera.Instance.isPortalCameraFocusingPlayer = true;
		open = false;
		audioClose.Play();
		yield return new WaitForSeconds(openTime * 2f);
		audioLoop.Stop();
		A_PortalClosed?.Invoke();
		PlayerCamera.Instance.StopPortalCamera();
		GameManager.Instance.StartPlaying();
		MyPlayer.Instance.PauseInventory(false);
		UiManager.Instance?.mapTile.StartAnimation();
		GameManager.Instance.cutscene = false;
		UiManager.Instance?.cinematicBars.Hide();
		yield return new WaitForSeconds(2f);
		UnityEngine.Object.Destroy(gameObject);
	}

	private void PassShake()
	{
		ControllerShaker.Shake(0, 0.4f, 0.25f);
	}

	private void MovePlayer()
	{
		if (movePlayer)
		{
			moveTimer = Mathf.Clamp01(moveTimer + MyTime.deltaTime / moveTime);
			MyPlayer.Instance.transform.position = Vector3.Lerp(playerStartPosition, desiredPosition, moveTimer);
		}
	}

	private void Update()
	{
		MovePlayer();
		if (open)
		{
			if (scaleTimer < 1f)
			{
				scaleTimer = Mathf.Clamp01(scaleTimer + Time.deltaTime / openTime);
			}
		}
		else if (scaleTimer > 0f)
		{
			scaleTimer = Mathf.Clamp01(scaleTimer - Time.deltaTime / openTime);
			portalRender.localScale = Vector3.Lerp(Vector3.zero, portalScale, Easing.InOutCirc(scaleTimer));
		}
		audioLoop.volume = Mathf.Lerp(0f, 0.5f, Easing.InOutCirc(scaleTimer));
	}

	private void ClosePortal()
	{
		audioClose.Play();
	}

	public SpawnPlayerPortal()
	{
		moveTime = 1f;
		openTime = 0.5f;
	}
}

using System.Collections;
using MilkShake;
using UnityEngine;

public class FianlBossCinematic : MonoBehaviour
{
	public bool skipIntro;

	public MapGenerationFinalBoss mapGeneration;

	public Transform cameraCircling;

	public Camera cameraCirclingCamera;

	public FinalFightController finalFightController;

	public GameObject meteor;

	public ShakePreset impactShake;

	public Shaker shaker;

	private float cameraRotationSpeed;

	private float fovSpeed;

	private float desiredFov;

	private Transform target;

	public GameObject finalPortal;

	public void Start()
	{
		StartCoroutine(AnimateCinematic());
		FinalFightController.A_BossDefeated += OnStageBossDied;
	}

	private void OnDestroy()
	{
		FinalFightController.A_BossDefeated -= OnStageBossDied;
	}

	private IEnumerator AnimateCinematic()
	{
		GameManager.Instance.cutscene = true;
		UiManager.Instance.cinematicBars.InstaShow();
		PlayerCamera.Instance.gameObject.SetActive(false);
		cameraCircling.gameObject.SetActive(true);
		yield return new WaitForSeconds(1.5f);
		meteor.SetActive(true);
		yield return new WaitForSeconds(4f);
		target = mapGeneration.Spawn().transform;
		yield return new WaitForSeconds(1.5f);
		cameraCircling.parent.gameObject.SetActive(false);
		PlayerCamera.Instance.gameObject.SetActive(true);
		target = null;
		cameraCirclingCamera.fieldOfView = 85f;
		cameraCircling.transform.localRotation = Quaternion.identity;
		finalFightController.SpawnBoss();
		yield return new WaitForSeconds(1f);
		MusicController.Instance.PlayStageMusic();
	}

	public void Impact()
	{
		shaker.Shake(impactShake);
	}

	private void OnStageBossDied(bool idk)
	{
		Invoke("SpawnPortal", 10f);
	}

	private void SpawnPortal()
	{
		finalPortal.SetActive(true);
	}

	private void Update()
	{
		cameraCircling.transform.localPosition = Vector3.Lerp(cameraCircling.transform.localPosition, new Vector3(0f, 0f, -180f), Time.deltaTime * 0.25f);
		if (target != null && target.gameObject.activeInHierarchy)
		{
			cameraCirclingCamera.fieldOfView = Mathf.Lerp(cameraCirclingCamera.fieldOfView, desiredFov, Time.deltaTime * 3f);
			cameraCircling.transform.rotation = Quaternion.Lerp(cameraCircling.transform.rotation, Quaternion.LookRotation(target.position - cameraCircling.transform.position), Time.deltaTime * 3f);
		}
	}

	public FianlBossCinematic()
	{
		skipIntro = true;
		fovSpeed = 0.5f;
		desiredFov = 10f;
	}
}

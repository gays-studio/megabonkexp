using System;
using System.Collections;
using Assets.Scripts.Game;
using Assets.Scripts.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransitionUI : MonoBehaviour
{
	public RawImage overlay;

	private float transitionTime = 0.5f;

	public static TransitionUI Instance;

	public bool isTransitioning;

	public static Action A_transitionEnd;

	public static Action A_transitionStart;

	public static Action A_MapTransitionStart;

	private string sceneMainMenuName = "MainMenu";

	private float fadeInTime = 1f;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		overlay.enabled = true;
		overlay.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		SceneManager.sceneLoaded += OnNewSceneLoaded;
	}

	private void Start()
	{
		if (!Testing.isTesting && !(Instance != this))
		{
			overlay.CrossFadeAlpha(1f, 0f, ignoreTimeScale: true);
			StartCoroutine(EndTransition());
		}
	}

	public void LoadMenu()
	{
		StartLoadingMap(sceneMainMenuName);
	}

	public void StartLoadingMap(string mapName)
	{
		if (mapName != sceneMainMenuName && GameManager.Instance != null && MapController.index == 0 && SaveManager.Instance != null && SaveManager.Instance.config.cfGameSettings.super_quick_resets == 1)
		{
			LoadingScreen.LoadInstant();
			return;
		}
		StartCoroutine(DoTransition(delegate
		{
			SceneManager.LoadScene(mapName);
		}, transitionTime));
		A_MapTransitionStart?.Invoke();
	}

	public void StartTransition(Action action, float transitionTime = 0.5f, float delay = 0.5f)
	{
		StartCoroutine(DoTransition(action, transitionTime, delay));
	}

	private IEnumerator DoTransition(Action action, float newTransitionTime, float delay = 0.5f)
	{
		A_transitionStart?.Invoke();
		isTransitioning = true;
		overlay.CrossFadeAlpha(1f, newTransitionTime, ignoreTimeScale: false);
		yield return new WaitForSeconds(newTransitionTime);
		yield return new WaitForSeconds(delay);
		if (isTransitioning)
		{
			action?.Invoke();
		}
		isTransitioning = false;
		yield return null;
		yield return EndTransition();
	}

	private IEnumerator EndTransition()
	{
		overlay.CrossFadeAlpha(0f, fadeInTime, ignoreTimeScale: false);
		yield return new WaitForSeconds(fadeInTime);
		A_transitionEnd?.Invoke();
	}

	public void StopTransition()
	{
		isTransitioning = false;
	}

	public bool IsTransitioning()
	{
		return isTransitioning;
	}

	private void OnNewSceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
	}

	public float GetTransitionTime()
	{
		return transitionTime;
	}
}

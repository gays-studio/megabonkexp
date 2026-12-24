using System.Collections;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
	private static string sceneName = "GeneratedMap";

	private static string finalMapName = "FinalBossMap";

	public Transform loadingBar;

	public TextMeshProUGUI t_loading;

	public static bool isLoading;

	private void Start()
	{
		WindowManager.CloseAll();
		t_loading.text = LocalizationUtility.GetLocalizedString("MainMenuOther", "LOADING");
		isLoading = true;
		StartCoroutine(LoadSceneAsync());
	}

	private void OnDestroy()
	{
		isLoading = false;
	}

	private void OnDisable()
	{
		isLoading = false;
	}

	private IEnumerator LoadSceneAsync()
	{
		string sceneToLoad = sceneName;
		if (MapController.IsFinalBossStage())
		{
			sceneToLoad = finalMapName;
		}
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);
		isLoading = true;
		asyncLoad.allowSceneActivation = false;
		float timer = 0f;
		float timeout = 30f;
		while (!asyncLoad.isDone)
		{
			timer += Time.deltaTime;
			if (loadingBar != null)
			{
				loadingBar.transform.localScale = new Vector3(asyncLoad.progress / 0.9f, 1f, 1f);
			}
			if (asyncLoad.progress >= 0.9f)
			{
				asyncLoad.allowSceneActivation = true;
			}
			if (timer > timeout)
			{
				Debug.LogError($"[LoadingScreen] Scene load stuck for {timeout} seconds! Scene='{sceneToLoad}'");
				asyncLoad.allowSceneActivation = false;
				SceneManager.LoadScene(sceneToLoad);
				yield break;
			}
			yield return null;
		}
	}

	public static void LoadInstant()
	{
		string text = sceneName;
		if (MapController.IsFinalBossStage())
		{
			text = finalMapName;
		}
		SceneManager.LoadScene(text);
	}
}

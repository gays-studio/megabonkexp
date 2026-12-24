using System;
using Assets.Scripts.UI.DynamicWindows;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DynamicWindows : MonoBehaviour
{
	public Transform contentParent;

	public Transform overlay;

	public GameObject dynamicWindowPrefab;

	public GameObject dynamicWindowPromptPrefab;

	private void Awake()
	{
		SceneManager.sceneLoaded += OnNewSceneLoaded;
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnNewSceneLoaded;
	}

	private void Update()
	{
		int childCount = contentParent.transform.childCount;
		bool activeSelf = overlay.gameObject.activeSelf;
		if (childCount < 2)
		{
			if (activeSelf)
			{
				overlay.gameObject.SetActive(value: false);
			}
		}
		else if (!activeSelf)
		{
			overlay.gameObject.SetActive(value: true);
		}
	}

	public bool HasWindows()
	{
		return contentParent.childCount > 1;
	}

	private void OnNewSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		for (int num = contentParent.childCount - 1; num > 0; num--)
		{
			UnityEngine.Object.Destroy(contentParent.GetChild(num).gameObject);
		}
	}

	public void NewWindow(string header, string content)
	{
		UnityEngine.Object.Instantiate(dynamicWindowPrefab, contentParent).GetComponent<DWindow>().Set(header, content, "Okey");
	}

	public void NewWindowPrompt(string header, string content, Action A_Accept)
	{
		UnityEngine.Object.Instantiate(dynamicWindowPromptPrefab, contentParent).GetComponent<DWindowPrompt>().Set(header, content, A_Accept);
	}
}

using System;
using TMPro;
using UnityEngine;

public class ResolutionListener : MonoBehaviour
{
	private float timeout;

	public TextMeshProUGUI timerText;

	private Action<int> revertAction;

	private Action<int> acceptAction;

	private int oldValue;

	private int newValue;

	public GameObject content;

	public static ResolutionListener Instance;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	public void NewResolution(int newResolution, int oldResolution, Action<int> revert, Action<int> accept)
	{
		if (!IsActive())
		{
			content.SetActive(value: true);
			revertAction = revert;
			acceptAction = accept;
			oldValue = oldResolution;
			newValue = newResolution;
			timeout = 15f;
		}
	}

	private void Update()
	{
		if (IsActive())
		{
			timeout -= Time.deltaTime;
			timerText.text = $"{Mathf.FloorToInt(timeout):D2}";
			if (timeout <= 0f)
			{
				Response(r: false);
			}
		}
	}

	public void Response(bool r)
	{
		if (r)
		{
			acceptAction?.Invoke(newValue);
		}
		else
		{
			revertAction(oldValue);
		}
		content.SetActive(value: false);
		SaveManager.Instance.SaveConfig();
	}

	private bool IsActive()
	{
		return content.activeInHierarchy;
	}
}

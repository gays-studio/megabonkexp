using System;
using Assets.Scripts.UI.Mouse;
using TMPro;
using UnityEngine;

public class ToolTipMouse : MonoBehaviour
{
	public GameObject parent;

	public TextMeshProUGUI t_tooltip;

	private bool opening;

	private float lerpValue;

	private float scaleTime = 0.1f;

	private void Awake()
	{
		ToolTipsText.A_OpenTooltip = (Action<string, Vector2>)Delegate.Combine(ToolTipsText.A_OpenTooltip, new Action<string, Vector2>(OpenTooltip));
		ToolTipsText.A_CloseTooltip = (Action<string>)Delegate.Combine(ToolTipsText.A_CloseTooltip, new Action<string>(CloseTooltip));
		parent.transform.localScale = Vector3.zero;
	}

	private void OnDestroy()
	{
		ToolTipsText.A_OpenTooltip = (Action<string, Vector2>)Delegate.Remove(ToolTipsText.A_OpenTooltip, new Action<string, Vector2>(OpenTooltip));
		ToolTipsText.A_CloseTooltip = (Action<string>)Delegate.Remove(ToolTipsText.A_CloseTooltip, new Action<string>(CloseTooltip));
	}

	private void OpenTooltip(string linkID, Vector2 position)
	{
		lerpValue = -1f / scaleTime;
		parent.transform.localScale = Vector3.zero;
		t_tooltip.text = Tooltip.GetIdInfo(linkID);
		parent.gameObject.SetActive(value: true);
		opening = true;
		parent.transform.localScale = Vector3.zero;
		parent.transform.position = position;
	}

	private void CloseTooltip(string linkID)
	{
		opening = false;
	}

	private void Update()
	{
		float num = Time.deltaTime / scaleTime;
		if (!opening)
		{
			num = 0f - num;
		}
		lerpValue = Mathf.Clamp(lerpValue + num, -1f, 1f);
		parent.transform.localScale = Vector3.one * Mathf.Lerp(0f, 1f, lerpValue);
		if (!opening && lerpValue <= 0f)
		{
			parent.SetActive(value: false);
		}
	}
}

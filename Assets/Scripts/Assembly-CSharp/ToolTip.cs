using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ToolTip : MonoBehaviour
{
	public TextMeshProUGUI t_tip;

	public CanvasGroup group;

	public Canvas parentCanvas;

	public RectTransform backDrop;

	public static ToolTip Instance;

	private bool visible;

	private bool useMouse;

	private float x;

	private float speed = 6f;

	private float offset = 4f;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		TransitionUI.A_transitionStart = (Action)Delegate.Combine(TransitionUI.A_transitionStart, new Action(HideTip));
		TransitionUI.A_transitionEnd = (Action)Delegate.Combine(TransitionUI.A_transitionEnd, new Action(HideTip));
	}

	private void OnDestroy()
	{
		TransitionUI.A_transitionStart = (Action)Delegate.Remove(TransitionUI.A_transitionStart, new Action(HideTip));
		TransitionUI.A_transitionEnd = (Action)Delegate.Remove(TransitionUI.A_transitionEnd, new Action(HideTip));
	}

	public void SetTip(string text)
	{
		t_tip.text = text;
		visible = true;
		useMouse = true;
	}

	public void SetTip(string text, RectTransform uiElement)
	{
		t_tip.text = text;
		visible = true;
		useMouse = false;
		Vector3[] array = new Vector3[4];
		uiElement.GetWorldCorners(array);
		base.transform.position = (array[1] + array[2]) * 0.5f + Vector3.up * 5f;
	}

	public void HideTip()
	{
		visible = false;
	}

	private void Update()
	{
		x = Mathf.Clamp01(x + (visible ? (Time.deltaTime * speed) : (0f - Time.deltaTime * speed)));
		float t = Easing.InOutQuad(x);
		group.alpha = x;
		group.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
		if (useMouse)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parentCanvas.transform as RectTransform, Input.mousePosition, parentCanvas.worldCamera, out var localPoint);
			localPoint = parentCanvas.transform.TransformPoint(localPoint);
			base.transform.position = localPoint + Vector2.one * offset * parentCanvas.scaleFactor;
		}
		Vector3[] array = new Vector3[4];
		backDrop.GetWorldCorners(array);
		Vector3 zero = Vector3.zero;
		float num = Screen.width;
		float num2 = Screen.height;
		if (array[2].x > num)
		{
			zero.x = array[2].x - num;
		}
		else if (array[0].x < 0f)
		{
			zero.x = array[0].x;
		}
		if (array[2].y > num2)
		{
			zero.y = array[2].y - num2;
		}
		else if (array[0].y < 0f)
		{
			zero.y = array[0].y;
		}
		base.transform.position -= zero;
	}
}

using System;
using Assets.Scripts.Managers;
using UnityEngine;
using UnityEngine.UI;

public class SelectionArrow : MonoBehaviour
{
	public RectTransform rectTransform;

	private RectTransform selectedRect;

	public Image renderer;

	public RectTransform mask;

	private Transform defaultParent;

	public static SelectionArrow Instance;

	public float sizeOffset = 30f;

	private Vector2 newSize;

	private float fps = 5f;

	private float nextUpdateTime;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		defaultParent = base.transform.parent;
		ButtonManager.A_ButtonHover = (Action<MyButton>)Delegate.Combine(ButtonManager.A_ButtonHover, new Action<MyButton>(OnButtonHover));
		CurrentSettings.A_ResolutionChanged = (Action<int>)Delegate.Combine(CurrentSettings.A_ResolutionChanged, new Action<int>(OnResolutionChanged));
		Window.A_WindowOpenedFirstTime = (Action)Delegate.Combine(Window.A_WindowOpenedFirstTime, new Action(Refresh));
	}

	private void Start()
	{
		Invoke("FirstSelection", 0.02f);
	}

	private void FirstSelection()
	{
		OnButtonHover(ButtonManager.GetCurrentButton());
	}

	private void OnDestroy()
	{
		ButtonManager.A_ButtonHover = (Action<MyButton>)Delegate.Remove(ButtonManager.A_ButtonHover, new Action<MyButton>(OnButtonHover));
		CurrentSettings.A_ResolutionChanged = (Action<int>)Delegate.Remove(CurrentSettings.A_ResolutionChanged, new Action<int>(OnResolutionChanged));
		Window.A_WindowOpenedFirstTime = (Action)Delegate.Remove(Window.A_WindowOpenedFirstTime, new Action(Refresh));
	}

	private void OnButtonHover(MyButton btn)
	{
		if (btn == null)
		{
			return;
		}
		OnButtonHover(btn.GetComponent<RectTransform>());
		ScrollRect componentInParent = btn.GetComponentInParent<ScrollRect>();
		if (componentInParent != null)
		{
			RectTransform rectTransform = ((componentInParent.viewport != null) ? componentInParent.viewport : ((RectTransform)componentInParent.transform));
			mask.position = rectTransform.position;
			mask.rotation = rectTransform.rotation;
			mask.sizeDelta = rectTransform.rect.size;
		}
		else
		{
			mask.localPosition = Vector3.zero;
			RectTransform rectTransform2 = (RectTransform)defaultParent;
			mask.sizeDelta = rectTransform2.rect.size;
		}
	}

	private void OnButtonHover(RectTransform button)
	{
		if (!(button == null))
		{
			selectedRect = button;
			UpdatePosition();
			rectTransform.sizeDelta = newSize;
		}
	}

	private void UpdatePosition()
	{
		if (!(selectedRect == null))
		{
			newSize = selectedRect.sizeDelta * selectedRect.localScale.x + new Vector2(sizeOffset, sizeOffset);
			Vector3 position = selectedRect.TransformPoint(selectedRect.rect.center);
			rectTransform.position = position;
		}
	}

	private void Update()
	{
		CheckVisibility();
		if (renderer.enabled)
		{
			UpdatePosition();
			if (!(Time.time < nextUpdateTime))
			{
				nextUpdateTime = Time.time + 1f / fps;
				rectTransform.sizeDelta = newSize + Vector2.one * (1f + Mathf.Sin(Time.time * 6f) * 5f);
			}
		}
	}

	private void CheckVisibility()
	{
		if (!(renderer == null))
		{
			if (selectedRect == null && renderer.enabled)
			{
				renderer.enabled = false;
			}
			else if (selectedRect != null && !renderer.enabled)
			{
				renderer.enabled = true;
			}
		}
	}

	public void Refresh()
	{
		OnButtonHover(selectedRect);
	}

	public void Hide()
	{
		selectedRect = null;
		CheckVisibility();
	}

	private void OnResolutionChanged(int i)
	{
		OnButtonHover(selectedRect);
	}

	private void OnWindowOpened(Window window)
	{
		OnButtonHover(selectedRect);
	}
}

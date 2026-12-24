using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class CinematicBars : MonoBehaviour
{
	public RectTransform topBar;

	public RectTransform bottomBar;

	public CanvasGroup canvasGroup;

	private float barHeight;

	private float moveTime = 1f;

	private float moveTimer;

	private bool isShowing;

	private void Awake()
	{
		barHeight = topBar.rect.height + 1f;
	}

	public void InstaShow()
	{
		isShowing = true;
		moveTimer = 1f;
		topBar.gameObject.SetActive(value: true);
		bottomBar.gameObject.SetActive(value: true);
		topBar.anchoredPosition = Vector2.zero;
		bottomBar.anchoredPosition = Vector2.zero;
	}

	public void Show()
	{
		if (!isShowing)
		{
			isShowing = true;
			moveTimer = 0f;
			topBar.anchoredPosition = new Vector2(0f, barHeight);
			bottomBar.anchoredPosition = new Vector2(0f, 0f - barHeight);
			topBar.gameObject.SetActive(value: true);
			bottomBar.gameObject.SetActive(value: true);
		}
	}

	public void Hide()
	{
		if (isShowing)
		{
			isShowing = false;
			moveTimer = 0f;
			topBar.anchoredPosition = Vector2.zero;
			bottomBar.anchoredPosition = Vector2.zero;
		}
	}

	public bool IsShowing()
	{
		return topBar.gameObject.activeSelf;
	}

	private void Update()
	{
		if (moveTimer > 1f)
		{
			return;
		}
		moveTimer += Mathf.Clamp01(Time.deltaTime / moveTime);
		float t = Mathf.Clamp01(moveTimer);
		float num = (isShowing ? Easing.OutCirc(t) : Easing.InOutCubic(t));
		if (isShowing)
		{
			topBar.anchoredPosition = new Vector2(0f, barHeight - num * barHeight);
			bottomBar.anchoredPosition = new Vector2(0f, num * barHeight - barHeight);
			canvasGroup.alpha = num;
			return;
		}
		topBar.anchoredPosition = new Vector2(0f, num * barHeight);
		bottomBar.anchoredPosition = new Vector2(0f, 0f - barHeight * num);
		canvasGroup.alpha = 1f - num;
		if (num >= 1f)
		{
			topBar.gameObject.SetActive(value: false);
			bottomBar.gameObject.SetActive(value: false);
		}
	}
}

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class ObjectiveArrow : MonoBehaviour
{
	private Vector3 offset;

	public Transform tutorialArrow;

	public RectTransform canvasRect;

	private float hideAtDistance;

	private float timeout;

	private float targetAtTime;

	private float minTime = 2f;

	private float scaleMultiplier;

	private Vector3 targetSize = Vector3.one;

	private Vector3 fromScale = Vector3.zero;

	private float timer;

	private float scaleTime = 0.5f;

	public Transform target { get; set; }

	private void Awake()
	{
		tutorialArrow.transform.localScale = Vector3.zero;
		targetSize = Vector3.zero;
		tutorialArrow.gameObject.SetActive(value: false);
	}

	public void SetTarget(Transform t, Vector3 offset, float hideAtDistance, float timeout, float scaleMultiplier = 1f)
	{
		target = t;
		this.offset = offset;
		this.hideAtDistance = hideAtDistance;
		this.timeout = timeout;
		this.scaleMultiplier = scaleMultiplier;
		targetAtTime = MyTime.time;
		Show();
	}

	public void ClearTarget()
	{
		target = null;
		Hide();
	}

	private void Show()
	{
		tutorialArrow.gameObject.SetActive(value: true);
		targetSize = Vector3.one;
		fromScale = tutorialArrow.transform.localScale;
		timer = 0f;
	}

	private void Hide()
	{
		targetSize = Vector3.zero;
		fromScale = tutorialArrow.transform.localScale;
		timer = 0f;
	}

	private bool IsHidden()
	{
		return tutorialArrow.localScale.magnitude < 0.001f;
	}

	private void UpdateSize()
	{
		if (timer < 1f)
		{
			timer += Time.deltaTime / scaleTime;
			tutorialArrow.transform.localScale = Vector3.Lerp(fromScale, targetSize, timer) * scaleMultiplier;
		}
	}

	private void Update()
	{
		UpdateSize();
		if (target != null)
		{
			TargetFollowItem();
			if (MyTime.time >= targetAtTime + timeout)
			{
				Hide();
			}
			if (Vector3.Distance(target.position, MyPlayer.Instance.transform.position) < hideAtDistance && MyTime.time > targetAtTime + minTime)
			{
				Hide();
			}
		}
		if (IsHidden() && tutorialArrow.gameObject.activeSelf)
		{
			tutorialArrow.gameObject.SetActive(value: false);
		}
	}

	private void TargetFollowItem()
	{
		tutorialArrow.gameObject.SetActive(value: true);
		Vector3 position = target.position + offset;
		Vector3 position2 = calculateWorldPosition(position, Camera.main);
		Vector3 vector = Camera.main.WorldToScreenPoint(position2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, vector, null, out var localPoint);
		Vector2 sizeDelta = canvasRect.sizeDelta;
		float num = sizeDelta.x * 0.5f * 0.85f;
		float num2 = sizeDelta.y * 0.5f * 0.85f;
		localPoint.x = Mathf.Clamp(localPoint.x, 0f - num, num);
		localPoint.y = Mathf.Clamp(localPoint.y, 0f - num2, num2);
		tutorialArrow.localPosition = localPoint;
	}

	private Vector3 calculateWorldPosition(Vector3 position, Camera camera)
	{
		Vector3 forward = camera.transform.forward;
		Vector3 vector = position - camera.transform.position;
		if (Vector3.Dot(vector.normalized, forward) <= 0f)
		{
			float num = Vector3.Dot(forward, vector);
			Vector3 vector2 = forward * num * 1.01f;
			position = camera.transform.position + (vector - vector2);
		}
		return position;
	}
}

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class StealWeaponWui : MonoBehaviour
{
	public RawImage icon;

	private Transform target;

	private Vector3 targetOffset;

	private float scale;

	private bool useScaleDown;

	private int phase;

	private float timer;

	private float moveUpTimer;

	private float moveUpTime;

	private float floatAbovePlayerHeadTime = 1f;

	private float moveTime = 1f;

	public void Set(UnlockableBase unlockable, Transform target, Vector3 targetOffset, float hoverTime, float moveTime, float scale, bool useScaleDown = false)
	{
		icon.texture = unlockable.GetIcon();
		this.target = target;
		this.targetOffset = targetOffset;
		base.transform.position = MyPlayer.Instance.transform.position;
		base.transform.localScale = Vector3.zero;
		this.scale = scale;
		this.useScaleDown = useScaleDown;
		timer = 0f;
		moveUpTimer = 0f;
		floatAbovePlayerHeadTime = hoverTime;
		moveUpTime = Mathf.Min(0.75f, hoverTime);
	}

	private void Update()
	{
		if (phase == 0)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.one * scale, Time.deltaTime * 4f);
			timer = Mathf.Clamp01(timer + MyTime.deltaTime / floatAbovePlayerHeadTime);
			moveUpTimer = Mathf.Clamp01(moveUpTimer + MyTime.deltaTime / moveUpTime);
			float num = Easing.InOutCirc(moveUpTimer);
			base.transform.position = MyPlayer.Instance.transform.position + Vector3.up * MyPlayer.Instance.height * num;
			if (timer >= 1f)
			{
				timer = 0f;
				phase++;
			}
		}
		else if (phase == 1)
		{
			timer = Mathf.Clamp01(timer + MyTime.deltaTime / moveTime);
			float t = Easing.InOutQuad(timer);
			Vector3 a = MyPlayer.Instance.transform.position + Vector3.up * MyPlayer.Instance.height;
			Vector3 b = target.position + targetOffset;
			base.transform.position = Vector3.Lerp(a, b, t);
			base.transform.localScale = Vector3.Lerp(Vector3.one * scale, Vector3.zero, t);
			if (timer >= 1f)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}

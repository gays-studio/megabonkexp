using Assets.Scripts.Actors.Player;
using UnityEngine;

public class MinimapIcon : MonoBehaviour
{
	public bool isStatic;

	public bool alignToCamera;

	private void Start()
	{
		base.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		if (isStatic)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Update()
	{
		if (alignToCamera && MyPlayer.Instance != null)
		{
			float y = MyPlayer.Instance.minimapCamera.transform.eulerAngles.y;
			base.transform.rotation = Quaternion.Euler(90f, 0f, 0f - y);
		}
		if (!isStatic)
		{
			base.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		}
	}
}

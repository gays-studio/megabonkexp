using Assets.Scripts.Actors.Player;
using UnityEngine;

public class MinimapArrow : MonoBehaviour
{
	public Transform target;

	public MeshRenderer meshRenderer;

	private void Update()
	{
		UpdateBossArrow();
	}

	private void UpdateBossArrow()
	{
		float num = Vector3.Distance(VectorExtensions.XZVector(MyPlayer.Instance.transform.position), VectorExtensions.XZVector(target.position));
		bool enabled = meshRenderer.enabled;
		float num2 = MyPlayer.Instance.minimapCamera.orthographicSize * 0.95f;
		if (enabled && num < num2)
		{
			meshRenderer.enabled = false;
			return;
		}
		if (!enabled && num > num2)
		{
			meshRenderer.enabled = true;
			return;
		}
		if (enabled)
		{
			Vector3 vector = VectorExtensions.XZVector(target.position - MyPlayer.Instance.transform.position);
			float num3 = Mathf.Atan2(vector.z, vector.x) * Mathf.Rad2Deg;
			base.transform.rotation = Quaternion.Euler(90f, 0f - num3 + 90f, 0f);
			base.transform.position = MyPlayer.Instance.minimapCamera.transform.position + vector.normalized * MyPlayer.Instance.minimapCamera.orthographicSize * 0.8f + Vector3.down * 20f;
		}
	}

	private bool IsVisible()
	{
		return meshRenderer.enabled;
	}
}

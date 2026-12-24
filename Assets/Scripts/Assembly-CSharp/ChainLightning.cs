using System.Collections.Generic;
using UnityEngine;

public class ChainLightning : MonoBehaviour
{
	public LineRenderer lineRenderer;

	public void Set(List<Vector3> positions)
	{
		base.gameObject.SetActive(value: true);
		lineRenderer.positionCount = positions.Count;
		lineRenderer.SetPositions(positions.ToArray());
		Invoke("DisableSelf", 0.18f);
	}

	private void DisableSelf()
	{
		base.gameObject.SetActive(value: false);
	}
}

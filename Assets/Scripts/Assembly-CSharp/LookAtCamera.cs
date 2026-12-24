using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
	public bool invert;

	public bool xzOnly;

	private Transform target;

	private void Update()
	{
		if (target == null)
		{
			if (PlayerCamera.Instance != null)
			{
				target = PlayerCamera.Instance.transform;
			}
		}
		else if (xzOnly)
		{
			base.transform.LookAt(new Vector3(target.position.x, base.transform.position.y, target.position.z));
		}
		else
		{
			float num = (invert ? (-1f) : 1f);
			base.transform.rotation = Quaternion.LookRotation((target.position - base.transform.position) * num);
		}
	}
}

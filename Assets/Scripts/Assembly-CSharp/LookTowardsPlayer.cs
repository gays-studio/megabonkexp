using Assets.Scripts.Actors.Player;
using UnityEngine;

public class LookTowardsPlayer : MonoBehaviour
{
	public bool onlyXZ;

	public bool lerp;

	private void Update()
	{
		if (!MyPlayer.Instance)
		{
			return;
		}
		if (onlyXZ)
		{
			if (lerp)
			{
				Vector3 vector = new Vector3(MyPlayer.Instance.transform.position.x, base.transform.position.y, MyPlayer.Instance.transform.position.z);
				Quaternion b = Quaternion.LookRotation(vector - base.transform.position);
				base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, Time.deltaTime * 2f);
			}
			else
			{
				Vector3 worldPosition = new Vector3(MyPlayer.Instance.transform.position.x, base.transform.position.y, MyPlayer.Instance.transform.position.z);
				base.transform.LookAt(worldPosition);
			}
		}
		else
		{
			base.transform.LookAt(MyPlayer.Instance.transform);
		}
	}
}

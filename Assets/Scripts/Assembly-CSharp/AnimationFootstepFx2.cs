using Assets.Scripts.Objects.Pooling;
using UnityEngine;

public class AnimationFootstepFx2 : MonoBehaviour
{
	public Transform leftFoot;

	public Transform rightFoot;

	public void RightFoot2()
	{
		Spawn(rightFoot.position);
	}

	public void LeftFoot2()
	{
		Spawn(leftFoot.position);
	}

	private void Spawn(Vector3 position)
	{
		GameObject gameObject = PoolManager.Instance.footstepPool.Get();
		if (!(gameObject == null))
		{
			gameObject.transform.position = position;
			gameObject.transform.rotation = Quaternion.LookRotation(-base.transform.forward);
		}
	}
}

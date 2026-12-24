using Assets.Scripts.Utility;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
	public bool useMeTime = true;

	public float speed;

	public Vector3 axis = new Vector3(0f, 1f, 0f);

	private void Update()
	{
		if (useMeTime)
		{
			base.transform.Rotate(axis, speed * MyTime.deltaTime);
		}
		else
		{
			base.transform.Rotate(axis, speed * Time.deltaTime, Space.World);
		}
	}
}

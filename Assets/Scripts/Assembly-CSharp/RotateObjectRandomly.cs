using Assets.Scripts.Utility;
using UnityEngine;

public class RotateObjectRandomly : MonoBehaviour
{
	public float minSpeed;

	public float maxSpeed;

	private float speed;

	private Vector3 rotation;

	private void Start()
	{
		FindNewRotation();
	}

	public void FindNewRotation()
	{
		base.transform.rotation = Quaternion.identity;
		speed = UnityEngine.Random.Range(minSpeed, maxSpeed);
		rotation = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f));
	}

	private void Update()
	{
		base.transform.Rotate(rotation * speed * MyTime.deltaTime);
	}
}

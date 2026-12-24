using UnityEngine;

public class BossMeteor : MonoBehaviour
{
	public Transform destination;

	public float speed;

	public GameObject explosionFx;

	public FianlBossCinematic cinematic;

	private void Update()
	{
		base.transform.position = Vector3.MoveTowards(base.transform.position, destination.position, speed * Time.deltaTime);
		if (!(destination.transform.position.y < base.transform.position.y))
		{
			explosionFx.SetActive(true);
			explosionFx.transform.SetParent(null);
			UnityEngine.Object.Destroy(base.gameObject);
			cinematic.shaker.Shake(cinematic.impactShake);
			ControllerShaker.Shake(0, 0.8f, 1f);
		}
	}

	public BossMeteor()
	{
		speed = 200f;
	}
}

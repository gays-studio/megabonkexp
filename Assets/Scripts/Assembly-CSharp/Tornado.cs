using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Utility;
using UnityEngine;

public class Tornado : MonoBehaviour
{
	public float force = 0.85f;

	public Rigidbody rb;

	private Vector3 desiredVelocity;

	private float speed = 5f;

	private float actualSpeed = 5f;

	private Vector3 lastPos;

	public AudioSource audio;

	private float defaultVolume;

	private float startTime;

	private float stopTime;

	private Vector3 defaultScale;

	private float scaleMultiplier;

	private float fadeTime = 2f;

	private void Start()
	{
		rb.isKinematic = true;
		defaultVolume = audio.volume;
		defaultScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
		Invoke("Spawn", 1f);
		scaleMultiplier = UnityEngine.Random.Range(0.5f, 4f);
		defaultScale *= scaleMultiplier;
	}

	private void Spawn()
	{
		Vector3 randomSpawnPositionOnMap = SpawnPositions.GetRandomSpawnPositionOnMap(999f);
		rb.isKinematic = false;
		rb.MovePosition(randomSpawnPositionOnMap);
		audio.volume = 0f;
		audio.Play();
		base.transform.localScale = Vector3.zero;
		speed = UnityEngine.Random.Range(4f, 10f);
		FindNewDir();
		startTime = MyTime.time;
		stopTime = startTime + UnityEngine.Random.Range(30f, 45f);
	}

	private void FindNewDir()
	{
		desiredVelocity = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized * speed;
		actualSpeed = 5f;
	}

	private void Update()
	{
		if (MyTime.time < startTime + fadeTime)
		{
			float t = (MyTime.time - startTime) / fadeTime;
			base.transform.localScale = Vector3.Lerp(Vector3.zero, defaultScale, t);
			audio.volume = Mathf.Lerp(0f, defaultVolume, t);
		}
		if (MyTime.time > stopTime - fadeTime)
		{
			float t2 = (MyTime.time - (stopTime - fadeTime)) / fadeTime;
			base.transform.localScale = Vector3.Lerp(defaultScale, Vector3.zero, t2);
			audio.volume = Mathf.Lerp(defaultVolume, 0f, t2);
		}
		if (MyTime.time >= stopTime)
		{
			Spawn();
		}
	}

	private void FixedUpdate()
	{
		if (!rb.isKinematic && !MyTime.paused && !(MyTime.fixedDeltaTime <= 0f))
		{
			if (Physics.CheckCapsule(base.transform.position, base.transform.position + Vector3.up * 10f, 4f * scaleMultiplier, GameManager.Instance.whatIsPlayer))
			{
				MyPlayer.Instance.playerMovement.GetRb().AddForce(Vector3.up * force * MyPlayer.Instance.playerMovement.GetRb().mass, ForceMode.Acceleration);
				MyPlayer.Instance.playerMovement.TouchingTornado();
			}
			rb.velocity = new Vector3(desiredVelocity.x, rb.velocity.y, desiredVelocity.z);
			float num = Vector3.Distance(rb.position, lastPos) / MyTime.fixedDeltaTime;
			actualSpeed = Mathf.Lerp(actualSpeed, num, 0.1f);
			if (actualSpeed < 2.5f)
			{
				FindNewDir();
			}
			lastPos = rb.position;
		}
	}

	private void OnDrawGizmosSelected()
	{
	}
}

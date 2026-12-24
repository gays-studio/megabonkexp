using System.Collections.Generic;
using UnityEngine;

public class MenuEnts : MonoBehaviour
{
	private class EntData
	{
		public GameObject obj;

		public int dir;

		public float speed;
	}

	public GameObject entPrefab;

	public Transform leftPos;

	public Transform rightPos;

	private float baseSpeed;

	private List<EntData> ents;

	private void Start()
	{
		ents = new List<EntData>();
		int num = UnityEngine.Random.Range(1, 7);
		for (int i = 0; i < num; i++)
		{
			Vector3 position = Vector3.Lerp(leftPos.position, rightPos.position, UnityEngine.Random.value);
			GameObject gameObject = UnityEngine.Object.Instantiate(entPrefab, position, Quaternion.identity);
			float num2 = UnityEngine.Random.Range(0.85f, 1.5f);
			gameObject.transform.localScale = entPrefab.transform.localScale * num2;
			gameObject.transform.position += Vector3.forward * UnityEngine.Random.Range(0f, 50f);
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.Play("Walking_Menu", 0, UnityEngine.Random.value);
				component.speed = UnityEngine.Random.Range(0.85f, 1.15f);
			}
			int num3 = ((UnityEngine.Random.value >= 0.5f) ? 1 : (-1));
			FaceDirection(gameObject.transform, num3);
			float speed = baseSpeed * num2;
			ents.Add(new EntData
			{
				obj = gameObject,
				dir = num3,
				speed = speed
			});
		}
		entPrefab.SetActive(false);
	}

	private void Update()
	{
		foreach (EntData ent in ents)
		{
			Transform transform = ent.obj.transform;
			transform.position += Vector3.right * ent.dir * ent.speed * Time.deltaTime;
			if (ent.dir > 0 && transform.position.x > rightPos.position.x)
			{
				transform.position = new Vector3(leftPos.position.x, transform.position.y, transform.position.z);
			}
			else if (ent.dir < 0 && transform.position.x < leftPos.position.x)
			{
				transform.position = new Vector3(rightPos.position.x, transform.position.y, transform.position.z);
			}
		}
	}

	private void FaceDirection(Transform tr, int dir)
	{
		tr.rotation = Quaternion.LookRotation(entPrefab.transform.forward * -dir, Vector3.up);
	}

	public MenuEnts()
	{
		baseSpeed = 1.4f;
	}
}

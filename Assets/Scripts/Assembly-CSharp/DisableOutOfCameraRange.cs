using Assets.Scripts.Actors.Player;
using UnityEngine;

public class DisableOutOfCameraRange : MonoBehaviour
{
	private float repeatTime = 0.5f;

	public float range = 50f;

	private float sqrRange;

	private bool isVisible;

	public bool useXZVector;

	public GameObject[] objectsToUse;

	private void Start()
	{
		Hide();
		sqrRange = range * range;
		InvokeRepeating("SlowUpdate", UnityEngine.Random.Range(0f, repeatTime), repeatTime);
	}

	private void SlowUpdate()
	{
		CheckVisibility();
	}

	private void CheckVisibility()
	{
		Vector3 vector = MyPlayer.Instance.transform.position;
		Vector3 vector2;
		if (useXZVector)
		{
			vector = VectorExtensions.XZVector(vector);
			vector2 = VectorExtensions.XZVector(base.transform.position);
		}
		else
		{
			vector2 = base.transform.position;
		}
		float sqrMagnitude = (vector - vector2).sqrMagnitude;
		if (isVisible)
		{
			if (sqrMagnitude > sqrRange)
			{
				Hide();
			}
		}
		else if (sqrMagnitude < sqrRange)
		{
			Show();
		}
	}

	private void Hide()
	{
		isVisible = false;
		GameObject[] array = objectsToUse;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	private void Show()
	{
		isVisible = true;
		GameObject[] array = objectsToUse;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
	}
}

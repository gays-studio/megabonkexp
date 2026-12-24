using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using UnityEngine;

public class AegisRenderer : MonoBehaviour
{
	public GameObject prefab;

	private List<GameObject> prefabs = new List<GameObject>();

	public float forwardOffset;

	private bool inited;

	private int maxAmount = 30;

	private void TryInit()
	{
		if (!inited)
		{
			inited = true;
			prefabs.Add(prefab);
		}
	}

	public void SetAmount(int amount)
	{
		int num = Mathf.Min(amount, maxAmount);
		TryInit();
		HideAll();
		for (int i = 0; i < num; i++)
		{
			if (i >= prefabs.Count)
			{
				GameObject item = Object.Instantiate(prefab, base.transform);
				prefabs.Add(item);
			}
			prefabs[i].SetActive(value: true);
		}
		for (int j = 0; j < num; j++)
		{
			float num2 = ((forwardOffset > 0f) ? forwardOffset : (MyPlayer.Instance.width * 3.5f));
			Quaternion quaternion = Quaternion.Euler(0f, (float)j * (360f / (float)num), 0f);
			Vector3 localPosition = quaternion * Vector3.forward * num2;
			prefabs[j].transform.localPosition = localPosition;
			prefabs[j].transform.localRotation = quaternion;
		}
	}

	private void HideAll()
	{
		foreach (GameObject prefab in prefabs)
		{
			prefab.SetActive(value: false);
		}
	}
}

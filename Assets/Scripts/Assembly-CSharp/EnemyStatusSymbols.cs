using System.Collections.Generic;
using UnityEngine;

public class EnemyStatusSymbols : MonoBehaviour
{
	public GameObject elite;

	public GameObject boss;

	public GameObject challenge;

	public GameObject bossMinimapIcon;

	public float size;

	public float padding;

	public void Set(bool isElite, bool isBoss, bool isChallenge)
	{
		elite.SetActive(isElite);
		boss.SetActive(isBoss);
		challenge.SetActive(isChallenge);
		bossMinimapIcon.SetActive(isBoss);
		List<Transform> list = new List<Transform>();
		if (isElite)
		{
			list.Add(elite.transform);
		}
		if (isBoss)
		{
			list.Add(boss.transform);
		}
		if (isChallenge)
		{
			list.Add(challenge.transform);
		}
		for (int i = 0; i < list.Count; i++)
		{
			float x = (size + padding) * ((float)(list.Count - 1) * -0.5f + (float)i);
			list[i].localPosition = new Vector3(x, 0f, 0f);
		}
	}
}

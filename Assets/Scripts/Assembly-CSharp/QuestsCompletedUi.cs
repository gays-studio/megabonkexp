using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;
using UnityEngine.UI;

public class QuestsCompletedUi : MonoBehaviour
{
	public GameObject prefab;

	public Transform contentParent;

	public ScrollRect scrollRect;

	public AudioSource source;

	private float delay = 0.35f;

	private void Start()
	{
		StartCoroutine(AnimateQuests(RunStats.achievements));
	}

	private IEnumerator AnimateQuests(List<MyAchievement> achievements)
	{
		yield return new WaitForSeconds(0.4f);
		int index = 0;
		foreach (MyAchievement achievement in achievements)
		{
			TestAddItem(achievement);
			source.pitch = 1f + (float)index / (float)achievements.Count * 0.5f;
			source.Play();
			yield return new WaitForSeconds(delay);
			index++;
		}
	}

	private void TestAddItem(MyAchievement ach)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, contentParent);
		gameObject.gameObject.SetActive(true);
		gameObject.GetComponent<QuestsCompletedEntry>().Set(ach);
		Canvas.ForceUpdateCanvases();
		scrollRect.verticalNormalizedPosition = 0f;
		Canvas.ForceUpdateCanvases();
	}
}

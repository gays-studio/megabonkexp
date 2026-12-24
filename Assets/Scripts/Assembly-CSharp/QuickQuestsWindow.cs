using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using UnityEngine;

public class QuickQuestsWindow : MonoBehaviour
{
	public GameObject prefab;

	public GameObject allQuestsCompletedText;

	private int numMaxQuests;

	private List<QuickQuestContainer> containers;

	private List<MyAchievement> quests;

	private Dictionary<MyAchievement, int> randomTieBreaker;

	private void Start()
	{
		Refresh();
		SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(Refresh));
		Invoke("Refresh", 2f);
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(Refresh));
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (DataManager.Instance == null)
		{
			return;
		}
		TryInit();
		List<MyAchievement> list = new List<MyAchievement>();
		foreach (MyAchievement quest in quests)
		{
			if (quest.IsCompleted())
			{
				list.Add(quest);
			}
		}
		foreach (MyAchievement item in list)
		{
			quests.Remove(item);
		}
		if (quests.Count < numMaxQuests)
		{
			List<MyAchievement> allAchievements = GetAllAchievements();
			int num = Mathf.Min(numMaxQuests - quests.Count, allAchievements.Count);
			for (int i = 0; i < num; i++)
			{
				quests.Add(allAchievements[i]);
			}
		}
		foreach (QuickQuestContainer container in containers)
		{
			container.gameObject.SetActive(false);
		}
		for (int j = 0; j < quests.Count; j++)
		{
			containers[j].gameObject.SetActive(true);
			containers[j].SetQuest(quests[j]);
		}
		if (quests.Count <= 0 && MyAchievements.AreAllQuestsCompleted())
		{
			allQuestsCompletedText.SetActive(true);
		}
		else
		{
			allQuestsCompletedText.SetActive(false);
		}
		UiUtility.RebuildUi(base.transform);
	}

	private int GetTie(MyAchievement a)
	{
		if (!randomTieBreaker.TryGetValue(a, out var value))
		{
			value = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			randomTieBreaker[a] = value;
		}
		return value;
	}

	private List<MyAchievement> GetAllAchievements()
	{
		List<MyAchievement> list = DataManager.Instance.unsortedAchievements.Where((MyAchievement a) => a != null && a.IsVisible() && !a.IsCompleted() && !quests.Contains(a)).ToList();
		list.Sort(delegate(MyAchievement a, MyAchievement b)
		{
			if (a == null || b == null)
			{
				return 0;
			}
			int num = b.GetProgress().CompareTo(a.GetProgress());
			if (num != 0)
			{
				return num;
			}
			int num2 = a.difficulty.CompareTo(b.difficulty);
			return (num2 != 0) ? num2 : GetTie(a).CompareTo(GetTie(b));
		});
		return list;
	}

	private void TryInit()
	{
		if (containers == null)
		{
			containers = new List<QuickQuestContainer>();
			containers.Add(prefab.GetComponent<QuickQuestContainer>());
			for (int i = 0; i < numMaxQuests - 1; i++)
			{
				containers.Add(UnityEngine.Object.Instantiate(prefab, prefab.transform.parent).GetComponent<QuickQuestContainer>());
			}
		}
		if (quests == null)
		{
			quests = new List<MyAchievement>();
			List<MyAchievement> allAchievements = GetAllAchievements();
			int num = Mathf.Min(numMaxQuests, allAchievements.Count);
			for (int j = 0; j < num; j++)
			{
				quests.Add(allAchievements[j]);
			}
		}
	}

	public QuickQuestsWindow()
	{
		numMaxQuests = 4;
		randomTieBreaker = new Dictionary<MyAchievement, int>();
	}
}

using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23B45A8) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B4F83) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B479F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private int GetTie(MyAchievement a)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B5565) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private List<MyAchievement> GetAllAchievements()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B5474) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23B50BB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public QuickQuestsWindow()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B55EF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

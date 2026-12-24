using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonTabsQuest : MyButtonTabs
{
	public TextMeshProUGUI t_progress;

	public TextMeshProUGUI t_unlcaimed;

	public RawImage i_progressBar;

	public GameObject unclaimedUi;

	private EAchievementType achievementType;

	private int unclaimed;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x2392123) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2392251) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Set(EAchievementType achievementType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2392397) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	private void OnClaimed(MyAchievement achievement)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239258A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public MyButtonTabsQuest()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2392670) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

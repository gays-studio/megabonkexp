using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class QuickQuestContainer : MonoBehaviour
{
	public RawImage icon;

	public RawImage progress;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_desc;

	public TextMeshProUGUI t_progress;

	private MyAchievement currentAchievement;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B41E9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B4259) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale obj)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B4294) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SetQuest(MyAchievement ach)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B4304) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

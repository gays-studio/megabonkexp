using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequirementPrefab : MonoBehaviour
{
	public GameObject checkMark;

	public GameObject progress;

	public TextMeshProUGUI t_requirement;

	public RawImage progressBar;

	public TextMeshProUGUI t_progress;

	public void Set(MyAchievement ach)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A741C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Set(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A7753) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void HideBar()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A78ED) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type RequirementPrefab)}) and cannot be created as IL.");
	}
}

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using UnityEngine;

public class RequirementsContainer : MonoBehaviour
{
	public RequirementPrefab[] reqContainers;

	public void Set(UnlockableBase unlockable)
	{
		RequirementPrefab[] array = reqContainers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(false);
		}
		int num = 0;
		MyAchievement unlockRequirement = unlockable.GetUnlockRequirement();
		if (unlockRequirement != null)
		{
			reqContainers[num].gameObject.SetActive(true);
			reqContainers[num].Set(unlockRequirement);
			num++;
		}
		UnlockableBase unlockableRequirement = unlockable.GetUnlockableRequirement();
		if (unlockableRequirement != null)
		{
			reqContainers[num].gameObject.SetActive(true);
			reqContainers[num].Set(unlockableRequirement);
		}
	}

	public void HideBar()
	{
		RequirementPrefab[] array = reqContainers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].HideBar();
		}
	}
}

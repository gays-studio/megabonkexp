using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class UnlocksExtraInformation : MonoBehaviour
{
	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_info;

	public TextMeshProUGUI t_infoNumbers;

	public LocalizedString titleStringWeapons;

	public LocalizedString titleStringCharacters;

	private PlayerInventory dummyInventory;

	public void TrySetInfo(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A8DC3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetInfoWeapon(WeaponData weaponData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A9004) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetCharacterInformation(CharacterData characterData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A95ED) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21AA478) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}

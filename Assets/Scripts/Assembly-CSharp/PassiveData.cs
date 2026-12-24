using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Me/Passive", order = 1)]
public class PassiveData : ScriptableObject
{
	public LocalizedString localizedName;

	public LocalizedString localizedDescription;

	public EPassive ePassive;

	public Texture icon;

	private PassiveAbility dummyPassive;

	public string GetName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBFB8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public string GetDescription()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBFDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB0A6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

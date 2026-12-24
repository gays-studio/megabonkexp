using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class HolyBookEffect : MonoBehaviour
{
	public EffectPlayer effectPlayer;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CF15A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CF43A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CF670) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnInventory(PlayerInventory inv)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CF7B0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Refresh(ItemBase obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CF6A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnUse(float radius)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CF7D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

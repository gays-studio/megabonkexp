using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class ToxicBarrelEffect : MonoBehaviour
{
	public EffectPlayer effectPlayer;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CF91A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CFBFA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CFE30) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnInventory(PlayerInventory inv)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CFF70) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Refresh(ItemBase obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CFE65) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnUse(float radius)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CFF95) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

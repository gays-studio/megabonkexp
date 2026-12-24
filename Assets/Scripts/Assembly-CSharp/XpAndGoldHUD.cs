using Cpp2IlInjected;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;

public class XpAndGoldHUD : MonoBehaviour
{
	public XpAndGoldText xpText;

	public XpAndGoldText goldText;

	public XpAndGoldText silverText;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237468D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23749AD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnGoldIncrease(PlayerInventory inv, int amount)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2374C18) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnXpIncrease(PlayerXp pXp, int amount)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2374EB8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSilverChange(int amount)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2374EF8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool IsActive()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2374C6B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

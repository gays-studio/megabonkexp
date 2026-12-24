using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ShopFooter : MonoBehaviour
{
	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public ShopContainer shopContainer;

	public RequirementsContainer requirementsContainer;

	public GameObject buy;

	public GameObject refund;

	public void Set(ShopContainer shopContainerClicked)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A5552) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SetLocked(ShopItemData shopItem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A578E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetUnlocked(ShopItemData shopItem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A572E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

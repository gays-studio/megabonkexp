using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class ShopContainer : MonoBehaviour
{
	public RawImage icon;

	public Transform levelsParent;

	public GameObject backgroundLocked;

	public GameObject backgroundUnlocked;

	public GameObject alert;

	public ShopItemData data
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21A4824) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21A4834) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A48BA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnButtonSelect(ShopContainer shopBtn)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A4A9F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A4DE2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Set(ShopItemData shopItemData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A4F01) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
	}

	private void RefreshLevel(bool isUnlocked)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A51D8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnShopItemLevelChanged(ShopContainer shopContainer)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A5461) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

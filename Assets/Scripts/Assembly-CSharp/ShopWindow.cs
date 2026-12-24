using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : MonoBehaviour
{
	public GameObject shopContainerPrefab;

	public Transform contentParent;

	public TabGridNavigation navigation;

	public Button btnBack;

	public ShopFooter shopFooter;

	public MyButtonNormal btnBuy;

	public MyButtonNormal btnRefund;

	public TextMeshProUGUI t_buy;

	public TextMeshProUGUI t_refund;

	private List<ShopContainer> shopContainers;

	public static Action<ShopContainer> A_LevelChanged;

	public ShopContainer currentContainer
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21A59E4) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21A59F4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A5A6F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A5C5E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A5F09) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void Buy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A6923) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Refund()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A6FB7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshPrices()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A6D76) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnShopClicked(ShopContainer shopContainerClicked)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A7219) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OnShopSelect(ShopContainer shopContainerClicked)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A731E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

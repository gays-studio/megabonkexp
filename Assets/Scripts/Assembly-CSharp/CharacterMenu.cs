using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class CharacterMenu : Window
{
	public BackEscape windowBackEscape;

	public static ECharacter selectedCharacter;

	public Transform characterGridParent;

	public GameObject characterPrefabUi;

	public MyButton b_confirm;

	public MyButton b_purchase;

	public MyButton b_back;

	public MyButton b_hatPrev;

	private List<MyButtonCharacter> characterButtons;

	public SkinSelection skinSelection;

	public GameObject hatSelection;

	public MyButton b_hats;

	private MyButtonCharacter selectedButton;

	public MainMenu mainMenu;

	public UnlocksUi shopUi;

	public new void FocusWindow()
	{
		TryInit();
		base.FocusWindow();
	}

	private new void Awake()
	{
		base.Awake();
		TryInit();
	}

	private new void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2394BE5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23941A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetupButtonNavigation()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2394E22) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnSelectCharacter(MyButtonCharacter characterButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2395064) is corrupt (Mismatched instance parameter. Expecting an instance of MyButton, actually {'this' (function parameter, type CharacterMenu)}) and cannot be created as IL.");
	}

	private void DisableNavigationStatWindow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2395407) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void EnableNavigationStatWindow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2395518) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnConfirmCharacter(MyButtonCharacter characterButton)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2395876) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void BuyCharacter()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23959CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2395A6A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private new void OnDisable()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2395AD6) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x2395B53) is corrupt (FieldRead is null) and cannot be created as IL.");
	}
}

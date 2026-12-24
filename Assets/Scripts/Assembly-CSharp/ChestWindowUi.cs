using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using TMPro;

public class ChestWindowUi : BaseEncounterWindow
{
	[CompilerGenerated]
	private sealed class _003CAnimateSingleTextObject_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TextMeshProUGUI text;

		public float fadeTime;

		private float _003Ctimer_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2388B74) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2388BC4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateSingleTextObject_003Ed__22(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2388930) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2388B90) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CAnimateText_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChestWindowUi _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2388F44) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2388F94) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateText_003Ed__21(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2388C37) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2388F60) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public TextMeshProUGUI t_itemName;

	public TextMeshProUGUI t_itemDesc;

	public TextMeshProUGUI t_itemRarity;

	public ChestOpening chestOpening;

	public LevelupScreen levelupScreen;

	public MyButtonOffersUtility b_banish;

	public MyButton b_open;

	public MyButton b_leave;

	public MyButton b_take;

	public ItemData itemData;

	public Window window;

	public static Action A_Open;

	public static Action A_Close;

	private EChest chestType;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2387742) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2387852) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void Open(EEncounter encounterType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238793F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void ShowOpenButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2387B38) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void OnClose()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2387B91) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void ChooseOffer(int index)
	{
	}

	private void OpeningFinished(ItemData unused)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2387C51) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateText_003Ed__21))]
	private IEnumerator AnimateText()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2387FFD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateSingleTextObject_003Ed__22))]
	private IEnumerator AnimateSingleTextObject(TextMeshProUGUI text, float fadeTime)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2388093) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void OpenButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2388145) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void TakeButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2388345) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void DiscardButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2388441) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void BanishButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23886CF) is corrupt (Mismatched instance parameter. Expecting an instance of LevelupScreen, actually {'this' (function parameter, type ChestWindowUi)}) and cannot be created as IL.");
	}
}

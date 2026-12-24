using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class QuestsCompletedUi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CAnimateQuests_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<MyAchievement> achievements;

		public QuestsCompletedUi _003C_003E4__this;

		private int _003Cindex_003E5__2;

		private List<MyAchievement>.Enumerator _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x237C744) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x237C794) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateQuests_003Ed__6(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237C36A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237C413) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237C720) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237C760) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public GameObject prefab;

	public Transform contentParent;

	public ScrollRect scrollRect;

	public AudioSource source;

	private float delay;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237C0B9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateQuests_003Ed__6))]
	private IEnumerator AnimateQuests(List<MyAchievement> achievements)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237C1E4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void TestAddItem(MyAchievement ach)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237C2D2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public QuestsCompletedUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237C350) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

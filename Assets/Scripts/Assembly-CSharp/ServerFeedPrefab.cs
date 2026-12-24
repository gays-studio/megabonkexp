using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerFeedPrefab : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShow_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ServerFeedPrefab _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2368E24) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2368E74) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShow_003Ed__9(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x2368BBD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2368E40) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public CanvasGroup canvasGroup;

	public RawImage i_icon;

	public TextMeshProUGUI t_info;

	private float currentTime;

	private float fadeTime;

	private float startFadeTime;

	private float destroyTime;

	private Action<ServerFeedPrefab> timeoutAction;

	public void SetFeed(string f, float duration, Action<ServerFeedPrefab> timeoutAction, Texture icon = null)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2368758) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShow_003Ed__9))]
	private IEnumerator Show()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2368AFD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

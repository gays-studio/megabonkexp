using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Audio;

public class CurrentSettings : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoUpdateResolution_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int index;

		public CurrentSettings _003C_003E4__this;

		public int oldValue;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2197DC4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2197E14) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoUpdateResolution_003Ed__17(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2197A6E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2197DE0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CDoUpdateTargetMonitor_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int index;

		public CurrentSettings _003C_003E4__this;

		public int oldValue;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21981C4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2198214) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoUpdateTargetMonitor_003Ed__22(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2197EEC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21981E0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CMoveToPrimaryDisplay_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21983B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2198404) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CMoveToPrimaryDisplay_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2198296) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21983D0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public AudioMixer audioMixer;

	public Material warningMaterial;

	public static CurrentSettings Instance;

	public static Action<EControllerType> A_ControllerTypeChanged;

	public static Action<string, object, object> A_SettingUpdated;

	public static Action<int> A_ResolutionChanged;

	private Resolution resolutionBeforeMonitorChange;

	private static bool firstResolutionChange;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219437B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2195333) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21953B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void UpdateSave()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2194575) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void BetterUpdateCfSettings(string settingName, object value, CFSettings cfSettings)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2195455) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string name, object value, object oldValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21956B8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateInputDelay(int i)
	{
		throw new AnalysisFailedException("Writing IL for ConditionalMoveAction is not implemented.");
	}

	private void UpdateLanguage(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219634C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateSkipChestAnimation(int i)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2196480) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateWarningColor(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21966AC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateResolution(int index, int oldValue)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21966F7) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void UpdateMonitor(int index, int oldValue)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2196787) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoUpdateResolution_003Ed__17))]
	private IEnumerator DoUpdateResolution(int index, int oldValue)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2196917) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void AcceptResolution(int newValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2196A73) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RevertResolution(int oldValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2196BE4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoUpdateTargetMonitor_003Ed__22))]
	private IEnumerator DoUpdateTargetMonitor(int index, int oldValue)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21969A7) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void AcceptTargetMonitor(int newValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2196EC3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RevertTargetMonitor(int oldValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2197357) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetResolution(int index)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2196D67) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CMoveToPrimaryDisplay_003Ed__27))]
	private IEnumerator MoveToPrimaryDisplay()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2197567) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void UpdateFullscreenMode(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2196814) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateVSync(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21954E4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateMaxFps(int i)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219550D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateShadowQuality(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2196827) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateShadowResolution(int i)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2196847) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateTextureQuality(int i)
	{
		throw new AnalysisFailedException("An action of type SubtractRegFromRegAction at (0x2196865) is corrupt (Missing an argument) and cannot be created as IL.");
	}

	private void UpdateAntiAliasing(int i)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2196873) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateSoftParticles(int b)
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x21968A5) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public void UpdateMixerVolume(float f, string groupVolumeName)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x21968CD) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private float SliderToDb(float sliderValue)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x21975C3) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void RefreshAudioMixer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219760C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static CurrentSettings()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21979DE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Utils
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ExternalTools : IExternalTools
	{
		private static Func<object> _getPlatformInitializerDelegate;

		private bool _isEditorPaused;

		private Action<bool> _EditorPausedStateChangedEvent;

		[CompilerGenerated]
		private Action<uint, bool> m_XboxOneInput_OnGamepadStateChange;

		public static Func<object> getPlatformInitializerDelegate
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C68D2) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21C690A) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
		}

		public bool isEditorPaused
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C6943) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		public bool UnityInput_IsTouchPressureSupported
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6F92) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public event Action<bool> EditorPausedStateChangedEvent
		{
			add
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C697E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
			remove
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C6A1E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public event Action<uint, bool> XboxOneInput_OnGamepadStateChange
		{
			[CompilerGenerated]
			add
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C6B11) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
			[CompilerGenerated]
			remove
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C6BC1) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public void Destroy()
		{
		}

		public object GetPlatformInitializer()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6A92) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public string GetFocusedEditorWindowTitle()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C6AB8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public bool IsEditorSceneViewFocused()
		{
			return 0 != 0;
		}

		public bool LinuxInput_IsJoystickPreconfigured(string name)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6AD5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public int XboxOneInput_GetUserIdForGamepad(uint id)
		{
			return 0;
		}

		public ulong XboxOneInput_GetControllerId(uint unityJoystickId)
		{
			return 0uL;
		}

		public bool XboxOneInput_IsGamepadActive(uint unityJoystickId)
		{
			return 0 != 0;
		}

		public string XboxOneInput_GetControllerType(ulong xboxControllerId)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C6C88) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public uint XboxOneInput_GetJoystickId(ulong xboxControllerId)
		{
			return 0u;
		}

		public void XboxOne_Gamepad_UpdatePlugin()
		{
		}

		public bool XboxOne_Gamepad_SetGamepadVibration(ulong xboxOneJoystickId, float leftMotor, float rightMotor, float leftTriggerLevel, float rightTriggerLevel)
		{
			return 0 != 0;
		}

		public void XboxOne_Gamepad_PulseVibrateMotor(ulong xboxOneJoystickId, int motorInt, float startLevel, float endLevel, ulong durationMS)
		{
		}

		public void GetDeviceVIDPIDs(out List<int> vids, out List<int> pids)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C6D12) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public int GetAndroidAPILevel()
		{
			return -1;
		}

		public void WindowsStandalone_ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize)
		{
		}

		public bool UnityUI_Graphic_GetRaycastTarget(object graphic)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C6DB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C6EB4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float UnityInput_GetTouchPressure(ref Touch touch)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6FA5) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Touch, actually {'this' (function parameter, type Rewired.Utils.ExternalTools)}) and cannot be created as IL.");
		}

		public float UnityInput_GetTouchMaximumPossiblePressure(ref Touch touch)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6FB5) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Touch, actually {'this' (function parameter, type Rewired.Utils.ExternalTools)}) and cannot be created as IL.");
		}

		public IControllerTemplate CreateControllerTemplate(Guid typeGuid, object payload)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7012) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Type[] GetControllerTemplateTypes()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C703B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public Type[] GetControllerTemplateInterfaceTypes()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C70EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

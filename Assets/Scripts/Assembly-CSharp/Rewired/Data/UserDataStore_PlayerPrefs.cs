using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2IlInjected;
using Rewired.Utils.Attributes;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	public class UserDataStore_PlayerPrefs : UserDataStore
	{
		private class ControllerAssignmentSaveInfo
		{
			public class PlayerInfo
			{
				public int id;

				public bool hasKeyboard;

				public bool hasMouse;

				public JoystickInfo[] joysticks;

				public int joystickCount
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC1E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public int IndexOfJoystick(int joystickId)
				{
					throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21DF27B) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public bool ContainsJoystick(int joystickId)
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DF298) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public class JoystickInfo
			{
				public Guid instanceGuid;

				public string hardwareIdentifier;

				public int id;
			}

			public PlayerInfo[] players;

			public int playerCount
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC547) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public ControllerAssignmentSaveInfo()
			{
			}

			public ControllerAssignmentSaveInfo(int playerCount)
			{
				throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21DE05E) is corrupt (Missing created local or type of array) and cannot be created as IL.");
			}

			public int IndexOfPlayer(int playerId)
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21DBE6F) is corrupt (FieldRead is null) and cannot be created as IL.");
			}

			public bool ContainsPlayer(int playerId)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DBE08) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private class JoystickAssignmentHistoryInfo
		{
			public readonly Joystick joystick;

			public readonly int oldJoystickId;

			public JoystickAssignmentHistoryInfo(Joystick joystick, int oldJoystickId)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC177) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		[Serializable]
		private class ControllerElementByRoleMap
		{
			[Serializable]
			public struct Entry
			{
				public int actionId;

				public ControllerElementType elementType;

				public AxisRange axisRange;

				public bool invert;

				public Pole axisContribution;

				public bool TryGetElementAssignment(ControllerType controllerType, Controller.Element targetElement, out ElementAssignment assignment)
				{
					throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21D8C6C) is corrupt (FieldRead is null) and cannot be created as IL.");
				}

				public override string ToString()
				{
					throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21DF580) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
				}
			}

			[DoNotSerialize]
			public string role;

			public List<Entry> data;

			[Preserve]
			public ControllerElementByRoleMap()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21DDD33) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public void Add(ActionElementMap elementMap)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DDDBC) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public override string ToString()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21DF387) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public string ToJson()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DDD72) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public static ControllerElementByRoleMap FromJson(string role, string json)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D9BB7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public enum ActionMappingSaveMode
		{
			ByController = 0,
			ByControllerElementRole = 1
		}

		[CompilerGenerated]
		private sealed class _003CLoadJoystickAssignmentsDeferred_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UserDataStore_PlayerPrefs _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21DF884) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21DF8D4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CLoadJoystickAssignmentsDeferred_003Ed__88(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DF769) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21DF8A0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		private const string thisScriptName = "UserDataStore_PlayerPrefs";

		private const string logPrefix = "Rewired: ";

		private const string playerPrefsKeySuffix_controllerAssignments = "ControllerAssignments";

		private const int controllerMapPPKeyVersion_original = 0;

		private const int controllerMapPPKeyVersion_includeDuplicateJoystickIndex = 1;

		private const int controllerMapPPKeyVersion_supportDisconnectedControllers = 2;

		private const int controllerMapPPKeyVersion_includeFormatVersion = 2;

		private const int controllerMapPPKeyVersion = 2;

		private const int controllerElementByRoleMapPPKeyVersion = 0;

		[Tooltip("Should this script be used? If disabled, nothing will be saved or loaded.")]
		[SerializeField]
		private bool isEnabled;

		[Tooltip("Should saved data be loaded on start?")]
		[SerializeField]
		private bool loadDataOnStart;

		[Tooltip("Should Player Joystick assignments be saved and loaded? This is not totally reliable for all Joysticks on all platforms. Some platforms/input sources do not provide enough information to reliably save assignments from session to session and reboot to reboot.")]
		[SerializeField]
		private bool loadJoystickAssignments;

		[Tooltip("Should Player Keyboard assignments be saved and loaded?")]
		[SerializeField]
		private bool loadKeyboardAssignments;

		[Tooltip("Should Player Mouse assignments be saved and loaded?")]
		[SerializeField]
		private bool loadMouseAssignments;

		[Tooltip("How should Action mapping data be saved?\n\nBy Controller: Data is stored per-controller. Action mappings apply only to the specific controller for which it was saved.\n\nBy Controller Element Role: Data is stored per-element on the controller if the controller element has a known role. Action mappings are mirrored on controller elements with the same role on all other controllers for the Player. Example: When saving Action mappings for a gamepad, element on all gamepads that have the same roles will inherit the mappings. This allows you to remap once for all compatible gamepads simultaneously, for example. This can extend beyond just gamepads, however. For example: On a console platform, a racing wheel with A, B, X, Y, D-Pad etc. elements will also reflect the same Action mappings if the gamepad is remapped. Action mappings for any controller elements that do not have known roles will be saved per-controller. Warning: Do not use this mode if you need to allow a Player to save different mappings for multiple controllers of the same type such as gamepads. (This option currently works best for gamepads and only miminally for other controller types.)")]
		[SerializeField]
		private ActionMappingSaveMode _actionMappingSaveMode;

		[Tooltip("The PlayerPrefs key prefix. Change this to change how keys are stored in PlayerPrefs. Changing this will make saved data already stored with the old key no longer accessible.")]
		[SerializeField]
		private string playerPrefsKeyPrefix;

		[NonSerialized]
		private bool allowImpreciseJoystickAssignmentMatching;

		[NonSerialized]
		private bool deferredJoystickAssignmentLoadPending;

		[NonSerialized]
		private bool wasJoystickEverDetected;

		[NonSerialized]
		private List<int> __allActionIds;

		[NonSerialized]
		private string __allActionIdsString;

		[NonSerialized]
		private readonly StringBuilder _sb;

		[NonSerialized]
		private Dictionary<string, ControllerElementByRoleMap> _tempElementByRoleMaps;

		[NonSerialized]
		private Dictionary<string, bool> _tempElementByRoleMapsEnabled;

		public bool IsEnabled
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D4323) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool LoadDataOnStart
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D4343) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool LoadJoystickAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D4363) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool LoadKeyboardAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D4383) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool LoadMouseAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D43A3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public ActionMappingSaveMode actionMappingSaveMode
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D43C3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public string PlayerPrefsKeyPrefix
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D43E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21D43F4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		private string playerPrefsKey_controllerAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D4447) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
			}
		}

		private bool loadControllerAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D4456) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private List<int> allActionIds
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D44DD) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private string allActionIdsString
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D4808) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public override void Save()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4930) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4CAE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerData(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4D98) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SavePlayerData(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4E44) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveInputBehavior(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4F68) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Load()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D50F0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D536E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadControllerData(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D5468) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadPlayerData(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D5504) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadInputBehavior(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D5698) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnInitialize()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D57F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D6248) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D65A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D67D4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D6837) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D6937) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadAll()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D5177) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadPlayerDataNow(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D55F2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadPlayerDataNow(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D6CB4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadAllJoystickCalibrationData()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D7089) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadJoystickCalibrationData(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D88D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadJoystickCalibrationData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D89C4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int LoadJoystickData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D633C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D5402) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int LoadControllerDataNow(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D54C3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D765C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D6AB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, ControllerElementByRoleMap> elementByRoleMaps)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D8A8D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private int LoadInputBehaviors(int playerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D72F2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int LoadInputBehaviorNow(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D570B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D9BF7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadControllerAssignmentsNow()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D6B97) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool LoadKeyboardAndMouseAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D9F35) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadJoystickAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DA740) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private ControllerAssignmentSaveInfo LoadControllerAssignmentData()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D9D52) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CLoadJoystickAssignmentsDeferred_003Ed__88))]
		private IEnumerator LoadJoystickAssignmentsDeferred()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D655D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void SaveAll()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4996) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SavePlayerDataNow(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4EB2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SavePlayerDataNow(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC591) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveAllJoystickCalibrationData()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC6D9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickCalibrationData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DCCC3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickCalibrationData(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DCC48) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D65EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private unsafe void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			int value = ((int*)playerId)->m_value;
			SaveControllerMaps(playerId, controllerType, controllerId);
			if (value == 2)
			{
				SaveJoystickCalibrationData(playerId);
			}
			PlayerPrefs.Save();
			PlayerPrefs.Save();
		}

		private void SaveControllerDataNow(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D4DF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DCB4D) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.PlayerSaveData, actually {'this' (function parameter, type Rewired.Data.UserDataStore_PlayerPrefs)}) and cannot be created as IL.");
		}

		private void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DCE0F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMap(Player player, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D6884) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMapByController(Player player, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DD024) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.ControllerMap, actually {'this' (function parameter, type Rewired.Data.UserDataStore_PlayerPrefs)}) and cannot be created as IL.");
		}

		private void SaveControllerMapByControllerElementRole(Player player, Controller controller, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DD26E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, ControllerElementByRoleMap> maps)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21DDB6D) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DCA2E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviorNow(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D4FDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DDE97) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool SaveControllerAssignments()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D58F0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool ControllerAssignmentSaveDataExists()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DE18A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		private string GetControllerMapPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DD828) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetControllerElementByRoleMapPlayerPrefsKey(Player player, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D9A85) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetJoystickCalibrationMapPlayerPrefsKey(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DCD7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetControllerMapKnownActionIdsPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DD998) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetInputBehaviorPlayerPrefsKey(Player player, int inputBehaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DDEF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendBaseKey(StringBuilder sb, string playerPrefsKeyPrefix)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE204) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendPlayerKey(StringBuilder sb, Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE249) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendControllerMapKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE2C6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendControllerMapKnownActionIdsKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE596) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE6EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE366) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendJoystickCalibrationMapKey(StringBuilder sb, Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE473) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendInputBehaviorKey(StringBuilder sb, int inputBehaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DE603) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetControllerMapXml(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D8E03) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
		}

		private List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D8F45) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private string GetJoystickCalibrationMapXml(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D8941) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private string GetInputBehaviorXml(Player player, int id)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D9CA1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D92DA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Joystick FindJoystickPrecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DBF21) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryFindJoysticksImprecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DC27F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DEB49) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void RefreshLayoutManager(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D884D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnControllerMapsSaved(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21DC8F2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Type GetControllerMapType(ControllerType controllerType)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x21DE9DE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DF0E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public UserDataStore_PlayerPrefs()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21DF1AF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

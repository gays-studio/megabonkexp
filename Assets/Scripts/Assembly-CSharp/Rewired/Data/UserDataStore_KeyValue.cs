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
	public abstract class UserDataStore_KeyValue : UserDataStore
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
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D37E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public int IndexOfJoystick(int joystickId)
				{
					throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D383B) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public bool ContainsJoystick(int joystickId)
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D3858) is corrupt (One of the arguments is null) and cannot be created as IL.");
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
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D35E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public ControllerAssignmentSaveInfo()
			{
			}

			public ControllerAssignmentSaveInfo(int playerCount)
			{
				throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21D364E) is corrupt (Missing created local or type of array) and cannot be created as IL.");
			}

			public int IndexOfPlayer(int playerId)
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21D372F) is corrupt (FieldRead is null) and cannot be created as IL.");
			}

			public bool ContainsPlayer(int playerId)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D3788) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private class JoystickAssignmentHistoryInfo
		{
			public readonly Joystick joystick;

			public readonly int oldJoystickId;

			public JoystickAssignmentHistoryInfo(Joystick joystick, int oldJoystickId)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D38D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected interface IDataStore
		{
			bool Save();

			bool Load();

			bool Clear();

			bool TryGetValue(string key, out object result);

			bool SetValue(string key, object value);
		}

		[Serializable]
		protected class ControllerElementByRoleMap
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
					throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21D3D8C) is corrupt (FieldRead is null) and cannot be created as IL.");
				}

				public override string ToString()
				{
					throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D3F70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
				}
			}

			[DoNotSerialize]
			public string role;

			public List<Entry> data;

			[Preserve]
			public ControllerElementByRoleMap()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D3983) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public void Add(ActionElementMap elementMap)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D39FC) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public override string ToString()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D3B67) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public string ToJson()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D3CD2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public static ControllerElementByRoleMap FromJson(string role, string json)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D3D37) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public enum ActionMappingSaveMode
		{
			ByController = 0,
			ByControllerElementRole = 1
		}

		[CompilerGenerated]
		private sealed class _003CLoadJoystickAssignmentsDeferred_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UserDataStore_KeyValue _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D42C4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21D4314) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CLoadJoystickAssignmentsDeferred_003Ed__81(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D41A9) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21D42E0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		private static readonly string thisScriptName;

		private const string logPrefix = "Rewired: ";

		private const string key_controllerAssignments = "ControllerAssignments";

		private const int controllerMapKeyVersion = 0;

		private const int controllerElementByRoleMapKeyVersion = 0;

		[Tooltip("Should this script be used? If disabled, nothing will be saved or loaded.")]
		[SerializeField]
		private bool _isEnabled;

		[Tooltip("Should saved data be loaded on start?")]
		[SerializeField]
		private bool _loadDataOnStart;

		[Tooltip("Should Player Joystick assignments be saved and loaded? This is not totally reliable for all Joysticks on all platforms. Some platforms/input sources do not provide enough information to reliably save assignments from session to session and reboot to reboot.")]
		[SerializeField]
		private bool _loadJoystickAssignments;

		[Tooltip("Should Player Keyboard assignments be saved and loaded?")]
		[SerializeField]
		private bool _loadKeyboardAssignments;

		[Tooltip("Should Player Mouse assignments be saved and loaded?")]
		[SerializeField]
		private bool _loadMouseAssignments;

		[Tooltip("How should Action mapping data be saved?\n\nBy Controller: Data is stored per-controller. Action mappings apply only to the specific controller for which it was saved.\n\nBy Controller Element Role: Data is stored per-element on the controller if the controller element has a known role. Action mappings are mirrored on controller elements with the same role on all other controllers for the Player. Example: When saving Action mappings for a gamepad, element on all gamepads that have the same roles will inherit the mappings. This allows you to remap once for all compatible gamepads simultaneously, for example. This can extend beyond just gamepads, however. For example: On a console platform, a racing wheel with A, B, X, Y, D-Pad etc. elements will also reflect the same Action mappings if the gamepad is remapped. Action mappings for any controller elements that do not have known roles will be saved per-controller. Warning: Do not use this mode if you need to allow a Player to save different mappings for multiple controllers of the same type such as gamepads. (This option currently works best for gamepads and only miminally for other controller types.)")]
		[SerializeField]
		private ActionMappingSaveMode _actionMappingSaveMode;

		[NonSerialized]
		private bool _allowImpreciseJoystickAssignmentMatching;

		[NonSerialized]
		private bool _deferredJoystickAssignmentLoadPending;

		[NonSerialized]
		private bool _wasJoystickEverDetected;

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

		public bool isEnabled
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C85D3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool loadDataOnStart
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C85F3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool loadJoystickAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C8613) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool loadKeyboardAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C8633) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool loadMouseAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C8653) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public ActionMappingSaveMode actionMappingSaveMode
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C8673) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		protected abstract IDataStore dataStore { get; }

		private bool loadControllerAssignments
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C8696) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private List<int> allActionIds
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C871D) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private string allActionIdsString
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C8A48) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public override void Save()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C8B8B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C8FF6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerData(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9140) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SavePlayerData(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C934C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveInputBehavior(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9550) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Load()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C979B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9A76) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadControllerData(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9C10) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadPlayerData(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9E1C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void LoadInputBehavior(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CA010) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnInitialize()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C75C4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CAC78) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB055) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB2F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CB367) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB4EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public virtual void ClearSaveData()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB746) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadAll()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C9867) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadPlayerDataNow(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C9F52) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadPlayerDataNow(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB8F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadAllJoystickCalibrationData()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CBCC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadJoystickCalibrationData(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CD2FC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadJoystickCalibrationData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CD452) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadJoystickData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CAD6C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C9B22) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int LoadControllerDataNow(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C9D36) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CC23E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB581) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, ControllerElementByRoleMap> elementByRoleMaps)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CD511) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private int LoadInputBehaviors(int playerId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CBED2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int LoadInputBehaviorNow(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CA0BB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int LoadInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CE63F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadControllerAssignmentsNow()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CB7D7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool LoadKeyboardAndMouseAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21CE9E0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool LoadJoystickAssignmentsNow(ControllerAssignmentSaveInfo data)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CF140) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private ControllerAssignmentSaveInfo LoadControllerAssignmentData()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CE851) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CLoadJoystickAssignmentsDeferred_003Ed__81))]
		private IEnumerator LoadJoystickAssignmentsDeferred()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21CB00D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void SaveAll()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C8C36) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SavePlayerDataNow(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C93F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SavePlayerDataNow(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D0D3E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveAllJoystickCalibrationData()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D0E56) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickCalibrationData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D1492) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickCalibrationData(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D136D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveJoystickData(int joystickId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB09C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21C90C4) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void SaveControllerDataNow(ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C9266) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D124D) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.PlayerSaveData, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D16BF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMap(Player player, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CB444) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveControllerMapByController(Player player, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D18F4) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.ControllerMap, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private void SaveControllerMapByControllerElementRole(Player player, Controller controller, ControllerMap controllerMap)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D1C61) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, ControllerElementByRoleMap> maps)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21D2727) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D116B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviorNow(int playerId, int behaviorId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C95FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D2870) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool SaveControllerAssignments()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CA229) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void AppendPlayerKey(StringBuilder sb, Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CE379) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetControllerMapKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D2446) is corrupt (Mismatched instance parameter. Expecting an instance of System.Text.StringBuilder, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private string GetControllerMapKnownActionIdsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D25A6) is corrupt (Mismatched instance parameter. Expecting an instance of System.Text.StringBuilder, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private static void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int keyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D2B71) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int keyVersion)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CE426) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetJoystickCalibrationMapKey(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D1567) is corrupt (Mismatched instance parameter. Expecting an instance of System.Text.StringBuilder, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private string GetInputBehaviorKey(Player player, int inputBehaviorId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D29B5) is corrupt (Mismatched instance parameter. Expecting an instance of System.Text.StringBuilder, actually {'this' (function parameter, type Rewired.Data.UserDataStore_KeyValue)}) and cannot be created as IL.");
		}

		private string GetControllerMapJson(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CD7CB) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
		}

		private List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21CD8B4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private string GetJoystickCalibrationMapJson(Joystick joystick)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CD3D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private string GetInputBehaviorJson(Player player, int id)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21CE75F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CDBE2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Joystick FindJoystickPrecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D07B1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryFindJoysticksImprecise(ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D0A6F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void RefreshLayoutManager(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CD26D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnControllerMapsSaved(Player player)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21D1032) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D2DF9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static bool TryGetString(IDataStore store, string key, out string result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21CE50A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21D3395) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected UserDataStore_KeyValue()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C7793) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static UserDataStore_KeyValue()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21D3484) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}
	}
}
